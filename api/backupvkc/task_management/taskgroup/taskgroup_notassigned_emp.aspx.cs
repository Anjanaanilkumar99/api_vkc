using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    string querry;
    string name = "";
    string taskgroup_id = "";
    string department_id = "";
    string designation_id = "";
    string keyword = "";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }


    public void getdata()
    {
        int index = 0;
        int size = 10; // Default value if not provided

        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }
        if (Request.Form["taskgroup_id"] != null)
        {
            taskgroup_id = Request.Form["taskgroup_id"];
        }
        if (Request.Form["department_id"] != null)
        {
            department_id = Request.Form["department_id"];
        }
        if (Request.Form["designation_id"] != null)
        {
            designation_id = Request.Form["designation_id"];
        }
        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }

        // Query using OFFSET and FETCH NEXT for pagination
        string query = @"
SELECT DISTINCT 
    e.id, 
    e.name, 
    ed.name AS department, 
    ds.name AS designation, 
    e.code
FROM tbl_employee e
LEFT JOIN tbl_emp_department ed ON e.department_id = ed.id
LEFT JOIN tbl_emp_designation ds ON e.designation_id = ds.id
LEFT JOIN tbl_taskgroup_member te ON te.emp_id = e.id
WHERE e.id NOT IN (
    SELECT te.emp_id
    FROM tbl_taskgroup_member te
    WHERE te.taskgroup_id = '" + taskgroup_id + @"'
)";

        // Adding additional filters based on the input parameters
        if (!string.IsNullOrEmpty(department_id))
        {
            query += " AND e.department_id = '" + department_id + "'";
        }
        if (!string.IsNullOrEmpty(designation_id))
        {
            query += " AND e.designation_id = '" + designation_id + "'";
        }
        if (!string.IsNullOrEmpty(keyword))
        {
            query += @"
        AND (
            e.name LIKE '%" + keyword + @"%' OR 
            e.email LIKE '%" + keyword + @"%' OR 
            e.mobile LIKE '%" + keyword + @"%' OR 
            e.location LIKE '%" + keyword + @"%'
        )";
        }

        // Adding ORDER BY, OFFSET and FETCH NEXT for pagination
        query += @"
ORDER BY e.id DESC
OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";

        // Execute the query and process results
        DataSet ds = cc.joinselect(query);
        string json = string.Empty;

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'Success.','data':[";
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                string name = row["name"].ToString()
                    .Replace("'", "`")
                    .Replace("\"", "")
                    .Replace("<br/>", "")
                    .Replace("\r", "")
                    .Replace("\n", "")
                    .Replace("\t", "")
                    .TrimEnd();

                json += "{'emp_id':'" + row["id"] + "'," +
                        "'name':'" + name +"',"+
                        "'code':'" + row["code"] + "'," +
                        "'department':'" + row["department"] + "'," +
                        "'designation':'" + row["designation"] + "'},";
            }
            json = json.TrimEnd(',') + "]}";
        }
        else
        {
            json = "{'status':false,'Message':'No data found!'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}