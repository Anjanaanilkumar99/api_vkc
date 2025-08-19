using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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
    string task_id = "";
    string department_id = "";
    string designation_id = "";
    string keyword = "";
    int index, size;

    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }


    public void getdata()
    {
        int index = 0, size = 10 ; // Default values
        string keyword = string.Empty, task_id = string.Empty, department_id = string.Empty, designation_id = string.Empty, taskgroup_id="";

        // Retrieve request parameters
        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }
        if (Request.Form["taskgroup_id"] != null)
        {
            taskgroup_id = Request.Form["taskgroup_id"];
        }
        if (Request.Form["task_id"] != null)
        {
            task_id = Request.Form["task_id"];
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

        string query = @"SELECT DISTINCT 
    e.id, 
    e.name, 
    ed.name AS department, 
    ds.name AS designation, 
    e.code
FROM tbl_employee e
LEFT JOIN tbl_emp_department ed ON e.department_id = ed.id
LEFT JOIN tbl_emp_designation ds ON e.designation_id = ds.id
LEFT JOIN tbl_taskgroup_member tg ON tg.emp_id = e.id
LEFT JOIN tbl_task_member te ON te.emp_id = e.id
WHERE e.id IN (
    SELECT tg.emp_id
    FROM tbl_taskgroup_member tg where taskgroup_id='"+taskgroup_id+@"'
    and tg.emp_id not IN (
        SELECT te.emp_id
        FROM tbl_task_member te
        WHERE te.task_id = '"+task_id+@"'
    )
)";
        //Response.Write(query);
        //return;
        // Add filters
        if (!string.IsNullOrEmpty(department_id))
        {
            query += " AND e.department_id = '" + department_id + "' ";
        }
        if (!string.IsNullOrEmpty(designation_id))
        {
            query += " AND e.designation_id = '" + designation_id + "' ";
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

        // Add pagination
        query += " ORDER BY e.id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";

        DataSet ds = cc.joinselect(query);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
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

                json += "{'emp_id':'" + row["id"] + "','name':'" + name + "'," +
                    "'code':'" + row["code"] + "','department':'" + row["department"] + "','designation':'" + row["designation"] + "'},";
            }
            json = json.TrimEnd(',');
            json += "]}";
            json = json.Replace("'", "\"");
        }
        else
        {
            json = "{'status':false,'Message' :'No data found!'}";
            json = json.Replace("'", "\"");
        }

        // Return JSON response
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}