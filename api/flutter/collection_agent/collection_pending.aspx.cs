using DocumentFormat.OpenXml.Drawing.Charts;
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
    string id = "", retailer_id = "", district = "", collectionagent_id = "", status = "", from_date="", to_date="", country="",state="";
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        getdata();
    }

    public void getdata()
    {
        string type = Request.Form["type"];
        //string id = Request.Form["id"];
        string retailer_id = Request.Form["retailer_id"];
        string from_date = Request.Form["from_date"];
        string to_date = Request.Form["to_date"];
        string country = Request.Form["country"];
        string state = Request.Form["state"];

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
        SUM(CASE WHEN st.return_pair != 0 THEN 1 ELSE 0 END) AS total_return_pairs
    FROM tbl_retailer_scheme2025 rs
     LEFT JOIN tbl_scheme_transfer st  ON rs.retailer_id = st.user_id   AND st.scheme_id = '142'
    LEFT JOIN tbl_scheme_collectionagent sc ON rs.collectionagent_id = sc.id
    LEFT JOIN tbl_retailers r ON rs.retailer_id = r.id
    WHERE 1=1";

        if (!string.IsNullOrEmpty(country))
            query1 += " AND r.country = '" + country + "' ";

        if (!string.IsNullOrEmpty(state))
            query1 += " AND r.state = '" + state + "' ";

    
        query1 += @" GROUP BY 
        sc.name, sc.id, r.name, r.id, r.code, r.location, r.district, r.state";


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

        if (!string.IsNullOrEmpty(country))
            query2 += " AND r.country = '" + country + "' ";

        if (!string.IsNullOrEmpty(state))
            query2 += " AND r.state = '" + state + "' ";

        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
            query2 += " AND CAST(rc.addedon AS date) >= '" + from_date + "' AND CAST(rc.addedon AS date) <= '" + to_date + "' ";

        query2 += @" GROUP BY rc.id, rc.scheme_id, rc.retailer_id,
        r.name, r.location, r.code, r.district, r.state,
        rc.collectionagent_id, c.name, rc.addedon";


        // Choose query
        string finalQuery = (type == "pending") ? query2 : query1;

        DataSet ds = cc.joinselect(finalQuery);

        if (ds.Tables[0].Rows.Count > 0)
        {
            var rows = new List<Dictionary<string, object>>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                var row = new Dictionary<string, object>();
                foreach (DataColumn col in ds.Tables[0].Columns)
                {
                    row[col.ColumnName] = dr[col].ToString();
                }
                rows.Add(row);
            }

            var result = new
            {
                status = true,
                Message = "Success.",
                data = rows
            };

            string json = JsonConvert.SerializeObject(result);
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            var result = new
            {
                status = false,
                Message = "No data found!"
            };

            string json = JsonConvert.SerializeObject(result);
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}