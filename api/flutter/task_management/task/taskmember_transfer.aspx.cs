using Newtonsoft.Json;
using System;
using System.Data;
using System.IO;
using System.Web;

public partial class api_country_add : System.Web.UI.Page
{
    CommFuncs commFuncs = new CommFuncs();

    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        Insert();
    }

    public class DataResponse
    {
        public int emp_id_to_remove { get; set; }
        public string emp_name_to_remove { get; set; }
        public int emp_id_to_add { get; set; }
        public string emp_name_to_add { get; set; }
        public string remark { get; set; }
        public int addedby { get; set; }
        public int task_id { get; set; }
        public int id { get; set; }


    }


    public void Insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string message = "";
        string query1 = "";

        //set body msg for notification
        var a = @"select name from tbl_employee where id='" + data.addedby + @"'";

        string emp_name = "";
        DataSet dss = cc.joinselect(a);
        if (dss.Tables[0].Rows.Count > 0)
        {
            emp_name = dss.Tables[0].Rows[0]["name"].ToString();
        }

        var b = @"select name from tbl_task where id='" + data.task_id + @"'";
        string task_name = "";
        DataSet dsss = cc.joinselect(b);
        if (dsss.Tables[0].Rows.Count > 0)
        {
            task_name = dsss.Tables[0].Rows[0]["name"].ToString();
        }
        //

        // Construct the update query
        query1 = "UPDATE tbl_task_member SET";

        if (data.emp_id_to_add != null)
        {
            query1 += " emp_id = '" + data.emp_id_to_add + "'";
        }

        query1 += " WHERE id = '" + data.id + "'";

        message = "Data updated successfully.";

        // Execute the query
        int status = cc.Insert(query1);

        // Prepare activity log message
        string activityMessage = "Transferred the task from '"
                                 + (data.emp_name_to_remove != null ? data.emp_name_to_remove.Replace("'", "''") : "")
                                 + "' to '"
                                 + (data.emp_name_to_add != null ? data.emp_name_to_add.Replace("'", "''") : "")
                                 + "' due to '"
                                 + (data.remark != null ? data.remark.Replace("'", "''") : "")
                                 + "'";

        // Log the activity
        commFuncs.activity(data.task_id, activityMessage, "transfer", data.addedby, "", "");

        // Send notification for task transfer
        commFuncs.notification("Transfer", "Transferred a task", data.emp_id_to_add, data.addedby);

        // Retrieve FCM token for emp_id_to_add
        string fcmToAdd = "";
        var queryToAdd = "SELECT fcm FROM tbl_employee WHERE id='" + data.emp_id_to_add + "'";
        DataSet dsToAdd = cc.joinselect(queryToAdd);
        if (dsToAdd.Tables[0].Rows.Count > 0)
        {
            fcmToAdd = dsToAdd.Tables[0].Rows[0]["fcm"].ToString();
        }
        string body = emp_name + " transffered task " + task_name
                 .Replace("\r", " ")
                 .Replace("\n", "<br/>")
                 .Replace("\t", " ")
                 .TrimEnd();

        //Response.Write(body);
        //return;
        // Send push notification to emp_id_to_add
        if (!string.IsNullOrEmpty(fcmToAdd))
        {
            string param = @"{
          'title': 'A task has been transferred',
          'body': '"+body+@"',
          'deviceToken': '"+fcmToAdd+@"',
          'topic': ''
        }";
            param = param.Replace("'", "\"");
            commFuncs.ApiCall(param, "");
        }

        // Retrieve FCM token for emp_id_to_remove
        string fcmToRemove = "";
        if (data.emp_id_to_remove != null)
        {
           
            var queryToRemove = "SELECT fcm FROM tbl_employee WHERE id='" + data.emp_id_to_remove + "'";
           
            DataSet dsToRemove = cc.joinselect(queryToRemove);
            if (dsToRemove.Tables[0].Rows.Count > 0)
            {
                fcmToRemove = dsToRemove.Tables[0].Rows[0]["fcm"].ToString();
            }

            string tst = emp_name + " removed from task " + task_name
                .Replace("\r", " ")
                .Replace("\n", "<br/>")
                .Replace("\t", " ")
                .TrimEnd();
           
            // Send push notification to emp_id_to_remove
            if (!string.IsNullOrEmpty(fcmToRemove))
            {
                string param1 = @"{
              'title': 'A task have been removed from you',
              'body': '"+tst+@"',
              'deviceToken': '" + fcmToRemove + @"',
              'topic': ''
            }";
                param1 = param1.Replace("'", "\"");
                commFuncs.ApiCall(param1, "");
            }
        }

        // Prepare and send JSON response
        string json;
        if (status > 0)
        {
            json = "{'status':true,'Message':'" + message + "'}";
        }
        else
        {
            json = "{'status':false,'Message':'Oops! Something went wrong'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}
