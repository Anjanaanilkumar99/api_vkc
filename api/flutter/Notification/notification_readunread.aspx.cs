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
    string querry, type="", user_id="",user_type="",state="",district="",country="",id="";

    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {
        // Assign values from Request.Form to local variables
        type = Request.Form["type"] ?? "";
        user_id = Request.Form["user_id"] ?? "";
        user_type = Request.Form["user_type"] ?? "";
        state = Request.Form["state"] ?? "";
        district = Request.Form["district"] ?? "";
        id = Request.Form["id"] ?? "";
        country = Request.Form["country"] ?? "";

        string query = "";

        if (string.IsNullOrEmpty(type))
        {
            // Get ALL data
            query = @"SELECT 
                    fn.id, 
                    fn.date,
                    fn.title, 
                    fn.description, 
                    fn.created_by, 
                    fn.user_id, 
                    fn.notification_type, 
                    e.name, 
                    e.state, 
                    e.district,
                    fn.image,
                    fn.attachment1,
                    fn.attachment2,
                    fn.attachment3,
                    fn.video1,
                    fn.video2,
                    fn.video3
                  FROM tbl_flutter_notification fn
                  LEFT JOIN tbl_employee e ON fn.user_id = e.id
                  WHERE 1=1"; // always true to append filters

            if (!string.IsNullOrEmpty(id))
            {
                query += " AND fn.id = '" + id + "' ";
            }
            if (!string.IsNullOrEmpty(user_type))
            {
                query += " AND fn.user_type = '" + user_type + "' ";
            }
            if (!string.IsNullOrEmpty(user_id))
            {
                query += " AND fn.user_id = '" + user_id + "' ";
            }
            if (!string.IsNullOrEmpty(state))
            {
                string[] states = state.Split(',');
                query += " AND (";
                for (int i = 0; i < states.Length; i++)
                {
                    if (i > 0) query += " OR ";
                    query += "fn.statewise LIKE '%" + states[i].Trim() + "%'";
                }
                query += " OR fn.statewise = 'all' OR fn.statewise IS NULL)";
            }
            if (!string.IsNullOrEmpty(country))
            {
                string[] countries = country.Split(',');
                query += " AND (";
                for (int i = 0; i < countries.Length; i++)
                {
                    if (i > 0) query += " OR ";
                    query += "fn.countrywise LIKE '%" + countries[i].Trim() + "%'";
                }
                query += ")";
            }

            query += " ORDER BY fn.id DESC";
        }
        else if (type == "unread")
        {
            // Unread notifications
            query = @"SELECT 
                    fn.id, 
                    fn.date,
                    fn.title, 
                    fn.description, 
                    fn.created_by, 
                    fn.user_id, 
                    fn.notification_type, 
                    e.name, 
                    e.state, 
                    e.district,
                    fn.image,
                    fn.attachment1,
                    fn.attachment2,
                    fn.attachment3,
                    fn.video1,
                    fn.video2,
                    fn.video3
                  FROM tbl_flutter_notification fn
                  LEFT JOIN tbl_employee e 
                    ON fn.user_id = e.id 
                  LEFT JOIN tbl_notification_read_status nrs 
                    ON fn.id = nrs.notification_id 
                    AND nrs.user_id = '" + user_id + @"' 
                    AND nrs.user_type = '" + user_type + @"'
                  WHERE 
                    (
                        (fn.notification_type = 'topic' AND fn.user_type = '" + user_type + @"' AND nrs.notification_id IS NULL)
                        OR 
                        (fn.notification_type = 'fcm' AND 
                         (fn.user_type = '" + user_type + @"' OR fn.user_type IS NULL) AND 
                         (fn.user_id = '" + user_id + @"' OR fn.user_id IS NULL) 
                         AND nrs.notification_id IS NULL)
                    )";

            if (!string.IsNullOrEmpty(id))
            {
                query += " AND fn.id = '" + id + "' ";
            }
            if (!string.IsNullOrEmpty(state))
            {
                string[] states = state.Split(',');
                query += " AND (";
                for (int i = 0; i < states.Length; i++)
                {
                    if (i > 0) query += " OR ";
                    query += "fn.statewise LIKE '%" + states[i].Trim() + "%'";
                }
                query += " OR fn.statewise = 'all' OR fn.statewise IS NULL)";
            }
            if (!string.IsNullOrEmpty(country))
            {
                string[] countries = country.Split(',');
                query += " AND (";
                for (int i = 0; i < countries.Length; i++)
                {
                    if (i > 0) query += " OR ";
                    query += "fn.countrywise LIKE '%" + countries[i].Trim() + "%'";
                }
                query += ")";
            }

            query += " ORDER BY fn.id DESC";
        }
        else if (type == "read")
        {
            // Read notifications
            query = @"SELECT n.date, n.user_id,n.notification_id,n.read_status,fn.title,fn.date, fn.description,fn.image,fn.attachment1,
                         fn.attachment2,
                         fn.attachment3,
                         fn.video1,
                         fn.video2,
                         fn.video3
                  FROM tbl_notification_read_status n
                  LEFT JOIN tbl_flutter_notification fn on n.notification_id=fn.id
                  WHERE read_status = 1";

            if (!string.IsNullOrEmpty(user_id))
            {
                query += " AND n.user_id = '" + user_id + "' ";
            }
            if (!string.IsNullOrEmpty(user_type))
            {
                query += " AND n.user_type = '" + user_type + "' ";
            }
            if (!string.IsNullOrEmpty(id))
            {
                query += " AND n.notification_id = '" + id + "' ";
            }

            query += " ORDER BY fn.id DESC";
        }

        // Execute the query and fetch data
        DataSet ds = cc.joinselect(query);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["image"].ToString() ?? "";
                string path = imagePath != "" ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + imagePath : "";

                string attPath = ds.Tables[0].Rows[i]["attachment1"].ToString() ?? "";
                string at1path = attPath != "" ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + attPath : "";

                string att2Path = ds.Tables[0].Rows[i]["attachment2"].ToString() ?? "";
                string at2path = att2Path != "" ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + att2Path : "";

                string att3Path = ds.Tables[0].Rows[i]["attachment3"].ToString() ?? "";
                string at3path = att3Path != "" ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + att3Path : "";

                json += "{";
                if (string.IsNullOrEmpty(type) || type == "unread")
                {
                    json += "'notification_id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                    json += "'date':'" + ds.Tables[0].Rows[i]["date"].ToString() + "',";
                    json += "'title':'" + ds.Tables[0].Rows[i]["title"].ToString().Replace("\"", "").Replace("'", "`").Replace("\r", " ").Replace("\n", "<br/>").Replace("\t", " ").TrimEnd() + "',";
                    json += "'description':'" + ds.Tables[0].Rows[i]["description"].ToString().Replace("\"", "").Replace("'", "`").Replace("\r", " ").Replace("\n", "<br/>").Replace("\t", " ").TrimEnd() + "',";
                    json += "'notification_type':'" + ds.Tables[0].Rows[i]["notification_type"].ToString() + "',";
                    json += "'image_name':'" + ds.Tables[0].Rows[i]["image"].ToString() + "',";
                    json += "'image':'" + path + "',";
                    json += "'attachment1_name':'" + ds.Tables[0].Rows[i]["attachment1"].ToString() + "',";
                    json += "'attachment1':'" + at1path + "',";
                    json += "'attachment2_name':'" + ds.Tables[0].Rows[i]["attachment2"].ToString() + "',";
                    json += "'attachment2':'" + at2path + "',";
                    json += "'attachment3_name':'" + ds.Tables[0].Rows[i]["attachment3"].ToString() + "',";
                    json += "'attachment3':'" + at3path + "',";
                    json += "'video1':'" + ds.Tables[0].Rows[i]["video1"].ToString() + "',";
                    json += "'video2':'" + ds.Tables[0].Rows[i]["video2"].ToString() + "',";
                    json += "'video3':'" + ds.Tables[0].Rows[i]["video3"].ToString() + "',";
                    json += "'created_by':'" + ds.Tables[0].Rows[i]["created_by"].ToString() + "'";
                }
                else if (type == "read")
                {
                    json += "'date':'" + ds.Tables[0].Rows[i]["date"].ToString() + "',";
                    json += "'user_id':'" + ds.Tables[0].Rows[i]["user_id"].ToString() + "',";
                    json += "'notification_id':'" + ds.Tables[0].Rows[i]["notification_id"].ToString() + "',";
                    json += "'title':'" + ds.Tables[0].Rows[i]["title"].ToString().Replace("\"", "").Replace("'", "`").Replace("\r", " ").Replace("\n", "<br/>").Replace("\t", " ").TrimEnd() + "',";
                    json += "'description':'" + ds.Tables[0].Rows[i]["description"].ToString().Replace("\"", "").Replace("'", "`").Replace("\r", " ").Replace("\n", "<br/>").Replace("\t", " ").TrimEnd() + "',";
                    json += "'image_name':'" + ds.Tables[0].Rows[i]["image"].ToString() + "',";
                    json += "'image':'" + path + "',";
                    json += "'attachment1_name':'" + ds.Tables[0].Rows[i]["attachment1"].ToString() + "',";
                    json += "'attachment1':'" + at1path + "',";
                    json += "'attachment2_name':'" + ds.Tables[0].Rows[i]["attachment2"].ToString() + "',";
                    json += "'attachment2':'" + at2path + "',";
                    json += "'attachment3_name':'" + ds.Tables[0].Rows[i]["attachment3"].ToString() + "',";
                    json += "'attachment3':'" + at3path + "',";
                    json += "'video1':'" + ds.Tables[0].Rows[i]["video1"].ToString() + "',";
                    json += "'video2':'" + ds.Tables[0].Rows[i]["video2"].ToString() + "',";
                    json += "'video3':'" + ds.Tables[0].Rows[i]["video3"].ToString() + "',";
                    json += "'read_status':'" + ds.Tables[0].Rows[i]["read_status"].ToString() + "'";
                }
                json += "},";
            }

            json = json.TrimEnd(',') + "]}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            json = "{'status':false,'Message':'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}