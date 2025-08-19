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
    static string querry;
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        insert();
    }


    public class DataResponse
    {
        public string date;

        public string user_id;
        public string notification_id;
        public int read_status;
         public string user_type;
        public string id;
    }
    public void insert()
    {
        string userId = Request.Form["user_id"];
        string notificationId = Request.Form["notification_id"];
        string readStatus = Request.Form["read_status"];
        string userType = Request.Form["user_type"];

        if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(notificationId)
            && !string.IsNullOrEmpty(readStatus) && !string.IsNullOrEmpty(userType))
        {
            // Check for duplicate record
            string checkQuery = @"SELECT COUNT(*) 
                              FROM tbl_notification_read_status 
                              WHERE notification_id = '" + notificationId + @"' 
                              AND user_id = '" + userId + @"' 
                              AND user_type = '" + userType + @"'";

            DataSet ds = cc.joinselect(checkQuery);

            if (ds.Tables[0].Rows[0][0].ToString() == "0") // No duplicate exists
            {
                string query = @"INSERT INTO tbl_notification_read_status(date, user_id, notification_id, read_status, user_type) 
                             VALUES(GETDATE(), '" + userId + "', '" + notificationId + "', '" + readStatus + "', '" + userType + "')";

                int status = cc.Insert(query);

                if (status > 0)
                {
                    json = "{'status':true,'Message':'Data added successfully.'}";
                }
                else
                {
                    json = "{'status':false,'Message':'Oops! Something went wrong'}";
                }
            }
            else
            {
                json = "{'status':false,'Message':'Duplicate exists corresponding to this user'}";
            }
        }
        else
        {
            json = "{'status':false,'Message':'Missing required fields!'}";
        }

        json = json.Replace("'", "\""); // Ensure valid JSON format
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}
