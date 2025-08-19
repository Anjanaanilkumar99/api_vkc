using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    string added_on = "";
    string scheme_id = "",keyword="", emp_id = "";
    int index = 0,size=0, totalRecords=0, totalPages=0; 
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }
        //chk_tocken();

        getdata();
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

    public void getdata()
    {
        if (Request.Form["scheme_id"] != null)
        {
            scheme_id = Request.Form["scheme_id"];
        }
        if (Request.Form["emp_id"] != null)
        {
            emp_id = Request.Form["emp_id"];
        }
        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }

        // Main query
        string baseQuery = @"SELECT 
    r.name,
    r.code,
    r.address,
    r.location,
    r.district,
    r.state,
    s.id,
    s.scheme_id,
    s.dealer_id,
    s.dealer_type,
    s.emp_id,
    s.addedon,
    s.q1,
    s.q2,
    s.q3,
    s.q4,
    s.q5,

s.latitude,
s.longitude,
s.gps_location
    FROM 
    tbl_emp_scheme_scanned_retailers s
    INNER JOIN tbl_retailers r ON r.id = s.dealer_id
    WHERE 
    emp_id = '" + emp_id + @"'";

        if (!string.IsNullOrEmpty(scheme_id))
        {
            baseQuery += " AND scheme_id = '" + scheme_id + "'";
        }
        if (!string.IsNullOrEmpty(keyword))
        {
            baseQuery += " AND (r.name LIKE '%" + keyword + "%' OR r.code LIKE '%" + keyword + "%')";
        }

        // Query to count total records
        string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + baseQuery + ") AS CountQuery";

        DataSet countDs = cc.joinselect(countQuery);

        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            totalRecords = int.Parse(countDs.Tables[0].Rows[0]["TotalCount"].ToString());
        }

        totalPages = (int)Math.Ceiling((double)totalRecords / size);

        if (index >= 0 && size > 0)
        {
            baseQuery += " ORDER BY scheme_id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        }

        DataSet ds = cc.joinselect(baseQuery);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{\"status\":true,\"Message\":\"Success.\",\"page\":" + index + ",\"total_count\":" + totalRecords + ",\"data\":[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{" +
                    "\"scheme_id\":\"" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "\"," +
                    "\"user_id\":\"" + ds.Tables[0].Rows[i]["dealer_id"].ToString() + "\"," +
                    "\"user_type\":\"" + ds.Tables[0].Rows[i]["dealer_type"].ToString() + "\"," +
                    "\"date\":\"" + ds.Tables[0].Rows[i]["addedon"].ToString() + "\"," +
                    "\"q1\":\"" + ds.Tables[0].Rows[i]["q1"].ToString() + "\"," +
                    "\"q2\":\"" + ds.Tables[0].Rows[i]["q2"].ToString() + "\"," +
                    "\"q3\":\"" + ds.Tables[0].Rows[i]["q3"].ToString() + "\"," +
                    "\"q4\":\"" + ds.Tables[0].Rows[i]["q4"].ToString() + "\"," +
                    "\"q5\":\"" + ds.Tables[0].Rows[i]["q5"].ToString() + "\"," +
                    "\"name\":\"" + ds.Tables[0].Rows[i]["name"].ToString() + "\"," +
                    "\"address\":\"" + ds.Tables[0].Rows[i]["address"].ToString() + "\"," +
                    "\"location\":\"" + ds.Tables[0].Rows[i]["location"].ToString() + "\"," +
                    "\"state\":\"" + ds.Tables[0].Rows[i]["state"].ToString() + "\"," +
                    "\"district\":\"" + ds.Tables[0].Rows[i]["district"].ToString() + "\"," +
                     "\"latitude\":\"" + ds.Tables[0].Rows[i]["latitude"].ToString() + "\"," +
                    "\"longitude\":\"" + ds.Tables[0].Rows[i]["longitude"].ToString() + "\"," +
                      "\"gps_location\":\"" + ds.Tables[0].Rows[i]["gps_location"].ToString() + "\"," +

                    "\"code\":\"" + ds.Tables[0].Rows[i]["code"].ToString() + "\"" +
                    "},";
            }

            json = json.TrimEnd(','); // Remove the trailing comma after the last item
            json += "]}";

            json = json.Replace("'", "\""); // Ensure proper escaping of quotes

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            ds.Dispose();
        }
        else
        {
            json = "{\"status\":false,\"Message\":\"No data found!\"}";
            json = json.Replace("'", "\""); // Ensure proper escaping of quotes

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        ds.Dispose();
    }

}
