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
    static string querry, userid, type, table, scheam_id;
    string json;
    int index, size;
    static double totalclaimed;
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((Request.Form["user_id"] != null) && (Request.Form["type"] != null) && (Request.Form["state"] != null) && (Request.Form["code"] != null))
        {

            userid = Request.Form["user_id"].ToString();
            type = Request.Form["type"].ToString(); // retailer, subdealer
            send();
        }
    }

    public void send()
    {
        string state = "", code="", sister_concern_id = "";

       // state = Request.Form["state"].ToString().TrimEnd(' ').TrimStart(' ');
        code = Request.Form["code"].ToString();

        if (type.ToLower() != "retailer")
        {
            json = "{'status':false,'Message' :'User type mismatch. Please try again!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }

       

        querry = " SELECT state from tbl_retailers where id=" + userid +" and code='"+code+"'";
        DataSet dss2 = cc.joinselect(querry);
        if (dss2.Tables[0].Rows.Count > 0)
        {
            state = safesql.SafeSqlLiterall(dss2.Tables[0].Rows[0]["state"].ToString(), 2);
        }
        else
        {
                json = "{'status':false,'Message' :'State not found. Please try again!'}";
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
        }
        dss2.Dispose();






        querry = " SELECT top 1 id,name,date_frm,actual_enddate_transfer,display_scheme,claim_date,date_to,dealer_point,subdealer_point,retailer_point from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state.TrimEnd(' ').TrimStart(' ') + "%' ";
            if (type.ToLower() == "subdealer")
            {
                querry += " and subdealer_point<>'0'";
            }
            if (type.ToLower() == "retailer")
            {
                querry += " and retailer_point<>'0' ";
            }
            querry += "order by date_to desc";


            DataSet dss = cc.joinselect(querry);
            if (dss.Tables[0].Rows.Count > 0)
            {
                json = "{ 'status':true,'schemes': [";

                for (int i = 0; i < dss.Tables[0].Rows.Count; i++)
                {
                    scheam_id = safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(0).ToString(), 2);
                    string display_scheme = safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(4).ToString(), 2);
                    string dfrm = Convert.ToDateTime(dss.Tables[0].Rows[i].ItemArray.GetValue(2)).ToString("dd MMM yyyy");
                    string dto = Convert.ToDateTime(dss.Tables[0].Rows[i].ItemArray.GetValue(3)).ToString("dd MMM yyyy");
                    string trasfer_end = Convert.ToDateTime(dss.Tables[0].Rows[i].ItemArray.GetValue(6)).ToString("dd MMM yyyy");
                    string claim_date = Convert.ToDateTime(dss.Tables[0].Rows[i].ItemArray.GetValue(5)).ToString("dd MMM yyyy");
                    string dealer_point = dss.Tables[0].Rows[i]["dealer_point"].ToString();
                    string subdealer_point = dss.Tables[0].Rows[i]["subdealer_point"].ToString();
                    string retailer_point = dss.Tables[0].Rows[i]["retailer_point"].ToString();


                    string point = "0";
                    querry = " SELECT sum(point) from tbl_scheme_transfer where scheme_id='" + scheam_id + "' and user_id in ('" + userid + "') and user_type='"+type+"' group by scheme_id"; //total coupon
                    

                    DataSet dss1 = cc.joinselect(querry);
                    if (dss1.Tables[0].Rows.Count > 0)
                    {
                        point = dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    }
                    dss1.Dispose();

                    totalclaimed_fn();


                    point = Convert.ToDouble(point).ToString();



                    string CouponGifts = dss.Tables[0].Rows[i].ItemArray.GetValue(1).ToString();

                    #region prize_check
                    bool gift_exists = false;
                    bool cash_exists = false;
                    querry = "select id,prize_type from tbl_coupon_prizes where delete_status=0 and scheme='" + scheam_id + "' and coupon_usertype='" + safesql.SafeSqlLiterall(type, 2) + "' order by coupon asc";
                    DataTable dtpri = cc.joinselect1(querry);
                    {
                        gift_exists = dtpri.Select().ToList().Exists(row => row["prize_type"].ToString().ToLower() == "gift");
                        cash_exists = dtpri.Select().ToList().Exists(row => row["prize_type"].ToString().ToLower() == "cash");
                    }
                    dtpri.Dispose();
                #endregion
                
                
               

                json += "{'schemeid':'" + scheam_id + "','schemename':'" + CouponGifts + "','schemefrom':'" + dfrm + "','schemeto':'" + dto + "','trasfr_end_date':'" + trasfer_end + "'";
                    json += ",'dealer_point':'" + dealer_point + "'";
                    json += ",'subdealer_point':'" + subdealer_point + "'";
                    json += ",'retailer_point':'" + retailer_point + "'";
                    json += ",'totalcoupon':'" + point + "'";
                    json += ",'totalclaimed':'" + Math.Floor(totalclaimed).ToString() + "'";
                    json += ",'gift_exists':'" + gift_exists + "','cash_exists':'" + cash_exists + "','claim_date':'" + claim_date + "'";

                if(state.ToLower()=="andhra pradesh" )
                    json += ",'reward levels':''";

                if (state.ToLower() == "Telengana")
                    json += ",'reward levels':''";

                else if (state.ToLower() == "tamilnadu")
                    json += ",'reward levels':''";
                else if (state.ToLower() == "kerala")
                    json += ",'reward levels':''";

                else if (state.ToLower() == "delhi" ||
         state.ToLower() == "rajasthan" ||
         state.ToLower() == "uttarakhand" ||
         state.ToLower() == "uttarpradesh")

                    json += ",'reward levels':''";


                    json += "},";
                }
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

    public void totalclaimed_fn()
    {
        totalclaimed = 0;
        querry = " SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_giftclaims WHERE (userid='" + userid + "') AND (usertype='" + type + "') and (claimstatus='Claimed') and scheme='" + scheam_id + "'";
        DataSet ds = cc.joinselect(querry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            totalclaimed = Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray[0].ToString());
        }
        ds.Dispose();

    }
}