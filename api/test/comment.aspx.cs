using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
        public int id;

        public string type;
        public string ticket_id;
        public string attachments;
        public string user_id;
        public string user_type;
        public string description;
        public int delete_status;
        //transfer to git
        public string flag;
        public string status;


    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        // string querry1 = "";
        string message = "";
        string json = "";

      
        if (data.type == "add")
        {
            if (!string.IsNullOrEmpty(data.description) && data.description.Length > 200)
            {
                Response.Write("{\"status\":false,\"Message\":\"Subject length exceeds 200 characters.\"}");
                Response.End();
                return;
            }

            int userId;
            if (!int.TryParse(data.ticket_id, out userId))
            {
                Response.Write("{\"status\":false,\"Message\":\"ticket_id must be an integer.\"}");
                Response.End();
                return;
            }
            if (!int.TryParse(data.user_id, out userId))
            {
                Response.Write("{\"status\":false,\"Message\":\"user_id must be an integer.\"}");
                Response.End();
                return;
            }

            string query1 = @" INSERT INTO tbl_comments (ticket_id, attachments, added_by, added_type, description, status, added_on, delete_status)  
                      VALUES ('" + data.ticket_id + "', '" + data.attachments + "', '" + data.user_id + "', '" + data.user_type + "', '" + data.description + "', '" + data.status + "', GETDATE(), 0);";
          //  query1 += @" UPDATE tbl_ticket SET status='" + data.status + "' WHERE id='" + data.ticket_id + "';";

            //if (data.flag != "")
            //{
            //    query1 += @"UPDATE tbl_ticket SET flag = '"+data.flag+"' WHERE id = '" + data.ticket_id + "';";
            //}


            // Update Read Status
            if (data.user_type.ToLower() == "employee")
            {
                query1 += @" UPDATE tbl_ticket SET VKC_read_status = 0,GIT_read_status = 0 WHERE id = '" + data.ticket_id + "';";
            }
            else if (data.user_type.ToLower() == "gitadmin")
            {
                query1 += @" UPDATE tbl_ticket SET VKC_read_status = 0,user_read_status=0 WHERE id = '" + data.ticket_id + "';";
            }
            else if (data.user_type.ToLower() == "admin")
            {
                query1 += @" UPDATE tbl_ticket SET user_read_status = 0,GIT_read_status = 0 WHERE id = '" + data.ticket_id + "';";
            }
            
            
            if (data.status.ToLower() == "closed")
            {
                query1 += @" UPDATE tbl_ticket SET status='Closed' WHERE id = '" + data.ticket_id + "';";
            }
            //transfer to git
            else if (data.status.ToLower() == "git")
            {
                query1 += @" UPDATE tbl_ticket SET flag='GIT' WHERE id = '" + data.ticket_id + "';";
            }


            //Transfer to GIT
            //string query3 = "";
            //if (data.flag == "GIT")
            //{
            //    query3 = @"UPDATE tbl_ticket SET flag = '" + data.flag + "' WHERE id = '" + data.ticket_id + "';";
            //}

            // Fetch FCM token
            string fcm = "";
            string test = @"SELECT u.fcm 
                    FROM tbl_comments c
                    LEFT JOIN tbl_ticket t ON c.ticket_id = t.id
                    LEFT JOIN tbl_employee u ON t.addedby = u.id
                    WHERE c.ticket_id='" + data.ticket_id + "' AND t.addedby IS NOT NULL;";

            DataSet ds = cc.joinselect(test);
            if (ds.Tables[0].Rows.Count > 0)
            {
                fcm = ds.Tables[0].Rows[0]["fcm"].ToString();
            }

            // Prepare notification body
            string body = data.description + " has been " + data.status
                          .Replace("\r", " ")
                          .Replace("\n", "<br/>")
                          .Replace("\t", " ")
                          .TrimEnd();

            // Send push notification
            string param = @"{
        'title': '" + data.description + @"',
        'body': '" + body + @"',
        'deviceToken': '" + fcm + @"',
        'topic': ''
    }";

            param = param.Replace("'", "\"");
            var result = commFuncs.ApiCall(param, ""); // Sending notification after inserting data

            // Execute SQL Queries
            cc.Insert(query1);
           

            // Retrieve the newly added comment ID
            string query4 = @"SELECT TOP 1 id FROM tbl_comments WHERE description = '" + data.description + "' ORDER BY id DESC;";
            DataSet dss = cc.joinselect(query4);

            if (dss.Tables[0].Rows.Count > 0)
            {
                int comment_id = Convert.ToInt32(dss.Tables[0].Rows[0]["id"]);
                json = "{\"status\": true, \"Message\": \"Data added successfully.\", \"id\": \"" + comment_id + "\"}";
            }
            else
            {
                json = "{\"status\": false, \"Message\": \"Failed to retrieve the added comment_id.\"}";
            }
        }



        else if (data.type == "edit")
            {
                // Update query for tbl_task
                string query1 = "UPDATE tbl_comments SET";
                bool isFirstField = true;

                if (!string.IsNullOrEmpty(data.ticket_id))
                {
                    query1 += (isFirstField ? "" : ",") + " ticket_id = '" + data.ticket_id + "'";
                    isFirstField = false;
                }

                if (!string.IsNullOrEmpty(data.description))
                {
                    query1 += (isFirstField ? "" : ",") + " description = '" + data.description + "'";
                    isFirstField = false;
                }

                // Only add WHERE if any fields were updated
                if (!isFirstField)
                {
                    query1 += " WHERE id = " + data.id;
                    cc.Insert(query1);

                    message = "Data updated successfully.";
                    json = "{'status':true,'Message':'" + message + "'}";
                }
                else
                {
                    message = "No fields provided to update.";
                    json = "{'status':false,'Message':'" + message + "'}";
                }
            }
            else if (data.type == "delete")
            {
                string query1 = @"UPDATE tbl_comments 
                      SET delete_status = 1, deleted_by = '" + data.user_id + "', deleted_on = GETDATE()  WHERE id = '" + data.id + "'";

                cc.Insert(query1);

                message = "Data deleted successfully.";
                json = "{'status':true,'Message':'" + message + "'}";

            }
        
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";
        Response.Write(json);

        Response.End();
    }

}