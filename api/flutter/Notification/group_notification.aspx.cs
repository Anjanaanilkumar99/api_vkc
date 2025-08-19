using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Protocols.WSTrust;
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
        public string topic;
        public string date;
        public string title;
        public string description;
        public int notification_type;
        public int user_id;
        public int created_by;
        public int id;
      
        public string user_type;
        public string image;
        public string data;

        public string attachment1;
        public string data1;
        public string attachment2;
        public string data2;
        public string attachment3;
        public string data3;

        public string group_id;
        public string video1;
        public string video2;
        public string video3;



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
            string folder = "../../../uploads/push_notification/";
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
                a = "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + imageName;
            }

            if (!string.IsNullOrEmpty(data.attachment1) && !string.IsNullOrEmpty(data.data1))
            {
                byte[] attachment1Bytes = Convert.FromBase64String(data.data1);
                string attachment1Path = Path.Combine(serverFolderPath, data.attachment1);
                File.WriteAllBytes(attachment1Path, attachment1Bytes);
                b = "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + data.attachment1;
            }

            if (!string.IsNullOrEmpty(data.attachment2) && !string.IsNullOrEmpty(data.data2))
            {
                byte[] attachment2Bytes = Convert.FromBase64String(data.data2);
                string attachment2Path = Path.Combine(serverFolderPath, data.attachment2);
                File.WriteAllBytes(attachment2Path, attachment2Bytes);
                c = "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + data.attachment2;
            }

            if (!string.IsNullOrEmpty(data.attachment3) && !string.IsNullOrEmpty(data.data3))
            {
                byte[] attachment3Bytes = Convert.FromBase64String(data.data3);
                string attachment3Path = Path.Combine(serverFolderPath, data.attachment3);
                File.WriteAllBytes(attachment3Path, attachment3Bytes);
                e = "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + data.attachment3;
            }

            string grpQuery = "SELECT user_type, user_id FROM tbl_group_detail WHERE group_id = '" + data.group_id + "'";
            DataSet grpDs = cc.joinselect(grpQuery);

            if (grpDs != null && grpDs.Tables.Count > 0 && grpDs.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in grpDs.Tables[0].Rows)
                {
                    string user_type = row["user_type"].ToString();
                    string user_id = row["user_id"].ToString();

                    query = @"INSERT INTO tbl_flutter_notification 
(date, title, description, delete_status, user_type, user_id, notification_type, created_by, image, attachment1, attachment2, attachment3, reference_id, type, video1, video2, video3) 
VALUES 
(GETDATE(), N'" + (data.title ?? "").Replace("'", "''") + "', N'" + (data.description ?? "").Replace("'", "''") + "', 0, '" + user_type + "', '" + user_id + "', 'fcm', '" + data.created_by + "', '" + data.image + "', '" + data.attachment1 + "','" + data.attachment2 + "','" + data.attachment3 + "','" + data.group_id + "','group','" + data.video1 + "','" + data.video2 + "','" + data.video3 + "');";

                    status = cc.Insert(query);

                    //fetch id
                    if (status > 0)
                    {
                        string query2 = @"SELECT TOP 1 id FROM tbl_flutter_notification WHERE title = '" + data.title.Replace("'", "''") + "' and reference_id='" + data.group_id + "' ORDER BY id DESC";
                        DataSet dss = cc.joinselect(query2);

                        if (dss != null && dss.Tables.Count > 0 && dss.Tables[0].Rows.Count > 0)
                        {
                            int not_id = Convert.ToInt32(dss.Tables[0].Rows[0]["id"]);

                            string fcm = "";
                            string fcmQuery = "";

                            if (user_type == "retailer")
                                fcmQuery = "SELECT fcm FROM tbl_retailers WHERE id = '" + user_id + "'";
                            else if (user_type == "dealer")
                                fcmQuery = "SELECT fcm FROM tbl_dealers WHERE id = '" + user_id + "'";
                            else if (user_type == "subdealer")
                                fcmQuery = "SELECT fcm FROM tbl_subdealers WHERE id = '" + user_id + "'";
                            else if (user_type == "employee")
                                fcmQuery = "SELECT fcm FROM tbl_employee WHERE id = '" + user_id + "'";

                            if (!string.IsNullOrEmpty(fcmQuery))
                            {
                                DataSet fcmDs = cc.joinselect(fcmQuery);
                                if (fcmDs != null && fcmDs.Tables.Count > 0 && fcmDs.Tables[0].Rows.Count > 0)
                                {
                                    fcm = fcmDs.Tables[0].Rows[0]["fcm"].ToString();
                                }
                            }

                            if (!string.IsNullOrEmpty(fcm))
                            {
                                List<string> paramParts = new List<string>
                            {
                                "\"title\": \"" + data.title + "\"",
                                "\"body\": \"" + data.description + "\""
                            };

                                if (!string.IsNullOrEmpty(a))
                                    paramParts.Add("\"image\": \"" + a + "\"");
                                if (!string.IsNullOrEmpty(b))
                                    paramParts.Add("\"attachment1\": \"" + b + "\"");
                                if (!string.IsNullOrEmpty(c))
                                    paramParts.Add("\"attachment2\": \"" + c + "\"");
                                if (!string.IsNullOrEmpty(e))
                                    paramParts.Add("\"attachment3\": \"" + e + "\"");

                                //video
                                if (!string.IsNullOrEmpty(data.video1))
                                    paramParts.Add("\"video1\": \"" + data.video1 + "\"");

                                if (!string.IsNullOrEmpty(data.video2))
                                    paramParts.Add("\"video2\": \"" + data.video2 + "\"");

                                if (!string.IsNullOrEmpty(data.video3))
                                    paramParts.Add("\"video3\": \"" + data.video3 + "\"");

                                paramParts.Add("\"deviceToken\": \"" + fcm + "\"");
                                paramParts.Add("\"type_id1\": \"" + not_id + "\"");


                                // Prepare payload object as JSON string
                              
                                string payloadJson = "{\"type\":\"notification\",\"type_id\":\"" + not_id + "\"}";
                                string contentJson = "\"content\": { \"payload\": " + payloadJson + " }";

                                paramParts.Add(contentJson);


                                // Build final JSON
                                string notifyParam = "{" + string.Join(",", paramParts) + "}";
                               
                                var notifyResult = commFuncs.ApiCall(notifyParam, "");
                              
                               
                            }
                        }
                    }
                }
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
            json = "{\"status\":false,\"Message\":\"Failed to update data.\",\"error\":\"" + responseMessage.ToString().Replace("\"", "\\\"") + "\"}";
        }

        HttpContext.Current.Response.ContentType = "application/json";
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.End();
    }


}