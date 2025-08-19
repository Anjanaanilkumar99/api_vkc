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
        if (Request.Form["type"] != null)
        {
            type = Request.Form["type"];
        }
        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"];
        }
        if (Request.Form["district"] != null)
        {
            district = Request.Form["district"];
        }

        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }

        string query = "";

        if (type == "read")
        {
            query = @"SELECT n.date, n.user_id,n.notification_id,n.read_status,fn.title,fn.date, fn.description,fn.image,fn.attachment1,
fn.attachment2,
fn.attachment3,
fn.video1,
fn.video2,
fn.video3
                  FROM tbl_notification_read_status n
				  left join tbl_flutter_notification fn on n.notification_id=fn.id
                  WHERE read_status = 1";
            if (!string.IsNullOrEmpty(user_id))
            {
                query += " AND n.user_id = '" + user_id + "' ";
            }
            if (!string.IsNullOrEmpty(user_type))
            {
                query += " AND n.user_type = '" + user_type + "' ";
            }

            //filter by id
            if (!string.IsNullOrEmpty(id))
            {
                query += " AND n.notification_id = '" + id + "' ";
            }

            query += @"order by fn.id desc";
        }

      

        else if (type == "unread")
        {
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
FROM 
    tbl_flutter_notification fn
LEFT JOIN 
    tbl_employee e 
    ON fn.user_id = e.id 
LEFT JOIN 
    tbl_notification_read_status nrs 
    ON fn.id = nrs.notification_id 
    AND nrs.user_id = '" + user_id+@"' 
    AND nrs.user_type = '"+user_type+@"'
WHERE 
    (
        -- If notification_type is 'topic', exclude read notifications for the given user
        (fn.notification_type = 'topic'   AND fn.user_type = '"+user_type+@"'  AND nrs.notification_id IS NULL)
        OR 
        -- Handle FCM notifications
        (fn.notification_type = 'fcm' AND 
         (fn.user_type = '"+user_type+@"' OR fn.user_type IS NULL) AND 
         (fn.user_id = '"+user_id+@"' OR fn.user_id IS NULL) 
         AND nrs.notification_id IS NULL)
    )
";

            string stateCondition = "";
            string districtCondition = "";
            string countryCondition = "";


            if (!string.IsNullOrEmpty(state))
            {
                string[] states = state.Split(',');
                stateCondition = " AND (";
                for (int i = 0; i < states.Length; i++)
                {
                    if (i > 0) stateCondition += " OR ";
                    stateCondition += "fn.statewise LIKE '%" + states[i].Trim() + "%'";
                }
                stateCondition += " OR fn.statewise = 'all' OR fn.statewise IS NULL)";
            }

            //if (!string.IsNullOrEmpty(district))
            //{
            //    string[] districts = district.Split(',');
            //    districtCondition = " AND (";
            //    for (int i = 0; i < districts.Length; i++)
            //    {
            //        if (i > 0) districtCondition += " OR ";
            //        districtCondition += "fn.districtwise LIKE '%" + districts[i].Trim() + "%'";
            //    }
            //    districtCondition += ")";
            //}


            //filter by id 
            if (!string.IsNullOrEmpty(id))
            {
                query += " AND fn.id = '" + id + "' ";
            }
            //

            if (!string.IsNullOrEmpty(country))
            {
                string[] countries = country.Split(',');
                countryCondition = " AND (";
                for (int i = 0; i < countries.Length; i++)
                {
                    if (i > 0) countryCondition += " OR ";
                    countryCondition += "fn.countrywise LIKE '%" + countries[i].Trim() + "%'";
                }
                countryCondition += ")";
            }
          
            query += stateCondition + districtCondition + countryCondition;
            query += @"order by fn.id desc";
        }
        else
        {
            json = "{'status':false,'Message':'Invalid type parameter!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        // Execute the query and fetch data
        DataSet ds = cc.joinselect(query);
       

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'Success.','data':[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["image"].ToString() ?? "";
                string path = imagePath != ""
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + imagePath
                    : "";

                //attachments
                string attPath = ds.Tables[0].Rows[i]["attachment1"].ToString() ?? "";
                string at1path = attPath != ""
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + attPath
                    : "";


                string att2Path = ds.Tables[0].Rows[i]["attachment2"].ToString() ?? "";
                string at2path = att2Path != ""
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + att2Path
                    : "";
                string att3Path = ds.Tables[0].Rows[i]["attachment3"].ToString() ?? "";
                string at3path = att3Path != ""
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + att3Path
                    : "";


                json += "{";
                if (type == "read")
                {
                    json += "'date':'" + ds.Tables[0].Rows[i]["date"].ToString() + "',";
                    json += "'user_id':'" + ds.Tables[0].Rows[i]["user_id"].ToString() + "',";
                    json += "'notification_id':'" + ds.Tables[0].Rows[i]["notification_id"].ToString() + "',";
                    json += "'title':'" + ds.Tables[0].Rows[i]["title"].ToString()
                         .Replace("\"", "")
                        .Replace("'", "`")
                        .Replace("\r", " ")
                        .Replace("\n", "<br/>")
                        .Replace("\t", " ")
                        .TrimEnd() + "',";
                    json += "'description':'" + ds.Tables[0].Rows[i]["description"].ToString()
                         .Replace("\"", "")
                        .Replace("'", "`")
                        .Replace("\r", " ")
                        .Replace("\n", "<br/>")
                        .Replace("\t", " ")
                        .TrimEnd() + "',";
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
                else if (type == "unread")
                {
                    json += "'notification_id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                    json += "'date':'" + ds.Tables[0].Rows[i]["date"].ToString() + "',";

                    json += "'title':'" + ds.Tables[0].Rows[i]["title"].ToString()
                          .Replace("\"", "")
                        .Replace("'", "`")
                        .Replace("\r", " ")
                        .Replace("\n", "<br/>")
                        .Replace("\t", " ")
                        .TrimEnd() + "',";
                    json += "'description':'" + ds.Tables[0].Rows[i]["description"].ToString()
                        .Replace("\"", "")
                        .Replace("'", "`")
                        .Replace("\r", " ")
                        .Replace("\n", "<br/>")
                        .Replace("\t", " ")
                        .TrimEnd() + "',";
                    json += "'notification_type':'" + ds.Tables[0].Rows[i]["notification_type"].ToString() + "',";
                    // json += "'district':'" + ds.Tables[0].Rows[i]["district"].ToString() + "',";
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
                json += "},";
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
            // No data found
            json = "{'status':false,'Message':'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}