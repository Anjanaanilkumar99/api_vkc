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
     string querry, emp_id;
   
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
        // Check if emp_id is provided
        if (string.IsNullOrEmpty(Request.Form["emp_id"]))
        {
            // Return "No data found" message if emp_id is not provided
            var errorResponse = new
            {
                status = false,
                Message = "No data found"
            };

            json = JsonConvert.SerializeObject(errorResponse);
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return; 
        }

        // Assign emp_id from the request
        emp_id = Request.Form["emp_id"];

        string query = @"SELECT COUNT(id) AS total_count 
                     FROM tbl_emp_scheme_scanned_retailers 
                     WHERE emp_id = '" + emp_id + "'";

        DataSet ds = cc.joinselect(query);

        int count = 0;

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            count = int.Parse(ds.Tables[0].Rows[0]["total_count"].ToString());
        }

        if (count == 0)
        {
            var noDataResponse = new
            {
                status = false,
                Message = "No data found"
            };

            json = JsonConvert.SerializeObject(noDataResponse);
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        var data = new
        {
            status = true,
            Message = "Success.",
            total_scanned_shops = count // Include total scanned shops here
        };

        // Serialize the response object to JSON
        json = JsonConvert.SerializeObject(data);

        // Send the JSON response
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }



}