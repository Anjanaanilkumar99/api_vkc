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
    string querry, type, status;

    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {
        string type = Request["type"]; // Retrieve type from the request
        string user_type = Request["user_type"]; // Retrieve user_type from the request
        string query = "";

        // Determine the query based on the type
        if (type == "read")
        {
            query = @"SELECT date, user_id, notification_id, read_status 
                  FROM tbl_notification_read_status 
                  WHERE read_status = 1"; // Filter based on user_type
        }
        else if (type == "unread")
        {
            query = @"SELECT 
                    fn.id, 
                    fn.title, 
                    fn.description, 
                    fn.notification_type
                FROM 
                    tbl_notification_read_status nr
                LEFT JOIN 
                    tbl_flutter_notification fn ON nr.notification_id = fn.id
                WHERE 
                    nr.read_status = 0"; // Filter based on user_type
        }
        else
        {
            // Handle invalid type
            json = "{'status':false,'Message':'Invalid type parameter!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        // Execute the query
        DataSet ds = cc.joinselect(query);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{";
                if (type == "read")
                {
                    json += "'date':'" + ds.Tables[0].Rows[i]["date"].ToString() + "',";
                    json += "'user_id':'" + ds.Tables[0].Rows[i]["user_id"].ToString() + "',";
                    json += "'notification_id':'" + ds.Tables[0].Rows[i]["notification_id"].ToString() + "',";
                    json += "'read_status':'" + ds.Tables[0].Rows[i]["read_status"].ToString() + "'";
                }
                else if (type == "unread")
                {
                    json += "'id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                    json += "'title':'" + ds.Tables[0].Rows[i]["title"].ToString() + "',";
                    json += "'description':'" + ds.Tables[0].Rows[i]["description"].ToString() + "',";
                    json += "'notification_type':'" + ds.Tables[0].Rows[i]["notification_type"].ToString() + "'";
                }
                json += "},";
            }
            json = json.TrimEnd(','); // Remove the trailing comma
            json += "]";

            json = json.Replace("'", "\""); // Convert single quotes to double quotes
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            // Handle no data found
            json = "{'status':false,'Message':'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}