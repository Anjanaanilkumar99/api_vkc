using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
        public string state;

        public string type;
        public string user_type;

        public string title;  
        public string description;  
        public string image;  
        public string data;  
        public string question;  
        public string user_id;
        public string created_type;

        public string id;
    }
    public void insert()
    {
        CommFuncs commFuncs = new CommFuncs();

        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        string query1 = "", a = "", json = "";
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string message = "";
        bool isSuccess = true;
        StringBuilder responseMessage = new StringBuilder();
        if (data.type == "add")
        {
            try
            {
                string folder = "/uploads/data_collection/";
                string serverFolderPath = HttpContext.Current.Server.MapPath(folder);

                if (!Directory.Exists(serverFolderPath))
                {
                    Directory.CreateDirectory(serverFolderPath);
                }

                // Upload image if present
                if (!string.IsNullOrEmpty(data.image) && !string.IsNullOrEmpty(data.data))
                {
                    string imageName = data.image;
                    string fileType = Path.GetExtension(imageName).TrimStart('.');
                    byte[] imgBytes = Convert.FromBase64String(data.data);
                    string imagePath = Path.Combine(serverFolderPath, imageName);
                    File.WriteAllBytes(imagePath, imgBytes);
                }

                // Set values safely (use empty string if question is null)
                string questionValue = string.IsNullOrEmpty(data.question) ? "" : data.question.Replace("'", "''");
                string imageValue = string.IsNullOrEmpty(data.image) ? "" : data.image;

                // Insert into tbl_datacollection
                query1 = @"INSERT INTO tbl_datacollection 
                    (state, type, title, description, image, question, delete_status, added_on, added_by,added_type) 
                    VALUES 
                    ('" + data.state + "','" + data.user_type + "','" + data.title.Replace("'", "''") + "','" + data.description.Replace("'", "''") + "','" + imageValue + "','" + questionValue + "', 0, GETDATE(), '" + data.user_id + "','"+data.created_type+"');";
                cc.Insert(query1);

                // Retrieve ID of the newly inserted record
                string query2 = @"SELECT TOP 1 id FROM tbl_datacollection WHERE title = '" + data.title.Replace("'", "''") + @"' ORDER BY id DESC";
                DataSet ds = cc.joinselect(query2);
                string newId = "";

                if (ds.Tables[0].Rows.Count > 0)
                {
                    newId = ds.Tables[0].Rows[0]["id"].ToString();
                }

                // Insert into tbl_flutter_notification
                query1 = @"INSERT INTO tbl_flutter_notification 
                    (reference_id, date, title, description, delete_status, user_type, user_id, notification_type, created_by, statewise, countrywise, image, type) 
                    VALUES 
                    (" + newId + @", GETDATE(), N'" + data.title.Replace("'", "''") + "', N'" + data.description.Replace("'", "''") + "', 0, '" + data.user_type + "', '', 'topic', '" + data.user_id + "', '" + data.state + "', '', '" + imageValue + "', 'data_collection');";
                cc.Insert(query1);

                if (!string.IsNullOrEmpty(imageValue))
                {
                    a = "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/data_collection/" + imageValue;
                }

                string param = @"{
          'title': '" + data.title + @"',
          'body': '" + data.description + @"',
          'image':'" + a + @"',
          'deviceToken': '',
          'topic': '" + data.state + @"'
        }";
                param = param.Replace("'", "\"");

                var apiResult = commFuncs.ApiCall(param, "");
                message = "Data added successfully.";
            }
            catch (Exception ex)
            {
                isSuccess = false;
                message = "Data insert failed.";
                responseMessage.Append("Exception: ").Append(ex.Message);
            }
        }

        else if (data.type == "edit")
        {
            List<string> updateFields = new List<string>();

            if (!string.IsNullOrEmpty(data.state))
                updateFields.Add("state = '" + data.state.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.user_type))
                updateFields.Add("type = '" + data.user_type.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.title))
                updateFields.Add("title = '" + data.title.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.description))
                updateFields.Add("description = '" + data.description.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.question))
                updateFields.Add("question = '" + data.question.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.image))
                updateFields.Add("image = '" + data.image.Replace("'", "''") + "'");

            if (updateFields.Count > 0)
            {
                query1 = "UPDATE tbl_datacollection SET " + string.Join(", ", updateFields) + " WHERE id = '" + data.id + "'";
                cc.Insert(query1);
                message = "Data updated successfully.";
            }
            else
            {
                message = "No fields provided to update.";
            }

            json = "{'status':true,'Message':'" + message + "'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }
        else if (data.type == "delete")
        {
            try
            {
                string folder = "/uploads/data_collection/";
                string serverFolderPath = HttpContext.Current.Server.MapPath(folder);
                string fileName = Path.GetFileName(data.image);

                if (!string.IsNullOrEmpty(fileName))
                {
                    string filePath = Path.Combine(serverFolderPath, fileName);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }

                if (Directory.Exists(serverFolderPath) && Directory.GetFiles(serverFolderPath).Length == 0)
                {
                    Directory.Delete(serverFolderPath);
                }

                query1 = "UPDATE tbl_datacollection SET delete_status = 1, deleted_on = GETDATE(), deleted_by = '" + data.user_id + "' WHERE id = '" + data.id + "';";
                query1 += "DELETE FROM tbl_flutter_notification WHERE reference_id = '" + data.id + "' AND type = 'data_collection';";
                cc.Insert(query1);

                message = "Data deleted successfully.";
            }
            catch (Exception ex)
            {
                isSuccess = false;
                message = "Failed to delete data.";
                responseMessage.Append("Error deleting attachment: ").Append(ex.Message);
            }
        }

        if (data.type == "add" || data.type == "delete")
        {
            json = (isSuccess)
                ? "{'status':true,'Message' :'" + message + "'}"
                : "{'status':false,'Message' :'" + message + " " + responseMessage.ToString() + "'}";
        }

        json = json.Replace("'", "\"");
        HttpContext.Current.Response.ContentType = "application/json";
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.End();
    }

}