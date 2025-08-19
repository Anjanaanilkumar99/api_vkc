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
     string querry, task_id, type = "", user_id = "", user_type = "", state = "", district = "", country = "";
   
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {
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

        string querry1 = @"SELECT 
        COUNT(fn.id) AS unread_count
    FROM 
        tbl_flutter_notification fn
    LEFT JOIN 
        tbl_notification_read_status nrs 
        ON fn.id = nrs.notification_id 
        AND (
            (fn.notification_type = 'fcm' AND nrs.user_id = '" + user_id + @"' AND nrs.user_type = '" + user_type + @"')
            OR fn.notification_type = 'topic'
        )
    LEFT JOIN 
        tbl_employee e 
        ON fn.user_id = e.id 
    WHERE 
        (
            (fn.notification_type = 'topic')
            OR 
            (fn.notification_type = 'fcm' AND 
             (fn.user_type = '" + user_type + @"' OR fn.user_type IS NULL) AND 
             (fn.user_id = '" + user_id + @"' OR fn.user_id IS NULL))
        )
        AND nrs.notification_id IS NULL";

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

        querry1 += stateCondition + districtCondition + countryCondition;

        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            // Extract the unread count from the result
            int unreadCount = Convert.ToInt32(ds.Tables[0].Rows[0]["unread_count"]);

            // Construct JSON with count as a key
            json = @"{'status':true,'Message':'Success','unread_count':'"+unreadCount+"'}";
        }
        else
        {
            json = "{'status':false,'Message':'No data found!','unread_count':0}";
        }

        // Convert to valid JSON format
        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}