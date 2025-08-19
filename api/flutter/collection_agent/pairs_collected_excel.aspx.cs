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
    string id = "", retailer_id = "", district = "", collectionagent_id = "", status = "", from_date="", to_date="";
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        getdata();
    }

    public void getdata()
    {
       

        string query1 = @"ELECT 
    ISNULL(SUM(st.return_pair), 0) AS total_count,
    c.name AS collectionagent,
    rs.addedon,
    r.name AS retailer,
    r.location,
    r.code
FROM tbl_retailer_scheme2025 rs
INNER JOIN tbl_scheme_transfer st 
    ON rs.retailer_id = st.user_id 
   AND st.scheme_id = '142'
   AND st.return_status = 'collected'
LEFT JOIN tbl_retailers r 
    ON rs.retailer_id = r.id
LEFT JOIN tbl_scheme_collectionagent c 
    ON rs.collectionagent_id = c.id
WHERE rs.delete_status = 0";

   
        query1 += @"GROUP BY 
    c.name,
    rs.addedon,
    r.name,
    r.location,
    r.code";

        DataSet ds = cc.joinselect(query1);
        DataTable customTable = new DataTable();

        // Define column headers
        customTable.Columns.Add("Retailer Name");
        customTable.Columns.Add("Collection Agent");
        customTable.Columns.Add("Location");
        customTable.Columns.Add("Code");

        customTable.Columns.Add("Collected Pair");
        customTable.Columns.Add("Date");

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];

            foreach (DataRow row in originalTable.Rows)
            {
                customTable.Rows.Add(
                    row["retailer"],
                    row["collectionagent"],
                    row["location"],
                    row["code"],
                    row["total_count"],
                    row["addedon"]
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
            Response.AddHeader("content-disposition", "attachment;filename_Collected_Excel.xlsx");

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