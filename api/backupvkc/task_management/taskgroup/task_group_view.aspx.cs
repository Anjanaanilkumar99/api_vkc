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
     string querry,emp_id, status;
   
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {
        if (Request.Form["emp_id"] != null)
        {
            emp_id = Request.Form["emp_id"];
        }
        if (Request.Form["status"] != null)
        {
            status = Request.Form["status"];
        }

        string querry1 = @"SELECT 
    COUNT(DISTINCT tgm.emp_id) AS emp_count,  
    tg.id,
    tg.name,
    tg.status,
    tg.color,
    COUNT(DISTINCT t.id) AS task_count, 
    COUNT(CASE WHEN t.status = 'pending' THEN 1 END) AS pending_task_count, 
    COUNT(CASE WHEN t.status = 'completed' THEN 1 END) AS completed_task_count 
FROM 
    tbl_taskgroup tg
LEFT JOIN 
    tbl_taskgroup_member tgm ON tgm.taskgroup_id = tg.id
LEFT JOIN 
    tbl_board b ON b.taskgroup_id = tg.id
LEFT JOIN 
    tbl_task t ON t.board_id = b.id
WHERE 
    tgm.taskgroup_id IN (
        SELECT tgm.taskgroup_id
        FROM tbl_taskgroup tg
        LEFT JOIN tbl_taskgroup_member tgm ON tgm.taskgroup_id = tg.id
        WHERE tgm.emp_id = '"+emp_id+ @"'  
    )";
             //tgm.emp_id = '" + emp_id + "'";

        //if (!string.IsNullOrEmpty(emp_id))
        //{
        //    querry1 += " AND tgm.emp_id = '" + emp_id + "' ";
        //}


        //Response.Write(querry1);
        //return;
        if (!string.IsNullOrEmpty(status) && !string.IsNullOrEmpty(status.ToLower()))
        {
            querry1 += " AND tg.status = '" + status + "'";
        }

        querry1 += @"GROUP BY tg.id, tg.name, tg.status, tg.color";

        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'taskgroup_id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "','project_name':'" + ds.Tables[0].Rows[i]["name"].ToString() + "','status':'" + ds.Tables[0].Rows[i]["status"].ToString() + "'," +
                    "'task_count':'" + ds.Tables[0].Rows[i]["task_count"].ToString() + "','color':'" + ds.Tables[0].Rows[i]["color"].ToString() + "','members_count':'" + ds.Tables[0].Rows[i]["emp_count"].ToString() + "'," +
                    "'pending_task_count':'" + ds.Tables[0].Rows[i]["pending_task_count"].ToString() + "','completed_task_count':'" + ds.Tables[0].Rows[i]["completed_task_count"].ToString() + "'},";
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