using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    string taskgroup_id = "";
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

    //public void getdata()
    //{     

    //    string querry1 = @"select * from tbl_taskgroup where delete_status=0";
    //           querry1+= "order by id";
    //        DataSet ds = cc.joinselect(querry1);
    //        if (ds.Tables[0].Rows.Count > 0)
    //        {
    //        json = "{'status':true,'Message' :'Success.','data':[";
    //        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
    //        {
    //            json += "{'name':'" + ds.Tables[0].Rows[i]["name"].ToString() + "','id':'" + ds.Tables[0].Rows[i]["id"].ToString() +"','color':'" + ds.Tables[0].Rows[i]["color"].ToString() + "','added_on':'" + ds.Tables[0].Rows[i]["added_on"].ToString() + "','sort_no':'" + ds.Tables[0].Rows[i]["sort_no"].ToString() + "'},";
    //        }
    //        json = json.TrimEnd(',');
    //        json += "]}";

    //            json = json.Replace("'", "\"");
    //            Response.ContentType = "application/json";
    //            Response.Write(json);
    //            Response.End();
    //            ds.Dispose();   
    //        }
    //        else
    //            json = "{'status':false,'Message' :'No data found!'}";

    //    ds.Dispose();

    //    json = json.Replace("'", "\"");

    //    Response.ContentType = "application/json";

    //    Response.Write(json);

    //    Response.End();
    //}
//taskgroupview
    public void getdata()
    {
        if (Request.Form["taskgroup_id"] != null)
        {
            taskgroup_id = Request.Form["taskgroup_id"];
        }

        string query1 = @"SELECT * FROM tbl_taskgroup WHERE delete_status = 0";
        if (!string.IsNullOrEmpty(taskgroup_id))
        {
            query1 += " AND id = '" + taskgroup_id + "' ";
        }
        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'name': '" + ds.Tables[0].Rows[i]["name"].ToString() + "',";
                json += "'id': '" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                json += "'color': '" + ds.Tables[0].Rows[i]["color"].ToString() + "',";
                json += "'added_by': '" + ds.Tables[0].Rows[i]["added_by"].ToString() + "',";

                json += "'added_on': '" + ds.Tables[0].Rows[i]["added_on"].ToString() + "',";
                json += "'sort_no': '" + ds.Tables[0].Rows[i]["sort_no"].ToString() + "',";
                json += "'members': [";

                string query2 = @"SELECT m.emp_id,e.name, m.id, m.taskgroup_id 
                              FROM tbl_taskgroup_member m
                              INNER JOIN tbl_taskgroup t ON m.taskgroup_id = t.id
                              LEFT JOIN tbl_employee e ON m.emp_id = e.id

                              WHERE m.delete_status = 0 AND t.delete_status = 0 
                              AND m.taskgroup_id = '" + ds.Tables[0].Rows[i]["id"].ToString() + "'";

                if (!string.IsNullOrEmpty(taskgroup_id))
                {
                    query2 += " AND t.id = '" + taskgroup_id + "' ";
                }

                DataSet dss = cc.joinselect(query2);

                if (dss.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < dss.Tables[0].Rows.Count; j++)
                    {
                        json += "{'emp_id': '" + dss.Tables[0].Rows[j]["emp_id"].ToString() + "',";
                        json += "'employee': '" + dss.Tables[0].Rows[j]["name"].ToString() + "',";

                        json += "'id': '" + dss.Tables[0].Rows[j]["id"].ToString() + "',";
                        json += "'taskgroup_id': '" + dss.Tables[0].Rows[j]["taskgroup_id"].ToString() + "'},";
                    }
                    json = json.TrimEnd(','); 
                }

                json += "]"; 
                json += "},"; 
                dss.Dispose();
            }

            json = json.TrimEnd(','); // Remove last comma in data array
            json += "]}"; // Close data array and JSON response

            ds.Dispose();
            json = json.Replace("'", "\""); // Replace single quotes with double quotes for JSON format
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            ds.Dispose();
            json = "{'status': false, 'Message': 'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}