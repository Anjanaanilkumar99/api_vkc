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
     string querry,id, status, ticket_id,user_id, user_type;
   
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {
        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }
        if (Request.Form["status"] != null)
        {
            status = Request.Form["status"];
        }
        if (Request.Form["ticket_id"] != null)
        {
            ticket_id = Request.Form["ticket_id"];
        }
        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }

        string querry1 = @"SELECT c.*, e.code,e.mobile,
       CASE 
           WHEN c.added_type IN ('gitadmin', 'admin') THEN s.username 
           WHEN c.added_type = 'salesadmin' THEN sa.username 

           ELSE e.name 
       END AS name 
FROM tbl_comments c 
LEFT JOIN tbl_employee e ON c.added_by = e.id AND c.added_type IN ('employee')
LEFT JOIN tbl_subadmin s ON c.added_by = s.id AND c.added_type IN ('gitadmin', 'admin')
LEFT JOIN tbl_sales_admin_login sa ON c.added_by = sa.id AND c.added_type = 'salesadmin'

WHERE c.delete_status = 0";
        if (!string.IsNullOrEmpty(status))
        {
            querry1 += " AND status = '" + status + "'";
        }

        if (!string.IsNullOrEmpty(id))
        {
            querry1 += " AND id = '" + id + "' ";
        }

        if (!string.IsNullOrEmpty(ticket_id))
        {
            querry1 += " AND ticket_id = '" + ticket_id + "' ";
        }
        if (!string.IsNullOrEmpty(user_id))
        {
            querry1 += " AND added_by = '" + user_id + "' ";
        }
        if (!string.IsNullOrEmpty(user_type))
        {
            querry1 += " AND added_type = '" + user_type + "' ";
        }
        querry1 += " ORDER BY id DESC";

        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string dscpn = ds.Tables[0].Rows[i]["description"].ToString();

                dscpn = dscpn.Replace("\\", "\\\\")
                                         .Replace("\"", "\\\"")
                                         .Replace("\r", "\\r")
                                         .Replace("\n", "\\n")
                                         .Replace("\t", "\\t");

                json += "{'id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "','ticket_id':'" + ds.Tables[0].Rows[i]["ticket_id"].ToString() + "'," +
                    "'added_by':'" + ds.Tables[0].Rows[i]["added_by"].ToString() + "','name':'" + ds.Tables[0].Rows[i]["name"].ToString() + "','added_type':'" + ds.Tables[0].Rows[i]["added_type"].ToString() + "','description':'" + dscpn + "'," +
                    "'status':'" + ds.Tables[0].Rows[i]["status"].ToString() + "','date':'" + ds.Tables[0].Rows[i]["added_on"].ToString() + "','code':'" + ds.Tables[0].Rows[i]["code"].ToString() + "','mobile':'" + ds.Tables[0].Rows[i]["mobile"].ToString() + "',";

                json += "\"attachments\":[";

                // Attachments subarray
                string query3 = @"
                SELECT DISTINCT tm.id, tm.ticket_comment_id, tm.attachments,tm.type 
                FROM tbl_ticket_attachments tm
                WHERE tm.ticket_comment_id = '" + ds.Tables[0].Rows[i]["id"].ToString() + "' AND LOWER(tm.type) = 'comment'";
                DataSet dss1 = cc.joinselect(query3);

                if (dss1.Tables[0].Rows.Count > 0)
                {
                    var attachmentList = new List<string>();
                    foreach (DataRow attachment in dss1.Tables[0].Rows)
                    {
                        string c_id= attachment["id"].ToString();
                        string attachId = attachment["ticket_comment_id"].ToString();

                        string type = attachment["type"].ToString();
                        string imagePath = attachment["attachments"].ToString();
                        string path = imagePath != "" ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/ticket_attachment/" + type + "/"+attachId+"/" + imagePath : "";

                        attachmentList.Add("{" +
                            "\"id\":\"" + c_id + "\"," +
                            "\"ticket_comment_id\":\"" + attachment["ticket_comment_id"].ToString() + "\"," +
                            "\"attachments\":\"" + imagePath + "\"," +
                            "\"image_path\":\"" + path + "\"" +
                        "}");
                    }
                    json += string.Join(",", attachmentList);
                }
                json += "]},";  // Closing attachments array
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
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}