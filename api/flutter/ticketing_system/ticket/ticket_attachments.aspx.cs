using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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
        public string type;
        public int ticket_comment_id;
        public string attachment_type;
        public string attachments; // File name
        public string file_type;
        public string data; // Base64-encoded string of file
        public int user_id;
        public string user_type;
        public string added_on;
        public int id;
    }

    public void insert()
    {
        CommFuncs CommFuncs = new CommFuncs();

        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        string query1 = "";
        List<DataResponse> DataResponse = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
        string message = "";
        bool isSuccess = true;
        StringBuilder responseMessage = new StringBuilder();

        foreach (var data in DataResponse)
        {
            if (data.type == "add")
            {
                if (!string.IsNullOrEmpty(data.attachments) && !string.IsNullOrEmpty(data.data))
                {
                    try
                    {
                        // Set folder path
                        string folder = "/uploads/ticket_attachment/" + data.attachment_type + "/" + data.ticket_comment_id + "/";
                        string serverFolderPath = HttpContext.Current.Server.MapPath(folder);

                        // Create directory if not exists
                        if (!Directory.Exists(serverFolderPath))
                        {
                            Directory.CreateDirectory(serverFolderPath);
                        }

                        string imageName = data.attachments;
                        string fileType = Path.GetExtension(imageName).TrimStart('.');
                        byte[] imgBytes = Convert.FromBase64String(data.data);
                        string imagePath = Path.Combine(serverFolderPath, imageName); // Full path
                        string dbFilePath = folder + imageName; // Path for DB

                        // Save file
                        File.WriteAllBytes(imagePath, imgBytes);
                        query1 += @" insert into tbl_ticket_attachments (ticket_comment_id,type,attachments,filetype,delete_status,added_on) 
                        values('" + data.ticket_comment_id + "','" + data.attachment_type + "','" + data.attachments + "','" + data.file_type + "',0,GETDATE());";

                        }
                    catch (Exception ex)
                    {
                        isSuccess = false;
                        responseMessage.Append("Error uploading image: ").Append(data.attachments).Append(". ");
                    }
                }
                message = "Data added successfully.";
            }


            //else if (data.type == "delete")
            //{
            //    query1 += @"update tbl_ticket_attachments set delete_status=1,deleted_on=GETDATE() where id=" + data.id + ";";
            //    message = "Data deleted successfully.";
            //}
            //else if (data.type == "delete")
            //{
            //    try
            //    {
            //        // Construct the folder path where the attachment is stored
            //        string folder = "/uploads/ticket_attachment/" + data.attachment_type + "/" + data.ticket_comment_id + "/";
            //        string serverFolderPath = HttpContext.Current.Server.MapPath(folder);

            //        // Get the filename directly from data.attachments
            //        string fileName = data.attachments;

            //        if (!string.IsNullOrEmpty(fileName))
            //        {
            //            // Construct full file path
            //            string filePath = Path.Combine(serverFolderPath, fileName);

            //            // Check if the file exists, then delete
            //            if (File.Exists(filePath))
            //            {
            //                File.Delete(filePath);
            //            }
            //        }

            //        // Update database to mark as deleted
            //        query1 += @"UPDATE tbl_ticket_attachments SET delete_status = 1, deleted_on = GETDATE() WHERE attachments = " + data.attachments + ";";

            //        message = "Attachment deleted successfully.";
            //    }
            //    catch (Exception ex)
            //    {
            //        isSuccess = false;
            //        responseMessage.Append("Error deleting attachment: ").Append(ex.Message);
            //    }
            //}

            else if (data.type == "delete")
            {
                try
                {
                    string folder = "/uploads/ticket_attachment/" + data.attachment_type + "/" + data.ticket_comment_id.ToString() + "/";
                    string serverFolderPath = HttpContext.Current.Server.MapPath(folder);

                    string fileName = Path.GetFileName(data.attachments); // Ensures only the filename is used
                  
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

                    query1 += "UPDATE tbl_ticket_attachments SET delete_status = 1, deleted_on = GETDATE() WHERE ticket_comment_id='" + data.ticket_comment_id + "' AND attachments = '" + data.attachments.Replace("'", "''") + "';";

                    message = "data deleted successfully.";
                }
                catch (Exception ex)
                {
                    isSuccess = false;
                    responseMessage.Append("Error deleting attachment: ").Append(ex.Message);
                }
            }



        }

        int result = cc.Insert(query1);
        string json;

        if (result > 0 && isSuccess)
        {
            json = "{'status':true,'Message' :'" + message + "'}";
        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Something went wrong " + responseMessage.ToString() + "'}";
        }

        json = json.Replace("'", "\"");
        HttpContext.Current.Response.ContentType = "application/json";
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.End();
    }


}