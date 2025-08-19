//using DocumentFormat.OpenXml.Office2010.Excel;
//using Newtonsoft.Json;
//using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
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
    string qr_code = "", user_type = "", scheme_id = "", state = "", country = "",  keyword = "",district="";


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
        int index = -1; // Default to -1 to identify if pagination is required
        int size = -1;
        int totalRecords = 0;
        int totalPages = 0;

        // Retrieve pagination parameters
        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }

        string scheme_id = Request.Form["scheme_id"];
        string user_type = Request.Form["user_type"];
        string state = Request.Form["state"];
        string country = Request.Form["country"];
        string district = Request.Form["district"];
        string keyword = Request.Form["keyword"];

        string baseQuery = "";
        string baseQuery1 = "";

        if (!string.IsNullOrEmpty(user_type))
        {
            user_type = user_type.ToLower(); // Ensure it is in lowercase for case-insensitive comparisons
            if (user_type == "dealer")
            {
                baseQuery = @"SELECT distinct d.id, s.user_type, s.scheme_id, 
d.name,d.location,d.district,d.address,d.state,d.code,  
(SELECT SUM(point) FROM tbl_scheme_transfer st WHERE st.scheme_id = '" + scheme_id + "' AND st.user_type = '" + user_type + "' and st.user_id=s.id) AS point " +
"FROM tbl_dealers d inner JOIN tbl_scheme_transfer s ON s.user_id = d.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";

                baseQuery1 = @"SELECT count(distinct s.user_id) TotalCount FROM tbl_dealers d inner JOIN tbl_scheme_transfer s ON s.user_id = d.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";


            }
            else if (user_type == "subdealer")
            {
                baseQuery = @"SELECT distinct sd.id, s.user_type, s.scheme_id, 
sd.name,sd.location,sd.district,sd.address,sd.state,sd.code, 
(SELECT SUM(point) FROM tbl_scheme_transfer st WHERE st.scheme_id = '" + scheme_id + "' AND st.user_type = '" + user_type + "' and st.user_id=sd.id) AS point " +
"FROM tbl_subdealers sd inner JOIN tbl_scheme_transfer s ON s.user_id = sd.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";

                baseQuery1 = @"SELECT count(distinct s.user_id) TotalCount FROM tbl_subdealers sd inner JOIN tbl_scheme_transfer s ON s.user_id = sd.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";

            }
            else if (user_type == "retailer")
            {
                
                baseQuery = @"SELECT distinct r.id, s.user_type, s.scheme_id, 
r.name,r.location,r.district,r.address,r.state,r.code, 
(SELECT SUM(point) FROM tbl_scheme_transfer st WHERE st.scheme_id = '" + scheme_id + "' AND st.user_type = '" + user_type + "' and st.user_id=r.id) AS point " +
"FROM tbl_retailers r inner JOIN tbl_scheme_transfer s ON s.user_id = r.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";

                baseQuery1 = @"SELECT  count(distinct s.user_id) TotalCount FROM tbl_retailers r inner JOIN tbl_scheme_transfer s ON s.user_id = r.id AND s.scheme_id = '" + scheme_id + "' AND s.user_type = '" + user_type + "'";


            }
        }

        string chk = !string.IsNullOrEmpty(user_type) ? (user_type == "dealer" ? "d." : user_type == "subdealer" ? "sd." : "r.") : "";

        baseQuery += " where " + chk + "isapproved=1 and " + chk + "delete_status=0 ";
        baseQuery1 += " where " + chk + "isapproved=1 and " + chk + "delete_status=0 ";

        if (!string.IsNullOrEmpty(state))
        {
            baseQuery += " AND " + chk + "state = '" + state + "'";
            baseQuery1 += " AND " + chk + "state = '" + state + "'";
        }
        if (!string.IsNullOrEmpty(district))
        {
            baseQuery += " AND " + chk + "district = '" + district + "'";
            baseQuery1 += " AND " + chk + "district = '" + district + "'";
        }

        if (!string.IsNullOrEmpty(country))
        {
            baseQuery += " AND " + chk + "country = '" + country + "'";
            baseQuery1 += " AND " + chk + "country = '" + country + "'";
        }
        if (!string.IsNullOrEmpty(keyword))
        {
            baseQuery += " AND (" + chk + "name LIKE '%" + keyword + "%' OR " + chk + "code LIKE '%" + keyword + "%')";
            baseQuery1 += " AND (" + chk + "name LIKE '%" + keyword + "%' OR " + chk + "code LIKE '%" + keyword + "%')";
        }


        //string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + baseQuery + ") AS TotalRecords";
        DataSet countDs = cc.joinselect(baseQuery1);

        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            totalRecords = int.Parse(countDs.Tables[0].Rows[0]["TotalCount"].ToString());
        }

        totalPages = (int)Math.Ceiling((double)totalRecords / size);

        if (index >= 0 && size > 0)
        {
            baseQuery += " ORDER BY s.scheme_id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        }

        //Response.Write(baseQuery);
        //Response.Write("<br/><br/>" + baseQuery1);
        //return;

        DataSet ds = cc.joinselect(baseQuery); // Assuming cc.joinselect() directly takes the query as a string
        //Response.Write(baseQuery);
        //return;

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'Success.','page':" + index + ",'total_count':" + totalRecords + ",'data':[";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'name':'" + ds.Tables[0].Rows[i]["name"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() +
                         "','user_id':'" + ds.Tables[0].Rows[i]["id"].ToString() +
                         "','user_type':'" + user_type +
                         "','scheme_id':'" +scheme_id +
                         "','location':'" + ds.Tables[0].Rows[i]["location"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() +
                         "','district':'" + ds.Tables[0].Rows[i]["district"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() +
                         "','address':'" + ds.Tables[0].Rows[i]["address"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() +
                         "','state':'" + ds.Tables[0].Rows[i]["state"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() +
                         "','code':'" + ds.Tables[0].Rows[i]["code"].ToString() +
                         "','point':'" + ds.Tables[0].Rows[i]["point"].ToString() + "'},";
            }

            json = json.TrimEnd(',');
            json += "]}";
            json = json.Replace("'", "\"");

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            json = "{'status':false,'Message':'No data found!'}";
            json = json.Replace("'", "\"");

            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}
