using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
//using System.IdentityModel.Protocols.WSTrust;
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
    string id = "", retailer_id = "", district = "", collectionagent_id = "", country = "", from_date="", to_date="",type="", state="";
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        getdata();
    }

    public void getdata()
    {
       
       
        if (Request.QueryString["type"] != null)
        {
            type = Request.QueryString["type"];
        }
      
        // Query 1
        string query1 = @"SELECT 
        sc.name AS collectionagent,
        sc.id as collectionagent_id,
        r.name AS retailer,
        r.id as retailer_id,
        r.code,
        r.location,
        r.district,
        r.state,
st.added_on,
        SUM(CASE WHEN st.return_pair != 0 THEN 1 ELSE 0 END) AS total_return_pairs
    FROM tbl_retailer_scheme2025 rs

     LEFT JOIN tbl_scheme_transfer st  ON rs.retailer_id = st.user_id   AND st.scheme_id = '142'
    LEFT JOIN tbl_scheme_collectionagent sc ON rs.collectionagent_id = sc.id
    LEFT JOIN tbl_retailers r ON rs.retailer_id = r.id
    WHERE 1=1";


        query1 += @" GROUP BY 
        sc.name, sc.id, r.name, r.id, r.code, r.location, r.district, r.state,st.added_on HAVING SUM(CASE WHEN st.return_pair != 0 THEN 1 ELSE 0 END) > 0";

        // Query 2
        string query2 = @"SELECT
        rc.id,
        rc.scheme_id,
        rc.retailer_id,
        r.name AS retailer,
        r.location,
        r.code,
        r.district,
        r.state,
        rc.collectionagent_id,
        c.name AS collectionagent,
        SUM(CASE WHEN st.return_status = 'pending' THEN 1 ELSE 0 END) AS pending_collection,
        rc.addedon
    FROM tbl_retailer_scheme2025 rc
    LEFT JOIN tbl_retailers r ON rc.retailer_id = r.id
    LEFT JOIN tbl_scheme_collectionagent c ON rc.collectionagent_id = c.id
     LEFT JOIN tbl_scheme_transfer st  ON rc.retailer_id = st.user_id   AND st.scheme_id = '142'
    WHERE 1=1";



        query2 += @" GROUP BY rc.id, rc.scheme_id, rc.retailer_id,
        r.name, r.location, r.code, r.district, r.state,
        rc.collectionagent_id, c.name, rc.addedon HAVING SUM(CASE WHEN st.return_status = 'pending' THEN 1 ELSE 0 END) > 0";

        // Choose query
        string finalQuery = (type == "pending") ? query2 : query1;
        DataSet ds = cc.joinselect(finalQuery);

        DataTable customTable = new DataTable();

        // Define columns based on type
        if (type == "pending")
        {
            customTable.Columns.Add("Retailer Name");
            customTable.Columns.Add("Collection Agent");
            customTable.Columns.Add("Location");
            customTable.Columns.Add("Code");
            customTable.Columns.Add("State");
            customTable.Columns.Add("District");
            customTable.Columns.Add("Pending Collection");
            customTable.Columns.Add("Date");
        }
        else
        {
            customTable.Columns.Add("Retailer Name");
            customTable.Columns.Add("Collection Agent");
            customTable.Columns.Add("Location");
            customTable.Columns.Add("Code");
            customTable.Columns.Add("State");
            customTable.Columns.Add("District");
            customTable.Columns.Add("Total Return Pairs");
            customTable.Columns.Add("Date");
        }

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];

            foreach (DataRow row in originalTable.Rows)
            {
                if (type == "pending")
                {
                    customTable.Rows.Add(
                        row["retailer"],
                        row["collectionagent"],
                        row["location"],
                        row["code"],
                        row["state"],
                        row["district"],
                        row["pending_collection"],
                        row["addedon"]
                    );
                }
                else
                {
                    customTable.Rows.Add(
                        row["retailer"],
                        row["collectionagent"],
                        row["location"],
                        row["code"],
                        row["state"],
                        row["district"],
                        row["total_return_pairs"],
                        row["added_on"]

                    );
                }
            }
        }

        // Create Excel file
        using (XLWorkbook workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add(customTable, "Sheet1");

            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment;filename=zero_footwear_data.xlsx");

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