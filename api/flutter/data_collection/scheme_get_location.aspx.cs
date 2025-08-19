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
    string id = "", state="", latitude="", longitude="", location = "", collectionagent_id="", pincode = "", type="", kilometer="", keyword = "";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }


    public void getdata()
    {
        string schemeid = "";
        type = !string.IsNullOrEmpty(Request.Form["type"]) ? Request.Form["type"] : "";
        latitude = !string.IsNullOrEmpty(Request.Form["lattitude"]) ? Request.Form["lattitude"] : "";
        longitude = !string.IsNullOrEmpty(Request.Form["longitude"]) ? Request.Form["longitude"] : "";

        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }
        if (Request.Form["latitude"] != null)
        {
            latitude = Request.Form["latitude"];
        }
        if (Request.Form["longitude"] != null)
        {
            longitude = Request.Form["longitude"];
        }
      
        if (Request.Form["kilometer"] != null)
        {
            kilometer = Request.Form["kilometer"].ToString();
        }

        if (Request.Form["pincode"] != null)
        {
            pincode = Request.Form["pincode"].ToString();
        }
        // pincode is mandatory when lat and long is not provided
        if (string.IsNullOrEmpty(latitude) || string.IsNullOrEmpty(longitude))
        {
            if (string.IsNullOrEmpty(pincode))
            {
                json = "{\"status\": false, \"Message\": \"Pincode is required when latitude and longitude are not provided.\"}";
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
                return;
            }
        }


        string query1 = @"
SELECT 
    r.name as retailer,
    r.code,
    r.location,
    r.state,
    r.district,
    r.latitude,
    r.longitude,
r.pincode,
rs.retailer_id,
rs.discount,
rs.discount_value";
       
        if (!string.IsNullOrEmpty(latitude) && !string.IsNullOrEmpty(longitude))
        {
            if (string.IsNullOrEmpty(kilometer))
                kilometer = "10";

            query1 += @",
    isnull(convert(decimal(18,2),
        (ACOS(
            SIN(PI() * (convert(float,'" + latitude + @"') / 180.0) ) * SIN(PI() * (convert(float, nullif(r.latitude,'')) / 180.0)) +
            COS(PI() * (convert(float,'" + latitude + @"') / 180.0) ) * COS(PI() * (convert(float, nullif(r.latitude,'')) / 180.0)) *
            COS(PI() * (convert(float, nullif(r.longitude,'')) / 180.0) - PI() * (convert(float,'" + longitude + @"') / 180.0))
        ) * 6371)), '0') AS distance ";
        }
        else
        {
            query1 += @", '0' AS distance ";
        }

        query1 += @"
FROM tbl_retailer_scheme2025 rs
LEFT JOIN tbl_retailers r ON rs.retailer_id = r.id
WHERE r.delete_status <> 1 
    AND isnull(r.latitude,'') != '' 
    AND isnull(r.longitude,'') != '' ";

        if (!string.IsNullOrEmpty(pincode))
        {
            query1 += " AND r.pincode = '" + pincode + "' ";
        }


        if (!string.IsNullOrEmpty(latitude) && !string.IsNullOrEmpty(longitude))
        {
            query1 += @" AND ACOS(
            SIN(PI() * (convert(float,'" + latitude + @"') / 180.0) ) * SIN(PI() * (convert(float, r.latitude) / 180.0)) +
            COS(PI() * (convert(float,'" + latitude + @"') / 180.0) ) * COS(PI() * (convert(float, r.latitude) / 180.0)) *
            COS(PI() * (convert(float, r.longitude) / 180.0) - PI() * (convert(float,'" + longitude + @"') / 180.0))
        ) * 6371 < convert(float,'" + kilometer + "')";
        }

        //keyword
        if (!string.IsNullOrEmpty(keyword))
        {
            query1 += " AND (r.name LIKE '%" + keyword + "%' OR r.mobile LIKE '%" + keyword + "%') ";
        }

        //
        query1 += " ORDER BY distance ASC";


        DataSet ds = cc.joinselect(query1);
       
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{";
                json += "'retailer': '" + ds.Tables[0].Rows[i]["retailer"].ToString() + "',";
                json += "'location': '" + ds.Tables[0].Rows[i]["location"].ToString() + "',";
                json += "'code': '" + ds.Tables[0].Rows[i]["code"].ToString() + "',";
                json += "'state': '" + ds.Tables[0].Rows[i]["state"].ToString() + "',";
                json += "'district': '" + ds.Tables[0].Rows[i]["district"].ToString() + "',";
                json += "'discount': '" + ds.Tables[0].Rows[i]["discount"].ToString() + "',";
                json += "'discount_value': '" + ds.Tables[0].Rows[i]["discount_value"].ToString() + "',";
                json += "'distance': '" + ds.Tables[0].Rows[i]["distance"].ToString() + "',";

                json += "'latitude': '" + ds.Tables[0].Rows[i]["latitude"].ToString() + "',";
                json += "'longitude': '" + ds.Tables[0].Rows[i]["longitude"].ToString() + "'";
              
                json += "},";
            }

            json = json.TrimEnd(',');
            json += "]}";
        }
        else
        {
            json = "{'status': false, 'Message': 'No data found!'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}