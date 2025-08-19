using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;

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
        dss2.Dispose();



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

            double totalclaimed = 0.0;
            string point2 = "0"; string point = "0"; string point1 = "0";

            //get my point
            querry = "SELECT sum(point) from tbl_scheme_transfer where scheme_id='" + scheme_id + "' and user_type='" + usertype + "' and user_id='" + user_id + "' group by scheme_id";
            DataSet dss1 = cc.joinselect(querry);
            if (dss1.Tables[0].Rows.Count > 0)
            {
                point = Math.Floor(Convert.ToDouble(dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString())).ToString();
            }
            dss1.Dispose();

            //claimed points
            querry = "SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_giftclaims WHERE (userid='" + user_id + "') AND (usertype='" + usertype + "') and (claimstatus='Claimed') and scheme='" + scheme_id + "'";
            DataSet ds = cc.joinselect(querry);
            if (ds.Tables[0].Rows.Count > 0)
            {
                totalclaimed = Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray[0].ToString());
            }
            ds.Dispose();


            //new claim point
            point2 = Math.Floor(Convert.ToDouble(point) - totalclaimed).ToString();

            if (Convert.ToDouble(point2) < Convert.ToDouble(no_of_coupons))
            {
                json += "{'status':false,'Message' :'You do not have sufficient point to transfer'}";
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
            }





            querry = "INSERT INTO tbl_giftclaims (userid, usertype, prizeid, no_of_coupons, prizecount, claimstatus, date, ip,dealer,scheme,prize_type,dealer_type) ";
            querry += " VALUES('" + user_id + "'";
            querry += ",'" + usertype + "'";
            querry += ",'" + prizeid + "'";
            querry += ",'" + no_of_coupons + "'";
            querry += ",'1','Pending',getdate(),'" + ip + "','" + dealer_id + "','" + scheme_id + "','" + prize_type + "','"+ dealer_type + "')";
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
        dss.Dispose();
        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }
}