using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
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
        int index = 0;
        int size = 0; // No default value
        int totalRecords = 0;
        int totalPages = 0;

        //if (Request.QueryString["index"] != null)
        //{
        //    int.TryParse(Request.QueryString["index"], out index);
        //}
        //if (Request.QueryString["size"] != null)
        //{
        //    int.TryParse(Request.QueryString["size"], out size);
        //}

        if (Request.QueryString["id"] != null)
        {
            id = Request.QueryString["id"];
        }

     
        if (Request.QueryString["retailer_id"] != null)
        {
            retailer_id = Request.QueryString["retailer_id"];
        }
        if (Request.QueryString["from_date"] != null)
        {
            from_date = Request.QueryString["from_date"];
        }
        if (Request.QueryString["to_date"] != null)
        {
            to_date = Request.QueryString["to_date"];
        }

        string query1 = @"SELECT 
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
        rc.weight,
        rs.addedon,
rc.image,
        (SELECT sum(return_pair) FROM tbl_scheme_transfer t WHERE t.user_id = rs.retailer_id) AS total_products
    FROM tbl_retailer_scheme2025 rs 
    LEFT JOIN tbl_retailers r ON rs.retailer_id = r.id
    LEFT JOIN tbl_scheme_collectionagent c ON rs.collectionagent_id = c.id
    LEFT JOIN tbl_retailer_scheme2025_returncollected rc ON rs.retailer_id = rc.retailer_id
    WHERE rs.delete_status = 0";

        if (!string.IsNullOrEmpty(retailer_id))
        {
            query1 += " AND rs.retailer_id = '" + retailer_id + "' ";
        }
        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND rs.collectionagent_id = '" + id + "' ";
        }

        //date filteration
        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        {
            query1 += " AND cast(rs.addedon as date)   >= '" + from_date + "' AND cast(rs.addedon as date)  <= '" + to_date + "' ";
        }
        //
        //string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + query1 + ") AS TotalRecords";
        //DataSet countDs = cc.joinselect(countQuery);

        //if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        //{
        //    int.TryParse(countDs.Tables[0].Rows[0]["TotalCount"].ToString(), out totalRecords);
        //}

        //if (size > 0)
        //{
        //    totalPages = (int)Math.Ceiling((double)totalRecords / size);
        //    query1 += " ORDER BY c.id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        //}

        DataSet ds = cc.joinselect(query1);
        DataTable customTable = new DataTable();

        // Define column headers
        customTable.Columns.Add("Retailer Name");
        customTable.Columns.Add("Collection Agent");
        customTable.Columns.Add("Image");
        customTable.Columns.Add("Location");
        customTable.Columns.Add("Code");
        customTable.Columns.Add("State");

        customTable.Columns.Add("District");
        customTable.Columns.Add("Total Products");
        customTable.Columns.Add("Weight");

        customTable.Columns.Add("Date");
       

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];

            foreach (DataRow row in originalTable.Rows)
            {
                string imagePath = row["image"].ToString();

                string path = !string.IsNullOrEmpty(imagePath)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/collection_agent/" + imagePath
                    : "";
                customTable.Rows.Add(

                     row["retailer"],
                    row["collectionagent"],
                   path,
                    row["location"],

                    row["code"],
                    row["state"],
                    row["district"],
                    row["total_products"],
                    row["weight"],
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
            Response.AddHeader("content-disposition", "attachment;filename=collection_history.xlsx");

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