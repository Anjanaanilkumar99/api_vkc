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


    public class DataResponse
    {
        public string type;
        public string topic;
        public string date;
        public string title;
        public string description;
        public int notification_type;
      
        public int created_by;
        public int id;
    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string querry1 = "";
        string message = "";
        string json = "";

        if (data.type == "add")
        {
            message = "Data added successfully.";

            if(data.topic== "district")
            {

            }
            // Execute the query and get the affected record ID
            int status = cc.Insert(querry1);

            if (status > 0)
            {
                message = "Data added successfully.";
                json = "{'status':true,'Message':'" + message + "'}";
            }
            else
            {
                json = "{'status':false,'Message':'Failed to update data.'}";
            }
        }

        else if (data.type == "delete")
        {
            querry1 = @"update tbl_flutter_notification 
                    set delete_status = 1, deleted_on = GETDATE() 
                    where id = '" + data.id + "'";
            int status = cc.Insert(querry1);

            if (status > 0)
            {
                message = "Data deleted successfully.";
                json = "{'status':true,'Message':'" + message + "'}";
            }
            else
            {
                json = "{'status':false,'Message':'Failed to delete data.'}";
            }
        }

        // Final JSON formatting
        json = json.Replace("'", "\"");

        // Set response content type and write JSON
        Response.ContentType = "application/json";
        Response.Write(json);

        Response.End();
    }

}