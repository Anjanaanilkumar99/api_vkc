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
    string scheme_id = "", type = "", user_id = "", from_date = "", to_date, user_type="";


    protected void Page_Load(object sender, EventArgs e)
    {
        //chk_tocken();

        getdata();
    }

    public void getdata()
    {
        int index = -1; // Default to -1 to identify if pagination is required
        int size = -1;
        int totalRecords = 0;
        int totalPages = 0;

        // Retrieve pagination parameters
        //if (Request.QueryString["size"] != null && Request.QueryString["index"] != null)
        //{
        //    index = int.Parse(Request.QueryString["index"]);
        //    size = int.Parse(Request.QueryString["size"]);
        //}

        string scheme_id = Request.QueryString["scheme_id"];
        string user_type = Request.QueryString["user_type"];
        string state = Request.QueryString["state"];
        string country = Request.QueryString["country"];
        string district = Request.QueryString["district"];
        string keyword = Request.QueryString["keyword"];

        string baseQuery = "";
        string baseQuery1 = "";

        
                baseQuery = @"SELECT 
    r.name,
    s.user_id,
    r.location,
    r.district,
    r.address,
    r.state,
    r.code,
    s.return_pair,
    s.extra_point,
    rs.discount,
    rs.discount_value,
    (
        SELECT SUM(point) 
        FROM tbl_scheme_transfer st 
        WHERE st.scheme_id = '"+scheme_id+@"' 
          AND st.user_type = '"+user_type+@"' 
          AND st.user_id = r.id
    ) AS point
FROM tbl_scheme_transfer s
LEFT JOIN tbl_retailer_scheme2025 rs ON rs.retailer_id = s.user_id
LEFT JOIN tbl_retailers r ON s.user_id = r.id AND s.user_type = 'retailer'
WHERE s.return_pair IS NOT NULL AND s.return_pair != 0

";

        if (!string.IsNullOrEmpty(keyword))
        {
            baseQuery += " AND (r.code = '" + keyword + "' or r.mobile='" + keyword + "' or r.name like '" + keyword + "%') ";
        }
        if (!string.IsNullOrEmpty(scheme_id))
        {
            baseQuery += " AND s.scheme_id = '" + scheme_id + "' ";
        }
        if (!string.IsNullOrEmpty(state))
        {
            baseQuery += " AND r.state LIKE '%" + state + "%' ";

        }
        if (!string.IsNullOrEmpty(district))
        {
            baseQuery += " AND r.district LIKE '%" + district + "%' ";

        }

      

        DataSet countDs = cc.joinselect(baseQuery1);
      
        //if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        //{
        //    totalRecords = int.Parse(countDs.Tables[0].Rows[0]["TotalCount"].ToString());
        //}

        //totalPages = (int)Math.Ceiling((double)totalRecords / size);

        //if (index >= 0 && size > 0)
        //{
        //    baseQuery += " ORDER BY s.scheme_id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        //}
       

        DataSet ds = cc.joinselect(baseQuery);
        
        if (ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];
            DataTable customTable = new DataTable();

            // Add desired columns to the custom DataTable
            customTable.Columns.Add("name");
            customTable.Columns.Add("user_id");
            customTable.Columns.Add("user_type");
            customTable.Columns.Add("scheme_id");

            customTable.Columns.Add("location");
            customTable.Columns.Add("district");
            customTable.Columns.Add("address");
            customTable.Columns.Add("state");
            customTable.Columns.Add("code");
            customTable.Columns.Add("point");
            customTable.Columns.Add("Return Pair");
            customTable.Columns.Add("Extra Point");
            customTable.Columns.Add("Discount");
            customTable.Columns.Add("Discount value");

            foreach (DataRow row in originalTable.Rows)
            {
                customTable.Rows.Add(
                    row["name"],
                    row["user_id"],
                    user_type,
                    scheme_id,
                    row["location"],
                    row["district"],
                    row["address"],
                    row["state"],
                    row["code"],
                   row["point"],

                    row["return_pair"],
                    row["extra_point"],
                    row["discount"],
                    row["discount_value"]
                );
            }

            // Create Excel file for download
            using (XLWorkbook workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(customTable, "Sheet1");

                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=return_pair_report.xlsx");

                using (System.IO.MemoryStream memoryStream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    memoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }
        else
        {
            string json = "{'status':false,'Message':'No data found!'}";
            json = json.Replace("'", "\"");

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}
