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
       

        string query1 = @"    SELECT 
        rs.id,
        rs.scheme_id,
        rs.retailer_id,
        r.name AS retailer,
        r.location,
        r.code,
        r.state,
        r.district,
        rs.collectionagent_id,
        c.name AS collectionagent,
        rs.addedon,
        ISNULL(rc.weight_collected, 0) AS weight_collected,
        ISNULL(st.pairs_collected, 0) AS pairs_collected
    FROM tbl_retailer_scheme2025 rs
    LEFT JOIN tbl_retailers r 
        ON rs.retailer_id = r.id
    LEFT JOIN tbl_scheme_collectionagent c 
        ON rs.collectionagent_id = c.id
    -- pre-aggregate weight
    LEFT JOIN (
        SELECT retailer_id, SUM(weight) AS weight_collected
        FROM tbl_retailer_scheme2025_returncollected
        GROUP BY retailer_id
    ) rc ON rs.retailer_id = rc.retailer_id
    -- pre-aggregate pairs
    LEFT JOIN (
        SELECT user_id, SUM(return_pair) AS pairs_collected
        FROM tbl_scheme_transfer
        WHERE scheme_id = '142'
        GROUP BY user_id
    ) st ON rs.retailer_id = st.user_id
    WHERE rs.delete_status = 0
    AND (ISNULL(rc.weight_collected, 0) > 0 OR ISNULL(st.pairs_collected, 0) > 0)";

   
   

        DataSet ds = cc.joinselect(query1);
        DataTable customTable = new DataTable();

        // Define column headers
        customTable.Columns.Add("Retailer Name");
        customTable.Columns.Add("Collection Agent");
        customTable.Columns.Add("Location");
        customTable.Columns.Add("Code");

        customTable.Columns.Add("Weight");
        customTable.Columns.Add("Pairs Collected");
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
                  
                    row["weight_collected"],
                    row["pairs_collected"],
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
            Response.AddHeader("content-disposition", "attachment;filename=Weight_Collected_Excel.xlsx");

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