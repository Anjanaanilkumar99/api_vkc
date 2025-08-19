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
    string user_id = "", user_type="", state="", datacollection_id="";
    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();

        getdata();
    }


    public void getdata()
    {
        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"];
        }
        if (Request.Form["datacollection_id"] != null)
        {
            datacollection_id = Request.Form["datacollection_id"];
        }

        // Step 1: Check if user already submitted data
        string checkQuery = "SELECT COUNT(*) FROM tbl_scheme_datacollected WHERE 1=1";

        if (!string.IsNullOrEmpty(user_id))
        {
            checkQuery += " AND user_id = '" + user_id + "'";
        }
        if (!string.IsNullOrEmpty(user_type))
        {
            checkQuery += " AND user_type = '" + user_type + "'";
        }
        if (!string.IsNullOrEmpty(datacollection_id))
        {
            checkQuery += " AND datacollection_id = '" + datacollection_id + "'";
        }

        DataSet checkDs = cc.joinselect(checkQuery);

        if (checkDs.Tables[0].Rows.Count > 0 && Convert.ToInt32(checkDs.Tables[0].Rows[0][0]) > 0)
        {
            // Data already collected, do not return questions
            json = "{'status': false, 'Message': 'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        // Step 2: Fetch data from tbl_datacollection if user hasn't answered yet
        string query1 = @"SELECT * FROM tbl_datacollection WHERE delete_status = 0";

        if (!string.IsNullOrEmpty(user_type))
        {
            query1 += " AND type = '" + user_type + "'";
        }
        if (!string.IsNullOrEmpty(state))
        {
            query1 += " AND state = '" + state + "'";
        }

        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["image"].ToString();

                string path = !string.IsNullOrEmpty(imagePath)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/data_collection/" + imagePath
                    : "";

                json += "{'state': '" + ds.Tables[0].Rows[i]["state"].ToString() + "',";
                json += "'id': '" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                json += "'type': '" + ds.Tables[0].Rows[i]["type"].ToString() + "',";
                json += "'title': '" + ds.Tables[0].Rows[i]["title"].ToString() + "',";
                json += "'description': '" + ds.Tables[0].Rows[i]["description"].ToString() + "',";
                json += "'image': '" + path + "',";
                json += "'question': '" + ds.Tables[0].Rows[i]["question"].ToString() + "'},";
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