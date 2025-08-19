using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
using System.Activities.Expressions;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

using System;
using System.IO;
using System.Text;
using System.Web;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Clear();
        Response.ContentType = "application/json";

        insert();

        Response.Flush();
        Response.SuppressContent = true;
        HttpContext.Current.ApplicationInstance.CompleteRequest();
    }

    public class DataResponse
    {
        public string id;
        public string scheme_id;
        public string image1;
        public string image2;
        public string image3;
        public string image4;
        public string image5;
    }
    public void insert()
    {
        string message = "";
        bool isSuccess = true;

        try
        {
            var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
            bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
            var bodyText = bodyStream.ReadToEnd();

            if (string.IsNullOrEmpty(bodyText))
                throw new Exception("Empty request body.");

            DataResponse data = Newtonsoft.Json.JsonConvert.DeserializeObject<DataResponse>(bodyText);

            if (data == null || string.IsNullOrEmpty(data.scheme_id) || string.IsNullOrEmpty(data.id))
                throw new Exception("Invalid or missing scheme_id or id.");

            // Folder path
            string folder = "/uploads/scheme_images/" + data.scheme_id;
            string serverFolderPath = HttpContext.Current.Server.MapPath(folder);

            // Dictionary with DB column names as keys
            var imagesToProcess = new Dictionary<string, string>
        {
            { "image1", data.image1 != null ? data.image1.Trim() : null },
            { "image2", data.image2 != null ? data.image2.Trim() : null },
            { "image3", data.image3 != null ? data.image3.Trim() : null },
            { "image4", data.image4 != null ? data.image4.Trim() : null },
            { "image5", data.image5 != null ? data.image5.Trim() : null }
        };

            List<string> columnsToNullify = new List<string>();

            foreach (var kvp in imagesToProcess)
            {
                string columnName = kvp.Key;    // This is the DB column name
                string imageFile = kvp.Value;

                if (!string.IsNullOrEmpty(imageFile))
                {
                    string fileName = Path.GetFileName(imageFile);
                    string filePath = Path.Combine(serverFolderPath, fileName);

                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    columnsToNullify.Add(columnName + " = NULL");
                }
            }

            if (columnsToNullify.Count == 0)
                throw new Exception("No image names provided to delete.");

            string updateQuery = "UPDATE tbl_scheme_images SET " + string.Join(", ", columnsToNullify) +
                                 " WHERE id = '" + data.id + "'";

            int dbResult = cc.Insert(updateQuery);

            if (dbResult <= 0)
                throw new Exception("Database update failed for id: " + data.id);

            // Delete folder if empty
            if (Directory.Exists(serverFolderPath) && Directory.GetFiles(serverFolderPath).Length == 0)
            {
                Directory.Delete(serverFolderPath);
            }

            message = "Data deleted successfully.";
        }
        catch (Exception ex)
        {
            isSuccess = false;
            message = "Error deleting attachments: " + ex.Message;
        }

        var result = new
        {
            status = isSuccess,
            Message = message
        };

        string json = Newtonsoft.Json.JsonConvert.SerializeObject(result);
        HttpContext.Current.Response.ContentType = "application/json";
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.SuppressContent = true;
        HttpContext.Current.ApplicationInstance.CompleteRequest();
    }

}


