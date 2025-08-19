using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Services.Description;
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
        //chk_tocken();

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
        public string id;
        public string image;
    }

    public void insert()
    {
        string json = "";
        string message = "";

        try
        {
            var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
            bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
            var bodyText = bodyStream.ReadToEnd();

            if (string.IsNullOrEmpty(bodyText))
            {
                message = "Empty request body.";
                json = "{'status':false,'Message':'" + message + "'}";
            }
            else
            {
                DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

                if (data != null && !string.IsNullOrEmpty(data.image) && !string.IsNullOrEmpty(data.id))
                {
                    // ✅ Define the correct folder path (without appending image name to folder)
                    string folder = "/uploads/in_app_notification/";
                    string serverFolderPath = HttpContext.Current.Server.MapPath(folder);

                    // ✅ Get just the image file name
                    string fileName = Path.GetFileName(data.image);

                    if (!string.IsNullOrEmpty(fileName))
                    {
                        // ✅ Build full file path
                        string filePath = Path.Combine(serverFolderPath, fileName);

                        // ✅ Delete image if it exists
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                    }

                    // ✅ Optionally delete folder if it's now empty
                    if (Directory.Exists(serverFolderPath) && Directory.GetFiles(serverFolderPath).Length == 0)
                    {
                        Directory.Delete(serverFolderPath);
                    }

                    // ✅ Soft delete record from DB
                    string query = "UPDATE tbl_inapp_notification SET delete_status = 1, deleted_on = GETDATE() WHERE id = " + data.id;
                    int status = cc.Insert(query);

                    if (status > 0)
                    {
                        message = "Data deleted successfully.";
                        json = "{'status':true,'Message':'" + message + "'}";
                    }
                    else
                    {
                        message = "Deletion failed.";
                        json = "{'status':false,'Message':'" + message + "'}";
                    }
                }
                else
                {
                    message = "Invalid data (missing image or id).";
                    json = "{'status':false,'Message':'" + message + "'}";
                }
            }
        }
        catch (Exception ex)
        {
            message = "Error: " + ex.Message.Replace("\"", "'"); // Avoid breaking JSON
            json = "{'status':false,'Message':'" + message + "'}";
        }

        // ✅ Fix quotes for valid JSON
        json = json.Replace("'", "\"");

        HttpContext.Current.Response.ContentType = "application/json";
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.End();
    }


}


