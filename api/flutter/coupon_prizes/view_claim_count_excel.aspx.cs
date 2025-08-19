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
    string scheme_id = "",  user_id = "", prize_type = "", user_type="";


    protected void Page_Load(object sender, EventArgs e)
    {
        //chk_tocken();

        getdata();
    }
    public void chk_tocken()
    {
        CommFuncs CommFuncs = new CommFuncs();

        string id = "";
        if (Request.Headers["Authorization"] != null)
        {
            id = CommFuncs.get_tocken_details(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
        }


        if (id == "Oops! Tocken Expired!")
        {
            json = "{'status':false,'Message' :'Oops! Tocken Expired!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
        else if (id != "")
        {

        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Unauthorised Access!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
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

        if (Request.QueryString["scheme_id"] != null)
        {
            scheme_id = Request.QueryString["scheme_id"];
        }

        if (Request.QueryString["user_type"] != null)
        {
            user_type = Request.QueryString["user_type"];
        }
        if (Request.QueryString["prize_type"] != null)
        {
            prize_type = Request.QueryString["prize_type"];
        }

        string query1 = @"SELECT 
        r.name AS retailer_name,
        r.mobile,
        r.code,
        r.state,
        r.district,
        CASE 
            WHEN g.dealer_type = 'dealer' THEN d.name
            WHEN g.dealer_type = 'subdealer' THEN s.name
            ELSE NULL
        END AS dealersubdealername,
        CASE 
            WHEN g.dealer_type = 'dealer' THEN d.mobile
            WHEN g.dealer_type = 'subdealer' THEN s.mobile
            ELSE NULL
        END AS dealersubdealermobile,
        CASE 
            WHEN g.dealer_type = 'dealer' THEN d.code
            WHEN g.dealer_type = 'subdealer' THEN s.code
            ELSE NULL
        END AS dealersubdealercode,
        c.id,
        c.prize,
        g.prize_type,
        g.userid,
        g.prizecount,
        g.usertype,
        g.dealer,
        g.no_of_coupons,
        d.name AS dealer_name,
        d.code AS dealer_code
    FROM 
        tbl_giftclaims g
    INNER JOIN 
        tbl_coupon_prizes c ON c.id = g.prizeid
    INNER JOIN 
        tbl_retailers r ON r.id = g.userid
    LEFT JOIN 
        tbl_dealers d ON g.dealer_type = 'dealer' AND d.id = g.dealer
    LEFT JOIN 
        tbl_subdealers s ON g.dealer_type = 'subdealer' AND s.id = g.dealer
    WHERE 
        g.claimstatus = 'Claimed'
        AND g.scheme = '" + scheme_id + @"' 
        AND g.usertype = '" + user_type + "'";

        if (!string.IsNullOrEmpty(prize_type))
        {
            query1 += " AND g.prize_type = '" + prize_type + "' ";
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
        customTable.Columns.Add("Retailer Name");
        customTable.Columns.Add("Mobile");
        customTable.Columns.Add("Code");
        customTable.Columns.Add("State");
        customTable.Columns.Add("District");
        customTable.Columns.Add("Dealer/Sub-Dealer Name");
        customTable.Columns.Add("Dealer/Sub-Dealer Mobile");
        customTable.Columns.Add("Dealer/Sub-Dealer Code");
        customTable.Columns.Add("DEALER");
        customTable.Columns.Add("DEALER CODE");
        customTable.Columns.Add("Prize");
        customTable.Columns.Add("Prize Type");
        customTable.Columns.Add("Prize Count");
        customTable.Columns.Add("Coupons");

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];

            foreach (DataRow row in originalTable.Rows)
            {
                customTable.Rows.Add(
                    row["retailer_name"],
                    row["mobile"],
                    row["code"],
                    row["state"],
                    row["district"],
                    row["dealersubdealername"],
                    row["dealersubdealermobile"],
                    row["dealersubdealercode"],
                    row["dealer_name"],
                    row["dealer_code"],
                    row["prize"],
                    row["prize_type"],
                    row["prizecount"],
                    row["no_of_coupons"]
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
            Response.AddHeader("content-disposition", "attachment;filename=Claim.xlsx");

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
