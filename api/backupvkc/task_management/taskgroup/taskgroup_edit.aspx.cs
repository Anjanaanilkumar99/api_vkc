using Newtonsoft.Json;
using System;
using System.IO;
using System.Web;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        Insert();
    }

    public class DataResponse
    {
        public int taskgroup_id { get; set; }
        public string name { get; set; }
        public string color {  get; set; }      
    }

    public void Insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);


        string qry = "";
        int count = 0;
        string message = "";

        string querry1 = "";
       
            querry1 = "update tbl_taskgroup set";
            bool isFirstField = true;

            if (!string.IsNullOrEmpty(data.name))
            {
                querry1 += " name = '" + data.name + "'";
                isFirstField = false; // First field added
            }
        if (!string.IsNullOrEmpty(data.color))
        {
            querry1 += " color = '" + data.color + "'";
            isFirstField = false; // First field added
        }



        querry1 += " where id = " + data.taskgroup_id;

            message = "Data updated successfully.";
        


        int status = cc.Insert(querry1);
        if (status > 0)
        {
            // json = "{'status':true,'Message' :'Data updated successfully.'}";
            json = "{'status':true,'Message' :'" + message + "'}";

            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
            json = "{'status':false,'Message' :'Oops! Something went wrong'}";


        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }

}
