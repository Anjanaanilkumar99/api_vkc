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
    string user_id = "", user_type="",id="";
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

        if (Request.QueryString["user_id"] != null)
        {
            user_id = Request.QueryString["user_id"];
        }

        if (Request.QueryString["user_type"] != null)
        {
            user_type = Request.QueryString["user_type"];
        }
        if (Request.QueryString["id"] != null)
        {
            id = Request.QueryString["id"];
        }

        string query1 = @"select d.state,d.type,d.title,d.description,d.image,d.question,s.answer,s.user_id,s.user_type ,r.name,r.code,r.district,s.added_on respond_date
        from tbl_datacollection d
        inner join tbl_scheme_datacollected s on s.datacollection_id=d.id 
        left join tbl_retailers r on s.user_id=r.id and s.user_type='retailer'
        where d.delete_status=0";

        if (!string.IsNullOrEmpty(user_id))
        {
            query1 += " AND s.user_id = '" + user_id + "' ";
        }
        if (!string.IsNullOrEmpty(user_type))
        {
            query1 += " AND s.user_type = '" + user_type + "' ";
        }
        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND s.datacollection_id = '" + id + "' ";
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
        customTable.Columns.Add("State");
        customTable.Columns.Add("Title");
        customTable.Columns.Add("Description");
        customTable.Columns.Add("Question");
        customTable.Columns.Add("Answer");
        customTable.Columns.Add("Shop");
        customTable.Columns.Add("Code");
        customTable.Columns.Add("District");
        customTable.Columns.Add("Responded_date");


        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];

            foreach (DataRow row in originalTable.Rows)
            {
                customTable.Rows.Add(

                     row["state"],

                    row["title"],
                    row["description"],
                    row["question"],
                    row["answer"],
                    row["name"],
                    row["code"],
                    row["district"],
                    row["respond_date"]
                 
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
            Response.AddHeader("content-disposition", "attachment;filename=data_collection.xlsx");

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