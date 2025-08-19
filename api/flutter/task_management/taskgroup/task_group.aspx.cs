using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;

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
        public string type;

        public string name;
        public string color;
        public string added_on;
        public int user_id;
        public string user_type;
        public int delete_status;
        public int delete_on;
        public int sort_no;
        public int status;


        public string id;
        public List<taskgroup_member> taskgroup_member;

    }
    public class taskgroup_member
    {
        public string emp_id;
    }
    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        // Deserialize the JSON input to a single object
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string message = "";  // To hold the message for a single insertion
        string json = "";

        if (data != null && data.type == "add")
        {
            string query1 = "";
            string query2 = "";

             query1 = @"INSERT INTO tbl_taskgroup (name, color, added_on, added_by, added_type, delete_status, sort_no, status)
            VALUES (
                '" + data.name + @"', 
                '" + data.color + @"', 
                GETDATE(), 
                '" + data.user_id + @"', 
                '" + data.user_type + @"', 
                0, 
               (SELECT ISNULL(MAX(sort_no), -1) + 1 FROM tbl_taskgroup), 
                'pending')";

            // Insert the task group into tbl_taskgroup
            int status1 = cc.Insert(query1);

            if (status1 > 0)
            {
                // Retrieve the task group id after insertion
                query2 = @"SELECT TOP 1 id,added_by FROM tbl_taskgroup WHERE added_by='" + data.user_id + "' and added_type='" + data.user_type + "' and name = '" + data.name + "' order by id desc";
                DataSet dss = cc.joinselect(query2);

                if (dss.Tables[0].Rows.Count > 0)
                {
                    int taskgrp_id = Convert.ToInt32(dss.Tables[0].Rows[0]["id"]);
                    int empid = Convert.ToInt32(dss.Tables[0].Rows[0]["added_by"]);

                    query2 = "";
                    query2 += @" INSERT INTO tbl_taskgroup_member (taskgroup_id, emp_id, delete_status) 
                                    VALUES ('" + taskgrp_id + "', '" +empid + "', 0); ";

                    query2 += @" INSERT INTO tbl_board (taskgroup_id, name, added_on, delete_status,sort_no) 
                                  VALUES ('" + taskgrp_id + "', 'To Do', GETDATE(), 0,(SELECT ISNULL(MAX(sort_no), 0) + 1 FROM tbl_board)) ";
                    
                    int statuss = cc.Insert(query2);

                    if (statuss > 0)
                        message = "Data added successfully.";
                    else
                        message = "Failed to insert board / member.";


                    // Insert a board entry for the new task group into tbl_board
                   // string query3 = @"INSERT INTO tbl_board (taskgroup_id, name, added_on, delete_status,sort_no) 
                     //             VALUES ('" + taskgrp_id + "', 'To Do', GETDATE(), 0,(SELECT ISNULL(MAX(sort_no), 0) + 1 FROM tbl_board))";
                    //int status3 = cc.Insert(query3);

                    //if (status3 > 0)
                    //    message = "Data added successfully.";
                    //else
                    //    message = "Failed to insert board.";
                }
            }
            else
            {
                message = "Failed to insert task group.";
            }
        }

        else if (data.type == "edit")
        {
            string querry1 = "UPDATE tbl_taskgroup SET";
            bool isFirstField = true;

            if (!string.IsNullOrEmpty(data.name))
            {
                querry1 += " name = '" + data.name + "'";
                isFirstField = false; // First field added
            }

            if (!string.IsNullOrEmpty(data.color))
            {
                if (!isFirstField)
                {
                    querry1 += ", "; // Add a comma if this is not the first field
                }
                querry1 += " color = '" + data.color + "'";
            }

            querry1 += " WHERE id = " + data.id;

            int status1 = cc.Insert(querry1);

            if (status1 > 0)
            {
                message = "Data updated successfully.";
                json = "{'status':true,'Message':'" + message + "'}";
            }
            else
            {
                json = "{'status':false,'Message':'Failed to update data.'}";
            }
        }

        else if (data.type == "delete")
        {
           string query1 = @"update tbl_taskgroup set delete_status=1,deleted_on=getdate(),deleted_by='" + data.user_id + "' where id=" + data.id + ";";
            int status1 = cc.Insert(query1);

            if (status1 > 0)
            {
                message = "Data deleted successfully.";
                json = "{'status':true,'Message':'" + message + "'}";
            }
        }



        else
        {
            message = "Invalid request or type.";
        }

        // Construct the JSON response with status and message
        bool status = !string.IsNullOrEmpty(message) && message.Contains("successfully"); // A simple check to see if message indicates success
        json = "{\"status\": " + (status ? "true" : "false") + ", \"Message\": \"" + message.Replace("\"", "\\\"") + "\"}";

        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}