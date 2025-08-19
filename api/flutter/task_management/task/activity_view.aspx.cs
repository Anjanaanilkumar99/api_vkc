using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    string querry, task_id, status;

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


        string querry1 = @"select a.id,a.remark,a.type,a.date,a.addedby,a.filename,a.task_id,t.name as task_name,e.name as emp_name from tbl_activity a 
left join tbl_task t on a.task_id=t.id
left join tbl_employee e on a.addedby=e.id where (1=1)";

        if (!string.IsNullOrEmpty(task_id))
        {
            querry1 += " AND task_id = '" + task_id + "'";
        }


        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string remark = ds.Tables[0].Rows[i]["remark"].ToString().Replace("'", "`").Replace("\r", " ").Replace("\n", "<br/>").Replace("\t", " ").TrimEnd();

                string id = ds.Tables[0].Rows[i]["id"].ToString();
                string imagePath = ds.Tables[0].Rows[i]["filename"].ToString();
                string path = "";
                if (imagePath != "")
                    path = "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/task_attachment/" + ds.Tables[0].Rows[i]["id"].ToString() + "/" + imagePath + "";

                json += "{'remark':'"+remark+"','type':'" + ds.Tables[0].Rows[i]["type"].ToString() + "','date':'" + ds.Tables[0].Rows[i]["date"].ToString() + "'," +
                    "'addedby':'" + ds.Tables[0].Rows[i]["addedby"].ToString() + "','emp_name':'" + ds.Tables[0].Rows[i]["emp_name"].ToString() + "','task_id':'" + ds.Tables[0].Rows[i]["task_id"].ToString() + "','task_name':'" + ds.Tables[0].Rows[i]["task_name"].ToString() + "'" +
                    ",'image_path':'" + path + "','filename':'" + ds.Tables[0].Rows[i]["filename"].ToString() + "'},";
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