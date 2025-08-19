using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
     string querry, from_date, to_date, user_type;
   
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {
        string from_date = "";
        string to_date = "";
        string user_type = "";
        string state = "";

        if (Request.Form["from_date"] != null)
        {
            from_date = Request.Form["from_date"];
        }
        if (Request.Form["to_date"] != null)
        {
            to_date = Request.Form["to_date"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"];
        }

        string querry1 = "SELECT * FROM tbl_inapp_notification WHERE delete_status = 0";

        // ✅ Apply date filter correctly once
        DateTime fromDateParsed, toDateParsed;
        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date)
            && DateTime.TryParse(from_date, out fromDateParsed)
            && DateTime.TryParse(to_date, out toDateParsed))
        {
            string fromFormatted = fromDateParsed.ToString("yyyy-MM-dd");
            string toFormatted = toDateParsed.ToString("yyyy-MM-dd");

            querry1 += " AND CAST(from_date AS date) >= '" + fromFormatted + "' AND CAST(to_date AS date) <= '" + toFormatted + "'";
        }

        if (!string.IsNullOrEmpty(user_type))
        {
            querry1 += " AND user_type LIKE '%" + user_type + "%'";
        }


        if (!string.IsNullOrEmpty(state))
        {
            querry1 += " AND state LIKE '%" + state + "%'";
        }


        querry1 += " ORDER BY id DESC";

        DataSet ds = cc.joinselect(querry1);
      

        if (ds.Tables[0].Rows.Count > 0)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("{\"status\":true,\"Message\":\"Success.\",\"data\":[");

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["image"].ToString() ?? "";
                string path = imagePath != ""
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/in_app_notification/" + imagePath
                    : "";

                sb.Append("{\"id\":\"" + ds.Tables[0].Rows[i]["id"].ToString() +
                          "\",\"state\":\"" + ds.Tables[0].Rows[i]["state"].ToString() +
                          "\",\"image\":\"" + ds.Tables[0].Rows[i]["image"].ToString() +
                          "\",\"image_path\":\"" + path +
                          "\",\"user_type\":\"" + ds.Tables[0].Rows[i]["user_type"].ToString() +
                          "\",\"from_date\":\"" + ds.Tables[0].Rows[i]["from_date"].ToString() +
                          "\",\"to_date\":\"" + ds.Tables[0].Rows[i]["to_date"].ToString() +
                          "\",\"addedon\":\"" + ds.Tables[0].Rows[i]["added_on"].ToString() +
                          "\"},");
            }

            string json = sb.ToString().TrimEnd(',') + "]}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            string json = "{\"status\":false,\"Message\":\"No data found!\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}