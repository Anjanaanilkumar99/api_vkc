using DocumentFormat.OpenXml.Drawing.Charts;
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
        public string type;
        public string task_id;
        public string emp_id;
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
        int task_id=0, addedby=0;
        string message = "", empname="",type="";
        bool deleteExecuted = false;
        string query1 = "";
        foreach (var data in DataResponse)
        {
            task_id = Convert.ToInt32(data.task_id);
            addedby = data.user_id;
            empname += data.emp_name+",";
            type = data.type;
            if (data.type == "add")
            {
                query1 += @" insert into tbl_task_member (task_id,emp_id) 
                        values('" + data.task_id + "','" + data.emp_id + "'); ";             
                message = "Data added successfully.";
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
            }
        }


        int aa=cc.Insert(query1);
        if (aa > 0)
        {
            if (type == "add")
                commFuncs.activity(task_id," added "+ empname.TrimEnd(','), "create", addedby,"");
            else if (type == "delete")
                commFuncs.activity(task_id, " deleted " + empname.TrimEnd(','), "delete", addedby,"");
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