using DocumentFormat.OpenXml.Drawing.Charts;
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
    string group_id = "",id="", keyword="";
    int totalRecords = 0, totalPages = 0, index=0,size=0;

    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }

    public void getdata()
    {
       

        if (!string.IsNullOrEmpty(Request.Form["index"]))
        {
            int.TryParse(Request.Form["index"], out index);
        }

        if (!string.IsNullOrEmpty(Request.Form["size"]))
        {
            int.TryParse(Request.Form["size"], out size);
        }

        if (Request.Form["group_id"] != null)
        {
            group_id = Request.Form["group_id"];
        }
        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }

        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }

        string query1 = @"SELECT 
    g.*,
    CASE 
        WHEN g.user_type = 'dealer' THEN d.name
        WHEN g.user_type = 'subdealer' THEN s.name
        ELSE NULL
    END AS name
   
FROM tbl_group_detail g
LEFT JOIN tbl_dealers d ON g.user_id = d.id AND g.user_type = 'dealer'
LEFT JOIN tbl_subdealers s ON g.user_id = s.id AND g.user_type = 'subdealer' where (1=1)";
        if (!string.IsNullOrEmpty(group_id))
        {
            query1 += " AND group_id = '" + group_id + "' ";
        }

        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND id = '" + id + "' ";
        }
        if (!string.IsNullOrEmpty(keyword))
        {
            query1 += @" AND (
        (g.user_type = 'dealer' AND d.name LIKE '%" + keyword + @"%') 
        OR 
        (g.user_type = 'subdealer' AND s.name LIKE '%" + keyword + @"%') 
        OR 
        (user_code LIKE '%" + keyword + @"%')
    )";
        }


        // Get total count
        string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + query1 + ") AS TotalRecords";
        DataSet countDs = cc.joinselect(countQuery);

        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            totalRecords = int.Parse(countDs.Tables[0].Rows[0]["TotalCount"].ToString());
        }

        totalPages = (size > 0) ? (int)Math.Ceiling((double)totalRecords / size) : 0;

        // Apply pagination only if index and size are provided
        if (size > 0)
        {
            query1 += " ORDER BY id desc OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        }
        else
        {
            query1 += " ORDER BY id desc";
        }

        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'page': " + index + ", 'total_count': " + totalRecords + ", 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'user_id': '" + ds.Tables[0].Rows[i]["user_id"].ToString() + "',";
                json += "'id': '" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                json += "'name': '" + ds.Tables[0].Rows[i]["name"].ToString() + "',";
                json += "'user_type': '" + ds.Tables[0].Rows[i]["user_type"].ToString() + "',";
                json += "'group_id': '" + ds.Tables[0].Rows[i]["group_id"].ToString() + "',";
                json += "'user_code': '" + ds.Tables[0].Rows[i]["user_code"].ToString() + "'},";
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