using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;

public partial class api_scheme_data_new : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry, userid, type, table, scheme_id;
    string json;
    int index, size;
    static double totalclaimed;
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((Request.Form["user_id"] != null) && (Request.Form["type"] != null) &&  (Request.Form["code"] != null))
        {

            userid = Request.Form["user_id"].ToString();
            type = Request.Form["type"].ToString(); // retailer, subdealer
            send();
        }
    }

    public void send()
    {
        string state = "", code = "", scheme_id = "";

        code = Request.Form["code"].ToString();

        if (type.ToLower() != "retailer")
        {
            json = "{\"status\":false,\"Message\":\"User type mismatch. Please try again!\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }

        string query = "SELECT state FROM tbl_retailers WHERE id=" + userid + " AND code='" + code + "'";
        DataSet dss2 = cc.joinselect(query);
        if (dss2.Tables[0].Rows.Count > 0)
        {
            state = safesql.SafeSqlLiterall(dss2.Tables[0].Rows[0]["state"].ToString(), 2);
        }
        else
        {
            json = "{\"status\":false,\"Message\":\"State not found. Please try again!\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        dss2.Dispose();

        query = "SELECT TOP 1 id, name, date_frm, actual_enddate_transfer, display_scheme, claim_date, date_to, dealer_point, subdealer_point, retailer_point " +
                "FROM tbl_scheme " +
                "WHERE claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) AND delete_status = 0 " +
                "AND states LIKE '%" + state.Trim() + "%' ";

        if (!string.IsNullOrEmpty(scheme_id))
        {
            query += " AND id = '" + scheme_id + "' ";
        }
       


        if (type.ToLower() == "subdealer")
        {
            query += " AND subdealer_point <> '0'";
        }
        if (type.ToLower() == "retailer")
        {
            query += " AND retailer_point <> '0'";
        }

        query += " ORDER BY claim_date DESC";

        DataSet dss = cc.joinselect(query);
      
        if (dss.Tables[0].Rows.Count > 0)
        {
            json = "{ \"status\":true,\"schemes\": [";

            for (int i = 0; i < dss.Tables[0].Rows.Count; i++)
            {
                 scheme_id = safesql.SafeSqlLiterall(dss.Tables[0].Rows[i]["id"].ToString(), 2);
                string display_scheme = safesql.SafeSqlLiterall(dss.Tables[0].Rows[i]["display_scheme"].ToString(), 2);
                string dfrm = Convert.ToDateTime(dss.Tables[0].Rows[i]["date_frm"]).ToString("dd MMM yyyy");
                string dto = Convert.ToDateTime(dss.Tables[0].Rows[i]["actual_enddate_transfer"]).ToString("dd MMM yyyy");
                string transfer_end = Convert.ToDateTime(dss.Tables[0].Rows[i]["date_to"]).ToString("dd MMM yyyy");
                string claim_date = Convert.ToDateTime(dss.Tables[0].Rows[i]["claim_date"]).ToString("dd MMM yyyy");
                string dealer_point = dss.Tables[0].Rows[i]["dealer_point"].ToString();
                string subdealer_point = dss.Tables[0].Rows[i]["subdealer_point"].ToString();
                string retailer_point = dss.Tables[0].Rows[i]["retailer_point"].ToString();
                string name = dss.Tables[0].Rows[i]["name"].ToString();

                json += "{\"scheme_id\":\"" + scheme_id + "\",\"display_scheme\":\"" + display_scheme + "\",\"date_frm\":\"" + dfrm + "\",\"date_to\":\"" + dto + "\"," +
                        "\"transfer_end\":\"" + transfer_end + "\",\"claim_date\":\"" + claim_date + "\",\"dealer_point\":\"" + dealer_point + "\",\"subdealer_point\":\"" + subdealer_point + "\",\"retailer_point\":\"" + retailer_point + "\"," +
                        "\"name\":\"" + name + "\",\"state\":\"" + state + "\"}";

                if (i < dss.Tables[0].Rows.Count - 1)
                    json += ",";
            }
            json += "]}";
        }


        else
        {
            json = "{\"status\":false,\"Message\":\"No scheme found!\"}";
        }
        dss.Dispose();

        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}