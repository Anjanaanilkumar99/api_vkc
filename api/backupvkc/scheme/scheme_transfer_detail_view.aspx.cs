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
    string scheme_id = "", type = "", user_id = "", from_date = "", to_date;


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
            type = Request.Form["user_type"];
        }

        if (Request.Form["from_date"] != null)
        {
            from_date = Request.Form["from_date"];
        }

        if (Request.Form["to_date"] != null)
        {
            to_date = Request.Form["to_date"];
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

       
            querry1 = @"SELECT 
            user_type,
            scheme_id,
            user_id,
            master_carton,
            sub_carton,
            art_no,
            color,
            size,
            unique_id,
            qty,
             point,
            added_on,sap_code
        FROM 
            tbl_scheme_transfer
        WHERE 
            delete_status = 0 
            AND user_type ='"+type+"'";


        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        {
            querry1 += " AND CAST(added_on as date) >= '" + from_date + "' AND CAST(added_on as date)<= '" + to_date + "' ";
        }
        if (!string.IsNullOrEmpty(scheme_id))
            {
                querry1 += " AND scheme_id = '" + scheme_id + "' ";
            }
            if (!string.IsNullOrEmpty(user_id))
            {
                querry1 += " AND user_id = '" + user_id + "' ";
            }



        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'scheme_id':'" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "','user_id':'" + ds.Tables[0].Rows[i]["user_id"].ToString() + "','master_carton':'" + ds.Tables[0].Rows[i]["master_carton"].ToString() + "','sub_carton':'" + ds.Tables[0].Rows[i]["sub_carton"].ToString() + "'," +
                    "'art_no':'" + ds.Tables[0].Rows[i]["art_no"].ToString() + "','color':'" + ds.Tables[0].Rows[i]["color"].ToString() + "','size':'" + ds.Tables[0].Rows[i]["size"].ToString() + "','unique_id':'" + ds.Tables[0].Rows[i]["unique_id"].ToString() + "','added_on':'" + ds.Tables[0].Rows[i]["added_on"].ToString() + "'," +
                    "'sap_code':'" + ds.Tables[0].Rows[i]["sap_code"].ToString() + "','qty':'" + ds.Tables[0].Rows[i]["qty"].ToString() + "','point':'" + ds.Tables[0].Rows[i]["point"].ToString() + "'";
               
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
