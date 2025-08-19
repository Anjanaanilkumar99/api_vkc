using DocumentFormat.OpenXml.Office2010.Excel;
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
     string querry, group_id, id;
   
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {
        if (Request.Form["group_id"] != null)
        {
            group_id = Request.Form["group_id"];
        }

        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }

        string filterConditions = "";
        if (!string.IsNullOrEmpty(group_id))
        {
            filterConditions += " AND n.reference_id = '" + group_id + "' ";
        }

        string querry1 = @"WITH RankedNotifications AS (
        SELECT 
            n.id, 
            n.date,
            n.title,
            n.description,
            n.user_type,
            n.user_id,
            n.image,
            n.attachment1,
            n.attachment2,
            n.attachment3,
            n.reference_id,
            g.name AS group_name,
            CASE 
                WHEN n.user_type = 'subdealer' THEN s.name
                WHEN n.user_type = 'dealer' THEN d.name
                WHEN n.user_type = 'retailer' THEN r.name
                ELSE ''
            END AS name,
            ROW_NUMBER() OVER (PARTITION BY n.reference_id,n.title, n.description ORDER BY n.date DESC) AS rn
        FROM tbl_flutter_notification n
        LEFT JOIN tbl_group g ON n.reference_id = g.id
        LEFT JOIN tbl_dealers d ON n.user_id = d.id
        LEFT JOIN tbl_subdealers s ON n.user_id = s.id
        LEFT JOIN tbl_retailers r ON n.user_id = r.id
        WHERE n.delete_status = 0" + filterConditions + @"
    )
    SELECT *
    FROM RankedNotifications
    WHERE rn = 1";

        if (!string.IsNullOrEmpty(id))
        {
            querry1 += " AND id = '" + id + "' ";
        }

        DataSet ds = cc.joinselect(querry1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{\"status\":true,\"Message\":\"Success.\",\"data\":[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["image"].ToString();
                string path = !string.IsNullOrEmpty(imagePath)
                    ? "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + imagePath
                    : "";

                string att1 = ds.Tables[0].Rows[i]["attachment1"].ToString();
                string at1path = !string.IsNullOrEmpty(att1)
                    ? "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + att1
                    : "";

                string att2 = ds.Tables[0].Rows[i]["attachment2"].ToString();
                string at2path = !string.IsNullOrEmpty(att2)
                    ? "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + att2
                    : "";

                string att3 = ds.Tables[0].Rows[i]["attachment3"].ToString();
                string at3path = !string.IsNullOrEmpty(att3)
                    ? "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + att3
                    : "";

                string title = ds.Tables[0].Rows[i]["title"].ToString()
                    .Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");

                string description = ds.Tables[0].Rows[i]["description"].ToString()
                    .Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");

                string groupName = ds.Tables[0].Rows[i]["group_name"].ToString()
                    .Replace("\\", "\\\\").Replace("\"", "\\\"");

                json += "{"
                    + "\"date\":\"" + ds.Tables[0].Rows[i]["date"].ToString() + "\","
                    + "\"id\":\"" + ds.Tables[0].Rows[i]["id"].ToString() + "\","
                    + "\"title\":\"" + title + "\","
                    + "\"description\":\"" + description + "\","
                    + "\"group_id\":\"" + ds.Tables[0].Rows[i]["reference_id"].ToString() + "\","
                    + "\"group\":\"" + groupName + "\","
                    + "\"image\":\"" + imagePath + "\","
                    + "\"image_path\":\"" + path + "\","
                    + "\"user_type\":\"" + ds.Tables[0].Rows[i]["user_type"].ToString() + "\","
                    + "\"user_id\":\"" + ds.Tables[0].Rows[i]["user_id"].ToString() + "\","
                    + "\"attachment1\":\"" + att1 + "\","
                    + "\"attachment2\":\"" + att2 + "\","
                    + "\"attachment3\":\"" + att3 + "\","
                    + "\"attachment1_path\":\"" + at1path + "\","
                    + "\"attachment2_path\":\"" + at2path + "\","
                    + "\"attachment3_path\":\"" + at3path + "\""
                    + "},";
            }

            json = json.TrimEnd(','); // remove trailing comma
            json += "]}";
        }
        else
        {
            json = "{\"status\":false,\"Message\":\"No data found!\"}";
        }

        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}