using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class app_validate_login : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, ip, scheme_id, user_id, date, usertype, prizeid, no_of_coupons, prizecount, dealer_id, prize_type = "", dealer_type="";
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["user_id"] != null && Request.Form["usertype"] != null && Request.Form["prizeid"] != null && Request.Form["no_of_coupons"] != null && Request.Form["dealer_id"] != null && Request.Form["scheme_id"] != null)
        {
            if (Request.Form["ip"] != null)
            {
                ip = Request.Form["ip"].ToString();
            }

            user_id = Request.Form["user_id"].ToString();
            usertype = Request.Form["usertype"].ToString();
            date = DateTime.Now.ToShortDateString();
            prizeid = Request.Form["prizeid"].ToString();
            no_of_coupons = Request.Form["no_of_coupons"].ToString();
            dealer_id = Request.Form["dealer_id"].ToString();
            scheme_id = Request.Form["scheme_id"].ToString();

            if (Request.Form["prize_type"] != null)
                prize_type = Request.Form["prize_type"].ToString();//Gift,Cash
            else
                prize_type = "Gift";

            if (Request.Form["dealer_type"] != null)
                dealer_type = Request.Form["dealer_type"].ToString();//dealer,subdealer
            else
                dealer_type = "dealer";

            insert();
        }
    }
    public void insert()
    {
        querry = "select id,coupon,prize,scheme from tbl_coupon_prizes where id =" + prizeid + " and delete_status=0  order by id asc";
        DataSet dss2 = cc.joinselect(querry);
        if (dss2.Tables[0].Rows.Count > 0)
        {
            scheme_id = dss2.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();
        }



        string scheme = "", gift = "", advance_coupon = "", distributed = "", balance = "", scheme1 = "", scheme1_1 = "", scheme1_2 = "";
      


        querry = "SELECT name,date_frm,date_to,id from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and id=" + scheme_id + "";
        if (Request.Form["usertype"].ToString().ToLower() == "subdealer")
        {
            querry += " and subdealer_point<>'0'";
        }
        if (Request.Form["usertype"].ToString().ToLower() == "retailer")
        {
            querry += " and retailer_point<>'0'";
        }
        querry += "order by date_to asc";



        DataSet dss = cc.joinselect(querry);



        if (dss.Tables[0].Rows.Count > 0)
        {
            querry = "INSERT INTO tbl_giftclaims (userid, usertype, prizeid, no_of_coupons, prizecount, claimstatus, date, ip,dealer,scheme,prize_type,dealer_type) ";
            querry += " VALUES('" + user_id + "'";
            querry += ",'" + usertype + "'";
            querry += ",'" + prizeid + "'";
            querry += ",'" + no_of_coupons + "'";
            querry += ",'1','Pending','" + date + "','" + ip + "','" + dealer_id + "','" + scheme_id + "','" + prize_type + "','"+ dealer_type + "')";
            int q = cc.Insert(querry);
            if (q > 0)
            {
                json = "{'status':true,'Message' :' success'";
                json += "}";
            }
            else
            {
                json += "{'status':false,'Message' :'No Data Found'}";
            }

        }
        else
        {
            json += "{'status':false,'Message' :'Scheme Claim Date Expired'}";
        }

        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}