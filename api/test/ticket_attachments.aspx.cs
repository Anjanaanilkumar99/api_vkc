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

        public int ticket_comment_id;
        public string attachment_type;
        public string attachments;
        public string file_type;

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

            if (data.type == "add")
            {
                query1 += @" insert into tbl_ticket_attachments (ticket_comment_id,type,attachments,filetype,delete_status,added_on) 
                        values('" + data.ticket_comment_id + "','"+data.attachment_type + "','" + data.attachments + "','"+data.file_type+"',0,GETDATE());";

              
                message = "Data added successfully.";
            }
           
            else if (data.type == "delete")
            {
                query1 += @"update tbl_ticket_attachments set delete_status=1,deleted_on=GETDATE() where id=" + data.id + ";";
                message = "Data deleted successfully.";

            }

        }
        int aa = cc.Insert(query1);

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