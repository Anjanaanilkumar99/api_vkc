using AjaxControlToolkit;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Activities;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Security.Cryptography;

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
        public string name;
        public int board_id;
        public string description;
        public string reminder;
        public string start_date;
        public string due_date;
        public string priority;
        public string status;
        public int delete_status;
        public int user_id;
        public string added_on;
        public string delete_on;
        public int sort_no;

        public string id;
    }

    public void insert()
    {
        CommFuncs CommFuncs = new CommFuncs();

        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string message = "";
        string json = "";

        if (data.type == "add")
        {
            // Insert query for tbl_task
            string query1 = @"INSERT INTO tbl_task (name, board_id, description, reminder, priority, status, delete_status, added_by, added_on, sort_no) 
                      VALUES ('" + data.name + "','" + data.board_id + "','" + data.description + "','" + data.reminder + "','" + data.priority + "', 'pending', 0, '" + data.user_id + "', GETDATE(),(SELECT ISNULL(MAX(sort_no), -1) + 1 FROM tbl_task))";

            // Execute insert query
            cc.Insert(query1);

            // Query to retrieve the id of the newly inserted record
            string query2 = @"SELECT TOP 1 id, added_by, name, board_id
                      FROM tbl_task
                      WHERE name = '" + data.name + @"' 
                      ORDER BY id DESC";

            DataSet dss = cc.joinselect(query2);

            if (dss.Tables[0].Rows.Count > 0)
            {
                int task_id = Convert.ToInt32(dss.Tables[0].Rows[0]["id"]);
                int addedby = Convert.ToInt32(dss.Tables[0].Rows[0]["added_by"]);

                // Insert into tbl_task_member
                string query3 = @"INSERT INTO tbl_task_member (task_id, emp_id) 
                          VALUES ('" + task_id + "', '" + addedby + "');";

                int statuss = cc.Insert(query3);

                if (statuss > 0)
                    message = "Data added successfully.";
                else
                    message = "Failed to insert task_member.";

                // Log the activity
                commFuncs.activity(task_id, "added a task", "create", addedby, "","");

                ///notification
              // commFuncs.notification("create", "added a task",addedby,addedby);

                json = "{'status':true,'Message':'Data added successfully.','data':{'id':'" + task_id + "','name':'" + dss.Tables[0].Rows[0]["name"] + "','board_id':'" + dss.Tables[0].Rows[0]["board_id"] + "','addedby':'" + dss.Tables[0].Rows[0]["added_by"] + "'}}";
            }
            else
            {
                json = "{'status':false,'Message':'Failed to retrieve the added task id.'}";
            }
        }



        else if (data.type == "edit")
        {
            // Update query for tbl_task
            string query1 = "UPDATE tbl_task SET";
            bool isFirstField = true;

            if (data.board_id != 0)
            {
                query1 += (isFirstField ? "" : ",") + " board_id = '" + data.board_id + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.name))
            {
                query1 += (isFirstField ? "" : ",") + " name = '" + data.name + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.description))
            {
                query1 += (isFirstField ? "" : ",") + " description = '" + data.description + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.reminder))
            {
                query1 += (isFirstField ? "" : ",") + " reminder = '" + data.reminder + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.start_date))
            {
                query1 += (isFirstField ? "" : ",") + " start_date = '" + data.start_date + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.due_date))
            {
                query1 += (isFirstField ? "" : ",") + " due_date = '" + data.due_date + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.priority))
            {
                query1 += (isFirstField ? "" : ",") + " priority = '" + data.priority + "'";
                isFirstField = false;
            }

            if (!string.IsNullOrEmpty(data.status))
            {
                query1 += (isFirstField ? "" : ",") + " status = '" + data.status + "'";
                isFirstField = false;
            }

            // Only add WHERE if any fields were updated
            if (!isFirstField)
            {
                query1 += " WHERE id = " + data.id;
                cc.Insert(query1);

                commFuncs.activity(Convert.ToInt32(data.id), "updated a task", "edit", data.user_id, "","");

                message = "Data updated successfully.";
                json = "{'status':true,'Message':'" + message + "','data':{'id':'" + data.id + "'}}";
            }
            else
            {
                message = "No fields provided to update.";
                json = "{'status':false,'Message':'" + message + "'}";
            }
        }
        else if (data.type == "delete")
        {
            string query1 = @"UPDATE tbl_task 
                      SET delete_status = 1, deleted_by = '" + data.user_id + "', deleted_on = GETDATE()  WHERE id = '" + data.id + "'";
            //string query3 = @"INSERT INTO tbl_activity (task_id, remark, type, date, addedby) 
            //              VALUES ('" + data.id + "', 'Task deleted', 'delete', GETDATE(), '" + data.user_id + "')";
            commFuncs.activity(Convert.ToInt32(data.id), "Task deleted", "delete", data.user_id, "","");


            query1 += @"delete from tbl_task_member  WHERE task_id = '" + data.id + "'";
            query1 += @"delete from tbl_task_attachments  WHERE task_id = '" + data.id + "'";


            cc.Insert(query1);

          //  message = "Data updated successfully and activity logged.";
            message = "Data deleted successfully.";
            json = "{'status':true,'Message':'" + message + "'}";
          //  cc.Insert(query1);
         //   message = "Data deleted successfully.";
        }
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}