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
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }

      
        if (Request.Form["scheme_id"] != null)
        {
            scheme_id = Request.Form["scheme_id"];
        }
        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
        }


        string querry1;

       
            querry1 = @"SELECT DISTINCT
s.id,
    s.scheme_id,
s.user_id,
s.user_type,
s.art_no,
s.color,
s.size,
s.unique_id,
s.sap_code,
s.qty,
s.added_on,
s.sub_carton,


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
        WHEN s.user_type = 'dealer' THEN d.state
        WHEN s.user_type = 'subdealer' THEN sd.state
        WHEN s.user_type = 'retailer' THEN r.state
    END AS state,
(SELECT SUM(point) 
     FROM tbl_scheme_transfer 
     WHERE scheme_id = '" + scheme_id+"' AND user_type = '"+user_type+@"' and user_id='"+user_id+ @"') AS point
  
FROM tbl_scheme_transfer s

LEFT JOIN tbl_dealers d ON s.user_id = d.id AND s.user_type = 'dealer'
LEFT JOIN tbl_subdealers sd ON s.user_id = sd.id AND s.user_type = 'subdealer'
LEFT JOIN tbl_retailers r ON s.user_id = r.id AND s.user_type = 'retailer'
WHERE  s.scheme_id='" + scheme_id+"' and s.user_id='"+user_id+"' and s.user_type='"+ user_type + "'";

        //if (!string.IsNullOrEmpty(scheme_id))
        //{
        //    querry1 += " AND s.scheme_id = '" + scheme_id + "' ";
        //}
        //if (!string.IsNullOrEmpty(user_id))
        //{
        //    querry1 += " AND s.user_id = '" + user_id + "' ";
        //}
        //Response.Write(querry1);
        //return;
        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "','scheme_id':'" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "','user_id':'" + ds.Tables[0].Rows[i]["user_id"].ToString() + "','user_type':'" + ds.Tables[0].Rows[i]["user_type"].ToString() + "'," +
                    "'art_no':'" + ds.Tables[0].Rows[i]["art_no"].ToString() + "','color':'" + ds.Tables[0].Rows[i]["color"].ToString() + "','size':'" + ds.Tables[0].Rows[i]["size"].ToString() + "','unique_id':'" + ds.Tables[0].Rows[i]["unique_id"].ToString() + "'," +
                    "'sap_code':'" + ds.Tables[0].Rows[i]["sap_code"].ToString() + "','qty':'" + ds.Tables[0].Rows[i]["qty"].ToString() + "','date':'" + ds.Tables[0].Rows[i]["added_on"].ToString() + "','point':'" + ds.Tables[0].Rows[i]["point"].ToString() + "'," +
                    "'name':'" + ds.Tables[0].Rows[i]["name"].ToString() + "','state':'" + ds.Tables[0].Rows[i]["state"].ToString() + "','location':'" + ds.Tables[0].Rows[i]["location"].ToString() + "','address':'" + ds.Tables[0].Rows[i]["address"].ToString() + "','sub_carton':'" + ds.Tables[0].Rows[i]["sub_carton"].ToString() + "'";
               
                json += "},";
            }
            json = json.TrimEnd(',');
            json += "]}";

            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            ds.Dispose();
        }
        else
        {
            json = "{'status':false,'Message' :'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        ds.Dispose();
    }

}
