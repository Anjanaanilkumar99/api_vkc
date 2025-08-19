using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;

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
        public string user_type;
        public string state;
        public string from_date;
        public string to_date;
        public string image;
        public string data;
      


    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string query = "";
        string json = "";
        string a = "", b = "", c = "", e = "";
        int status = 0;

        StringBuilder responseMessage = new StringBuilder();
        bool isSuccess = true;

        try
        {
            string folder = "../../../uploads/in_app_notification/";
            string serverFolderPath = HttpContext.Current.Server.MapPath(folder);

            if (!Directory.Exists(serverFolderPath))
            {
                Directory.CreateDirectory(serverFolderPath);
            }

            if (!string.IsNullOrEmpty(data.image) && !string.IsNullOrEmpty(data.data))
            {
                string imageName = data.image;
                byte[] imgBytes = Convert.FromBase64String(data.data);
                string imagePath = Path.Combine(serverFolderPath, imageName);
                File.WriteAllBytes(imagePath, imgBytes);
                a = "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/in_app_notification/" + imageName;
            }

       
       

                    query = @"INSERT INTO tbl_inapp_notification 
(user_type, state, from_date,to_date,image,delete_status,added_on) 
VALUES 
( '" + data.user_type + "', '" +data.state + "','" + data.from_date + "', '" + data.to_date + "', '" + data.image + "',0,getdate());";

                    status = cc.Insert(query);

                    //string fcm = "";
                    //string fcmQuery = "";

                    //if (data.user_type == "retailer")
                    //    fcmQuery = "SELECT fcm FROM tbl_retailers WHERE id = '" + user_id + "'";
                    //else if (data.user_type == "dealer")
                    //    fcmQuery = "SELECT fcm FROM tbl_dealers WHERE id = '" + user_id + "'";
                    //else if (data.user_type == "subdealer")
                    //    fcmQuery = "SELECT fcm FROM tbl_subdealers WHERE id = '" + user_id + "'";
                    //else if (data.user_type == "employee")
                    //    fcmQuery = "SELECT fcm FROM tbl_employee WHERE id = '" + user_id + "'";
                    //if (!string.IsNullOrEmpty(fcmQuery))
                    //{
                    //    DataSet fcmDs = cc.joinselect(fcmQuery);
                    //    if (fcmDs != null && fcmDs.Tables.Count > 0 && fcmDs.Tables[0].Rows.Count > 0)
                    //    {
                    //        fcm = fcmDs.Tables[0].Rows[0]["fcm"].ToString();
                    //    }
                    //}
               
                    //if (!string.IsNullOrEmpty(fcm))
                    //{
                    //    List<string> paramParts = new List<string>
                    //{
                    //    "\"title\": \"" + data.title + "\"",
                    //    "\"body\": \"" + data.description + "\""
                    //};

                    //    if (!string.IsNullOrEmpty(a))
                    //        paramParts.Add("\"image\": \"" + a + "\"");
               
                    //    //

                    //    paramParts.Add("\"deviceToken\": \"" + fcm + "\"");
                    // //  paramParts.Add("\"deviceToken\": \"dtqkHqBMQo6BXatrZvcZI-:APA91bFmks7mUVildAqgZEghvEJ6cYFvWnvPdkKU7YopxAhi6BJbuzc5WNoyfL60ZHq38lLz3hvJO82NX5GadDL4iws03TVgcxggwHYhq30oGZwgLXqA2lE\"");


                    //    string notifyParam = "{" + string.Join(",", paramParts) + "}";
                    
                    //    var notifyResult = commFuncs.ApiCall(notifyParam, "");
                      

                    //}
          
        }
        catch (Exception ex)
        {
            isSuccess = false;
            responseMessage.Append("Error uploading image or attachment: ").Append(ex.Message);
        }

        if (status > 0 && isSuccess)
        {
            json = "{\"status\":true,\"Message\":\"Data added successfully.\"}";
        }
        else
        {
            json = "{\"status\":false,\"Message\":\"Failed to update data.\",\"error\":\"" + responseMessage.ToString().Replace("\"", "\\\"") + "\"}";
        }

        HttpContext.Current.Response.ContentType = "application/json";
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.End();
    }


}