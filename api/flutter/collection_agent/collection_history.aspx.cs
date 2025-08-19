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
        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }
        if (Request.Form["retailer_id"] != null)
        {
            retailer_id = Request.Form["retailer_id"];
        }
        if (Request.Form["from_date"] != null)
        {
            from_date = Request.Form["from_date"];
        }
        if (Request.Form["to_date"] != null)
        {
            to_date = Request.Form["to_date"];
        }

        string query1 = @"SELECT 
    rc.id,
    rc.scheme_id,
    rc.retailer_id,
    r.name AS retailer,
    r.location,
    r.code,
    r.state,
    r.district,
    rc.collectionagent_id,
    c.name AS collectionagent,
    rc.weight,
    SUM(rc.quantity) AS total_products,
    rc.added_on,
    rc.image
FROM tbl_retailer_scheme2025_returncollected rc 
LEFT JOIN tbl_retailers r ON rc.retailer_id = r.id
LEFT JOIN tbl_scheme_collectionagent c ON rc.collectionagent_id = c.id
    WHERE (1=1)";

    
        if (!string.IsNullOrEmpty(retailer_id))
        {
            query1 += " AND rc.retailer_id = '" + retailer_id + "' ";
        }
        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND rc.collectionagent_id = '" + id + "' ";
        }

        //date filteration
        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        {
            query1 += " AND cast(rc.added_on as date)   >= '" + from_date + "' AND cast(rc.added_on as date)  <= '" + to_date + "' ";
        }
        //
        query1 += @"GROUP BY 
    rc.id,
    rc.scheme_id,
    rc.retailer_id,
    r.name,
    r.location,
    r.code,
    r.state,
    r.district,
    rc.collectionagent_id,
    c.name,
    rc.weight,
    rc.added_on,
    rc.image";

        DataSet ds = cc.joinselect(query1);
      
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["image"].ToString();

                string path = !string.IsNullOrEmpty(imagePath)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/collection_agent/" + imagePath
                    : "";

                string retId = ds.Tables[0].Rows[i]["retailer_id"].ToString();

                json += "{";
                json += "'retailer_id': '" + retId + "',";
                json += "'scheme_id': '" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "',";
                json += "'retailer': '" + ds.Tables[0].Rows[i]["retailer"].ToString() + "',";

                json += "'collectionagent_id': '" + ds.Tables[0].Rows[i]["collectionagent_id"].ToString() + "',";
                json += "'collectionagent': '" + ds.Tables[0].Rows[i]["collectionagent"].ToString() + "',";

                json += "'image': '" + path + "',";

                json += "'location': '" + ds.Tables[0].Rows[i]["location"].ToString() + "',";
                json += "'code': '" + ds.Tables[0].Rows[i]["code"].ToString() + "',";
                json += "'state': '" + ds.Tables[0].Rows[i]["state"].ToString() + "',";
                json += "'district': '" + ds.Tables[0].Rows[i]["district"].ToString() + "',";
                json += "'total_products': '" + ds.Tables[0].Rows[i]["total_products"].ToString() + "',";
                json += "'weight': '" + ds.Tables[0].Rows[i]["weight"].ToString() + "',";
                json += "'date': '" + ds.Tables[0].Rows[i]["added_on"].ToString() + "'";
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