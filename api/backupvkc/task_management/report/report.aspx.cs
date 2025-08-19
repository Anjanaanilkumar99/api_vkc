using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    string scheme_id = "";
    string state_d = "", state_s = "", state_r = "", keyword_d="", keyword_s="", keyword_r="", district_d="", district_s = "", district_r = "", status="";
   
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }

    public void getdata()
    {
        int index = 0;
        int size = 100;

        // Retrieve pagination parameters
        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }
        if (Request.Form["state"] != null)
        {
            state_d = "and d.state='" + Request.Form["state"]+"'";
            state_s = "and sd.state='" + Request.Form["state"]+"'";
            state_r = "and r.state='" + Request.Form["state"]+"'";
        }
        if (Request.Form["keyword"] != null)
        {
            keyword_d = "AND d.name LIKE '%" + Request.Form["keyword"]+"%' OR d.code LIKE '%" + Request.Form["keyword"] + @"%'";
            keyword_s = "AND sd.name LIKE '%" + Request.Form["keyword"]+"%' OR sd.code LIKE '%" + Request.Form["keyword"] + @"%'";
            keyword_r = "AND r.name LIKE '%" + Request.Form["keyword"]+"%' OR r.code LIKE '%" + Request.Form["keyword"] + @"%'";
        }
        if (Request.Form["district"] != null)
        {
            district_d = "AND d.district='"+Request.Form["district"]+"'";
            district_s = "AND sd.district='"+Request.Form["district"]+"'";
            district_r = "AND r.district='"+Request.Form["district"]+"'";
        }
        if (Request.Form["status"] != null)
        {
            status = Request.Form["status"];
        }
        if (Request.Form["scheme_id"] != null)
        {
            scheme_id = Request.Form["scheme_id"];
        }

        string baseQuery = @"SELECT DISTINCT 
        user_type,
        p.qr_code,
		p.addedon,

        s.user_id,
        s.added_on,
        --s.added_on as claimed,
        p.dealer,
        p.retailer,
        p.subdealer,
	CASE 
        WHEN p.subdealer = 1 OR p.dealer = 1 OR p.retailer = 1 THEN 'claimed'
        WHEN p.subdealer = 0 AND p.dealer = 0 AND p.retailer = 0 THEN 'unclaimed'
    END AS claim_status,

        CASE 
    WHEN s.user_type = 'dealer' THEN d.name
    WHEN s.user_type = 'subdealer' THEN sd.name
    WHEN s.user_type = 'retailer' THEN r.name
END AS dealer_name,
CASE 
    WHEN s.user_type = 'dealer' THEN d.code
    WHEN s.user_type = 'subdealer' THEN sd.code
    WHEN s.user_type = 'retailer' THEN r.code
END AS dealer_code,
CASE 
    WHEN s.user_type = 'dealer' THEN d.state
    WHEN s.user_type = 'subdealer' THEN sd.state
    WHEN s.user_type = 'retailer' THEN r.state
END AS state,
CASE 
    WHEN s.user_type = 'dealer' THEN d.location
    WHEN s.user_type = 'subdealer' THEN sd.location
    WHEN s.user_type = 'retailer' THEN r.location
END AS location,
        s.added_on claimed_date
        FROM tbl_scheme_transfer s
        INNER JOIN tbl_product_qrcode_pool p ON p.qr_code = s.sub_carton
        LEFT JOIN tbl_dealers d ON s.user_id = d.id AND s.user_type = 'dealer' " + state_d + @" " + keyword_d + @" " + district_d + @" 
        LEFT JOIN tbl_subdealers sd ON s.user_id = sd.id AND s.user_type = 'subdealer' " + state_s + @" " + keyword_s + @" " + district_s + @"
        LEFT JOIN tbl_retailers r ON s.user_id = r.id AND s.user_type = 'retailer' " + state_r + @" " + keyword_r + @" " + district_r + @"
