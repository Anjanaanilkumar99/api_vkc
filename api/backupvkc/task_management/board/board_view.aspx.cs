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
    string taskgroup_id = "", emp_id="";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }


    public void getdata()
    {


        if (Request.Form["taskgroup_id"] != null)
        {
            taskgroup_id = Request.Form["taskgroup_id"];
        }

        if (Request.Form["emp_id"] != null)
        {
            emp_id = Request.Form["emp_id"];
        }

        string query1 = @"select * from tbl_board where delete_status=0";

        if (!string.IsNullOrEmpty(taskgroup_id))
        {
            query1 += " AND taskgroup_id = '" + taskgroup_id + "' ";
        }


        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {

            json = "{'status':true,'Message':'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {


                json += "{'id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "','name':'" + ds.Tables[0].Rows[i]["name"].ToString() + "','taskgroup_id':'" + ds.Tables[0].Rows[i]["taskgroup_id"].ToString().Replace("\"", "") + "','added_on':'" + ds.Tables[0].Rows[i]["added_on"].ToString() + "',";

                json += "'tasks':[";

                string query2 = @"SELECT 
    t.id,
    t.name,
    t.board_id,
    t.description,
    t.start_date,
    t.due_date,
    t.status,
    (SELECT COUNT(emp_id) FROM tbl_task_member WHERE task_id = t.id) AS member_count,
    (SELECT COUNT(id) FROM tbl_task_attachments WHERE task_id = t.id) AS attachment_count
FROM 
    tbl_task t
LEFT JOIN 
    tbl_task_member tm ON tm.task_id = t.id
LEFT JOIN 
    tbl_board b ON b.id = t.board_id


WHERE t.board_id='" + ds.Tables[0].Rows[i]["id"].ToString() + "' and t.delete_status=0";

                if (!string.IsNullOrEmpty(emp_id))
                {
                    query2 += " AND tm.emp_id = '" + emp_id + "' ";
                }
               
                query2 += @"GROUP BY 
    t.id, t.name, t.board_id, t.description, t.start_date, t.due_date, t.status";
                DataSet dss = cc.joinselect(query2);
               
                if (dss.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < dss.Tables[0].Rows.Count; j++)
                    {
                        json += "{'name':'" + dss.Tables[0].Rows[j]["name"].ToString() + "','id':'" + dss.Tables[0].Rows[j]["id"].ToString() + "','description':'" + dss.Tables[0].Rows[j]["description"].ToString() + "','start_date':'" + dss.Tables[0].Rows[j]["start_date"].ToString() + "','due_date':'" + dss.Tables[0].Rows[j]["due_date"].ToString() + "','status':'" + dss.Tables[0].Rows[j]["status"].ToString() + "','member_count':'" + dss.Tables[0].Rows[j]["member_count"].ToString() + "','attachment_count':'" + dss.Tables[0].Rows[j]["attachment_count"].ToString() + "'},";
                        //json += "{'id':'" + dss.Tables[0].Rows[j]["id"].ToString() + "'},";

                    }
                    json = json.TrimEnd(',');
                }
                json += "]";
                dss.Dispose();
                json += "},";
            }
            json = json.TrimEnd(',');
            json += "]}";
            ds.Dispose();
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            ds.Dispose();
            json = "{'status':false,'Message':'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }
}