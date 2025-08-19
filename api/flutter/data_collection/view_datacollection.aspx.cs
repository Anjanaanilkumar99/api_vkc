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

        if (string.IsNullOrEmpty(user_type) || user_type.ToLower() != "retailer")
        {
            json = "{\"status\": false, \"Message\": \"No data found!\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        string safeUserId = string.IsNullOrEmpty(user_id) ? "0" : user_id;
        string safeState = string.IsNullOrEmpty(state) ? "" : state;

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
            json = "{\"status\": true, \"Message\": \"Success.\", \"data\": [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string description = ds.Tables[0].Rows[i]["description"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                string title = ds.Tables[0].Rows[i]["title"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";



                string imagePath = ds.Tables[0].Rows[i]["image"].ToString();
                string path = !string.IsNullOrEmpty(imagePath)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/data_collection/" + imagePath
                    : "";

                string stateVal = ds.Tables[0].Rows[i]["state"].ToString().Replace("\\", "\\\\").Replace("\"", "\\\"");
                string idVal = ds.Tables[0].Rows[i]["id"].ToString().Replace("\\", "\\\\").Replace("\"", "\\\"");
                string typeVal = ds.Tables[0].Rows[i]["type"].ToString().Replace("\\", "\\\\").Replace("\"", "\\\"");
                string questionVal = ds.Tables[0].Rows[i]["question"].ToString().Replace("\\", "\\\\").Replace("\"", "\\\"");

                json += "{";
                json += "\"state\": \"" + stateVal + "\",";
                json += "\"id\": \"" + idVal + "\",";
                json += "\"type\": \"" + typeVal + "\",";
                json += "\"title\": \"" + title + "\",";
                json += "\"description\": \"" + description + "\",";
                json += "\"image\": \"" + path + "\",";
                json += "\"question\": \"" + questionVal + "\"";
                json += "},";
            }

            json = json.TrimEnd(',');
            json += "]}";

            ds.Dispose();
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            ds.Dispose();
            json = "{\"status\": false, \"Message\": \"No data found!\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}