using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    string added_on = "";
    string qr_code = "", type="", user_id="", from_date="", to_date;


    protected void Page_Load(object sender, EventArgs e)
    {
      // chk_tocken();

        getdata();
    }
    public void chk_tocken()
    {
        CommFuncs CommFuncs = new CommFuncs();

        string id = "";
        if (Request.Headers["Authorization"] != null)
        {
            id = CommFuncs.get_tocken_details(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
        }


        if (id == "Oops! Tocken Expired!")
        {
            json = "{'status':false,'Message' :'Oops! Tocken Expired!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
        else if (id != "")
        {

        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Unauthorised Access!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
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

        if (Request.Form["qr_code"] != null)
        {
            qr_code = Request.Form["qr_code"];
        }

        string baseQuery = @"SELECT DISTINCT 
s.id,
    s.user_type,
    s.user_id,
    s.added_on,
    s.sub_carton,
s.scheme_id,
s.added_type,
s.art_no,
s.remark,
s.color,
s.size,
s.sap_code,
s.qty,
s.point,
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
    LEFT JOIN tbl_dealers d ON s.user_id = d.id AND s.user_type = 'dealer'
    LEFT JOIN tbl_subdealers sd ON s.user_id = sd.id AND s.user_type = 'subdealer'
    LEFT JOIN tbl_retailers r ON s.user_id = r.id AND s.user_type = 'retailer'
    where (1=1) ";

        // Add status filter
        if (!string.IsNullOrEmpty(qr_code))
        {
            baseQuery += " AND s.sub_carton = '" + qr_code + "'";
        }

        DataSet ds = cc.joinselect(baseQuery);

        if (ds.Tables[0].Rows.Count > 0)
        {
            // Get the first DataTable
            DataTable table = ds.Tables[0];

            // Use LINQ to get distinct qr_code values
            var distinctQrCodes1 = table.AsEnumerable()
                                        .Select(row => new
                                        {
                                            id = row.Field<int>("id"),

                                            QrCode = row.Field<string>("sub_carton"),
                                            scheme_id = row.Field<int>("scheme_id"),
                                            added_type = row.Field<string>("added_type"),
                                            remark=row.Field<string>("remark"),
                                             art_no = row.Field<string>("art_no"),  // Fix: user_type should be a string
                                            color = row.Field<string>("color"),
                                            size = row.Field<string>("size"),
                                            sap_code = row.Field<string>("sap_code"),
                                            point = row.Field<double>("point"),

                                        })
                                        .Distinct();

            var distinctQrCodes = distinctQrCodes1.Skip(index).Take(size);

            // Optionally convert to a list or other structure
            var qrCodeList = distinctQrCodes.ToList();

            json = "{'status':true,'Message' :'Success!','details':[";

            // Example: Print distinct qr_code values
            foreach (var qrCode in qrCodeList)
            {
                json += "{'id':'" + qrCode.id + "','Qrcode':'" + qrCode.QrCode + "','added_type':'" + qrCode.added_type + "','scheme_id':'" + qrCode.scheme_id + "','remark':'" + qrCode.remark + "','art_no':'" + qrCode.art_no + "','color':'" + qrCode.color + "','size':'" + qrCode.size + "','sap_code':'" + qrCode.sap_code + "','point':'" + qrCode.point + "','data':[";

                var datas = table.AsEnumerable()
                                   .Where(row => row.Field<string>("sub_carton") == qrCode.QrCode);

                foreach (var data in datas)
                {
                    json += "{'user_type':'" + data.Field<string>("user_type") + "',";
                    json += "'user_id':'" + data.Field<Int32>("user_id") + "',";
                    json += "'name':'" + data.Field<string>("dealer_name") + "',";
                    json += "'code':'" + data.Field<string>("dealer_code") + "',";
                    json += "'state':'" + data.Field<string>("state") + "',";
                    json += "'location':'" + data.Field<string>("location") + "',";
                    json += "'date':'" + data.Field<DateTime>("claimed_date") + "'},";

                }
                json = json.TrimEnd(',');

                json += "]},";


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
    }


}
