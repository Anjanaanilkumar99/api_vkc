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
    string to_date = "";
    string from_date = "";
    string state ="";
    string claim_data = "";
    string id = "";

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
        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }
        if (Request.Form["from_date"] != null)
        {
            from_date = Request.Form["from_date"];
        }

        if (Request.Form["to_date"] != null)
        {
            to_date = Request.Form["to_date"];
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"];
        }
        if (Request.Form["claim_data"] != null)
        {
            claim_data = Request.Form["claim_data"];
        }
        string querry1 = @"SELECT id, name, date_frm, date_to, states, dealer_point, subdealer_point, retailer_point, country,
                 actual_enddate_transfer, claim_date, banner 
                 FROM tbl_scheme
                 WHERE delete_status = 0";

        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        {
            querry1 += " AND cast(date_frm as date)   >= '" + from_date + "' AND cast(date_to as date)  <= '" + to_date + "' ";
        }
        else if (!string.IsNullOrEmpty(from_date))
        {
            querry1 += " AND cast(date_frm as date)  >= '" + from_date + "' ";
        }
        else if (!string.IsNullOrEmpty(to_date))
        {
            querry1 += " AND cast(date_to as date) <= '" + to_date + "' ";
        }

        else if (!string.IsNullOrEmpty(id))
        {
            querry1 += " AND id = '" + id + "' ";
        }

        else
        {
            string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
            querry1 += " AND '" + currentDate + "' BETWEEN date_frm AND date_to";
        }


        if (!string.IsNullOrEmpty(state))
        {
            querry1 += " and states like '%" + safesql.SafeSqlLiterall(state.TrimEnd(' ').TrimStart(' '), 2) + "%' ";
        }

        if (!string.IsNullOrEmpty(claim_data))
        {
            querry1 += " AND claim_date = '" + claim_data + "' ";
        }
        //Response.Write (querry1);
        //return;


        querry1 += " ORDER BY id DESC";  

        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["banner"].ToString();
                string path = "";
                if (imagePath != "")
                    path = "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/scheme/" + imagePath + "";

                json += "{'id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "'," +
                        "'name':'" + ds.Tables[0].Rows[i]["name"].ToString() + "'," +
                        "'date_frm':'" + ds.Tables[0].Rows[i]["date_frm"].ToString() + "'," +
                        "'date_to':'" + ds.Tables[0].Rows[i]["date_to"].ToString() + "'," +
                        "'states':'" + ds.Tables[0].Rows[i]["states"].ToString() + "'," +
                        "'dealer_point':'" + ds.Tables[0].Rows[i]["dealer_point"].ToString() + "'," +
                        "'subdealer_point':'" + ds.Tables[0].Rows[i]["subdealer_point"].ToString() + "'," +
                        "'retailer_point':'" + ds.Tables[0].Rows[i]["retailer_point"].ToString() + "'," +
                        "'country':'" + ds.Tables[0].Rows[i]["country"].ToString() + "'," +
                        "'actual_enddate_transfer':'" + ds.Tables[0].Rows[i]["actual_enddate_transfer"].ToString() + "'," +
                        "'claim_date':'" + ds.Tables[0].Rows[i]["claim_date"].ToString() + "'," +
                        "'banner':'" + ds.Tables[0].Rows[i]["banner"].ToString() + "','banner_path':'"+path+"'},";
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
            ds.Dispose();
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}
