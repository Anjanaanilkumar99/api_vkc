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
    string scheme_id = "",keyword="", emp_id = "", state="";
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

    public void getdata()
    {
        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }
        if (Request.Form["scheme_id"] != null)
        {
            scheme_id = Request.Form["scheme_id"];
        }
        if (Request.Form["emp_id"] != null)
        {
            emp_id = Request.Form["emp_id"];
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"];
        }
        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }


        // Main query
        string baseQuery = @"SELECT 
s.scheme_id,
    s.emp_id,
    e.name,
    e.code,
    e.state,
    e.designation_id,
		d.name as designation,

    COUNT(s.dealer_id) AS count
FROM 
    tbl_emp_scheme_scanned_retailers s
INNER JOIN 
    tbl_employee e ON s.emp_id = e.id
LEFT JOIN 
	tbl_emp_designation d ON e.designation_id = d.id

WHERE 
    s.scheme_id = '" + scheme_id + "'";

        if (!string.IsNullOrEmpty(state))
        {
            baseQuery += " AND e.state = '" + state + "'";
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            baseQuery += " AND (e.name LIKE '%" + keyword + "%' OR e.code LIKE '%" + keyword + "%')";
        }
        baseQuery += " GROUP BY s.emp_id, e.name, e.code, e.state, e.designation_id,d.name,s.scheme_id,s.emp_id";

        string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + baseQuery + ") AS CountQuery";

        DataSet countDs = cc.joinselect(countQuery);

        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            totalRecords = int.Parse(countDs.Tables[0].Rows[0]["TotalCount"].ToString());
        }

        totalPages = (int)Math.Ceiling((double)totalRecords / size);

        if (index >= 0 && size > 0)
        {
            baseQuery += " ORDER BY emp_id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        }

        DataSet ds = cc.joinselect(baseQuery);
     
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{\"status\":true,\"Message\":\"Success.\",\"page\":" + index + ",\"total_count\":" + totalRecords + ",\"data\":[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{" +
                    "\"scheme_id\":\"" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "\"," +
                  "\"emp_id\":\"" + ds.Tables[0].Rows[i]["emp_id"].ToString() + "\"," +

                      "\"emp_name\":\"" + ds.Tables[0].Rows[i]["name"].ToString() + "\"," +
                    "\"state\":\"" + ds.Tables[0].Rows[i]["state"].ToString() + "\"," +
                    "\"code\":\"" + ds.Tables[0].Rows[i]["code"].ToString() + "\"," +

                    "\"designation_id\":\"" + ds.Tables[0].Rows[i]["designation_id"].ToString() + "\"," +
                    "\"designation\":\"" + ds.Tables[0].Rows[i]["designation"].ToString() + "\"," +

                    "\"count\":\"" + ds.Tables[0].Rows[i]["count"].ToString() + "\"" +

                    "},";
            }

            json = json.TrimEnd(',');
            json += "]}";

            json = json.Replace("'", "\"");

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            ds.Dispose();
        }
        else
        {
            json = "{\"status\":false,\"Message\":\"No data found!\"}";
            json = json.Replace("'", "\"");

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        ds.Dispose();
    }


}


