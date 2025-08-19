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
    string id = "", state="", district="", collectionagent_id="", status="", emp_id="", keyword = "";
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

        if (Request.QueryString["keyword"] != null)
        {
            keyword = Request.QueryString["keyword"];
        }
        if (Request.QueryString["state"] != null)
        {
            state = Request.QueryString["state"];
        }
        if (Request.QueryString["district"] != null)
        {
            district = Request.QueryString["district"];
        }
        if (Request.QueryString["collectionagent_id"] != null)
        {
            collectionagent_id = Request.QueryString["collectionagent_id"];
        }
        if (Request.QueryString["status"] != null)
        {
            status = Request.QueryString["status"];
        }
        if (Request.QueryString["emp_id"] != null)
        {
            emp_id = Request.QueryString["emp_id"];
        }

        string query1 = @"select rs.id,rs.retailer_id,r.name as retailer,r.location,r.code,r.state,r.district,rs.collectionagent_id,c.name as collectionagent,rs.discount,
rs.discount_value,rs.status,rs.answer1,rs.answer2 from tbl_retailer_scheme2025 rs 
left join tbl_retailers r on rs.retailer_id=r.id
left join tbl_scheme_collectionagent c on rs.collectionagent_id=c.id
where rs.delete_status=0";

        if (!string.IsNullOrEmpty(keyword))
        {
            query1 += " AND (r.code = '" + keyword + "' or r.mobile='" + keyword + "' or r.name like '" + keyword + "%') ";
        }
        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND rs.id = '" + id + "' ";
        }
        if (!string.IsNullOrEmpty(state))
        {
            query1 += " AND r.state LIKE '%" + state + "%' ";

        }
        if (!string.IsNullOrEmpty(district))
        {
            query1 += " AND r.district LIKE '%" + district + "%' ";

        }
        if (!string.IsNullOrEmpty(collectionagent_id))
        {
            query1 += " AND rs.collectionagent_id = '" + collectionagent_id + "' ";
        }
        if (!string.IsNullOrEmpty(status))
        {
            query1 += " AND rs.status LIKE '%" + status + "%' ";

        }

        if (!string.IsNullOrEmpty(emp_id))
        {
            query1 += " AND rs.added_by = '" + emp_id + "' AND LOWER(rs.added_type) = 'employee' ";

        }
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
        customTable.Columns.Add("Code");
        customTable.Columns.Add("Location");
        customTable.Columns.Add("District");
        customTable.Columns.Add("Collection Agent");
        customTable.Columns.Add("Answer1");
        customTable.Columns.Add("Answer2");

        customTable.Columns.Add("Discount");
        customTable.Columns.Add("Discount Value");
      
        customTable.Columns.Add("status");

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];

            foreach (DataRow row in originalTable.Rows)
            {
                customTable.Rows.Add(
                  
                     row["retailer"],

                    row["code"],
                    row["location"],
                    row["district"],
                    row["collectionagent"],
                    row["answer1"],
                    row["answer2"],
                    row["discount"],
                    row["discount_value"],
                  
                    row["status"]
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
            Response.AddHeader("content-disposition", "attachment;filename=scheme_request.xlsx");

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