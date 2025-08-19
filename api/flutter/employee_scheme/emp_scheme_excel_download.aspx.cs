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
        if (Request.QueryString["scheme_id"] != null)
        {
            scheme_id = Request.QueryString["scheme_id"];
        }

        string query1 = @"SELECT 
        st.scheme_id,
        st.emp_id,
        st.dealer_id,
        e.name as emp_name,
        e.code as emp_code,
        r.name as shop_name,
        r.code as shop_code,
        r.state,
        r.district,
        r.address,
        st.addedon,
        st.q1,
        st.q2,
        st.q3,
        st.q4,
        st.q5
    FROM 
        tbl_emp_scheme_scanned_retailers st
    INNER JOIN 
        tbl_retailers r ON st.dealer_id = r.id
    INNER JOIN 
        tbl_employee e ON st.emp_id = e.id
    WHERE 
        st.scheme_id = '" + scheme_id + @"' 
    GROUP BY 
        st.scheme_id,
        st.emp_id,
        st.dealer_id,
        e.name,
        e.code,
        r.name,
        r.code,
        r.state,
        r.district,
        r.address,
        st.addedon,
        st.q1,
        st.q2,
        st.q3,
        st.q4,
        st.q5";

        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            DataTable originalTable = ds.Tables[0];
            DataTable customTable = new DataTable();

            // Add desired columns to the custom DataTable
            customTable.Columns.Add("Employee Name");
            customTable.Columns.Add("Employee Code");
            customTable.Columns.Add("Shop Name");
            customTable.Columns.Add("Shop Code");
            customTable.Columns.Add("State");
            customTable.Columns.Add("District");
            customTable.Columns.Add("Address");
            customTable.Columns.Add("Date");
            customTable.Columns.Add(" Are you aware of the “Scan more earn more” scheme?");
            customTable.Columns.Add("What is your expected achievable target of this scheme?");
            customTable.Columns.Add("Are you participating in the display scheme?");
            customTable.Columns.Add("Is the scanning process satisfactory to you?");
            customTable.Columns.Add("How would you rate your experience with the scanning process");

            // Populate the custom DataTable with selected data
            foreach (DataRow row in originalTable.Rows)
            {
                customTable.Rows.Add(
                    row["emp_name"],
                    row["emp_code"],
                    row["shop_name"],
                    row["shop_code"],
                    row["state"],
                    row["district"],
                    row["address"],
                    row["addedon"],
                    row["q1"],
                    row["q2"],
                    row["q3"],
                    row["q4"],
                    row["q5"]
                );
            }

            // Create an Excel workbook using ClosedXML
            using (XLWorkbook workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(customTable, "Sheet1");

                // Prepare the response
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=employee_scheme_detail_report.xlsx");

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
            string json = "{'status':false,'Message' :'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}
