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
      
        string baseQuery = @"select s.emp_id,s.scheme_id,r.name,r.code,r.address,r.location,r.state,s.addedon,
r.district,s.q1,s.q2,s.q3,s.q4,s.q5 from tbl_emp_scheme_scanned_retailers s
inner join tbl_retailers r on s.dealer_id=r.id  
WHERE s.emp_id = '" + emp_id + @"' and s.scheme_id='"+scheme_id+ "' group by s.emp_id,s.scheme_id,s.addedon,r.name," +
"r.code,r.address,r.location,r.state,r.district,s.q1,s.q2,s.q3,s.q4,s.q5";

      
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
        //Response.Write(baseQuery);
        //return;
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{\"status\":true,\"Message\":\"Success.\",\"page\":" + index + ",\"total_count\":" + totalRecords + ",\"data\":[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{" +
                      "\"scheme_id\":\"" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "\"," +
                   "\"emp_id\":\"" + ds.Tables[0].Rows[i]["emp_id"].ToString() + "\"," +
                    "\"date\":\"" + ds.Tables[0].Rows[i]["addedon"].ToString() + "\"," +

                      "\"name\":\"" + ds.Tables[0].Rows[i]["name"].ToString() + "\"," +
                    "\"address\":\"" + ds.Tables[0].Rows[i]["address"].ToString() + "\"," +
                    "\"state\":\"" + ds.Tables[0].Rows[i]["state"].ToString() + "\"," +
                    "\"district\":\"" + ds.Tables[0].Rows[i]["district"].ToString() + "\"," +
                    "\"code\":\"" + ds.Tables[0].Rows[i]["code"].ToString() + "\"" +

                  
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
