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
        if (Request.QueryString["user_type"] != null)
        {
            user_type = Request.QueryString["user_type"];
        }

        if (Request.QueryString["scheme_id"] != null)
        {
            scheme_id = Request.QueryString["scheme_id"];
        }

        string query1;

        query1 = @"SELECT 
        st.sub_carton,
        st.scheme_id,
        st.art_no,
        st.size,
        st.color,
        st.added_on,
        r.name,
        r.code,
        r.address,
r.district,
		r.state,
        st.user_id
    FROM 
        tbl_scheme_transfer st
    INNER JOIN 
        tbl_retailers r ON st.user_id = r.id
    WHERE 
        st.user_type = '" + user_type + @"' and st.scheme_id='" + scheme_id + @"'
    GROUP BY 
        st.sub_carton, 
        st.scheme_id, 
        st.art_no, 
        st.size, 
        st.color, 
        st.added_on, 
        r.name, 
        r.code,
r.district,
		r.state,
        st.user_id,
        r.address;";

        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            // Create an Excel workbook using ClosedXML
            using (XLWorkbook workbook = new XLWorkbook())
            {
                // Add a DataTable to the workbook
                DataTable dt = ds.Tables[0];
                workbook.Worksheets.Add(dt, "Sheet1");

                // Prepare the response
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=scheme_reward_points.xlsx");

                using (System.IO.MemoryStream memoryStream = new System.IO.MemoryStream())
                {
                    // Save the workbook to the MemoryStream
                    workbook.SaveAs(memoryStream);
                    memoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }
        else
        {
            json = "{'status':false,'Message' :'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }
}
