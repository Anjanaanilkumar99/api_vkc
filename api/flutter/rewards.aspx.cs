using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DocumentFormat.OpenXml.EMMA;

public partial class Api_get_all_products : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, userid, type, table, prize_type="",scheme_id="";
    string json;
    int index, size;
    double totalclaimed;
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((Request.Form["user_id"] != null) && (Request.Form["type"] != null) && Request.Form["scheme_id"] != null && Request.Form["prize_type"] != null)
        {
            userid = Request.Form["user_id"].ToString();
            type = Request.Form["type"].ToString(); // retailer, subdealer
            prize_type= Request.Form["prize_type"].ToString();//Gift,Cash           
            scheme_id= Request.Form["scheme_id"].ToString();   
            send();
        }
    }

    public void send()
    {
        string point = "0"; double actual_coupon=0.00;
        querry = " SELECT sum(point) from tbl_scheme_transfer where scheme_id='" + scheme_id + "' and user_type='" + type + "' and user_id="+userid+""; //total coupon
        DataSet dss1 = cc.joinselect(querry);
        if (dss1.Tables[0].Rows.Count > 0)
        {
            point = Math.Floor(Convert.ToDouble(dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString())).ToString();
        }      
        dss1.Dispose();

        totalclaimed = 0;
        querry = " SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_giftclaims WHERE (userid='" + userid + "') AND (usertype='" + type + "') and (claimstatus='Claimed') and scheme='" + scheme_id + "'";
        DataSet ds = cc.joinselect(querry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            totalclaimed = Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray[0].ToString());
        }
        ds.Dispose();

        actual_coupon = Convert.ToDouble(point) - totalclaimed;


        querry = " SELECT id,name from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and id=" + scheme_id;
        if (type.ToLower() == "subdealer")
        {
            querry += " and subdealer_point<>'0'";
        }
        if (type.ToLower() == "retailer")
        {
            querry += " and retailer_point<>'0'";
        }
        querry += "order by date_to asc";
        DataSet dss = cc.joinselect(querry);
        if (dss.Tables[0].Rows.Count > 0)
        {
            json = "{ 'status':true,'schemes': [{'coupongifts':'" + dss.Tables[0].Rows[0]["name"].ToString() + "','balancecoupon':'" + actual_coupon + "'";
            json += ",'Details':[";
            querry = "select id,coupon,prize,image from tbl_coupon_prizes where delete_status=0 and prize_type='" + prize_type + "' and scheme='" + scheme_id + "' and coupon_usertype='" + safesql.SafeSqlLiterall(type, 2) + "' order by coupon asc";
            DataSet dss2 = cc.joinselect(querry);
            if (dss2.Tables[0].Rows.Count > 0)
            {
                for (int i1 = 0; i1 < dss2.Tables[0].Rows.Count; i1++)
                {
                    string imagePath = dss2.Tables[0].Rows[i1]["image"].ToString() ?? "";
                    string path = imagePath != ""
                        ? "http://" + HttpContext.Current.Request.Url.Authority + "/uploads/coupon/" + imagePath
                        : "";

                    string prize = dss2.Tables[0].Rows[i1].ItemArray.GetValue(2).ToString();
                    //string image = dss2.Tables[0].Rows[i1].ItemArray.GetValue(3).ToString();
                    //  string image_path = "'" + path + "'";

                    string coupon = dss2.Tables[0].Rows[i1].ItemArray.GetValue(1).ToString();

                    json += "{'prize_id':'" + dss2.Tables[0].Rows[i1].ItemArray.GetValue(0).ToString() + "','prize':'" + prize + "','coupon':'" + coupon + "','image':'" + path + "'},";

                }
                json = json.Remove(json.Length - 1);
            }
            json += "]},";
            dss2.Dispose();

            json = json.Remove(json.Length - 1);
            json += "]}";

        }
        else
        {
            json = "{'status':false,'Message' :'No scheme found !'}";
        }
        dss.Dispose();  


        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }
}