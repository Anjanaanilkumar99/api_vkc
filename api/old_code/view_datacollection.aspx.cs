using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    string user_id = "", user_type="", state="", datacollection_id="";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }


    public void getdata()
    {
        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"];
        }

        //  allow if user_type is 'retailer'
        if (string.IsNullOrEmpty(user_type) || user_type.ToLower() != "retailer")
        {
            json = "{'status': false, 'Message': 'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        string safeUserId = string.IsNullOrEmpty(user_id) ? "0" : user_id;
        string safeState = string.IsNullOrEmpty(state) ? "" : state;

        //  unanswered questions for the retailer
        string query1 = @"
SELECT c.*
FROM tbl_datacollection c
LEFT JOIN tbl_scheme_datacollected sd 
    ON sd.datacollection_id = c.id 
    AND sd.user_id = '" + safeUserId + @"'
    AND sd.user_type = 'retailer'
WHERE sd.datacollection_id IS NULL
  AND c.delete_status = 0";

        if (!string.IsNullOrEmpty(state))
        {
            query1 += " AND c.state = '" + safeState + "'";
        }

        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string description = ds.Tables[0].Rows[i]["description"].ToString()
                      .Replace("\\", "\\\\")   // escape backslashes
                      .Replace("\"", "\\\"")   // escape double quotes
                      .Replace("\r", "")       // remove carriage return
                      .Replace("\n", " ");     // replace line breaks with space

                string title = ds.Tables[0].Rows[i]["title"].ToString()
                    .Replace("\\", "\\\\")   // escape backslashes
                    .Replace("\"", "\\\"")   // escape double quotes
                    .Replace("\r", "")       // remove carriage return
                    .Replace("\n", " ");     // replace line breaks with space

                string imagePath = ds.Tables[0].Rows[i]["image"].ToString();
                string path = !string.IsNullOrEmpty(imagePath)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/data_collection/" + imagePath
                    : "";

                json += "{'state': '" + ds.Tables[0].Rows[i]["state"].ToString() + "',";
                json += "'id': '" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                json += "'type': '" + ds.Tables[0].Rows[i]["type"].ToString() + "',";
                //json += "'title': '" + ds.Tables[0].Rows[i]["title"].ToString() + "',";
                //json += "'description': '" + ds.Tables[0].Rows[i]["description"].ToString() + "',";
                json += "\"title\": \"" + title + "\",";

                json += "\"description\": \"" + description + "\",";

                json += "'image': '" + path + "',";
                json += "'question': '" + ds.Tables[0].Rows[i]["question"].ToString() + "'},";
            }

            json = json.TrimEnd(',');
            json += "]}";

            ds.Dispose();
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            ds.Dispose();
            json = "{'status': false, 'Message': 'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}