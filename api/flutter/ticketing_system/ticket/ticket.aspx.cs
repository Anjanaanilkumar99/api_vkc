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

        public string subject;
        public string description;
        public string priority;
        public string status;
        public string GIT_read_status;
        public string user_read_status;
        public string VKC_read_status;
        public string user_id;
        public string user_type;
        public string addedon;
        public int delete_status;
        public string flag;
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
            Response.ContentType = "application/json"; // Ensure JSON response

                if (!string.IsNullOrEmpty(data.subject) && data.subject.Length > 100)
                {
                    Response.Write("{\"status\":false,\"Message\":\"Subject length exceeds 100 characters.\"}");
                    Response.End();
                    return;
                }

            if (!string.IsNullOrEmpty(data.description) && data.description.Length > 550)
            {
                Response.Write("{\"status\":false,\"Message\":\"Description length exceeds 550 characters.\"}");
                Response.End();
                return;
            }
            int userId;
            if (!int.TryParse(data.user_id, out userId))
            {
                Response.Write("{\"status\":false,\"Message\":\"user_id must be an integer.\"}");
                Response.End();
                return;
            }

            string query1 = @"INSERT INTO tbl_ticket (subject, description, priority, status, GIT_read_status, user_read_status, VKC_read_status, addedby, addedtype, addedon, delete_status, flag)  
                      VALUES ('" + data.subject + "','" + data.description + "','" + data.priority + "','opened',0,0,0, '" + data.user_id + "','" + data.user_type + "',GETDATE(),0,'VKC')";

            // Execute insert query


            cc.Insert(query1);

            string query2 = @"SELECT TOP 1 id
                      FROM tbl_ticket
                      WHERE subject = '" + data.subject + @"' 
                      ORDER BY id DESC";

            DataSet dss = cc.joinselect(query2);

            if (dss.Tables.Count > 0 && dss.Tables[0].Rows.Count > 0)
            {
                int ticket_id = Convert.ToInt32(dss.Tables[0].Rows[0]["id"]);

                Response.Write("{\"status\":true,\"Message\":\"Data added successfully.\",\"id\":\"" + ticket_id + "\"}");
            }
            else
            {
                Response.Write("{\"status\":false,\"Message\":\"Failed to retrieve the added ticket_id.\"}");
            }

            Response.End(); // Ensure the response ends properly
        }


        else if (data.type == "edit")
        {
            string query1 = "UPDATE tbl_ticket SET";
            bool isFirstField = true;

            if (!string.IsNullOrEmpty(data.subject))
            {
                query1 += (isFirstField ? "" : ",") + " subject = '" + data.subject + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.description))
            {
                query1 += (isFirstField ? "" : ",") + " description = '" + data.description + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.priority))
            {
                query1 += (isFirstField ? "" : ",") + " priority = '" + data.priority + "'";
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
            string query1 = @"UPDATE tbl_ticket 
                      SET delete_status = 1, deleted_by = '" + data.user_id + "', deleted_on = GETDATE()  WHERE id = '" + data.id + "'";

             query1 += @"UPDATE tbl_comments 
                      SET delete_status = 1, deleted_by = '" + data.user_id + "', deleted_on = GETDATE()  WHERE ticket_id = '" + data.id + "'";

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