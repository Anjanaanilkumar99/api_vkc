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
    string state = "";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }

   

    public void getdata()
    {
        string user_id = "";
        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
        }
      

        string collectionagent_id = "";
        string collectionagent_name = "";
        string retailername = "";
        string retailerid = "",id="", discount_value="", discount="",status="", answer1="", answer2="";
        string enableedit = "yes";
        if (Request.Form["collectionagent_id"] != null)
        {
            collectionagent_id = Request.Form["collectionagent_id"];
        }
        // Check for retailer scheme data
        if (!string.IsNullOrEmpty(user_id))
        {
            
            string checkExistingQuery = @"SELECT top 1 id FROM tbl_scheme_transfer 
WHERE user_id = '" + user_id + @"' AND delete_status = 0 and month(added_on)="+DateTime.Now.Month+" and year(added_on)="+DateTime.Now.Year+"";
            DataSet dsCheck = cc.joinselect(checkExistingQuery);
            if (dsCheck.Tables[0].Rows.Count > 0)
            {
                enableedit = "no";
            }


                string query = @"SELECT rs.id,rs.collectionagent_id, c.name,r.name as retailer,rs.retailer_id,rs.discount,rs.discount_value,rs.status,rs.answer1,rs.answer2
                         FROM tbl_retailer_scheme2025 rs 
                         LEFT JOIN tbl_scheme_collectionagent c ON rs.collectionagent_id = c.id 
                         LEFT JOIN tbl_retailers r ON rs.retailer_id = r.id 

                         WHERE rs.retailer_id = '" + user_id + "' AND rs.delete_status = 0";

            DataSet ds = cc.joinselect(query);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                collectionagent_id = ds.Tables[0].Rows[0]["collectionagent_id"].ToString();
                collectionagent_name = ds.Tables[0].Rows[0]["name"].ToString();
                retailername = ds.Tables[0].Rows[0]["retailer"].ToString();
                retailerid = ds.Tables[0].Rows[0]["retailer_id"].ToString();
                id = ds.Tables[0].Rows[0]["id"].ToString();
                answer1 = ds.Tables[0].Rows[0]["answer1"].ToString();
                answer2 = ds.Tables[0].Rows[0]["answer2"].ToString();
                discount = ds.Tables[0].Rows[0]["discount"].ToString();
                discount_value = ds.Tables[0].Rows[0]["discount_value"].ToString();
                retailerid = ds.Tables[0].Rows[0]["retailer_id"].ToString();
                status = ds.Tables[0].Rows[0]["status"].ToString();

            }
        }

        // Build JSON response
        string json = "{'status':true,'Message':'Success.','data':[";
        json += "{'name':'Retailer scheme',";
        json += "'description':'',";
        json += "'enableedit':'"+ enableedit + "',";
        json += "'image':'http://newtest.vkcparivar.com/uploads/zero_reg_banner.png',";
        json += "'image1':'http://newtest.vkcparivar.com/uploads/zero_pending_reg_banner.png',";


        // If collection agent data exists, include it
        if (!string.IsNullOrEmpty(collectionagent_id))
        {
            json += "'collectionagent_id':'" + collectionagent_id + "',";
            json += "'collectionagent':'" + collectionagent_name + "',";
            json += "'retailer_id':'" + retailerid + "',";

            json += "'retailer':'" + retailername + "',";
            json += "'id':'" + id + "',";
            json += "'answer1':'" + answer1 + "',";
            json += "'answer2':'" + answer2 + "',";
            json += "'discount':'" + discount + "',";
            json += "'discount_value':'" + discount_value + "',";
            json += "'status':'" + status + "',";

        }

        // Add discounts
        json += "'discounts':[";
        json += "{'discount':'0%','value':'0'},";
        json += "{'discount':'2.5%','value':'0.25'},";
        json += "{'discount':'5%','value':'0.5'},";
        json += "{'discount':'7.5%','value':'0.75'},";
        json += "{'discount':'10%','value':'1'}";
        json += "]}"; // close inner object

        json += "]}"; // close array and object

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }



}