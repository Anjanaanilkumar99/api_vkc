
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;

using System.Text;

using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
  //  private readonly string apiUrl = "https://localhost:7142/api/send_notification"; 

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
        public string type;
        public string task_id;
        public int emp_id;
        public string emp_name;
        public int user_id;  
        public string id; 
    }

    public void insert()
    {


    var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        string query = "";
        List<DataResponse> DataResponse = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
        string qry = "";
        int status = 0;
        int task_id=0, addedby=0, emp_id=0;
        string message = "", empname="",type="";
        bool deleteExecuted = false;
        string query1 = "";
        foreach (var data in DataResponse)
        {
            task_id = Convert.ToInt32(data.task_id);
            addedby = data.user_id;
            emp_id = data.emp_id;

            empname += data.emp_name+",";
            type = data.type;
            if (data.type == "add")
            {
                query1 += @"insert into tbl_task_member (task_id,emp_id) 
                        values('" + data.task_id + "','" + data.emp_id + "'); ";             
                message = "Data added successfully.";

                commFuncs.notification("create", "added a task",emp_id,addedby);

                string fcm = "";
               var test = @"select fcm from tbl_employee where id='" + emp_id + "'";
               DataSet ds = cc.joinselect(test);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    fcm = ds.Tables[0].Rows[0]["fcm"].ToString();
                }

                //send pushnoti
                string param = @"{
  'title': 'You have been added to a task.',
  'body': 'You have been added to a task.',
  'deviceToken': '"+fcm+@"',
'topic': ''
}";
                param = param.Replace("'", "\"");
                var result = commFuncs.ApiCall(param, "");
                //send pushnoti end

                
            }

            //else if (data.type == "edit")
            //{
            //    if (!deleteExecuted)
            //    {
            //        query1 += @"delete from tbl_task_member where task_id=" + data.task_id + ";";
            //        deleteExecuted = true;
            //    }
            //    query1 += @" insert into tbl_task_member (task_id, emp_id) 
            //            values('" + data.task_id + "','" + data.emp_id + "'); ";
            //    message = "Data updated successfully.";
            //}
            else if (data.type == "delete")
            {
                query1 += @" delete from tbl_task_member  where id=" + data.id + "; ";
                message = "Data deleted successfully.";
//                commFuncs.notification("deleted from a task", "deleted from a task", emp_id, addedby);
//                //send pushnoti
//                string param = @"{
//  'title': 'deleted from a task.',
//  'body': 'deleted from a task',
//  'deviceToken': 'eHNFaAmJTJKQ1tQYC1tXSF:APA91bHsnWyQEqJ65SadSOr_u9Yag6p1dpXG5zBCz-FSqftVoWcjouOLcu4tQ51dl0qVBvnbc08S7foSK0gcA09ZG0sxoL3w5UpMBOyjrznczeUQ5_cGOxA',
//  'topic': ''
//}";
//                param = param.Replace("'", "\"");
//                var result = commFuncs.ApiCall(param, "");
//                //send pushnoti end




            }
        }


        int aa=cc.Insert(query1);
        if (aa > 0)
        {
            if (type == "add")
                commFuncs.activity(task_id," added "+ empname.TrimEnd(','), "create", addedby,"","");
            else if (type == "delete")
                commFuncs.activity(task_id, " deleted " + empname.TrimEnd(','), "delete", addedby,"","");
        }

        string json;
        if (aa > 0)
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