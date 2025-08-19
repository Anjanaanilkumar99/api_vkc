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
     string querry, scheme_id, prize_type, user_type;
   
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
            int.TryParse(Request.Form["index"], out index);
            int.TryParse(Request.Form["size"], out size);
        }

        string scheme_id = Request.Form["scheme_id"];
        string user_type = Request.Form["user_type"];
        string prize_type = Request.Form["prize_type"];
        string keyword = Request.Form["keyword"];


        string baseQuery = @"
    SELECT 
        r.name AS retailer_name,
        r.mobile,
        r.code,
        r.state,
        r.district,
        c.id,
        c.prize,
        g.prize_type,
         g.id as gift_id,

        g.userid,
        g.prizecount,
        g.usertype,
        g.dealer,
        g.no_of_coupons,
        d.name AS dealer_name,
        d.code AS dealer_code,
        CASE 
            WHEN g.dealer_type = 'dealer' THEN d.name
            WHEN g.dealer_type = 'subdealer' THEN s.name
            ELSE NULL
        END AS dealersubdealername,
        CASE 
            WHEN g.dealer_type = 'dealer' THEN d.mobile
            WHEN g.dealer_type = 'subdealer' THEN s.mobile
            ELSE NULL
        END AS dealersubdealermobile,
 CASE 
            WHEN g.dealer_type = 'dealer' THEN d.code
            WHEN g.dealer_type = 'subdealer' THEN s.code
            ELSE NULL
        END AS dealersubdealercode
    FROM 
        tbl_giftclaims g
    INNER JOIN 
        tbl_coupon_prizes c ON c.id = g.prizeid
    INNER JOIN 
        tbl_retailers r ON r.id = g.userid
    LEFT JOIN 
        tbl_dealers d ON g.dealer_type = 'dealer' AND d.id = g.dealer
    LEFT JOIN 
        tbl_subdealers s ON g.dealer_type = 'subdealer' AND s.id = g.dealer
    WHERE 
        g.claimstatus = 'Claimed'
        AND g.scheme = '" + scheme_id + @"' 
        AND g.usertype = '" + user_type + "'";

        if (!string.IsNullOrEmpty(prize_type))
        {
            baseQuery += " AND g.prize_type = '" + prize_type + "'";
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            baseQuery += " AND (r.name LIKE '%" + keyword + "%' OR r.code LIKE '%" + keyword + "%' OR r.mobile LIKE '%" + keyword + "%')";
        }

        // Step 1: Get total count of records
        string countQuery = "SELECT COUNT(*) AS TotalCount FROM (" + baseQuery + ") AS TotalRecords";
        DataSet countDs = cc.joinselect(countQuery);
       

        if (countDs.Tables.Count > 0 && countDs.Tables[0].Rows.Count > 0)
        {
            int.TryParse(countDs.Tables[0].Rows[0]["TotalCount"].ToString(), out totalRecords);
        }

        totalPages = (int)Math.Ceiling((double)totalRecords / size);

        // Step 2: Apply pagination
        string paginatedQuery = baseQuery + " ORDER BY c.id OFFSET " + (index * size) + " ROWS FETCH NEXT " + size + " ROWS ONLY";
        DataSet ds = cc.joinselect(paginatedQuery);

        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'Success.','page':" + index + ",'total_count':" + totalRecords + ",'data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'retailer_name':'" + ds.Tables[0].Rows[i]["retailer_name"].ToString().Replace("'", "\\'") + "'," +
                    "'gift_id':'" + ds.Tables[0].Rows[i]["gift_id"].ToString() + "'," +

                    "'mobile':'" + ds.Tables[0].Rows[i]["mobile"].ToString() + "'," +
                    "'code':'" + ds.Tables[0].Rows[i]["code"].ToString() + "'," +
                    "'state':'" + ds.Tables[0].Rows[i]["state"].ToString() + "'," +
                    "'district':'" + ds.Tables[0].Rows[i]["district"].ToString() + "'," +
                    "'prize':'" + ds.Tables[0].Rows[i]["prize"].ToString() + "'," +
                    "'prize_type':'" + ds.Tables[0].Rows[i]["prize_type"].ToString() + "'," +
                    "'prizecount':'" + ds.Tables[0].Rows[i]["prizecount"].ToString() + "'," +
                    "'no_of_coupons':'" + ds.Tables[0].Rows[i]["no_of_coupons"].ToString() + "'," +
                    "'dealer_name':'" + ds.Tables[0].Rows[i]["dealer_name"].ToString() + "'," +

                    "'dealer_code':'" + ds.Tables[0].Rows[i]["dealer_code"].ToString() + "'," +
                    "'dealersubdealer':'" + ds.Tables[0].Rows[i]["dealersubdealername"].ToString() + "'," +
                   "'dealersubdealercode':'" + ds.Tables[0].Rows[i]["dealersubdealercode"].ToString() + "'," +

                    "'dealersubdealermobile':'" + ds.Tables[0].Rows[i]["dealersubdealermobile"].ToString() + "'},";
           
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