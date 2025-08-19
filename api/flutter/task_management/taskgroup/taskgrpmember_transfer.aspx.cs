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
        public int taskgroup_id { get; set; }


    }

    public void Insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);


        string qry = "";
        int count = 0;
        string message = "";

        string querry1 = "";
        //set body msg for notification
        var a = @"select name from tbl_employee where id='" + data.addedby + @"'";

        string emp_name = "";
        DataSet dss = cc.joinselect(a);
        if (dss.Tables[0].Rows.Count > 0)
        {
            emp_name = dss.Tables[0].Rows[0]["name"].ToString();
        }

        var b = @"select name from tbl_taskgroup where id='" + data.taskgroup_id + @"'";
        string taskgrp_name = "";
        DataSet dsss = cc.joinselect(b);
        if (dsss.Tables[0].Rows.Count > 0)
        {
            taskgrp_name = dsss.Tables[0].Rows[0]["name"].ToString();
        }
        //

        querry1 = "update tbl_taskgroup_member set";
            bool isFirstField = true;

            if (data.emp_id_to_add!=null)
            {
                querry1 += " emp_id = '" + data.emp_id_to_add + "'";
                isFirstField = false; // First field added
            }

        querry1 += " where taskgroup_id = " + data.taskgroup_id;

        message = "Data updated successfully.";

        int status = cc.Insert(querry1);

        string activityMessage = "Transferred the taskgroup from '"
                        + (data.emp_name_to_remove != null ? data.emp_name_to_remove.Replace("'", "''") : "")
                        + "' to '"
                        + (data.emp_name_to_add != null ? data.emp_name_to_add.Replace("'", "''") : "")
                        + "' due to '"
                        + (data.remark != null ? data.remark.Replace("'", "''") : "")
                        + "'";

        commFuncs.activity(0, activityMessage, "transfer", data.addedby, "",data.taskgroup_id.ToString());

        // Send notification for task transfer
        commFuncs.notification("Transfer", "Transferred a taskgroup", data.emp_id_to_add, data.addedby);

        // Retrieve FCM token for emp_id_to_add
        string fcmToAdd = "";
        var queryToAdd = "SELECT fcm FROM tbl_employee WHERE id='" + data.emp_id_to_add + "'";
        DataSet dsToAdd = cc.joinselect(queryToAdd);
        if (dsToAdd.Tables[0].Rows.Count > 0)
        {
            fcmToAdd = dsToAdd.Tables[0].Rows[0]["fcm"].ToString();
        }

        string body = emp_name + " transffered taskgroup " + taskgrp_name
               .Replace("\r", " ")
               .Replace("\n", "<br/>")
               .Replace("\t", " ")
               .TrimEnd();

        if (!string.IsNullOrEmpty(fcmToAdd))
        {
            string param = @"{
          'title': 'A taskgroup has been transferred',
          'body': '"+body+@"',
          'deviceToken': '" + fcmToAdd + @"',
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
            string tst = emp_name + " removed from taskgroup " + taskgrp_name
             .Replace("\r", " ")
             .Replace("\n", "<br/>")
             .Replace("\t", " ")
             .TrimEnd();

          
            // Send push notification to emp_id_to_remove
            if (!string.IsNullOrEmpty(fcmToRemove))
            {
                string param1 = @"{
              'title': 'A taskgroup has been removed from you',
              'body': '"+tst+@"',
              'deviceToken': '" + fcmToRemove + @"',
              'topic': ''
            }";
                param1 = param1.Replace("'", "\"");
                commFuncs.ApiCall(param1, "");
            }
        }
        //


        if (status > 0)
        {
            // json = "{'status':true,'Message' :'Data updated successfully.'}";
            json = "{'status':true,'Message' :'" + message + "'}";

            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
            json = "{'status':false,'Message' :'Oops! Something went wrong'}";


        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }

}
