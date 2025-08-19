using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
    string task_id = "";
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
        if (Request.Form["task_id"] != null)
        {
            task_id = Request.Form["task_id"];
        }


        string querry1 = @"SELECT ta.id, ta.attachments,ta.added_by,ta.task_id,t.name,e.name as emp_name
FROM tbl_task_attachments ta
LEFT JOIN tbl_task t ON ta.task_id = t.id
LEFT JOIN tbl_employee e ON ta.added_by = e.id WHERE (1=1)";

        if (!string.IsNullOrEmpty(task_id))
        {
            querry1 += " AND ta.id = '" + task_id + "'";
        }


        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {

                string id = ds.Tables[0].Rows[i]["id"].ToString();
                string imagePath = ds.Tables[0].Rows[i]["attachments"].ToString();
                string path = "";
                if (imagePath != "")
                    path = "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/task_attachment/" + ds.Tables[0].Rows[i]["id"].ToString() + "/" + imagePath + "";

                json += "{'id':'" + ds.Tables[0].Rows[i]["id"] + "','attachments':'" + ds.Tables[0].Rows[i]["attachments"] + "'" +
                    ",'added_by':'" + ds.Tables[0].Rows[i]["added_by"] + "','emp_name':'" + ds.Tables[0].Rows[i]["emp_name"] + "','image_path':'" + path + "'" +
                    ",'task_id':'" + ds.Tables[0].Rows[i]["task_id"] + "','task_name':'" + ds.Tables[0].Rows[i]["name"] + "'},";




            }
            json = json.TrimEnd(',');
            json += "]}";

            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            json = "{'status':false,'Message' :'No data found!'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}