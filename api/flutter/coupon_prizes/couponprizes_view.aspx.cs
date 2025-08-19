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
     string querry, task_id, status, user_type;
   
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
        int size = 10;
        int totalRecords = 0;
        int totalPages = 0;

        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }

        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }

        string baseQuery = @"SELECT c.id, c.coupon, c.prize, c.image, c.addedby, c.addedon, c.scheme, s.name, 
c.coupon_usertype, c.prize_type 
FROM tbl_coupon_prizes c
INNER JOIN tbl_scheme s ON c.scheme = s.id 
WHERE c.delete_status = 0";

        if (!string.IsNullOrEmpty(user_type))
        {
            baseQuery += " AND c.coupon_usertype = '" + user_type + "' ";
        }

        // Step 1: Get total count of records
        string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + baseQuery + ") AS TotalRecords";
        DataSet countDs = cc.joinselect(countQuery);

        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            totalRecords = int.Parse(countDs.Tables[0].Rows[0]["TotalCount"].ToString());
        }

        totalPages = (int)Math.Ceiling((double)totalRecords / size);

        // Step 2: Apply pagination
        string paginatedQuery = baseQuery + " ORDER BY c.id desc OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
      
        DataSet ds = cc.joinselect(paginatedQuery);

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'Success.','page':" + index + ",'total_count':" + totalRecords + ",'data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["image"].ToString() ?? "";
                string path = imagePath != ""
                    ? "http://" + HttpContext.Current.Request.Url.Authority + "" + imagePath.Replace("..","")
                    : "";
                json += "{'coupon':'" + ds.Tables[0].Rows[i]["coupon"].ToString() + "','id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "'" +
                    ",'prize':'" + ds.Tables[0].Rows[i]["prize"].ToString() + "','image':'" + ds.Tables[0].Rows[i]["image"].ToString() + "','image_path':'" +path + "'" +
                    ",'date':'" + ds.Tables[0].Rows[i]["addedon"].ToString() + "','scheme_id':'" + ds.Tables[0].Rows[i]["scheme"].ToString() + "'" +
                    ",'scheme':'" + ds.Tables[0].Rows[i]["name"].ToString() + "','coupon_usertype':'" + ds.Tables[0].Rows[i]["coupon_usertype"].ToString() + "'" +
                    ",'prize_type':'" + ds.Tables[0].Rows[i]["prize_type"].ToString() + "'},";
            }

            json = json.TrimEnd(','); // Remove trailing comma
            json += "]}";
        }
        else
        {
            json = "{'status':false,'Message':'No data found!','page':" + index + ",'total_count':0}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}