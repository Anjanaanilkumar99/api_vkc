using ClosedXML.Excel;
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
    string keyword = "",  user_id = "", group_id = "", id = "";


    protected void Page_Load(object sender, EventArgs e)
    {
        //chk_tocken();

        getdata();
    }

    public void getdata()
    {
        int index = 0;
        int size = 0; // No default value
        int totalRecords = 0;
        int totalPages = 0;

        if (Request.QueryString["index"] != null)
        {
            int.TryParse(Request.QueryString["index"], out index);
        }
        if (Request.QueryString["size"] != null)
        {
            int.TryParse(Request.QueryString["size"], out size);
        }

        if (Request.QueryString["keyword"] != null)
        {
            keyword = Request.QueryString["keyword"];
        }

        if (Request.QueryString["group_id"] != null)
        {
            group_id = Request.QueryString["group_id"];
        }
        if (Request.QueryString["id"] != null)
        {
            id = Request.QueryString["id"];
        }

        string query1 = @"SELECT 
    g.*,
    CASE 
        WHEN g.user_type = 'dealer' THEN d.name
        WHEN g.user_type = 'subdealer' THEN s.name
        ELSE NULL
    END AS name
   
FROM tbl_group_detail g
LEFT JOIN tbl_dealers d ON g.user_id = d.id AND g.user_type = 'dealer'
LEFT JOIN tbl_subdealers s ON g.user_id = s.id AND g.user_type = 'subdealer' where (1=1)";

        if (!string.IsNullOrEmpty(group_id))
        {
            query1 += " AND group_id = '" + group_id + "' ";
        }

        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND id = '" + id + "' ";
        }
        if (!string.IsNullOrEmpty(keyword))
        {
            query1 += @" AND (
        (g.user_type = 'dealer' AND d.name LIKE '%" + keyword + @"%') 
        OR 
        (g.user_type = 'subdealer' AND s.name LIKE '%" + keyword + @"%') 
        OR 
        (user_code LIKE '%" + keyword + @"%')
    )";
        }


        string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + query1 + ") AS TotalRecords";
        DataSet countDs = cc.joinselect(countQuery);

        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            int.TryParse(countDs.Tables[0].Rows[0]["TotalCount"].ToString(), out totalRecords);
        }

        if (size > 0)
        {
            totalPages = (int)Math.Ceiling((double)totalRecords / size);
            query1 += " ORDER BY c.id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        }

        DataSet ds = cc.joinselect(query1);
        DataTable customTable = new DataTable();

        // Define column headers
       // customTable.Columns.Add("name");
        customTable.Columns.Add("user_type");
        customTable.Columns.Add("user_code");
       

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];

            foreach (DataRow row in originalTable.Rows)
            {
                customTable.Rows.Add(
                  //  row["name"],
                    row["user_type"],
                    row["user_code"]
                 
                );
            }
        }

        // Create Excel file
        using (XLWorkbook workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add(customTable, "Sheet1");

            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment;filename=members.xlsx");

            using (MemoryStream memoryStream = new MemoryStream())
            {
                workbook.SaveAs(memoryStream);
                memoryStream.WriteTo(Response.OutputStream);
                Response.Flush();
                Response.End();
            }
        }
    }
}
