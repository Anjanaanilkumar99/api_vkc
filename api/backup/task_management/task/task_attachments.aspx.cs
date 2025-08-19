using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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
        public string type;

        public int task_id;
        public string attachments;
        public int user_id;
        public string user_type;
        public string added_on;

        public int id;
    }

    public void insert()
    {
        CommFuncs CommFuncs = new CommFuncs();

        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        string query = "";
        List<DataResponse> DataResponse = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
        string qry = "";
        int status = 0;
        string message = "",  type="", filename="";
        int task_id = 0, user_id=0;
        bool deleteExecuted = false;
        string query1 = "";

        foreach (var data in DataResponse)
        {
            task_id = data.task_id;
            user_id = data.user_id;
            type = data.type;
            filename += data.attachments+",";


            if (data.type == "add")
            {
                query1 += @" insert into tbl_task_attachments (task_id,attachments,added_on,added_by,added_type) 
                        values('" + data.task_id + "','" + data.attachments + "',GETDATE(),'"+data.user_id+"','"+data.user_type+"');";

                //insert to activity
                //query1 += @" insert into tbl_activity (remark,type,date,addedby,task_id,filename) 
                //        values('file uploaded','create',GETDATE(),'" + data.user_id + "','" + data.task_id + "','"+data.attachments+"');";


                message = "Data added successfully.";
            }
            //else if (data.type == "edit")
            //{
            //    if (!deleteExecuted)
            //    {
            //        query1 += @"delete from tbl_task_attachments where task_id=" + data.task_id + ";";
            //        deleteExecuted = true;
            //    }
            //    query1 += @"insert into tbl_task_attachments (task_id,attachments,added_on,added_by,added_type) 
            //            values('" + data.task_id + "','" + data.attachments + "',GETDATE(),'"+data.user_id+"','"+data.user_type+"');";

            //    //query1 += @"insert into tbl_activity (remark,type,date,addedby,task_id,filename) 
            //    //        values('file uploaded','updated',GETDATE(),'" + data.user_id + "','" + data.task_id + "','" + data.attachments + "');";


            //    message = "Data updated successfully.";
            //}
            else if (data.type == "delete")
            {
                query1 += @"delete from tbl_task_attachments where id=" + data.id + ";";
                message = "Data deleted successfully.";


            }

        }
        int aa = cc.Insert(query1);
        if (aa > 0)
        {
            if (type == "add")
                commFuncs.activity(task_id, "uploaded file " + filename.TrimEnd(','), "file", user_id,filename);

            else if (type == "delete")
                commFuncs.activity(task_id, "deleted file", "file", user_id, filename);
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