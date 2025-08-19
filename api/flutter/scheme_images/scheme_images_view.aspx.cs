using DocumentFormat.OpenXml.Wordprocessing;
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
        string user_id = "";
        string scheme_id = "";
        string user_type = "";
        string state = "";
        string country = "";

        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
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

        string querry1 = "select s.id,s.user_id,r.name as retailer,s.user_type,s.scheme_id,sh.name as scheme,s.image1,s.image2,s.image3,s.image4,s.image5,s.created_by,s.added_on,s.created_usertype,r.state,r.country,s.is_uploaded_complete from tbl_scheme_images s left join tbl_scheme sh on s.scheme_id=sh.id left join tbl_retailers r on s.user_id=r.id where s.delete_status=0";

        // ✅ Apply date filter correctly once
       

        if (!string.IsNullOrEmpty(user_type))
        {
            querry1 += " AND s.user_type LIKE '%" + user_type + "%'";
        }

        if (!string.IsNullOrEmpty(user_id))
        {
            querry1 += " AND s.user_id = '" + user_id + "' ";
        }

        if (!string.IsNullOrEmpty(scheme_id))
        {
            querry1 += " AND s.scheme_id LIKE '%" + scheme_id + "%'";
        }


        if (!string.IsNullOrEmpty(state))
        {
            querry1 += " AND r.state LIKE '%" + state + "%'";
        }
        if (!string.IsNullOrEmpty(country))
        {
            querry1 += " AND r.country LIKE '%" + country + "%'";
        }


        querry1 += " ORDER BY id DESC";

        DataSet ds = cc.joinselect(querry1);
      

        if (ds.Tables[0].Rows.Count > 0)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("{\"status\":true,\"Message\":\"Success.\",\"data\":[");

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string schemeId = ds.Tables[0].Rows[i]["scheme_id"].ToString();

                string imagePath1 = ds.Tables[0].Rows[i]["image1"].ToString() ?? "";
                string path1 = !string.IsNullOrEmpty(imagePath1)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/scheme_images/" + schemeId + "/" + imagePath1
                    : "";

                string imagePath2 = ds.Tables[0].Rows[i]["image2"].ToString() ?? "";
                string path2 = !string.IsNullOrEmpty(imagePath2)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/scheme_images/" + schemeId + "/" + imagePath2
                    : "";

                string imagePath3 = ds.Tables[0].Rows[i]["image3"].ToString() ?? "";
                string path3 = !string.IsNullOrEmpty(imagePath3)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/scheme_images/" + schemeId + "/" + imagePath3
                    : "";

                string imagePath4 = ds.Tables[0].Rows[i]["image4"].ToString() ?? "";
                string path4 = !string.IsNullOrEmpty(imagePath4)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/scheme_images/" + schemeId + "/" + imagePath4
                    : "";

                string imagePath5 = ds.Tables[0].Rows[i]["image5"].ToString() ?? "";
                string path5 = !string.IsNullOrEmpty(imagePath5)
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/scheme_images/" + schemeId + "/" + imagePath5
                    : "";

                sb.Append("{\"id\":\"" + ds.Tables[0].Rows[i]["id"].ToString() +
                          "\",\"user_id\":\"" + ds.Tables[0].Rows[i]["user_id"].ToString() +
                          "\",\"image1\":\"" + imagePath1 +
                          "\",\"image_path1\":\"" + path1 +
                          "\",\"image2\":\"" + imagePath2 +
                          "\",\"image_path2\":\"" + path2 +
                          "\",\"image3\":\"" + imagePath3 +
                          "\",\"image_path3\":\"" + path3 +
                          "\",\"image4\":\"" + imagePath4 +
                          "\",\"image_path4\":\"" + path4 +
                          "\",\"image5\":\"" + imagePath5 +
                          "\",\"image_path5\":\"" + path5 +
                          "\",\"retailer\":\"" + ds.Tables[0].Rows[i]["retailer"].ToString() +
                          "\",\"user_type\":\"" + ds.Tables[0].Rows[i]["user_type"].ToString() +
                          "\",\"scheme_id\":\"" + schemeId +
                          "\",\"scheme\":\"" + ds.Tables[0].Rows[i]["scheme"].ToString() +
                          "\",\"created_usertype\":\"" + ds.Tables[0].Rows[i]["created_usertype"].ToString() +
                          "\",\"added_on\":\"" + ds.Tables[0].Rows[i]["added_on"].ToString() +
                          "\",\"state\":\"" + ds.Tables[0].Rows[i]["state"].ToString() +
                          "\",\"country\":\"" + ds.Tables[0].Rows[i]["country"].ToString() +
                          "\",\"created_by\":\"" + ds.Tables[0].Rows[i]["created_by"].ToString() +
                          "\",\"is_uploaded_complete\":\"" + ds.Tables[0].Rows[i]["is_uploaded_complete"].ToString() + "\"},");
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