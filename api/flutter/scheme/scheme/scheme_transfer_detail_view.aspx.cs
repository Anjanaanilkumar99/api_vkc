using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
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
    string scheme_id = "", type = "", keyword="", user_id = "", from_date = "", to_date;


    protected void Page_Load(object sender, EventArgs e)
    {
        //chk_tocken();
        if (Request.Form["size"] != null && Request.Form["index"] != null && Request.Form["scheme_id"] != null
            && Request.Form["user_type"] != null && Request.Form["user_id"] != null)
        {
            getdata();
        }
        else
        {
            json = "{'status':false,'Message' :'Parameter Missing!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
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
        int index = 0; // Default to -1 to identify if pagination is required
        int size = 0;
        int totalRecords = 0;
        int totalPages = 0;

        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }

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
        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }

        // Main query
        string select1 = @" SELECT 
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
            added_on,
            sap_code";

        string select_count = @" SELECT count(id) AS TotalCount";


        string baseQuery = @" FROM tbl_scheme_transfer WHERE 
                        delete_status = 0 
                        AND user_type ='" + type + "'";


        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        {
            baseQuery += " AND CAST(added_on as date) >= '" + from_date + "' AND CAST(added_on as date)<= '" + to_date + "' ";
        }
        if (!string.IsNullOrEmpty(scheme_id))
        {
            baseQuery += " AND scheme_id = '" + scheme_id + "' ";
        }
        if (!string.IsNullOrEmpty(user_id))
        {
            baseQuery += " AND user_id = '" + user_id + "' ";
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            baseQuery += " AND (sub_carton LIKE '%" + keyword + "%')";
        }
        ///total coupons
        string point = "0";//, point1 = "0",temp_point="0";
        querry = " SELECT SUM(point + ISNULL(extra_point, 0)) as point from tbl_scheme_transfer where scheme_id='" + scheme_id + "' and user_id in ('" + user_id + "') and user_type='" + type + "' group by scheme_id"; //total coupon
        
                    DataSet dss1 = cc.joinselect(querry);
                    if (dss1.Tables[0].Rows.Count > 0)
                    {
                        point = dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    }
        ///

        // Query to count total records
        //string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + baseQuery + ") AS CountQuery";

        string countQuery = select_count + " " + baseQuery;
        DataSet countDs = cc.joinselect(countQuery);
        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            totalRecords = int.Parse(countDs.Tables[0].Rows[0]["TotalCount"].ToString());
        }
        countDs.Dispose();  

        totalPages = (int)Math.Ceiling((double)totalRecords / size);

        if (index >= 0 && size > 0)
        {
            baseQuery += " ORDER BY scheme_id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        }
      
        DataSet ds = cc.joinselect(select1+""+ baseQuery);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'Success.','total_coupons':" + point + ",'page':" + index + ",'total_count':" + totalRecords + ",'data':[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'scheme_id':'" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "','user_id':'" + ds.Tables[0].Rows[i]["user_id"].ToString() + "','master_carton':'" + ds.Tables[0].Rows[i]["master_carton"].ToString() + "','sub_carton':'" + ds.Tables[0].Rows[i]["sub_carton"].ToString() + "'," +
                    "'art_no':'" + ds.Tables[0].Rows[i]["art_no"].ToString() + "','color':'" + ds.Tables[0].Rows[i]["color"].ToString() + "','size':'" + ds.Tables[0].Rows[i]["size"].ToString() + "','unique_id':'" + ds.Tables[0].Rows[i]["unique_id"].ToString() + "','added_on':'" + ds.Tables[0].Rows[i]["added_on"].ToString() + "'," +
                    "'sap_code':'" + ds.Tables[0].Rows[i]["sap_code"].ToString() + "','qty':'" + ds.Tables[0].Rows[i]["qty"].ToString() + "','point':'" + ds.Tables[0].Rows[i]["point"].ToString() + "'";

                json += "},";
            }
            json = json.TrimEnd(',');
            json += "]}";
            ds.Dispose();
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            ds.Dispose();
        }
        else
        {
            ds.Dispose();
            json = "{'status':false,'Message' :'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        
    }

}
