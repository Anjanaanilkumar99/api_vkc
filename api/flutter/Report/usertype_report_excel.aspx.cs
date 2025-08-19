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
        int index = -1; // Default to -1 to identify if pagination is required
        int size = -1;
        int totalRecords = 0;
        int totalPages = 0;

        // Retrieve pagination parameters
        if (Request.QueryString["size"] != null && Request.QueryString["index"] != null)
        {
            index = int.Parse(Request.QueryString["index"]);
            size = int.Parse(Request.QueryString["size"]);
        }

        string scheme_id = Request.QueryString["scheme_id"];
        string user_type = Request.QueryString["user_type"];
        string state = Request.QueryString["state"];
        string country = Request.QueryString["country"];
        string district = Request.QueryString["district"];
        string keyword = Request.QueryString["keyword"];

        string baseQuery = "";
        string baseQuery1 = "";

        if (user_type!="")
        {
            user_type = user_type.ToLower();
            if (user_type == "dealer")
            {
                baseQuery = @"SELECT distinct d.id, s.user_type, s.scheme_id, 
d.name,d.location,d.district,d.address,d.state,d.code,  
(SELECT SUM(point) FROM tbl_scheme_transfer st WHERE st.scheme_id = '" + scheme_id + "' AND st.user_type = '" + user_type + "' and st.user_id=s.id) AS point " +
    "FROM tbl_dealers d inner JOIN tbl_scheme_transfer s ON s.user_id = d.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";

                baseQuery1 = @"SELECT count(distinct s.user_id) TotalCount FROM tbl_dealers d inner JOIN tbl_scheme_transfer s ON s.user_id = d.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";
            }
            else if (user_type == "subdealer")
            {
                baseQuery = @"SELECT distinct sd.id, s.user_type, s.scheme_id, 
sd.name,sd.location,sd.district,sd.address,sd.state,sd.code, 
(SELECT SUM(point) FROM tbl_scheme_transfer st WHERE st.scheme_id = '" + scheme_id + "' AND st.user_type = '" + user_type + "' and st.user_id=sd.id) AS point " +
    "FROM tbl_subdealers sd inner JOIN tbl_scheme_transfer s ON s.user_id = sd.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";

                baseQuery1 = @"SELECT count(distinct s.user_id) TotalCount FROM tbl_subdealers sd inner JOIN tbl_scheme_transfer s ON s.user_id = sd.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";
            }
            else if (user_type == "retailer")
            {
                baseQuery = @"SELECT distinct r.id, s.user_type, s.scheme_id, 
r.name,r.location,r.district,r.address,r.state,r.code, 
(SELECT SUM(point) FROM tbl_scheme_transfer st WHERE st.scheme_id = '" + scheme_id + "' AND st.user_type = '" + user_type + "' and st.user_id=r.id) AS point " +
    "FROM tbl_retailers r inner JOIN tbl_scheme_transfer s ON s.user_id = r.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";

                baseQuery1 = @"SELECT  count(distinct s.user_id) TotalCount FROM tbl_retailers r inner JOIN tbl_scheme_transfer s ON s.user_id = r.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";
            }
        }

        string chk = !string.IsNullOrEmpty(user_type) ? (user_type == "dealer" ? "d." : user_type == "subdealer" ? "sd." : "r.") : "";

        baseQuery += " where " + chk + "isapproved=1 and " + chk + "delete_status=0 ";
        baseQuery1 += " where " + chk + "isapproved=1 and " + chk + "delete_status=0 ";
       

        if (!string.IsNullOrEmpty(state))
        {
            baseQuery += " AND " + chk + "state = '" + state + "'";
            baseQuery1 += " AND " + chk + "state = '" + state + "'";
        }
        if (!string.IsNullOrEmpty(district))
        {
            baseQuery += " AND " + chk + "district = '" + district + "'";
            baseQuery1 += " AND " + chk + "district = '" + district + "'";
        }
       
        if (!string.IsNullOrEmpty(country))
        {
            baseQuery += " AND " + chk + "country = '" + country + "'";
            baseQuery1 += " AND " + chk + "country = '" + country + "'";
        }
        if (!string.IsNullOrEmpty(keyword))
        {
            baseQuery += " AND (" + chk + "name LIKE '%" + keyword + "%' OR " + chk + "code LIKE '%" + keyword + "%')";
            baseQuery1 += " AND (" + chk + "name LIKE '%" + keyword + "%' OR " + chk + "code LIKE '%" + keyword + "%')";
        }


        

        DataSet countDs = cc.joinselect(baseQuery1);
      
        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            totalRecords = int.Parse(countDs.Tables[0].Rows[0]["TotalCount"].ToString());
        }

        totalPages = (int)Math.Ceiling((double)totalRecords / size);

        if (index >= 0 && size > 0)
        {
            baseQuery += " ORDER BY s.scheme_id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        }
       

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

            foreach (DataRow row in originalTable.Rows)
            {
                customTable.Rows.Add(
                    row["name"],
                    row["id"],
                    user_type,
                    scheme_id,
                    row["location"],
                    row["district"],
                    row["address"],
                    row["state"],
                    row["code"],
                    row["point"]
                );
            }

            // Create Excel file for download
            using (XLWorkbook workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(customTable, "Sheet1");

                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=usertype_report.xlsx");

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
