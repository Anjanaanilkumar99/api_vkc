using Newtonsoft.Json;
using System;
using System.Data;
using System.Web;
using System.Web.UI;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string query1, user_type;

    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();
        getcounts();
    }
    public void chk_tocken()
    {
        CommFuncs CommFuncs = new CommFuncs();

        string id = "";
        if (Request.Headers["Authorization"] != null)
        {
            id = CommFuncs.get_tocken_details(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
        }


        if (id == "Oops! Tocken Expired!")
        {
            json = "{'status':false,'Message' :'Oops! Tocken Expired!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
        else if (id != "")
        {

        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Unauthorised Access!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
    }

    public void getcounts()
    {
        string user_type = "";
        string user_id = "";

        if (!string.IsNullOrEmpty(Request.Form["user_type"]))
        {
            user_type = Request.Form["user_type"].ToLower();
        }

        if (!string.IsNullOrEmpty(Request.Form["user_id"]))
        {
            user_id = Request.Form["user_id"];
        }

        string key = " WHERE delete_status = 0";

        if (user_type == "gitadmin")
        {
            key += " AND flag = 'git'";
        }
        else if (user_type == "employee" || user_type == "salesadmin")
        {
            if (!string.IsNullOrEmpty(user_id))
            {
                key += " AND addedby = '" + user_id + "'";
            }
        }

        int all = GetCount("SELECT COUNT(*) AS total_count FROM tbl_ticket " + key);

        int openedcount = 0;
        int closedcount = 0;

        if (user_type == "employee" || user_type == "salesadmin")
        {
            // Only user's own tickets
            openedcount = GetCount("SELECT COUNT(*) AS total_count FROM tbl_ticket " + key + " AND LOWER(status) = 'opened'");
            closedcount = GetCount("SELECT COUNT(*) AS total_count FROM tbl_ticket " + key + " AND LOWER(status) = 'closed'");
        }
        else
        {
            // All tickets
            openedcount = GetCount("SELECT COUNT(*) AS total_count FROM tbl_ticket " + key + " AND LOWER(status) = 'opened'");
            closedcount = GetCount("SELECT COUNT(*) AS total_count FROM tbl_ticket " + key + " AND LOWER(status) = 'closed'");
        }

        var responseData = new
        {
            status = true,
            Message = "Success.",
            data = new[]
            {
            new
            {
                all = all,
                openedcount = openedcount,
                closedcount = closedcount
            }
        }
        };

        string json = JsonConvert.SerializeObject(responseData);
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

    private int GetCount(string query)
    {
        DataSet ds = cc.joinselect(query);
        if (ds.Tables[0].Rows.Count > 0)
        {
            return Convert.ToInt32(ds.Tables[0].Rows[0]["total_count"]);
        }
        return 0;
    }
}
