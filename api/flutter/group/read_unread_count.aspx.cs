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
    string group_id = "", notification_id="";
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
        if (Request.Form["group_id"] != null)
        {
            group_id = Request.Form["group_id"];
        }

        if (Request.Form["notification_id"] != null)
        {
            notification_id = Request.Form["notification_id"];
        }

        string query1 = @"SELECT 
    SUM(CASE WHEN rs.notification_id IS NOT NULL THEN 1 ELSE 0 END) AS read_count,
    SUM(CASE WHEN rs.notification_id IS NULL THEN 1 ELSE 0 END) AS unread_count
FROM 
    tbl_flutter_notification n
LEFT JOIN 
    tbl_notification_read_status rs 
    ON n.id = rs.notification_id
LEFT JOIN 
    tbl_group g 
    ON n.reference_id = g.id
WHERE 
    n.type = 'group'";
        if (!string.IsNullOrEmpty(group_id))
        {
            query1 += " AND g.id = '" + group_id + "' ";
        }

        if (!string.IsNullOrEmpty(notification_id))
        {
            query1 += " AND n.id = '" + notification_id + "' ";
        }
        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'read_count': '" + ds.Tables[0].Rows[i]["read_count"].ToString() + "',";
              
                json += "'unread_count': '" + ds.Tables[0].Rows[i]["unread_count"].ToString() + "'},";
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
            json = "{'status': false, 'Message': 'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}