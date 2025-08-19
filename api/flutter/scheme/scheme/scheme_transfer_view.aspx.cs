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
    string scheme_id = "", type="", user_id="", from_date="", to_date;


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

        string joinTable = "tbl_dealers"; // Default table

        if (type == "subdealer")
        {
            joinTable = "tbl_subdealers";
        }
        else if (type == "retailer")
        {
            joinTable = "tbl_retailers";
        }

        string querry1 = @"select t.user_type, t.user_id, t.scheme_id, d.name, d.state, d.district, d.code, d.mobile, sum(t.qty) as total_qty,SUM(t.point + ISNULL(t.extra_point, 0)) as total_point
                       from tbl_scheme_transfer t
                       inner join " + joinTable + @" d on t.user_id = d.id and t.user_type = '" + type + @"'
                       where d.delete_status = 0  ";

        if (!string.IsNullOrEmpty(from_date) && !string.IsNullOrEmpty(to_date))
        {
            querry1 += " AND t.added_on >= '" + from_date + "' AND t.added_on<= '" + to_date + "' ";
        }
        if (!string.IsNullOrEmpty(scheme_id))
        {
            querry1 += " AND t.scheme_id = '" + scheme_id + "' ";
        }
        if (!string.IsNullOrEmpty(user_id))
        {
            querry1 += " AND t.user_id = '" + user_id + "' ";
        }

        querry1 += @"group by t.user_type, t.user_id, t.scheme_id, d.name, d.state, d.district, d.code, d.mobile";
     
        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'user_type':'" + ds.Tables[0].Rows[i]["user_type"].ToString() + "','scheme_id':'" + ds.Tables[0].Rows[i]["scheme_id"].ToString() + "','name':'" + ds.Tables[0].Rows[i]["name"].ToString() + "','state':'" + ds.Tables[0].Rows[i]["state"].ToString() + "','district':'" + ds.Tables[0].Rows[i]["district"].ToString() + "','code':'" + ds.Tables[0].Rows[i]["code"].ToString() + "','mobile':'" + ds.Tables[0].Rows[i]["mobile"].ToString() + "','total_qty':'" + ds.Tables[0].Rows[i]["total_qty"].ToString() + "','total_point':'" + ds.Tables[0].Rows[i]["total_point"].ToString() + "'},";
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
