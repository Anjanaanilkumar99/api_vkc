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
    string id = "", state="", district="", collectionagent_id="", status="", emp_id="", keyword = "";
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
        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"];
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"];
        }
        if (Request.Form["district"] != null)
        {
            district = Request.Form["district"];
        }
        if (Request.Form["collectionagent_id"] != null)
        {
            collectionagent_id = Request.Form["collectionagent_id"];
        }
        if (Request.Form["status"] != null)
        {
            status = Request.Form["status"];
        }
        if (Request.Form["emp_id"] != null)
        {
            emp_id = Request.Form["emp_id"];
        }

        string query1 = @"select rs.id,rs.retailer_id,r.name as retailer,r.location,r.code,r.state,r.district,rs.collectionagent_id,c.name as collectionagent,rs.discount,
rs.discount_value,rs.status,rs.answer1,rs.answer2 from tbl_retailer_scheme2025 rs 
left join tbl_retailers r on rs.retailer_id=r.id
left join tbl_scheme_collectionagent c on rs.collectionagent_id=c.id
where rs.delete_status=0";

        if (!string.IsNullOrEmpty(keyword))
        {
            query1 += " AND (r.code = '" + keyword + "' or r.mobile='"+keyword+"' or r.name like '"+keyword+"%') ";
        }
        if (!string.IsNullOrEmpty(id))
        {
            query1 += " AND rs.id = '" + id + "' ";
        }
        if (!string.IsNullOrEmpty(state))
        {
            query1 += " AND r.state LIKE '%" + state + "%' ";

        }
        if (!string.IsNullOrEmpty(district))
        {
            query1 += " AND r.district LIKE '%" + district + "%' ";

        }
        if (!string.IsNullOrEmpty(collectionagent_id))
        {
            query1 += " AND rs.collectionagent_id = '" + collectionagent_id + "' ";
        }
        if (!string.IsNullOrEmpty(status))
        {
            query1 += " AND rs.status LIKE '%" + status + "%' ";

        }

        if (!string.IsNullOrEmpty(emp_id))
        {
            query1 += " AND rs.added_by = '" + emp_id + "' AND LOWER(rs.added_type) = 'employee' ";

        }

        DataSet ds = cc.joinselect(query1);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status': true, 'Message': 'Success.', 'data': [";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'retailer_id': '" + ds.Tables[0].Rows[i]["retailer_id"].ToString() + "',";
                json += "'id': '" + ds.Tables[0].Rows[i]["id"].ToString() + "',";
                json += "'retailer': '" + ds.Tables[0].Rows[i]["retailer"].ToString() + "',";
                json += "'code': '" + ds.Tables[0].Rows[i]["code"].ToString() + "',";

                json += "'location': '" + ds.Tables[0].Rows[i]["location"].ToString() + "',";
                json += "'district': '" + ds.Tables[0].Rows[i]["district"].ToString() + "',";

                json += "'collectionagent_id': '" + ds.Tables[0].Rows[i]["collectionagent_id"].ToString() + "',";
                json += "'collectionagent': '" + ds.Tables[0].Rows[i]["collectionagent"].ToString() + "',";
                json += "'answer1': '" + ds.Tables[0].Rows[i]["answer1"].ToString() + "',";
                json += "'answer2': '" + ds.Tables[0].Rows[i]["answer2"].ToString() + "',";
                json += "'discount': '" + ds.Tables[0].Rows[i]["discount"].ToString() + "',";
                json += "'discount_value': '" + ds.Tables[0].Rows[i]["discount_value"].ToString() + "',";
                json += "'status': '" + ds.Tables[0].Rows[i]["status"].ToString() + "'},";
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