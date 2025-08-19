using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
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
        public string collectionagent_id;  
        public string retailer_id;
        public string status;
        public string id;
    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        querry = "";
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string qry = "";
        int count = 0;
        string message = "";
        string querry1 = "";

        if (data != null)
        {
            querry1 = @"update tbl_retailer_scheme2025 
                    set status = '" + data.status + "',collectionagent_id= '" + data.collectionagent_id + "'  where retailer_id = " + data.retailer_id + "";
            message = "Data updated successfully.";

            int status = cc.Insert(querry1);

            if (status > 0)
            {
                json = "{'status':true,'Message':'" + message + "'}";
            }
            else
            {
                json = "{'status':false,'Message':'Oops! Something went wrong'}";
            }

            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            json = "{\"status\":false,\"Message\":\"Invalid input data.\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}




