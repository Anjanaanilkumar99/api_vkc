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
    static string query1, user_type, user_id;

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
        string user_type = Request.Form["user_type"] ?? "";
        string user_id = Request.Form["user_id"] ?? "";

        string query = "SELECT COUNT(status) AS ticket_count FROM tbl_ticket WHERE addedby='" + user_id + "' AND addedtype='" + user_type + "' and LOWER(status)='opened'";

        DataSet ds = cc.joinselect(query); // Assuming this method returns a DataSet
        int ticketCount = 0;

        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            ticketCount = Convert.ToInt32(ds.Tables[0].Rows[0]["ticket_count"]);
        }

        var responseData = new
        {
            status = ticketCount > 5 ? false : true,
            Message = ticketCount > 5 ? "Unable to create new ticket." : "Success.",
            data = new
            {
           
                count = ticketCount
            
        }
        };

        string json = JsonConvert.SerializeObject(responseData);
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}
