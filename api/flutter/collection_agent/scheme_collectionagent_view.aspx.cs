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
    string id = "";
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

        string query1 = @"select id,name,phone_no,username,password from tbl_scheme_collectionagent where delete_status=0";
       
        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND id = '" + id + "' ";
        }
        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'name': '" + ds.Tables[0].Rows[i]["name"].ToString() + "',";
                json += "'id': '" + ds.Tables[0].Rows[i]["id"].ToString() + "',";

                json += "'phone': '" + ds.Tables[0].Rows[i]["phone_no"].ToString() + "',";
                json += "'username': '" + ds.Tables[0].Rows[i]["username"].ToString() + "',";
                json += "'password': '" + ds.Tables[0].Rows[i]["password"].ToString() + "'},";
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