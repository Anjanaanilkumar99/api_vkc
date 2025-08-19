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
    string group_id = "";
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

        string query1 = @"SELECT 
    g.*, 
    (
        SELECT COUNT(*) 
        FROM tbl_group_detail gd 
        WHERE gd.group_id = g.id
    ) AS members_count
FROM tbl_group g 
WHERE g.delete_status = 0";
        if (!string.IsNullOrEmpty(group_id))
        {
            query1 += " AND g.id = '" + group_id + "' ";
        }

        query1 += " ORDER BY g.id DESC";    
        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'name': '" + ds.Tables[0].Rows[i]["name"].ToString() + "',";
                json += "'id': '" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                json += "'remark': '" + ds.Tables[0].Rows[i]["remark"].ToString() + "',";
                json += "'reference_no': '" + ds.Tables[0].Rows[i]["reference_no"].ToString() + "',";
                json += "'topic': '" + ds.Tables[0].Rows[i]["topic"].ToString() + "',";
                json += "'group_type': '" + ds.Tables[0].Rows[i]["group_type"].ToString() + "',";
                json += "'members_count': '" + ds.Tables[0].Rows[i]["members_count"].ToString() + "',";

                json += "'created_date': '" + ds.Tables[0].Rows[i]["created_date"].ToString() + "'},";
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