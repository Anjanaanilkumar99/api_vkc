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
    string id = "";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }


    public void getdata()
    {
        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }

        string query1 = @"select * from tbl_datacollection where delete_status=0";

        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND id = '" + id + "' ";
        }
        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{\"status\": true, \"Message\": \"Success.\", \"data\": [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string description = ds.Tables[0].Rows[i]["description"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                string title = ds.Tables[0].Rows[i]["title"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";



                string stateVal = ds.Tables[0].Rows[i]["state"].ToString()
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"");

                string idVal = ds.Tables[0].Rows[i]["id"].ToString()
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"");

                string typeVal = ds.Tables[0].Rows[i]["type"].ToString()
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"");

                string question = ds.Tables[0].Rows[i]["question"].ToString()
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"");

                string imagePath = ds.Tables[0].Rows[i]["image"].ToString();
                string path = !string.IsNullOrEmpty(imagePath)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/data_collection/" + imagePath
                    : "";

                json += "{";
                json += "\"state\": \"" + stateVal + "\",";
                json += "\"id\": \"" + idVal + "\",";
                json += "\"type\": \"" + typeVal + "\",";
                json += "\"title\": \"" + title + "\",";
                json += "\"description\": \"" + description + "\",";
                json += "\"image\": \"" + path + "\",";
                json += "\"question\": \"" + question + "\"";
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