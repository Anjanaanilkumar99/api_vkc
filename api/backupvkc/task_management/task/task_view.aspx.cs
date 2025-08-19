using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    string name = "";
    string board_id = "", task_id = "", emp_id="";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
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

    public void getdata()
    {
        if (Request.Form["board_id"] != null)
        {
            board_id = Request.Form["board_id"];
        }
        if (Request.Form["task_id"] != null)
        {
            task_id = Request.Form["task_id"];
        }
        if (Request.Form["emp_id"] != null)
        {
            emp_id = Request.Form["emp_id"];
        }
        //Response.Write(task_id);
        //return;
        string query1 = @"
    SELECT t.id, t.board_id, b.name AS board, t.name, t.description,b.taskgroup_id,
           t.start_date, t.due_date, t.priority, t.status,t.reminder,t.added_by
    FROM tbl_task t
    INNER JOIN tbl_board b ON t.board_id = b.id 
    WHERE (1 = 1)";
        if (!string.IsNullOrEmpty(emp_id))
        {
            query1 += " AND t.added_by = '" + emp_id + "' ";
        }

        if (!string.IsNullOrEmpty(board_id))
        {
            query1 += " AND t.board_id = '" + board_id + "' ";
        }
        if (!string.IsNullOrEmpty(task_id))
        {
            query1 += " AND t.id = '" + task_id + "' ";
        }

        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            var dataList = new List<string>();

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                var task = ds.Tables[0].Rows[i];

                string jsonTask = "{" +
                    "\"id\":\"" + task["id"].ToString().Trim() + "\"," +
                    "\"board_id\":\"" + task["board_id"].ToString().Trim() + "\"," +
                    "\"added_by\":\"" + task["added_by"].ToString().Trim() + "\"," +
                    "\"taskgroup_id\":\"" + task["taskgroup_id"].ToString().Trim() + "\"," +

                    "\"board\":\"" + task["board"].ToString().Trim() + "\"," +
                    "\"name\":\"" + task["name"].ToString().Trim() + "\"," +
                    "\"description\":\"" + task["description"].ToString().Trim() + "\"," +
                    "\"start_date\":\"" + task["start_date"].ToString().Trim() + "\"," +
                    "\"due_date\":\"" + task["due_date"].ToString().Trim() + "\"," +
                    "\"priority\":\"" + task["priority"].ToString().Trim() + "\"," +
                    "\"reminder\":\"" + task["reminder"].ToString().Trim() + "\"," +

                    "\"status\":\"" + task["status"].ToString().Trim() + "\"," +
                    "\"employees\":[";

                // Employees subarray
                string query2 = @"
            SELECT DISTINCT t.id, t.task_id, t.emp_id, e.name 
            FROM tbl_task_member t
            LEFT JOIN tbl_task tm ON tm.id = t.task_id  
            LEFT JOIN tbl_employee e ON t.emp_id = e.id  
            WHERE t.task_id = '" + task_id + "'";
                DataSet dss = cc.joinselect(query2);
                //Response.Write(query2);
                //return;
                if (dss.Tables[0].Rows.Count > 0)
                {
                    var employeeList = new List<string>();
                    foreach (DataRow employee in dss.Tables[0].Rows)
                    {
                        employeeList.Add("{" +
                            "\"task_id\":\"" + employee["task_id"].ToString().Trim() + "\"," +
                            "\"id\":\"" + employee["id"].ToString().Trim() + "\"," +
                            "\"emp_id\":\"" + employee["emp_id"].ToString().Trim() + "\"," +
                            "\"emp_name\":\"" + employee["name"].ToString().Trim() + "\"" +
                        "}");
                    }
                    jsonTask += string.Join(",", employeeList);
                }
                jsonTask += "],\"attachments\":[";

                // Attachments subarray
                string query3 = @"
            SELECT DISTINCT t.id, t.task_id, t.attachments 
            FROM tbl_task_attachments t
            LEFT JOIN tbl_task tm ON tm.id = t.task_id  
            WHERE t.task_id = '"+ task_id + "'";
                DataSet dss1 = cc.joinselect(query3);
               

                if (dss1.Tables[0].Rows.Count > 0)
                {
                    var attachmentList = new List<string>();
                    foreach (DataRow attachment in dss1.Tables[0].Rows)
                    {
                        string id = dss1.Tables[0].Rows[i]["id"].ToString();
                        string imagePath = dss1.Tables[0].Rows[i]["attachments"].ToString();
                        string path = "";
                        if (imagePath != "")
                            path = "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/task_attachment/" + task_id + "/" + imagePath + "";

                        attachmentList.Add("{" +
                            "\"id\":\"" + attachment["id"].ToString().Trim() + "\"," +
                            "\"task_id\":\"" + attachment["task_id"].ToString().Trim() + "\"," +
                            "\"attachments\":\"" + attachment["attachments"].ToString().Trim() + "\"," +
                        "\"image_path\":\"" + path + "\"" +

                        "}");
                    }
                    jsonTask += string.Join(",", attachmentList);
                }
                jsonTask += "],\"activity\":[";

                // Activity subarray
                string query4 = @"
            SELECT a.id, a.remark, a.type, a.date, a.addedby, a.filename, a.task_id, 
                   t.name AS task_name, e.name AS emp_name 
            FROM tbl_activity a 
            LEFT JOIN tbl_task t ON a.task_id = t.id
            LEFT JOIN tbl_employee e ON a.addedby = e.id 
            WHERE a.task_id = '" + task["id"].ToString() + "'";
                DataSet dss2 = cc.joinselect(query4);

                if (dss2.Tables[0].Rows.Count > 0)
                {
                    var activityList = new List<string>();
                    foreach (DataRow activity in dss2.Tables[0].Rows)
                    {
                        activityList.Add("{" +
                            "\"id\":\"" + activity["id"].ToString().Trim() + "\"," +
                            "\"remark\":\"" + activity["remark"].ToString().Trim() + "\"," +
                            "\"type\":\"" + activity["type"].ToString().Trim() + "\"," +
                            "\"date\":\"" + activity["date"].ToString().Trim() + "\"," +
                            "\"addedby\":\"" + activity["addedby"].ToString().Trim() + "\"," +
                            "\"filename\":\"" + activity["filename"].ToString().Trim() + "\"," +
                            "\"task_name\":\"" + activity["task_name"].ToString().Trim() + "\"," +
                            "\"emp_name\":\"" + activity["emp_name"].ToString().Trim() + "\"" +
                        "}");
                    }
                    jsonTask += string.Join(",", activityList);
                }
                jsonTask += "]}";

                dss.Dispose();
                dss1.Dispose();
                dss2.Dispose();
                dataList.Add(jsonTask);
            }
            ds.Dispose();

            string json = "{\"status\":true,\"Message\":\"Success.\",\"data\":[" + string.Join(",", dataList) + "]}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            ds.Dispose();
            string json = "{\"status\":false,\"Message\":\"No data found!\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }


}