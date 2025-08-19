using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        insert();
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

    public class DataResponse
    {
        public string type;
        public string status;

        public string ticket_id;
        public string comment_id;

    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string query = "";
        int status = 0;

        if (data.type.ToLower() == "ticket")
        {
            string query1 = "UPDATE tbl_ticket SET";
            bool isFirstField = true;

            if (!string.IsNullOrEmpty(data.status))
            {
                query1 += " status = '" + data.status + "'";
                isFirstField = false;
            }

            if (!isFirstField)
            {
                query1 += " WHERE id = " + data.ticket_id;
                status = cc.Insert(query1);
            }
        }
        else
        {
            string query1 = "UPDATE tbl_comments SET";
            bool isFirstField = true;

            if (!string.IsNullOrEmpty(data.status))
            {
                query1 += " status = '" + data.status + "'";
                isFirstField = false;
            }

            if (!isFirstField)
            {
                query1 += " WHERE id = " + data.comment_id;
                status = cc.Insert(query1);
            }
        }

        string json;
        if (status > 0)
        {
            json = "{\"status\": true, \"Message\": \"Data updated successfully\"}";
        }
        else
        {
            json = "{\"status\": false, \"Message\": \"Oops! Something went wrong\"}";
        }

        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}