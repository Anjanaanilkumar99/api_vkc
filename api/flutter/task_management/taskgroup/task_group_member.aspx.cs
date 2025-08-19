using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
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
    CommFuncs CommFuncs = new CommFuncs();

    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
   // private object commFuncs;

    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        insert();
    }


    public class DataResponse
    {
        public string type;

        public string taskgroup_id;
        public int emp_id;
        public string emp_name;

        public int user_id;
        public int delete_status;
        public int delete_on;

        public string id;
    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        string query = "";
        List<DataResponse> DataResponse = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
       // string qry = "";
        int status = 0, addedby=0;
        string message = "";
        bool deleteExecuted = false;
        string empname = "",type="", taskgroup_id="";
        string json;

        foreach (var data in DataResponse)
        {
            taskgroup_id = data.taskgroup_id;

            string query1 = "";
          int  emp_id = data.emp_id;
            int user_id = data.user_id;
            empname += data.emp_name + ",";
            type = data.type;
            addedby = data.user_id;
            var a = @"select name from tbl_employee where id='" + user_id + @"'";
            string emp_name = "";
            DataSet dss = cc.joinselect(a);
            if (dss.Tables[0].Rows.Count > 0)
            {
                emp_name = dss.Tables[0].Rows[0]["name"].ToString();
            }

            var b = @"select name from tbl_taskgroup where id='" + taskgroup_id + @"'";
            string taskgrp_name = "";
            DataSet dsss = cc.joinselect(b);
            if (dsss.Tables[0].Rows.Count > 0)
            {
                taskgrp_name = dsss.Tables[0].Rows[0]["name"].ToString();
            }


            if (data.type == "add")
            {
                querry = @"select * from tbl_taskgroup_member where emp_id='" + data.emp_id + "' and taskgroup_id='"+data.taskgroup_id+"'";
                DataSet ds1 = cc.joinselect(querry);
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    json = "{'status':false,'Message' :'Member already exist'}";
                    json = json.Replace("'", "\"");
                    Response.ContentType = "application/json";
                    Response.Write(json);
                    Response.End();
                }
                else
                {
                    query1 += @"insert into tbl_taskgroup_member (taskgroup_id,emp_id,delete_status) 
                        values('" + data.taskgroup_id + "','" + data.emp_id + "', 0);";
                }
                message = "Data added successfully.";
                CommFuncs.notification("You have been added to a taskgroup", "You have been added to a taskgroup", emp_id, user_id);
                string fcm = "";
                var test = @"select fcm from tbl_employee where id='" + emp_id + "'";
                DataSet ds = cc.joinselect(test);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    fcm = ds.Tables[0].Rows[0]["fcm"].ToString();
                }

             

                string body = emp_name + " added to a taskgroup " + taskgrp_name
      .Replace("\r", " ")
      .Replace("\n", "<br/>")
      .Replace("\t", " ")
      .TrimEnd();
                //Response.Write(body);
                //return;
                //send pushnoti
                string param = @"{
  'title': 'You have been added to a taskgroup.',
  'body': '"+body+@"',
  'deviceToken': '" + fcm+@"',
  'topic': ''
}";
                param = param.Replace("'", "\"");
                var result = CommFuncs.ApiCall(param, "");
                //send pushnoti end


            }
            else if (data.type == "edit")
            {
                if (!deleteExecuted)
                {
                    query1 += @"delete from tbl_taskgroup_member where taskgroup_id=" + data.taskgroup_id + ";";
                    deleteExecuted = true;
                }
                query1 += @"insert into tbl_taskgroup_member (taskgroup_id, emp_id, delete_status) 
                        values('" + data.taskgroup_id + "','" + data.emp_id + "',0);";
                message = "Data updated successfully.";
            }

            else if (data.type == "delete")
            {
                query1 = @"delete from tbl_taskgroup_member where id=" + data.id + ";";
                message = "Data deleted successfully.";

                CommFuncs.notification("deleted from a taskgroup", "deleted from a taskgroup", emp_id, user_id);
                string fcm = "";
                var test = @"select fcm from tbl_employee where id='" + emp_id + "'";
                //Response.Write(test);
                //return;
                DataSet ds = cc.joinselect(test);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    fcm = ds.Tables[0].Rows[0]["fcm"].ToString();
                }
                string tst = emp_name + " deleted from a taskgroup " + taskgrp_name;


                //send pushnoti
                string param = @"{
  'title': 'deleted from a taskgroup.',
  'body': '"+tst+@"',
  'deviceToken': '" + fcm + @"',
  'topic': ''
}";
                param = param.Replace("'", "\"");
                var result = CommFuncs.ApiCall(param, "");
                //send pushnoti end


            }

            query += query1;

        }

        status = cc.Insert(query);

        if (status > 0)
        {
            if (type == "add")
                CommFuncs.activity(0, " added " + empname.TrimEnd(','), "create",addedby , "",taskgroup_id);
            else if (type == "delete")
                CommFuncs.activity(0, " deleted " + empname.TrimEnd(','), "delete", addedby, "", taskgroup_id);
        }

        if (status > 0)
        {
            json = "{'status':true,'Message' :'" + message + "'}";
        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Something went wrong'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}