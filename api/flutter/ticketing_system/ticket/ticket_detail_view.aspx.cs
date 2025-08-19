using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
using System.Activities.Expressions;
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
     string querry, ticket_id, status, priority, from_date, to_date, user_type;
   
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {
        if (Request.Form["ticket_id"] != null)
        {
            ticket_id = Request.Form["ticket_id"];
        }
        if (Request.Form["status"] != null)
        {
            status = Request.Form["status"];
        }
        if (Request.Form["priority"] != null)
        {
            priority = Request.Form["priority"];
        }
        if (Request.Form["from_date"] != null)
        {
            from_date = Request.Form["from_date"];
        }
        if (Request.Form["to_date"] != null)
        {
            to_date = Request.Form["to_date"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }

        // Separate UPDATE Query Execution
        if (!string.IsNullOrEmpty(ticket_id))
        {
            string updateQuery = "";
            if (user_type == "admin")
            {
                updateQuery = "UPDATE tbl_ticket SET VKC_read_status=1 WHERE id='" + ticket_id + "'";
            }
            else if (user_type == "gitadmin")
            {
                updateQuery = "UPDATE tbl_ticket SET GIT_read_status=1 WHERE id='" + ticket_id + "'";
            }
            else if (user_type == "employee" || user_type == "salesadmin")
            {
                updateQuery = "UPDATE tbl_ticket SET user_read_status=1 WHERE id='" + ticket_id + "'";
            }

            if (!string.IsNullOrEmpty(updateQuery))
            {
                cc.joinselect(updateQuery);  // Execute the update separately
            }
        }

        // Construct SELECT Query
        string query1 = @"SELECT t.*,  
       CASE 
           WHEN t.addedtype IN ('gitadmin', 'admin') THEN s.username 
           WHEN t.addedtype = 'salesadmin' THEN sa.username 
           ELSE e.name 
       END AS name,
       e.code,
       e.mobile
FROM tbl_ticket t 
LEFT JOIN tbl_employee e ON t.addedby = e.id AND t.addedtype = 'employee'
LEFT JOIN tbl_subadmin s ON t.addedby = s.id AND t.addedtype IN ('gitadmin', 'admin')
LEFT JOIN tbl_sales_admin_login sa ON t.addedby = sa.id AND t.addedtype = 'salesadmin'
WHERE t.delete_status = 0";

        if (!string.IsNullOrEmpty(status))
        {
            query1 += " AND t.status = '" + status + "'";
        }
        if (!string.IsNullOrEmpty(ticket_id))
        {
            query1 += " AND t.id = '" + ticket_id + "' ";
        }
        if (!string.IsNullOrEmpty(priority))
        {
            query1 += " AND t.priority = '" + priority + "' ";
        }
        //if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        //{
        //    query1 += " AND cast(t.addedon as date) >= '" + from_date + "' AND cast(t.addedon as date) <= '" + to_date + "' ";
        //}

        DataSet ds = cc.joinselect(query1);
       
       
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{\"status\":true,\"Message\":\"Success.\",\"data\":[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                //description
                string description = ds.Tables[0].Rows[i]["description"].ToString();

                description = description.Replace("\\", "\\\\")
                                         .Replace("\"", "\\\"")
                                         .Replace("\r", "\\r")
                                         .Replace("\n", "\\n")
                                         .Replace("\t", "\\t");
                //
                json += "{"
                    + "\"ticket_id\":\"" + ds.Tables[0].Rows[i]["id"].ToString() + "\","
                    + "\"subject\":\"" + ds.Tables[0].Rows[i]["subject"].ToString() + "\","
                                              //+ "\"description\":\"" + ds.Tables[0].Rows[i]["description"].ToString() + "\","
                                              + "\"description\":\"" + description + "\","

                    + "\"priority\":\"" + ds.Tables[0].Rows[i]["priority"].ToString() + "\","
                    + "\"status\":\"" + ds.Tables[0].Rows[i]["status"].ToString() + "\","
                   + "\"user_type\":\"" + ds.Tables[0].Rows[i]["addedtype"].ToString() + "\","

                    + "\"user_id\":\"" + ds.Tables[0].Rows[i]["addedby"].ToString() + "\","
                     + "\"name\":\"" + ds.Tables[0].Rows[i]["name"].ToString() + "\","

                    + "\"GIT_read_status\":\"" + ds.Tables[0].Rows[i]["GIT_read_status"].ToString() + "\","
                    + "\"user_read_status\":\"" + ds.Tables[0].Rows[i]["user_read_status"].ToString() + "\","
                    + "\"VKC_read_status\":\"" + ds.Tables[0].Rows[i]["VKC_read_status"].ToString() + "\","
                    + "\"date\":\"" + ds.Tables[0].Rows[i]["addedon"].ToString() + "\","
                    + "\"flag\":\"" + ds.Tables[0].Rows[i]["flag"].ToString() + "\","
                    + "\"code\":\"" + ds.Tables[0].Rows[i]["code"].ToString() + "\","
                    + "\"mobile\":\"" + ds.Tables[0].Rows[i]["mobile"].ToString() + "\",";
                    

                // Attachments array
                json += "\"attachments\":[";

                string query3 = @"
                SELECT DISTINCT id, ticket_comment_id, attachments, type 
                FROM tbl_ticket_attachments 
                WHERE delete_status=0 
                AND ticket_comment_id = '" + ds.Tables[0].Rows[i]["id"].ToString() + "'  AND LOWER(type) = 'ticket'";
    
            DataSet dss1 = cc.joinselect(query3);
                List<string> attachmentList = new List<string>();

                foreach (DataRow attachment in dss1.Tables[0].Rows)
                {
                    string imagePath = attachment["attachments"].ToString();
                    string path = !string.IsNullOrEmpty(imagePath)
                        ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/ticket_attachment/ticket/" + attachment["ticket_comment_id"] + "/" + imagePath
                        : "";

                    attachmentList.Add("{"
                        + "\"id\":\"" + attachment["id"].ToString() + "\","
                        + "\"ticket_comment_id\":\"" + attachment["ticket_comment_id"].ToString() + "\","
                        + "\"type\":\"" + attachment["type"].ToString() + "\","
                        + "\"attachments\":\"" + imagePath + "\","
                        + "\"image_path\":\"" + path + "\""
                        + "}");
                }
                json += string.Join(",", attachmentList);
                json += "],";

                // Comments array
                json += "\"comments\":[";

                string commentQuery = @"
SELECT c.*, 
       CASE 
           WHEN c.added_type IN ('gitadmin', 'admin') THEN s.username 
           WHEN c.added_type = 'salesadmin' THEN sa.username 

           ELSE e.name 
       END AS name 
FROM tbl_comments c 
LEFT JOIN tbl_employee e ON c.added_by = e.id AND c.added_type NOT IN ('gitadmin', 'admin')
LEFT JOIN tbl_subadmin s ON c.added_by = s.id AND c.added_type IN ('gitadmin', 'admin')
LEFT JOIN tbl_sales_admin_login sa ON c.added_by = sa.id AND c.added_type = 'salesadmin'
WHERE c.delete_status = 0 
AND c.ticket_id = '" + ds.Tables[0].Rows[i]["id"].ToString() + "'";

                DataSet dss2 = cc.joinselect(commentQuery);
              
                List<string> commentsList = new List<string>();
              
                foreach (DataRow comment in dss2.Tables[0].Rows)
                {
                    //description
                    string dscpn = comment["description"].ToString();

                    dscpn = dscpn.Replace("\\", "\\\\")
                                             .Replace("\"", "\\\"")
                                             .Replace("\r", "\\r")
                                             .Replace("\n", "\\n")
                                             .Replace("\t", "\\t");
                    //


                    string commentAttachmentQuery = @"
                    SELECT DISTINCT id as attachment_id, ticket_comment_id, attachments, type 
                    FROM tbl_ticket_attachments 
                    WHERE delete_status = 0 
                    AND ticket_comment_id = '" + comment["id"].ToString() + "'  AND LOWER(type) = 'comment'";
    
                DataSet dss4 = cc.joinselect(commentAttachmentQuery);

                    string imgPath = "";
                    if (dss4.Tables[0].Rows.Count > 0)
                    {
                        string imgName = dss4.Tables[0].Rows[0]["attachments"].ToString();
                        imgPath = !string.IsNullOrEmpty(imgName)
                            ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/ticket_attachment/comment/" + dss4.Tables[0].Rows[0]["ticket_comment_id"].ToString() + "/" + imgName
                            : "";
                    }

                    commentsList.Add("{"
                        + "\"id\":\"" + comment["id"].ToString().Trim() + "\","
                        + "\"added_by\":\"" + comment["added_by"].ToString().Trim() + "\","
                        + "\"name\":\"" + comment["name"].ToString().Trim() + "\","
                        + "\"added_type\":\"" + comment["added_type"].ToString().Trim() + "\","
                        + "\"date\":\"" + comment["added_on"].ToString().Trim() + "\","
                                                  //+ "\"description\":\"" + comment["description"].ToString().Trim() + "\","
                        + "\"description\":\"" + dscpn + "\","

                        + "\"img_path\":\"" + imgPath + "\","
                        + "\"status\":\"" + comment["status"].ToString().Trim() + "\""
                        + "}");
                }
                json += string.Join(",", commentsList);
                json += "]";

                json += "},";
            }

            json = json.TrimEnd(',');
            json += "]}";

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            json = "{\"status\":false,\"Message\":\"No data found!\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}