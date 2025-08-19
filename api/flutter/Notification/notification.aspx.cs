using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
//using System.Linq;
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

        //insert();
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
        public string attachment1;
        public string attachment2;
        public string attachment3;
        public string video1;
        public string video2;
        public string video3;




    }

    //public void insert()
    //{
    //    var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
    //    bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
    //    var bodyText = bodyStream.ReadToEnd();
    //    DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

    //    string message = "";
    //    string json = "";
    //    string query = "";

    //    message = "Data added successfully.";

    //    string states = string.Join(",", data.states.Split(',').Select(d => d.Trim()));
    //    string country = string.Join(",", data.country.Split(',').Select(d => d.Trim()));

    //    query = @"INSERT INTO tbl_flutter_notification 
    //            (date, title, description, delete_status, user_type, user_id, notification_type, created_by, statewise, countrywise, image, attachment1, attachment2, attachment3, video1, video2, video3) 
    //          VALUES 
    //            (GETDATE(), N'" + data.title.Replace("'", "''") + "', N'" + data.description.Replace("'", "''") + "', 0, '" + data.user_type + "', '', 'topic', '" + data.created_by + "', '" + states + "', '" + country + "', '" + data.image + "', '" + data.attachment1 + "', '" + data.attachment2 + "', '" + data.attachment3 + "', '" + data.video1 + "', '" + data.video2 + "', '" + data.video3 + "');";

    //    int status = cc.Insert(query);

    //    string baseUrl = "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/";

    //    string imageUrl = !string.IsNullOrEmpty(data.image) ? baseUrl + data.image : "";
    //    string attachment1Url = !string.IsNullOrEmpty(data.attachment1) ? baseUrl + data.attachment1 : "";
    //    string attachment2Url = !string.IsNullOrEmpty(data.attachment2) ? baseUrl + data.attachment2 : "";
    //    string attachment3Url = !string.IsNullOrEmpty(data.attachment3) ? baseUrl + data.attachment3 : "";
    //    string video1Url = !string.IsNullOrEmpty(data.video1) ? baseUrl + data.video1 : "";
    //    string video2Url = !string.IsNullOrEmpty(data.video2) ? baseUrl + data.video2 : "";
    //    string video3Url = !string.IsNullOrEmpty(data.video3) ? baseUrl + data.video3 : "";

    //    // Build JSON payload dynamically
    //    var paramParts = new List<string>
    //{
    //    "\"title\": \"" + data.title + "\"",
    //    "\"body\": \"" + data.description + "\""
    //};

    //    if (!string.IsNullOrEmpty(imageUrl)) paramParts.Add("\"image\": \"" + imageUrl + "\"");
    //    if (!string.IsNullOrEmpty(attachment1Url)) paramParts.Add("\"attachment1\": \"" + attachment1Url + "\"");
    //    if (!string.IsNullOrEmpty(attachment2Url)) paramParts.Add("\"attachment2\": \"" + attachment2Url + "\"");
    //    if (!string.IsNullOrEmpty(attachment3Url)) paramParts.Add("\"attachment3\": \"" + attachment3Url + "\"");
    //    if (!string.IsNullOrEmpty(video1Url)) paramParts.Add("\"video1\": \"" + video1Url + "\"");
    //    if (!string.IsNullOrEmpty(video2Url)) paramParts.Add("\"video2\": \"" + video2Url + "\"");
    //    if (!string.IsNullOrEmpty(video3Url)) paramParts.Add("\"video3\": \"" + video3Url + "\"");

    //    paramParts.Add("\"deviceToken\": \"\"");
    //    paramParts.Add("\"topic\": \"" + data.topic + "\"");

    //    string param = "{" + string.Join(",", paramParts) + "}";

    //    // API Call
    //    var result = commFuncs.ApiCall(param, "");

    //    // Final response
    //    if (status > 0)
    //    {
    //        message = "Data added successfully.";
    //        json = "{\"status\":true,\"Message\":\"" + message + "\"}";
    //    }
    //    else
    //    {
    //        json = "{\"status\":false,\"Message\":\"Failed to insert data.\"}";
    //    }

    //    HttpContext.Current.Response.ContentType = "application/json";
    //    HttpContext.Current.Response.Write(json);
    //    HttpContext.Current.Response.End();
    //}


}