where (1=1) ";

        // Add status filter
        if (!string.IsNullOrEmpty(status))
        {
            if (status == "claimed")
            {
                baseQuery += " AND (p.subdealer = 1 OR p.dealer = 1 OR p.retailer = 1)";
            }
            else
            {
                baseQuery += " AND (p.subdealer = 0 AND p.dealer = 0 AND p.retailer = 0)";
            }
        }
        if (!string.IsNullOrEmpty(scheme_id))
        {
            baseQuery += " AND s.scheme_id = '" + scheme_id + "'";
        }

        baseQuery += " order by p.qr_code asc ";
        Response.Write(baseQuery);
        return;
        DataSet ds = cc.joinselect(baseQuery);

        if (ds.Tables[0].Rows.Count > 0)
        {
            // Get the first DataTable
            DataTable table = ds.Tables[0];

            // Use LINQ to get distinct qr_code values
            var distinctQrCodes1 = table.AsEnumerable()
                                        .Select(row => new
                                        {
                                            QrCode = row.Field<string>("qr_code"),
                                            Dealer = row.Field<Int32>("dealer"),
                                            Subealer = row.Field<Int32>("subdealer"),
                                            Retailer = row.Field<Int32>("retailer"),
                                            Status = row.Field<string>("claim_status"),
                                            Date = row.Field<DateTime>("added_on"),
                                        })
                                        .Distinct();
            var distinctQrCodes = distinctQrCodes1.Skip(index).Take(size);


            // Optionally convert to a list or other structure
            var qrCodeList = distinctQrCodes.ToList();

            json = "{'status':true,'Message' :'Success!','details':[";
            // Example: Print distinct qr_code values
            foreach (var qrCode in qrCodeList)
            {
                json += "{'Qrcode':'" + qrCode.QrCode + "','Date':'" + qrCode.Date + "','dealer':'"+ qrCode.Dealer + "','subdealer':'"+ qrCode.Subealer + "','retailer':'"+ qrCode.Retailer + "','data':[";

                var datas = table.AsEnumerable()
                                       .Where(row => row.Field<string>("qr_code") == qrCode.QrCode);
                foreach (var data in datas)
                {
                    json += "{'user_type':'"+ data.Field<string>("user_type") + "',";
                    json += "'user_id':'"+ data.Field<Int32>("user_id") + "',";
                    json += "'name':'"+ data.Field<string>("dealer_name") + "',";
                    json += "'code':'"+ data.Field<string>("dealer_code") + "',";
                    json += "'state':'"+ data.Field<string>("state") + "',";
                    json += "'location':'"+ data.Field<string>("location") + "',";
                    json += "'status':'" + data.Field<string>("claim_status") + "',";
                    json += "'date':'"+ data.Field<DateTime>("claimed_date") + "'}";

                }

                json+="]},";
               
            }
            json = json.TrimEnd(',');
            json += "]}";
        }
        else
        {
            json = "{'status':false,'Message' :'No data found!'}";
            json = json.Replace("'", "\"");
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
        return;












        ////Response.Write(baseQuery);
        ////return;

        //// Get total count of matching records
        //string countQuery = "SELECT COUNT(*) AS totalCount FROM (" + baseQuery + ") AS totalRecords";
        //DataSet countDs = cc.joinselect(countQuery);
        //int totalCount = int.Parse(countDs.Tables[0].Rows[0]["totalCount"].ToString());
        //int totalPages = (int)Math.Ceiling((double)totalCount / size);

        //// Add pagination using OFFSET-FETCH
        //string dataQuery = baseQuery + @"
        //ORDER BY p.addedon DESC
        //OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";

        //// Execute the data query
        //DataSet dataDs = cc.joinselect(dataQuery);

        //// Build the JSON response
        //if (dataDs.Tables[0].Rows.Count > 0)
        //{
        //    var response = new
        //    {
        //        status = true,
        //        Message = "Success.",
        //        totalCount = totalCount,
        //        totalPages = totalPages,
        //        data = dataDs.Tables[0].AsEnumerable().Select(row => new
        //        {
        //            user_type = row["user_type"].ToString(),
        //            qr_code = row["qr_code"].ToString(),
        //            user_id = row["user_id"].ToString(),
        //            dealer_claimed = row["dealer_claimed"].ToString(),
        //            subdealer_claimed = row["subdealer_claimed"].ToString(),
        //            retailer_claimed = row["retailer_claimed"].ToString(),

        //            dealer = row["dealer"].ToString(),
        //            retailer = row["retailer"].ToString(),
        //            subdealer = row["subdealer"].ToString(),
        //            dealer_name = row["dealer_name"].ToString(),
        //            subdealer_name = row["subdealer_name"].ToString(),
        //            retailer_name = row["retailer_name"].ToString(),
        //            dealer_code = row["dealer_code"].ToString(),
        //            subdealer_code = row["subdealer_code"].ToString(),
        //            retailer_code = row["retailer_code"].ToString(),
        //            dealer_location = row["dealer_location"].ToString(),
        //            subdealer_location = row["subdealer_location"].ToString(),
        //            retailer_location = row["retailer_location"].ToString(),
        //            dealer_state = row["dealer_state"].ToString(),
        //            subdealer_state = row["subdealer_state"].ToString(),
        //            retailer_state = row["retailer_state"].ToString(),
        //            date = row["addedon"].ToString(),
        //            status = (row["dealer"].ToString() == "1" || row["retailer"].ToString() == "1" || row["subdealer"].ToString() == "1") ? "claimed" : "unclaimed"
        //        })
        //    };

        //    string jsonResponse = Newtonsoft.Json.JsonConvert.SerializeObject(response);
        //    Response.ContentType = "application/json";
        //    Response.Write(jsonResponse);
        //    Response.End();
        //}
        //else
        //{
        //    var response = new
        //    {
        //        status = false,
        //        Message = "No data found!"
        //    };

        //    string jsonResponse = Newtonsoft.Json.JsonConvert.SerializeObject(response);
        //    Response.ContentType = "application/json";
        //    Response.Write(jsonResponse);
        //    Response.End();
        //}
    }


}