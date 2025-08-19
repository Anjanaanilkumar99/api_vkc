using ClosedXML.Excel;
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
    string user_id = "", user_type="";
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

        string query1 = @"select d.state,d.type,d.title,d.description,d.image,d.question,s.answer,s.user_id,s.user_type 
                      from tbl_datacollection d
                      inner join tbl_scheme_datacollected s on s.datacollection_id=d.id 
                      where d.delete_status=0";

        if (!string.IsNullOrEmpty(user_id))
        {
            query1 += " AND user_id = '" + user_id + "' ";
        }
        if (!string.IsNullOrEmpty(user_type))
        {
            query1 += " AND user_type = '" + user_type + "' ";
        }

        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{\"status\": true, \"Message\": \"Success.\", \"data\": [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string description = ds.Tables[0].Rows[i]["description"].ToString()
                                     .Replace("\\", "\\\\")
                                     .Replace("\"", "\\\"")
                                     .Replace("\r", "")
                                     .Replace("\n", " ");

                string title = ds.Tables[0].Rows[i]["title"].ToString()
                                  .Replace("\\", "\\\\")
                                  .Replace("\"", "\\\"")
                                  .Replace("\r", "")
                                  .Replace("\n", " ");

                string state = ds.Tables[0].Rows[i]["state"].ToString()
                                  .Replace("\\", "\\\\")
                                  .Replace("\"", "\\\"");

                string type = ds.Tables[0].Rows[i]["type"].ToString()
                                  .Replace("\\", "\\\\")
                                  .Replace("\"", "\\\"");

                string question = ds.Tables[0].Rows[i]["question"].ToString()
                                     .Replace("\\", "\\\\")
                                     .Replace("\"", "\\\"");

                string answer = ds.Tables[0].Rows[i]["answer"].ToString()
                                    .Replace("\\", "\\\\")
                                    .Replace("\"", "\\\"");

                string imagePath = ds.Tables[0].Rows[i]["image"].ToString();
                string path = !string.IsNullOrEmpty(imagePath)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/data_collection/" + imagePath
                    : "";

                path = path.Replace("\\", "\\\\").Replace("\"", "\\\"");

                json += "{";
                json += "\"state\": \"" + state + "\",";
                json += "\"type\": \"" + type + "\",";
                json += "\"title\": \"" + title + "\",";
                json += "\"description\": \"" + description + "\",";
                json += "\"image\": \"" + path + "\",";
                json += "\"question\": \"" + question + "\",";
                json += "\"answer\": \"" + answer + "\"";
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