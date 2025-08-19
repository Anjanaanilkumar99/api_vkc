using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    CommFuncs commFuncs = new CommFuncs();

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
       // public string type;
        public string topic;
        public string date;
        public string title;
        public string description;
        public int notification_type;
        public int user_id;
        public int created_by;
        public int id;
        public string districts;
        public string states;
        public string country;
        public string user_type;
        public string image;



    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string query = "";
        string message = "";
        string json = "";
        string a = "";
            message = "Data added successfully.";

         //   string districts = string.Join(",", data.districts.Split(',').Select(d => d.Trim()));
            string states = string.Join(",", data.states.Split(',').Select(d => d.Trim()));
            string country = string.Join(",", data.country.Split(',').Select(d => d.Trim()));

            query = @"INSERT INTO tbl_flutter_notification 
                      (date, title, description, delete_status, user_type, user_id, notification_type, created_by, statewise, countrywise,image) 
                      VALUES 
                      (GETDATE(), N'" + data.title.Replace("'", "''") + "', N'" + data.description.Replace("'", "''") + "', 0, '"+data.user_type+"', '', 'topic', '" + data.created_by + "', '"+states+"', '"+country+"','"+data.image+"');";
            
         
            int status = cc.Insert(query);

        if(!string.IsNullOrEmpty(data.image))
        {
             a = "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + data.image + @"";

        }
        else
        {
             a = ""; 
        }
        

        string param = @"{
          'title': '" + data.title + @"',
          'body': '" + data.description + @"',

          'image':'"+a+@"',
          'deviceToken': '',
          'topic': '" + data.topic + @"'
        }";
        param = param.Replace("'", "\"");

        var result = commFuncs.ApiCall(param, "");

        if (status > 0)
            {
                message = "Data added successfully.";
                json = "{'status':true,'Message':'" + message + "'}";
            }
            else
            {
                json = "{'status':false,'Message':'Failed to update data.'}";
            }
        
        json = json.Replace("'", "\"");
        HttpContext.Current.Response.ContentType = "application/json";
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.End();
    }

}