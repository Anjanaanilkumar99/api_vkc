using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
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
     string querry,id, status, priority, from_date, to_date, keyword, flag, user_id,user_type;
   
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

        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }
        if (Request.Form["flag"] != null)
        {
            flag = Request.Form["flag"];
        }

        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }


        string querry1 = @"SELECT t.*,  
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
            querry1 += " AND t.status = '" + status + "'";
        }

        if (!string.IsNullOrEmpty(priority))
        {
            querry1 += " AND t.priority = '" + priority + "'";
        }

        if (!string.IsNullOrEmpty(id))
        {
            querry1 += " AND t.id = '" + id + "' ";
        }

        if (!string.IsNullOrEmpty(priority))
        {
            querry1 += " AND t.priority = '" + priority + "' ";
        }
        if (!string.IsNullOrEmpty(user_id) && user_type != "admin" && flag!="git")
        {
            querry1 += " AND t.addedby = '" + user_id + "' ";
        }
        if (!string.IsNullOrEmpty(user_type) && user_type != "admin" && flag != "git")
        {
            querry1 += " AND t.addedtype = '" + user_type + "' ";
        }


        //if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        //{
        //    querry1 += " AND cast(t.addedon as date)   >= '" + from_date + "' AND cast(t.addedon as date)  <= '" + to_date + "' ";
        //}

        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        {
            // Ensure the from_date and to_date are in a valid SQL-compatible format (yyyy-MM-dd)
            DateTime fromDate, toDate;

            if (DateTime.TryParse(from_date, out fromDate) && DateTime.TryParse(to_date, out toDate))
            {
                string formattedFromDate = fromDate.ToString("yyyy-MM-dd");
                string formattedToDate = toDate.ToString("yyyy-MM-dd");

                // Use the formatted date in the query string
                querry1 += " AND cast(t.addedon as date) >= '" + formattedFromDate + "' AND cast(t.addedon as date) <= '" + formattedToDate + "' ";
            }
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            querry1 += " AND (t.subject LIKE '%" + keyword + "%'  OR t.description LIKE '%" + keyword + "%')";
        }
        if (!string.IsNullOrEmpty(flag))
        {
            querry1 += " AND t.flag = '" + flag + "' ";
        }


        //querry1 += "ORDER BY VKC_read_status,GIT_read_status,user_read_status,id DESC";
        querry1 += "ORDER BY id DESC";



        DataSet ds = cc.joinselect(querry1);
      
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string description = ds.Tables[0].Rows[i]["description"].ToString();

                description = description.Replace("\\", "\\\\")  
                                         .Replace("\"", "\\\"")  
                                         .Replace("\r", "\\r")   
                                         .Replace("\n", "\\n")  
                                         .Replace("\t", "\\t"); 
                json += "{\"ticket_id\":\"" + ds.Tables[0].Rows[i]["id"].ToString() + "\","
                   + "\"subject\":\"" + ds.Tables[0].Rows[i]["subject"].ToString() + "\","
                          //+ "\"description\":\"" + ds.Tables[0].Rows[i]["description"].ToString() + "\","
                          + "\"description\":\"" + description + "\","
                                  + "\"priority\":\"" + ds.Tables[0].Rows[i]["priority"].ToString() + "\","
                   + "\"status\":\"" + ds.Tables[0].Rows[i]["status"].ToString() + "\","
                   + "\"GIT_read_status\":\"" + ds.Tables[0].Rows[i]["GIT_read_status"].ToString() + "\","
                   + "\"user_read_status\":\"" + ds.Tables[0].Rows[i]["user_read_status"].ToString() + "\","
                   + "\"VKC_read_status\":\"" + ds.Tables[0].Rows[i]["VKC_read_status"].ToString() + "\","
                   + "\"date\":\"" + ds.Tables[0].Rows[i]["addedon"].ToString() + "\","
                  + "\"addedby\":\"" + ds.Tables[0].Rows[i]["addedby"].ToString() + "\","
                   + "\"addedtype\":\"" + ds.Tables[0].Rows[i]["addedtype"].ToString() + "\","

                    + "\"name\":\"" + ds.Tables[0].Rows[i]["name"].ToString() + "\","

                   + "\"flag\":\"" + ds.Tables[0].Rows[i]["flag"].ToString() + "\","
                   + "\"code\":\"" + ds.Tables[0].Rows[i]["code"].ToString() + "\","
                   + "\"mobile\":\"" + ds.Tables[0].Rows[i]["mobile"].ToString() + "\",";

                json += "\"attachments\":[";

                // Attachments subarray
                string query3 = @"
              SELECT DISTINCT t.id, t.ticket_comment_id, t.attachments, t.type
            FROM tbl_ticket_attachments t
            WHERE t.delete_status=0 and t.ticket_comment_id = '" + ds.Tables[0].Rows[i]["id"].ToString() + "' AND LOWER(t.type) = 'ticket'";
                DataSet dss1 = cc.joinselect(query3);

                if (dss1.Tables[0].Rows.Count > 0)
                {
                    var attachmentList = new List<string>();
                    foreach (DataRow attachment in dss1.Tables[0].Rows)
                    {
                        string attachId = attachment["ticket_comment_id"].ToString();
                        string a_id = attachment["id"].ToString();

                        string type = attachment["type"].ToString();
                        string imagePath = attachment["attachments"].ToString();
                        string path = imagePath != "" ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/ticket_attachment/" + type + "/"+attachId+"/" + imagePath : "";

                        attachmentList.Add("{" +
                            "\"id\":\"" + a_id + "\"," +
                            "\"ticket_comment_id\":\"" + attachment["ticket_comment_id"].ToString() + "\"," +
                            "\"type\":\"" + type + "\"," +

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