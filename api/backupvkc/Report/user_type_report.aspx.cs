//using DocumentFormat.OpenXml.Office2010.Excel;
//using Newtonsoft.Json;
//using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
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
    string qr_code = "", user_type = "", scheme_id = "", state = "", country = "",  keyword = "",district="";


    protected void Page_Load(object sender, EventArgs e)
    {
      // chk_tocken();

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
        int size = 100;

        // Retrieve pagination parameters
        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }

        if (Request.Form["scheme_id"] != null)
        {
            scheme_id = Request.Form["scheme_id"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"];
        }
        if (Request.Form["country"] != null)
        {
            country = Request.Form["country"];
        }
        if (Request.Form["district"] != null)
        {
            district = Request.Form["district"];
        }
        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }

        string baseQuery = @"SELECT DISTINCT
    s.scheme_id,
s.user_id,
s.user_type,
    CASE
        WHEN s.user_type = 'dealer' THEN d.name
        WHEN s.user_type = 'subdealer' THEN sd.name
        WHEN s.user_type = 'retailer' THEN r.name
    END AS name,
    CASE
        WHEN s.user_type = 'dealer' THEN d.address
        WHEN s.user_type = 'subdealer' THEN sd.address
        WHEN s.user_type = 'retailer' THEN r.address
    END AS address,
    CASE
        WHEN s.user_type = 'dealer' THEN d.location
        WHEN s.user_type = 'subdealer' THEN sd.location
        WHEN s.user_type = 'retailer' THEN r.location
    END AS location,
 CASE
        WHEN s.user_type = 'dealer' THEN d.district
        WHEN s.user_type = 'subdealer' THEN sd.district
        WHEN s.user_type = 'retailer' THEN r.district
    END AS district,
    CASE
        WHEN s.user_type = 'dealer' THEN d.state
        WHEN s.user_type = 'subdealer' THEN sd.state
        WHEN s.user_type = 'retailer' THEN r.state
    END AS state,
    (SELECT SUM(point) 
     FROM tbl_scheme_transfer 
     WHERE scheme_id = '" + scheme_id+"' AND user_type = '"+user_type+@"' and user_id=r.id) AS point
FROM tbl_scheme_transfer s
LEFT JOIN tbl_dealers d ON s.user_id = d.id AND s.user_type = 'dealer'
LEFT JOIN tbl_subdealers sd ON s.user_id = sd.id AND s.user_type = 'subdealer'
LEFT JOIN tbl_retailers r ON s.user_id = r.id AND s.user_type = 'retailer'
WHERE s.scheme_id = '"+scheme_id+@"'
AND s.user_type = '"+user_type+@"'";

       

        string chk = "r.";
        if (user_type.ToLower() == "dealer")
        {
            chk = "d.";
        }
        else if (user_type.ToLower() == "subdealer")
        {
            chk = "sd.";
        }

        if (Request.Form["state"] != null)
        {
            baseQuery += " and " + chk + "state='" + Request.Form["state"] + "' ";
        }
        if (Request.Form["district"] != null)
        {
            baseQuery += " and " + chk + "district='" + Request.Form["district"] + "'";
        }
        if (Request.Form["country"] != null)
        {
            baseQuery += " and " + chk + "country='" + Request.Form["country"] + "'";
        }

        //if (Request.Form["keyword"] != null)
        //{
        //    //baseQuery += " and " + chk + "keyword = '" + Request.Form["keyword"] + "%' OR d.code LIKE '%" + Request.Form["keyword"] + @"%'";
        //    baseQuery += "AND d.name LIKE '%" + Request.Form["keyword"] + "%' OR d.code LIKE '%" + Request.Form["keyword"] + @"%'";

        //    baseQuery += "AND sd.name LIKE '%" + Request.Form["keyword"] + "%' OR sd.code LIKE '%" + Request.Form["keyword"] + @"%'";
        //    baseQuery += "AND r.name LIKE '%" + Request.Form["keyword"] + "%' OR r.code LIKE '%" + Request.Form["keyword"] + @"%'";
        //}
        if (Request.Form["keyword"] != null)
        {
            string keyword = Request.Form["keyword"];
            baseQuery += " AND (";

            if (chk == "d.")
            {
                baseQuery += "d.name LIKE '%" + keyword + "%' OR d.code LIKE '%" + keyword + "%'";
            }
            else if (chk == "sd.")
            {
                baseQuery += "sd.name LIKE '%" + keyword + "%' OR sd.code LIKE '%" + keyword + "%'";
            }
            else if (chk == "r.")
            {
                baseQuery += "r.name LIKE '%" + keyword + "%' OR r.code LIKE '%" + keyword + "%'";
            }

            baseQuery += ")";
        }

        string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + baseQuery + ") AS CountQuery";

        DataSet countDs = cc.joinselect(countQuery);
        int totalCount = countDs.Tables[0].Rows.Count > 0 ? Convert.ToInt32(countDs.Tables[0].Rows[0]["TotalCount"]) : 0;

        baseQuery += " ORDER BY s.scheme_id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        //Response.Write(baseQuery);
        //return;
        DataSet ds = cc.joinselect(baseQuery);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','totalCount':" + totalCount + ",'page':" + index + ",'data':[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'name':'" + ds.Tables[0].Rows[i]["name"].ToString() +
                         "','user_id':'" + ds.Tables[0].Rows[i]["user_id"].ToString() +
                      "','user_type':'" + ds.Tables[0].Rows[i]["user_type"].ToString() +

                        "','scheme_id':'" + ds.Tables[0].Rows[i]["scheme_id"].ToString() +
                        "','location':'" + ds.Tables[0].Rows[i]["location"].ToString() +
                         "','district':'" + ds.Tables[0].Rows[i]["district"].ToString() +

                        "','address':'" + ds.Tables[0].Rows[i]["address"].ToString() +
                        "','state':'" + ds.Tables[0].Rows[i]["state"].ToString() +

                        "','point':'" + ds.Tables[0].Rows[i]["point"].ToString() + "'},";
            }
            json = json.TrimEnd(',');
            json += "]}";

            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            json = "{'status':false,'Message' :'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        return;
    }


}
