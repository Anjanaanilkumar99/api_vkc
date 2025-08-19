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
    string id = "", retailer_id = "", district="", collectionagent_id="", status="";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }


    public void getdata()
    {
        string schemeid = "";

        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }
        if (Request.Form["retailer_id"] != null)
        {
            retailer_id = Request.Form["retailer_id"];
        }
        //fetching schemeid
        string querry1 = "select scheme_id from tbl_retailer_scheme2025 where  retailer_id='" + Request.Form["retailer_id"].ToString() + "'"; //total coupon
        DataSet dss1 = cc.joinselect(querry1);

        if (dss1.Tables[0].Rows.Count > 0)
        {
            schemeid = dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

        }
        dss1.Dispose();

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
(SELECT sum(return_pair) FROM tbl_scheme_transfer t WHERE t.user_id = rs.retailer_id and t.scheme_id='"+schemeid+@"') AS
total_products,
(SELECT sum(quantity) FROM tbl_retailer_scheme2025_returncollected rc WHERE rc.retailer_id = rs.retailer_id 
and rc.scheme_id='"+schemeid+@"') AS collected_products,
(SELECT sum(return_pair) FROM tbl_scheme_transfer t WHERE t.user_id = rs.retailer_id AND t.return_status = 'pending' and
t.scheme_id='"+schemeid+@"') AS pending_products
FROM tbl_retailer_scheme2025 rs
LEFT JOIN tbl_retailers r ON rs.retailer_id = r.id
LEFT JOIN tbl_scheme_collectionagent c ON rs.collectionagent_id = c.id
    WHERE rs.delete_status = 0";

        if (!string.IsNullOrEmpty(retailer_id))
        {
            query1 += " AND rs.retailer_id = '" + retailer_id + "' ";
        }
        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND rs.collectionagent_id = '" + id + "' ";
        }

        DataSet ds = cc.joinselect(query1);
      
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string retId = ds.Tables[0].Rows[i]["retailer_id"].ToString();

                json += "{";
                json += "'retailer_id': '" + retId + "',";
               json += "'scheme_id': '" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "',";
                json += "'retailer': '" + ds.Tables[0].Rows[i]["retailer"].ToString() + "',";
                json += "'location': '" + ds.Tables[0].Rows[i]["location"].ToString() + "',";
                json += "'code': '" + ds.Tables[0].Rows[i]["code"].ToString() + "',";
                json += "'state': '" + ds.Tables[0].Rows[i]["state"].ToString() + "',";
                json += "'district': '" + ds.Tables[0].Rows[i]["district"].ToString() + "',";
                json += "'total_products': '" + ds.Tables[0].Rows[i]["total_products"].ToString() + "',";
                json += "'pending_products': '" + ds.Tables[0].Rows[i]["pending_products"].ToString() + "',";
                json += "'collected_products': '" + ds.Tables[0].Rows[i]["collected_products"].ToString() + "',";

                string query2 = @"SELECT 
    sum(return_pair) AS quantity, 
    FORMAT(claim_date, 'dd/MM/yyyy') AS date
FROM tbl_scheme_transfer 
WHERE user_id = '"+retailer_id+@"' AND return_status = 'collected'
GROUP BY FORMAT(claim_date, 'dd/MM/yyyy')";

                DataSet dsc = cc.joinselect(query2);
              
                json += "'collected_items': [";

                for (int j = 0; j < dsc.Tables[0].Rows.Count; j++)
                {
                    json += "{";
                    json += "'quantity': '" + dsc.Tables[0].Rows[j]["quantity"].ToString() + "',";
                    json += "'date': '" + dsc.Tables[0].Rows[j]["date"].ToString() + "'";
                    json += "},"; 
                }

                json = json.TrimEnd(','); 
                json += "]"; 

                json += "},"; 
            }

            json = json.TrimEnd(','); 
            json += "]}";

            ds.Dispose();
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            ds.Dispose();
            json = "{'status': false, 'Message': 'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}