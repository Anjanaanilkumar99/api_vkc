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
        string a = "";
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

            //  Check if a duplicate already exists
            string checkQuery = "SELECT COUNT(*) FROM tbl_inapp_notification " +
                                "WHERE user_type = '" + data.user_type + "' AND " +
                                "state = '" + data.state + "' AND " +
                                "from_date = '" + data.from_date + "' AND " +
                                "to_date = '" + data.to_date + "' AND delete_status = 0";

            DataSet ds = cc.joinselect(checkQuery);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 &&
                Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
            {
                isSuccess = false;
                responseMessage.Append("Data already exists for this user_type, state, from_date, and to_date.");
            }
            else
            {
                //  No duplicate, proceed to insert
                query = @"INSERT INTO tbl_inapp_notification 
(user_type, state, from_date, to_date, image, delete_status, added_on) 
VALUES 
('" + data.user_type + "', '" + data.state + "', '" + data.from_date + "', '" + data.to_date + "', '" + data.image + "', 0, GETDATE());";

                status = cc.Insert(query);
            }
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
            string err = responseMessage.ToString().Replace("\"", "\\\"");
            json = "{\"status\":false,\"Message\":\"Data already exists for this user_type, state, from_date, and to_date\"}";
        }

        HttpContext.Current.Response.ContentType = "application/json";
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.End();
    }


}