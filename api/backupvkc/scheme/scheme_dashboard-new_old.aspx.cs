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
        
        if (Request.Form["sister_concern_id"] != null)
        {
            sister_concern_id = Request.Form["sister_concern_id"].ToString();
        }

        state = Request.Form["state"].ToString().TrimEnd(' ').TrimStart(' ');
        code = Request.Form["code"].ToString();

        if(state=="")
        {
            json = "{'status':false,'Message' :'State missing. Please try again!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }


        if (type.ToLower() == "retailer")
            {                               
                if(sister_concern_id!="")
                    code = "" + sister_concern_id.Replace(",","','") + ""; 
                // code replaced with sisterconcern code to get all retailer point
            }
            querry = " SELECT id,name,date_frm,actual_enddate_transfer,display_scheme,claim_date,date_to,dealer_point,subdealer_point,retailer_point from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state.TrimEnd(' ').TrimStart(' ') + "%' ";
            if (type.ToLower() == "subdealer")
            {
                querry += " and subdealer_point<>'0'";
            }
            if (type.ToLower() == "retailer")
            {
                querry += " and retailer_point<>'0' ";
            }
            querry += "order by date_to desc";


            if (Request.Form["scheme_type"] != null)// this is to show scheme history
            {
                if (Request.Form["scheme_type"].ToString() != "")
                {
                    querry = " SELECT top 2 id,name,date_frm,actual_enddate_transfer,display_scheme,claim_date,date_to,dealer_point,subdealer_point,retailer_point from tbl_scheme where claim_date < CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state.TrimEnd(' ').TrimStart(' ') + "%'  ";
                    if (type.ToLower() == "retailer")
                    {
                        querry += " ";
                    }
                    querry += " order by id desc";
                }
            }

               
                
            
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


                    string point = "0";//, point1 = "0",temp_point="0";
                    querry = " SELECT sum(point) from tbl_scheme_transfer where scheme_id='" + scheam_id + "' and user_id in ('" + userid + "') and user_type='"+type+"' group by scheme_id"; //total coupon
                    
                    // querry += " SELECT sum(point) from tbl_dealer_sales where scheme='" + scheam_id + "' and addedby in ('" + code + "') and addedtype='" + type + "' group by scheme";//distributed coupon

                    //if (type.ToLower() == "retailer" && sister_concern_id!="")
                    //{
                    //    querry += " SELECT sum(pending_coupon) from tbl_dealer_temp_coupons where scheme='" + scheam_id + "' and to_id in (select id from tbl_retailers where code in ('" + code + "')) and to_type='" + type + "' group by scheme";//temporary coupon
                    //}
                    //else
                    //    querry += " SELECT sum(pending_coupon) from tbl_dealer_temp_coupons where scheme='" + scheam_id + "' and to_id='" + userid + "' and to_type='" + type + "' group by scheme";//temporary coupon


                    DataSet dss1 = cc.joinselect(querry);
                    if (dss1.Tables[0].Rows.Count > 0)
                    {
                        point = dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    }
                    //if (dss1.Tables[1].Rows.Count > 0)
                    //{
                    //    point1 = dss1.Tables[1].Rows[0].ItemArray.GetValue(0).ToString();
                    //}
                    //if (dss1.Tables[2].Rows.Count > 0)
                    //{
                    //    temp_point = dss1.Tables[2].Rows[0].ItemArray.GetValue(0).ToString();
                    //}
                    dss1.Dispose();

                    totalclaimed_fn();

                    //string point2 = "0";

                  

                    //point = Math.Floor(Convert.ToDouble(point)).ToString();
                    point = Convert.ToDouble(point).ToString();



                    //point1 = Math.Floor(Convert.ToDouble(point1)).ToString();
                    //point2 = (Convert.ToDouble(point) - Convert.ToDouble(point1)).ToString(); //Balance Coupon


                    ////reduce claimed coupon
                    //point2 = (Convert.ToDouble(point2) - totalclaimed).ToString();
                    //point2 = Math.Floor(Convert.ToDouble(point2)).ToString();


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

                json += ",'sister_concerns':[";
                    querry = "select id,name,code,state,district,location from tbl_retailers where code in('"+code+"')";
                    DataSet dsq = cc.joinselect(querry);
                    if (dsq.Tables[0].Rows.Count > 0)
                    {                        
                        for (int k = 0; k < dsq.Tables[0].Rows.Count; k++)
                        {
                            json += "{'id':'" + dsq.Tables[0].Rows[k]["id"].ToString() + "'";
                            json += ",'name':'" + dsq.Tables[0].Rows[k]["name"].ToString() + "'";
                            json += ",'code':'" + dsq.Tables[0].Rows[k]["code"].ToString() + "'";
                            json += ",'state':'" + dsq.Tables[0].Rows[k]["state"].ToString() + "'";
                            json += ",'district':'" + dsq.Tables[0].Rows[k]["district"].ToString() + "'";
                           
                           json += ",'location':'" + dsq.Tables[0].Rows[k]["location"].ToString() + "'";

                        
                        json += "},";

                    }
                        json = json.Remove(json.Length - 1);                       
                    }
                    dsq.Dispose();
                    json += "]";


                    querry = "select sd.id,sd.sync_dealers_id from tbl_sync_dealers sd where sd.sync_dealers_id like ',%" + userid + "%,'";
                    DataSet ds = cc.joinselect(querry);
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        json += ",'Details':[";



                        string[] dealers = ds.Tables[0].Rows[0].ItemArray[1].ToString().TrimEnd(',').TrimStart(',').Split(',');
                        for (int k = 0; k < dealers.Length; k++)
                        {



                            json += "{'Dealers':'" + dealers[k] + "'";

                            querry = "select id,password,name,code,isapproved,mobile_approve_status,state,contact_person,mobile,landline,email,district,pincode,location,address, country from tbl_dealers";

                            string condition = " and id='" + dealers[k] + "'";
                            DataSet dssn = cc.select(querry, condition);
                            if (dssn.Tables[0].Rows.Count > 0)
                            {


                                //    string country = dssn.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();

                                if (dssn.Tables[0].Rows[0].ItemArray.GetValue(4).ToString() == "1")
                                {

                                    json += ",'code':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(3).ToString().ToUpper(), 2) + "'";
                                    json += ",'type':'" + safesql.SafeSqlLiterall(type.ToString().ToLower(), 2) + "'";
                                    json += ",'id':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "'";
                                    json += ",'otp':'1',";
                                    json += "'state':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(6).ToString(), 2) + "','name':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(2).ToString(), 2) + "'";
                                    json += ",'contact_person':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(7).ToString(), 2) + "'";
                                    json += ",'mobile':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(8).ToString(), 2) + "'";
                                    json += ",'landline':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(9).ToString(), 2) + "'";
                                    json += ",'email':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(10).ToString(), 2) + "'";
                                    json += ",'district':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(11).ToString(), 2) + "'";
                                    json += ",'pincode':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(12).ToString(), 2) + "'";
                                    json += ",'location':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(13).ToString(), 2) + "'";
                                    json += ",'address':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(14).ToString(), 2).Replace("'", "`").Replace("\"", "") + "'";
                                    json += ",'country':'" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(15).ToString(), 2) + "'";


                                    string state1 = dssn.Tables[0].Rows[0].ItemArray.GetValue(6).ToString();

                                    querry = " SELECT id,name,date_frm,actual_enddate_transfer,display_scheme from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state1 + "%'";
                                    if (type.ToLower() == "subdealer")
                                    {
                                        querry += " and subdealer_point<>'0'";
                                    }
                                    if (type.ToLower() == "retailer")
                                    {
                                        querry += " and retailer_point<>'0'";
                                    }
                                    querry += "order by date_to asc";
                                    DataSet dsss = cc.joinselect(querry);
                                    if (dsss.Tables[0].Rows.Count > 0)
                                    {
                                        if (safesql.SafeSqlLiterall(dsss.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) != "")
                                        {
                                            querry = " SELECT distinct(dealer) ";
                                            querry += " FROM tbl_giftclaims AS g WHERE (userid = '" + safesql.SafeSqlLiterall(dssn.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "' and scheme = '" + safesql.SafeSqlLiterall(dsss.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "'  )  ";
                                            DataSet dsd = cc.joinselect(querry);
                                            if (dsd.Tables[0].Rows.Count > 0)
                                            {

                                                if (safesql.SafeSqlLiterall(dsd.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) != "")
                                                {
                                                    json += ",'dealer_id':'" + safesql.SafeSqlLiterall(dsd.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "'";

                                                    querry = " SELECT name FROM ";
                                                    querry += " tbl_dealers";
                                                    querry += " WHERE id =" + safesql.SafeSqlLiterall(dsd.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2);
                                                    DataSet dd = cc.joinselect(querry);
                                                    if (dd.Tables[0].Rows.Count > 0)
                                                    {
                                                        json += ",'dealer_name':'" + safesql.SafeSqlLiterall(dd.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "'";

                                                    }
                                                    else
                                                    {
                                                        querry = " SELECT name FROM ";
                                                        querry += " tbl_subdealers";
                                                        querry += " WHERE id =" + safesql.SafeSqlLiterall(dsd.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2);
                                                        DataSet dds = cc.joinselect(querry);
                                                        if (dds.Tables[0].Rows.Count > 0)
                                                        {
                                                            json += ",'dealer_name':'" + safesql.SafeSqlLiterall(dds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "'";

                                                        }
                                                        dds.Dispose();
                                                    }
                                                    dd.Dispose();
                                                }
                                            }
                                            dsd.Dispose();
                                        }
                                    }
                                    dsss.Dispose();
                                    //  json += "}]}";


                                }




                            }

                            dssn.Dispose();
                            json += "},";
                        }


                        json = json.Remove(json.Length - 1);
                        json += "]";
                    }
                    ds.Dispose();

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