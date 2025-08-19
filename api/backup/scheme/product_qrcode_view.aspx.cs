using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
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
    string scheme_id = "", type="", user_id="", from_date="", to_date;


    protected void Page_Load(object sender, EventArgs e)
    {
        chk_tocken();


        if (Request.Form["from_date"] != null && Request.Form["to_date"] != null)
        {
            getdata();
        }
        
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

        string qr_code = Request.Form["qr_code"]; // optional parameter
        string from_date = Request.Form["from_date"]; // mandatory
        string to_date = Request.Form["to_date"]; // mandatory

        string query1 = @"SELECT qr_code, CAST(addedon AS DATE) AS date, uniqueid, id 
                      FROM tbl_product_qrcode_pool 
                      WHERE (1=1)";

        // Apply date filter
        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        {
            query1 += " AND CAST(addedon AS DATE) >= '" + from_date + "' AND CAST(addedon AS DATE) <= '" + to_date + "'";
        }

        // Apply qr_code filter if provided
        if (!string.IsNullOrEmpty(qr_code))
        {
            query1 += " AND qr_code = '" + qr_code + "'";
        }

        query1 += " ORDER BY CAST(addedon AS DATE) DESC";

        DataSet ds = cc.joinselect(query1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            // Apply primary dataset pagination
            DataTable dt = ds.Tables[0].AsEnumerable().Skip(index).Take(size).CopyToDataTable();
            json = "{'status':true,'Message':'Success.','data':[";

            foreach (DataRow row in dt.Rows)
            {
                json += "{'id':'" + row["id"].ToString() + "'," +
                        "'date':'" + row["date"].ToString() + "'," +
                        "'qr_code':'" + row["qr_code"].ToString() + "'," +
                        "'uniqueid':'" + row["uniqueid"].ToString() + "'," +
                        "'details':[";

                string qr_codes = row["qr_code"].ToString();
                string query2 = @"
                SELECT DISTINCT 'dealer' AS user_type, qr_code, s.user_id, p.dealer, p.retailer, p.subdealer, d.name, d.code, d.mobile, d.location, d.state, p.addedon 
                FROM tbl_scheme_transfer s
                INNER JOIN tbl_product_qrcode_pool p ON p.qr_code = s.sub_carton 
                LEFT JOIN tbl_dealers d ON s.user_id = d.id AND s.user_type = 'dealer'
                WHERE qr_code = '" + qr_codes + @"'
                
                UNION ALL
                
                SELECT DISTINCT 'subdealer' AS user_type, qr_code, s.user_id, p.dealer, p.retailer, p.subdealer, d.name, d.code, d.mobile, d.location, d.state, p.addedon
                FROM tbl_scheme_transfer s
                INNER JOIN tbl_product_qrcode_pool p ON p.qr_code = s.sub_carton 
                LEFT JOIN tbl_subdealers d ON s.user_id = d.id AND s.user_type = 'subdealer'
                WHERE qr_code = '" + qr_codes + @"'
                
                UNION ALL
                
                SELECT DISTINCT 'retailer' AS user_type, qr_code, s.user_id, p.dealer, p.retailer, p.subdealer, d.name, d.code, d.mobile, d.location, d.state, p.addedon
                FROM tbl_scheme_transfer s
                INNER JOIN tbl_product_qrcode_pool p ON p.qr_code = s.sub_carton 
                LEFT JOIN tbl_retailers d ON s.user_id = d.id AND s.user_type = 'retailer'
                WHERE qr_code = '" + qr_codes + "'";

                DataSet dss = cc.joinselect(query2);

                // Apply secondary dataset pagination
                if (dss.Tables[0].Rows.Count > 0)
                {
                    DataTable dtDetails = dss.Tables[0].AsEnumerable().Skip(index).Take(size).CopyToDataTable();
                    foreach (DataRow detailRow in dtDetails.Rows)
                    {
                        json += "{'user_type':'" + detailRow["user_type"].ToString() + "'," +
                                "'qr_code':'" + detailRow["qr_code"].ToString() + "'," +
                                "'user_id':'" + detailRow["user_id"].ToString() + "'," +
                                "'dealer':'" + detailRow["dealer"].ToString() + "'," +
                                "'retailer':'" + detailRow["retailer"].ToString() + "'," +
                                "'subdealer':'" + detailRow["subdealer"].ToString() + "'," +
                                "'name':'" + detailRow["name"].ToString() + "'," +
                                "'code':'" + detailRow["code"].ToString() + "'," +
                                "'mobile':'" + detailRow["mobile"].ToString() + "'," +
                                "'location':'" + detailRow["location"].ToString() + "'," +
                                "'date':'" + detailRow["addedon"].ToString() + "'," +
                                "'state':'" + detailRow["state"].ToString() + "'},";
                    }
                    json = json.TrimEnd(','); // Remove the trailing comma
                }
                json += "]},"; // Close details array
                dss.Dispose();
            }
            json = json.TrimEnd(','); // Remove the trailing comma after the last data entry
            json += "]}";
            json = json.Replace("'", "\"");

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            json = "{'status':false,'Message':'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        ds.Dispose();
    }


}
