using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;
using DocumentFormat.OpenXml.EMMA;
using System.IO;

public partial class api_catlog_dashboard : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    GetBaseURL objbaseurl = new GetBaseURL();
    Getserverdate serverdate = new Getserverdate();
    string querry, state, district="", user_id, user_type, date, lattitude, longitude;
    string json, url;
    protected void Page_Load(object sender, EventArgs e)
    {

        //DataSet dsq = getexceldata("~/menu/event_menu.xlsx");
        //if (dsq.Tables[0].Rows.Count > 0)
        //{
        //    var rows = dsq.Tables[0].AsEnumerable().Where(r => r["user_type"].ToString().Trim().ToLower() == "employee"
        //       && r["user_code"].ToString().Trim() == "VKCFE0001");
        //    if (rows.Any())
        //    {

        //        Response.Write("success");
        //    }
        //}
        //return;






        date = serverdate.time().ToString();
        url = objbaseurl.Geturl();
        if (Request.Form["state"] != null && Request.Form["user_id"] != null && Request.Form["user_type"] != null)
        {
            state = Request.Form["state"].ToString();
            user_id = Request.Form["user_id"].ToString();
            user_type = Request.Form["user_type"].ToString();

            if (Request.Form["district"] != null)
                district = Request.Form["district"].ToString();

            if (Request.Form["latitude"] != null)
                lattitude = Request.Form["latitude"].ToString();
            if (Request.Form["longitude"] != null)
                longitude = Request.Form["longitude"].ToString();            

            Data();
        }
    }

    public void Data()
    {
        string table = "", is_available = "";

        //check user is deleted or not
        #region
        if (user_type.ToLower() == "dealer")
            table = " tbl_dealers";
        else if (user_type.ToLower() == "subdealer")
            table = "tbl_subdealers";
        else if (user_type.ToLower() == "retailer")
            table = "tbl_retailers";
        if (user_type.ToLower() == "customer")
        {
            querry = " select id from tbl_catalog_customer where delete_status<>'1' and id='" + user_id + "' ";

        }
        else if (user_type.ToLower() == "employee" || user_type.ToLower() == "dealer_employee" || user_type.ToLower() == "subdealer_employee" || user_type.ToLower() == "retailer_employee")
            querry = " select e.id,e.dealer_id,e.dealer_type,(case when e.dealer_type='dealer' then isnull((select code from tbl_dealers where id=e.dealer_id),'') when  e.dealer_type='subdealer' then isnull((select code from tbl_subdealers where id=e.dealer_id),'') when e.dealer_type='retailer' then isnull((select code from tbl_retailers where id=e.dealer_id),'') end) dealer_code from tbl_employee e where activestatus='1' and id='" + user_id + "' ";
        else
            querry = " select id from " + table + " where delete_status='0' and id='" + user_id + "' ";

        string dealer_id = "", dealer_type = "", dealer_code = "";
        DataSet dscheck = cc.joinselect(querry);
        if (dscheck.Tables[0].Rows.Count > 0)
        {
            is_available = "true";

            if (user_type.ToLower() == "dealer_employee" || user_type.ToLower() == "subdealer_employee" || user_type.ToLower() == "retailer_employee")
            {
                dealer_id = dscheck.Tables[0].Rows[0]["dealer_id"].ToString();
                dealer_type = dscheck.Tables[0].Rows[0]["dealer_type"].ToString();
                dealer_code = dscheck.Tables[0].Rows[0]["dealer_code"].ToString();
            }
        }
        else
            is_available = "false";
        #endregion

        dscheck.Dispose();

        string schemeavailability = "false";
        string priority = "false";

        string newscheme_availability = "false";
        string newscheme_banner = "";
        string incentive_scheme_id = "";
        string incentive_scheme_parti_status = "";//incentive_scheme_participation
        string incentive_scheme_document = "";
        string dummy_scheme = "";
        string dealer_point = "0";
        string subdealer_point = "0";
        string retailer_point = "0";

        if (user_type.ToLower() != "customer")
        {
            querry = " SELECT id,name,date_frm,actual_enddate_transfer,display_scheme,new_incentive_scheme,banner,dummy_scheme,dealer_point,subdealer_point,retailer_point,addedon from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state.TrimEnd(' ').TrimStart(' ') + "%' order by id desc ";
            querry += "select id from tbl_catlog_user_priority where from_id='" + user_id + "' and from_type='" + user_type + "'";//priority for retailer,subdealer
            DataSet dss = cc.joinselect(querry);
            if (dss.Tables[0].Rows.Count > 0)
            {
                incentive_scheme_id = dss.Tables[0].Rows[0]["id"].ToString();
                dealer_point = dss.Tables[0].Rows[0]["dealer_point"].ToString();
                subdealer_point = dss.Tables[0].Rows[0]["subdealer_point"].ToString();
                retailer_point = dss.Tables[0].Rows[0]["retailer_point"].ToString();

               // if (dss.Tables[0].Rows[0]["new_incentive_scheme"].ToString() == "0")//old scheme
                    schemeavailability = "false";
               // else if (dss.Tables[0].Rows[0]["new_incentive_scheme"].ToString() == "1")//new scheme
                {
                    if(Convert.ToDateTime(dss.Tables[0].Rows[0]["addedon"].ToString())<Convert.ToDateTime("11-28-2024"))
                        newscheme_availability = "true";

                    if (incentive_scheme_id != "113" && incentive_scheme_id != "128")//temporary update
                    {
                        if (user_type.ToLower() == "retailer" && (retailer_point != "0" && retailer_point != ""))
                        {
                            newscheme_banner = dss.Tables[0].Rows[0]["banner"].ToString();
                            if (newscheme_banner != "")
                                newscheme_banner = url + "/uploads/scheme/" + newscheme_banner;
                        }
                        else if (user_type.ToLower() == "dealer" && (dealer_point != "0" && dealer_point != ""))
                        {
                            newscheme_banner = dss.Tables[0].Rows[0]["banner"].ToString();
                            if (newscheme_banner != "")
                                newscheme_banner = url + "/uploads/scheme/" + newscheme_banner;
                        }
                        else if (user_type.ToLower() == "subdealer" && (subdealer_point != "0" && subdealer_point != ""))
                        {
                            newscheme_banner = dss.Tables[0].Rows[0]["banner"].ToString();
                            if (newscheme_banner != "")
                                newscheme_banner = url + "/uploads/scheme/" + newscheme_banner;
                        }
                        else
                            newscheme_banner = "";

                    }
                   

                    dummy_scheme= dss.Tables[0].Rows[0]["dummy_scheme"].ToString();
                }


            }
            dss.Dispose();





            ////if incentive_scheme_parti_status=="" it will show display scheme popup so as per client req we are hiding that popup
            ////by keeping dummy value in that instead of blank

            //querry = " select status from tbl_incentive_scheme_participation where user_id='" + user_id + "' and user_type='" + user_type + "' ";
            //DataTable dtpart = cc.joinselect1(querry);
            //if (dtpart.Rows.Count > 0)
            //    incentive_scheme_parti_status = dtpart.Rows[0]["status"].ToString();
            //dtpart.Dispose();

            incentive_scheme_parti_status = "-";




            querry = " select document_name from tbl_incentive_scheme_document where (','+state+',' like '%," + state + ",%') and user_type='" + user_type + "' ";
            DataTable dtdoc = cc.joinselect1(querry);
            if (dtdoc.Rows.Count > 0)
                incentive_scheme_document = url + "/uploads/incentive_scheme_document/" + Uri.EscapeUriString(dtdoc.Rows[0]["document_name"].ToString());

            dtdoc.Dispose();

            if (dss.Tables[1].Rows.Count > 0)
                priority = "true";
            else
                priority = "false";


            dss.Dispose();


        }

        #region retailer insurance
        string insurance_availability = "false", insurance_banner="";
        
        if (user_type.ToLower() == "retailer")
        {



            querry = " select id,banner from tbl_retailer_insurance where state='" + state + "' ";
            DataTable dtins = cc.joinselect1(querry);
            if (dtins.Rows.Count > 0)
            {
                if (state.ToLower() != "kerala")
                {
                    insurance_availability = "true";
                    insurance_banner = dtins.Rows[0]["banner"].ToString();
                    if (insurance_banner != "")
                        insurance_banner = url + "/uploads/insurance/" + insurance_banner;
                }
            }
            dtins.Dispose();
        }
        #endregion

        #region offerzone
        string offerzone_availability = "false", offerzone_banner = "";

        querry = "select o.id";
        querry += " from tbl_catlog_offer_zone o";
        querry += " where (1=1) and o.activestatus=1 and o.user_type='" + user_type + "'  ";
        querry += " and o.state='" + state + "' and (','+o.district+',' like '%," + district + ",%') ";
        querry += " and (o.start_date <= '" + date + "' and o.end_date >= '" + date + "') ";
        querry += " and o.id in(select offer_zone_id from tbl_catlog_offer_zone_product where activestatus=1) ";
        DataTable dtoz = cc.joinselect1(querry);
        if (dtoz.Rows.Count>0)
        {
            offerzone_availability = "true";
            offerzone_banner = url + "/uploads/catlog/offerzone/offerzone_banner.png";
        }
        dtoz.Dispose();
        #endregion


        string assignedstates = "", assigneddistrict = ",'emp_assigned_district':''"; 
        string product_track_menu = "false";
        string event_menu = "false", event_admission_menu="false";
        if (user_type.ToLower() == "employee")
        {

            if (Request.Form["user_code"] != null)
            {
                try
                {
                    DataSet dsq = getexceldata("~/menu/event_menu.xlsx");
                    if (dsq.Tables[0].Rows.Count > 0)
                    {
                        var rows = dsq.Tables[0].AsEnumerable().Where(r => r["user_type"].ToString().Trim().ToLower() == Request.Form["user_type"].ToLower()
                           && r["user_code"].ToString().Trim().ToLower() == Request.Form["user_code"].ToString().Trim().ToLower());
                        if (rows.Any())
                        {
                            event_menu = "true";
                            //for employee menu open from excel. for others event admitted menu will enable

                            var rows1 = dsq.Tables[0].AsEnumerable().Where(r => r["user_type"].ToString().Trim().ToLower() == Request.Form["user_type"].ToLower()
                          && r["user_code"].ToString().Trim().ToLower() == Request.Form["user_code"].ToString().Trim().ToLower()
                          && r["event_admission"].ToString().Trim().ToLower() == "1");
                            if (rows1.Any())
                            {
                                event_admission_menu = "true";
                                //for employee menu open from excel. for others event admitted menu will enable
                            }

                        }
                    }
                    dsq.Dispose();
                }catch (Exception ex) { }
            }

            //if (user_id == "225" || user_id == "1959" || user_id == "168" || user_id == "170" || user_id == "171" || user_id == "174" || user_id == "277" || user_id == "280" || user_id == "1582" || user_id == "1583" || user_id == "1584" || user_id == "2420" || user_id == "2421" || user_id == "2424" || user_id == "2425" || user_id == "2426" || user_id == "2502" || user_id == "2506")
            //if (user_id == "4" || user_id == "225" || user_id == "2077" || user_id == "2376" || user_id == "2513")
            //{
            //    event_menu = "true";
            //}
            if(user_id=="223" || user_id == "2571" || user_id == "2741")
            {
                product_track_menu = "true"; //product tracking for directors
            }
            newscheme_banner = "";
            newscheme_availability = "false";


           


            if (user_id == "222" || user_id == "223")
            {
                assignedstates = ",'emp_assigned_states':'ANDAMAN & NICOBAR ISLAND,ANDHRA PRADESH,ARUNACHAL PRADESH,ASSAM,BIHAR,CHHATTISGARH,DELHI,GUJARAT,HARYANA,JAMMU & KASHMIR,JHARKHAND,KARNATAKA,KERALA,MADHYA PRADESH,MAHARASHTRA,MANIPUR,MEGHALAYA,NAGALAND,ODISHA,PUNJAB,RAJASTHAN,TAMILNADU,TELANGANA,TRIPURA,UTTAR PRADESH,UTTARAKHAND,WEST BENGAL'";
            }
            else
            {
                querry = "SELECT state,district from tbl_employee where id=" + user_id;
                DataSet dsx = cc.joinselect(querry);
                if (dsx.Tables[0].Rows.Count > 0)
                {
                    assignedstates = ",'emp_assigned_states':'" + dsx.Tables[0].Rows[0]["state"].ToString() + "'";
                    assigneddistrict = ",'emp_assigned_district':'" + dsx.Tables[0].Rows[0]["district"].ToString() + "'";
                }
                else
                {
                    assignedstates = ",'emp_assigned_states':''";
                    assigneddistrict = ",'emp_assigned_district':''";
                }
                dsx.Dispose();
            }
            


        }







        string special_order_progroup = "new_arrival", order_taking_menu = "false",
           order_taking_menu_name = "";

        if (Request.Form["user_code"] != null && user_type.ToLower() == "employee")
        {
            try
            {
                DataSet dsq = getexceldata("~/menu/special_order_taking_menu.xlsx");
                if (dsq.Tables[0].Rows.Count > 0)
                {
                    var rows = dsq.Tables[0].AsEnumerable().Where(r => r["user_type"].ToString().Trim().ToLower() == Request.Form["user_type"].ToLower()
                       && r["user_code"].ToString().Trim().ToLower() == Request.Form["user_code"].ToString().Trim().ToLower()
                       && r["menu"].ToString().Trim().ToLower() == "new_arrival");
                    if (rows.Any())
                    {
                        order_taking_menu = "true"; // menu enable or disABLE
                        order_taking_menu_name = "New Arrival"; // display menu name
                                                                     //special_order_flag >> used to save in order table to identify
                                                                     //special_order_progroup >> to retirve the pro groups from the table

                    }
                }
                dsq.Dispose();
            }catch (Exception ex) { }
        }

        if (user_type.ToLower() == "dealer" || user_type.ToLower() == "subdealer")
        {
            order_taking_menu = "true"; 
            order_taking_menu_name = "New Arrival";
        }



        string zerofootprint_banner = "http://newtest.vkcparivar.com/uploads/zero_reg_banner.png";
        if (user_type.ToLower() == "retailer")
        {
            if (state.ToLower() == "kerala")
            {
                querry = " SELECT id from tbl_retailer_scheme2025 where retailer_id='" + user_id.TrimEnd(' ').TrimStart(' ') + "' order by id desc ";
                DataSet dssa1 = cc.joinselect(querry);
                if (dssa1.Tables[0].Rows.Count > 0)
                {
                    zerofootprint_banner = "";
                }
                dssa1.Dispose();
            }
        }



        json += @"{'status':true,'Message':'success' " + assignedstates + " " + assigneddistrict + @" 
,'zerofootprint_banner':'"+zerofootprint_banner+@"'
,'product_track_menu':" + product_track_menu + ",'event_admission_menu_display':" + event_admission_menu + @"
,'event_menu_display':" + event_menu + ",'schemeavailability':" + schemeavailability + ",'priority':" + priority + @"
,'is_available':'" + is_available + "','dealer_id':'" + dealer_id + "','dealer_type':'" + dealer_type + @"'
,'dealer_code':'" + dealer_code + "','insurance_availability':'" + insurance_availability + @"'
,'insurance_banner':'" + insurance_banner + "','offerzone_availability':'" + offerzone_availability + @"'
,'offerzone_banner':'" + offerzone_banner + "','newscheme_availability':" + newscheme_availability + @"
,'newscheme_banner':'" + newscheme_banner + @"'
,'dealer_point':'" + dealer_point + @"'
,'subdealer_point':'" + subdealer_point + @"'
,'retailer_point':'" + retailer_point + @"'
,'incentive_scheme_id':'" + incentive_scheme_id + @"'
,'incentive_scheme_parti_status':'" + incentive_scheme_parti_status + @"'
,'incentive_scheme_document':'" + incentive_scheme_document + "','dummy_scheme':'" + dummy_scheme + @"'";


        string employee_scheme = "false";
        //if (user_type.ToLower() == "employee" && state.ToLower() == "tamilnadu")
        //{
        //    employee_scheme = "true";
        //}
        json += ",'employee_scheme':"+ employee_scheme;



        //video URL for banner video

        json += ",'Banner_video':'tbkwWMD88s0'";
        json += ",'Banner_autoplay':false";
        json += ",'Banner_video_usertype':'dealer'";//dealer.subdealer,retailer



        //if(state!="" && state.ToLower()=="tamilnadu")
        //{
        //    json += ",'claim_gift_banner':'https://vkcparivar.com/ads/tn_banner_new.jpg'";
        //}
        //else 
        if (state.ToLower() == "west bengal" && user_type.ToLower() == "retailer" && (retailer_point!="0" && retailer_point!=""))
        {
            json += ",'claim_gift_banner':'http://vkcparivar.com/ads/newarrivalbanner.jpg'";
        }
        else
        {
            json += ",'claim_gift_banner':''";
        }

        if (state.ToLower() == "karnataka" || state.ToLower() == "tamilnadu")
        {
            if (user_type.ToLower() != "employee" && user_type.ToLower() != "customer")
                json += ",'new_scheme_banner':'https://vkcparivar.com/ads/new_scheme_banner.jpg'";
        }
        else
            json += ",'new_scheme_banner':''";

        json += ",'special_order_progroup':'" + special_order_progroup + "'" +
         ",'special_order_flag':'" + special_order_progroup + "'" +
         ",'special_order_taking_menu':'" + order_taking_menu + "'" +
        ",'special_order_taking_homebanner':'http://vkcparivar.com/ads/newarrivalbanner.jpg'" +
         ",'special_order_taking_menu_text':'" + order_taking_menu_name + "'";


        string d2r = "",payment_type="",credit_limit="";
        //sister concern id
        if (user_type.ToLower() == "retailer")
        {

            querry = "select sister_concern_id,billing,payment,credit_limit from tbl_retailers where id='" + user_id + "'";
            DataSet dsq = cc.joinselect(querry);
            if (dsq.Tables[0].Rows.Count > 0)
            {              
                json += ",'sister_concern_id':'" + dsq.Tables[0].Rows[0]["sister_concern_id"].ToString() + "'";
                //if(dsq.Tables[0].Rows[0]["billing"].ToString().ToLower()=="direct")
                //{
                //d2r = "Yes";
                d2r = dsq.Tables[0].Rows[0]["billing"].ToString().ToLower();
                //}
                payment_type = ""+ dsq.Tables[0].Rows[0]["payment"].ToString();
                credit_limit = ""+ dsq.Tables[0].Rows[0]["credit_limit"].ToString();
            }
            dsq.Dispose();
        }
        else if (user_type.ToLower() == "employee")
        {
            querry = "select emp_type from tbl_employee where id='" + user_id + "'";
            DataSet dsq = cc.joinselect(querry);
            if (dsq.Tables[0].Rows.Count > 0)
            {
                if (dsq.Tables[0].Rows[0]["emp_type"].ToString().ToLower() == "d2r")
                {
                    //d2r = "Yes";
                    d2r = dsq.Tables[0].Rows[0]["emp_type"].ToString().ToLower();
                }
            }
            dsq.Dispose();
        }


        json += ",'special_user_type':'" + d2r+"'";
        json += ",'d2r':''";
        json += ",'payment_type':'" + payment_type+ "'";
        json += ",'credit_limit':'" + credit_limit + "'";
        json += ",'data':[{";

        //dealer care scheme
        if (user_type.ToLower() == "retailer")
        {
           
            querry = " SELECT id,name,datefrom,dateto,banner from tbl_dealer_care_scheme where cast(datefrom as date) <= CAST(CURRENT_TIMESTAMP AS DATE) and cast(dateto as date) >= CAST(CURRENT_TIMESTAMP AS DATE) and visibility=1 and state like '%" + state.TrimEnd(' ').TrimStart(' ') + "%' order by id desc ";
            DataSet dssa = cc.joinselect(querry);
            json += "'dealer_care_scheme':[";
            if (dssa.Tables[0].Rows.Count > 0)
            {
                json += "{'dealer_care_scheme_id':'" + dssa.Tables[0].Rows[0]["id"].ToString() + "'";
                json += ",'dealer_care_scheme_banner':'" + url + "/uploads/" + Uri.EscapeUriString(dssa.Tables[0].Rows[0]["banner"].ToString()) + "'";
                json += ",'dealer_care_scheme_name':'" + dssa.Tables[0].Rows[0]["name"].ToString() + "'";
                json += ",'dealer_care_scheme_date':'" + dssa.Tables[0].Rows[0]["datefrom"].ToString() + " - " + dssa.Tables[0].Rows[0]["dateto"].ToString() + "'";
                json += "}";
            }
            json += "],";
            dssa.Dispose();
        }

        List<string> mybrandIds = new List<string>();
        if (user_type.ToLower() == "dealer" || user_type.ToLower() == "subdealer")
        {
            querry = " select brand_id from tbl_catlog_user_brand where user_id="+user_id+" and user_type='"+user_type+"' ";
            DataSet dssa = cc.joinselect(querry);
            json += "'visible_brands':[";
            if (dssa.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dssa.Tables[0].Rows.Count; i++)
                {
                    json += "{'brand_id':'" + dssa.Tables[0].Rows[i]["brand_id"].ToString() + "'";
                    json += "},";

                    mybrandIds.Add(dssa.Tables[0].Rows[i]["brand_id"].ToString());
                }
                json = json.TrimEnd(',');
            }
            json += "],";
            dssa.Dispose();
        }



        //top banner
        querry = " SELECT id, image, state, type, addedon,tag,tag_id ";
        querry += " ,(case when tag='Brand' then isnull((select name from tbl_catlog_brand where id=tbl_catlog_banner.tag_id),'') ";
        querry += " when tag='Construction' then isnull((select name from tbl_catlog_construction where id=tbl_catlog_banner.tag_id),'')end)tagname ";
        querry += " FROM tbl_catlog_banner  ";
        querry += " where (','+state+',' like '%," + state + ",%') and type='Top' ";
        querry += "  order by id desc";
        DataTable dt = cc.joinselect1(querry);
        json += "'topbanner':[";
        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                json += "{'id':'" + dt.Rows[i]["id"].ToString() + "'";
                json += ",'image':'" + url + "/uploads/catlog/banner/" + Uri.EscapeUriString(dt.Rows[i]["image"].ToString()) + "'";
                json += ",'tag':'" + dt.Rows[i]["tag"].ToString() + "'";
                json += ",'tag_id':'" + dt.Rows[i]["tag_id"].ToString() + "'";
                json += ",'tagname':'" + dt.Rows[i]["tagname"].ToString() + "'";
                json += "},";
            }
            json = json.Remove(json.Length - 1);
        }
        dt.Dispose();

        json += "]";

        //bottom banner
        querry = " SELECT id, image, state, type, addedon,tag,tag_id ";
        querry += " ,(case when tag='Brand' then isnull((select name from tbl_catlog_brand where id=tbl_catlog_banner.tag_id),'') ";
        querry += " when tag='Construction' then isnull((select name from tbl_catlog_construction where id=tbl_catlog_banner.tag_id),'')end)tagname ";
        querry += " FROM tbl_catlog_banner  ";
        querry += " where (','+state+',' like '%," + state + ",%') and type='Bottom' ";
        querry += "  order by id desc";
        DataTable dt1 = cc.joinselect1(querry);
        json += ",'bottombanner':[";
        if (dt1.Rows.Count > 0)
        {
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                json += "{'id':'" + dt1.Rows[i]["id"].ToString() + "'";
                json += ",'image':'" + url + "/uploads/catlog/banner/" + Uri.EscapeUriString(dt1.Rows[i]["image"].ToString()) + "'";
                json += ",'tag':'" + dt1.Rows[i]["tag"].ToString() + "'";
                json += ",'tag_id':'" + dt1.Rows[i]["tag_id"].ToString() + "'";
                json += ",'tagname':'" + dt1.Rows[i]["tagname"].ToString() + "'";
                json += "},";
            }
            json = json.Remove(json.Length - 1);
        }
        json += "]";
        dt1.Dispose();




        json += ",'news':[";
        json += "{'id':''";
        json += ",'news':''";
        json += "}]";

        ////news
        //querry = " SELECT id, news, state, addedon FROM tbl_catlog_news ";
        //querry += " where (','+state+',' like '%," + state + ",%') ";
        //querry += "  order by id desc";
        //DataTable dt2 = cc.joinselect1(querry);
        //json += ",'news':[";
        //if (dt2.Rows.Count > 0)
        //{
        //    for (int i = 0; i < dt2.Rows.Count; i++)
        //    {
        //        json += "{'id':'" + dt2.Rows[i]["id"].ToString() + "'";
        //        json += ",'news':'" + dt2.Rows[i]["news"].ToString() + "'";
        //        json += "},";
        //    }
        //    json = json.Remove(json.Length - 1);
        //}
        //json += "]";
        //dt2.Dispose();


        ////new arrival products
        //querry = " SELECT top 10 p.id ,p.name,  p.art_no,p.category_id,p.construction_id,p.brand_id,  ";
        //querry += " c.name as categoryname, ";
        //querry += " con.name as constructionname,   ";
        //querry += " b.name as brandname,p.state,p.is_trending,p.is_newlaunch,p.description,p.image1  ";
        //querry += " ,isnull((SELECT top 1 mrp FROM   tbl_catlog_product_attribute where product_id=p.id and isdisplay='1'),'') as mrp ";
        //querry += "  ,isnull((SELECT top 1 product_id FROM   tbl_catlog_rating where product_id=p.id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as rating ";
        ////querry += " ,isnull((SELECT top 1 product_id FROM   tbl_catlog_wishlist where product_id=p.id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as wishlist ";
        //querry += " from tbl_catlog_product p    ";
        //querry += " INNER JOIN tbl_catlog_category c ON p.category_id = c.id ";
        //querry += " INNER JOIN tbl_catlog_brand b ON p.brand_id = b.id ";
        //querry += " INNER JOIN tbl_catlog_construction con ON p.construction_id = con.id ";
        //querry += " where (1=1) and p.activestatus='1' and p.id in (select product_id from tbl_catlog_product_attribute where activestatus='1' and (','+state+',' like '%," + state + ",%')) and p.is_newlaunch='1'";
        //querry += "  order by p.id desc";

        //new arrival products
        querry = " SELECT top 10 p.id ,p.name,  p.art_no,p.category_id,p.construction_id,p.brand_id,  ";
        querry += " c.name as categoryname, ";
        querry += " con.name as constructionname,   ";
        querry += " b.name as brandname,p.state,p.is_trending,p.is_newlaunch,p.description,p.image1  ";
        querry += " ,isnull((SELECT top 1 mrp FROM   tbl_catlog_product_attribute where product_id=p.id and isdisplay='1'),'') as mrp ";
        querry += "  ,isnull((SELECT top 1 product_id FROM   tbl_catlog_rating where product_id=p.id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as rating ";
        //querry += " ,isnull((SELECT top 1 product_id FROM   tbl_catlog_wishlist where product_id=p.id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as wishlist ";
        querry += " from tbl_catlog_product p    ";
        querry += " INNER JOIN tbl_catlog_category c ON p.category_id = c.id ";
        querry += " INNER JOIN tbl_catlog_brand b ON p.brand_id = b.id ";
        querry += " INNER JOIN tbl_catlog_construction con ON p.construction_id = con.id ";
        querry += " where (1=1) and p.activestatus='1' and (show_in_event is null or show_in_event=0)  and p.id in (select product_id from tbl_catlog_product_attribute where activestatus='1' and (','+state+',' like '%," + state + ",%')  and (','+new_launch_state+',' like '%," + state + ",%') )";
        
        if(d2r.ToLower()=="d2r")
        {
            querry += " and (p.pro_type='d2r' or p.pro_type='both') ";
        }
        else
        {
            querry += " and (p.pro_type='parivar' or p.pro_type='both' or p.pro_type is null) ";
        }
        
        querry += "  order by p.id desc";
        DataTable dt3 = cc.joinselect1(querry);


        if (user_type.ToLower() == "dealer" || user_type.ToLower() == "subdealer")
        {
            //get only visible brands products
            var carton_rows = dt3.AsEnumerable().Where(r => mybrandIds.Contains(r["brand_id"].ToString()));
            if (carton_rows.Any())
                dt3 = carton_rows.CopyToDataTable();
        }



        json += ",'product':[";
        if (dt3.Rows.Count > 0)
        {
            for (int i = 0; i < dt3.Rows.Count; i++)
            {
                json += "{'id':'" + dt3.Rows[i]["id"].ToString() + "'";
                json += ",'name':'" + dt3.Rows[i]["name"].ToString() + "'";
                json += ",'art_no':'" + dt3.Rows[i]["art_no"].ToString() + "'";
                json += ",'categoryname':'" + dt3.Rows[i]["categoryname"].ToString() + "'";
                json += ",'category_id':'" + dt3.Rows[i]["category_id"].ToString() + "'";
                json += ",'brandname':'" + dt3.Rows[i]["brandname"].ToString() + "'";
                json += ",'brand_id':'" + dt3.Rows[i]["brand_id"].ToString() + "'";
                json += ",'constructionname':'" + dt3.Rows[i]["constructionname"].ToString() + "'";
                json += ",'construction_id':'" + dt3.Rows[i]["construction_id"].ToString() + "'";
                json += ",'mrp':'" + dt3.Rows[i]["mrp"].ToString() + "'";
                json += ",'description':'" + dt3.Rows[i]["description"].ToString() + "'";

                //if (dt3.Rows[i]["image1"].ToString() != "")
                //    json += ",'brochure':'" + url + "/uploads/catlog/product-brochure/" + dt3.Rows[i]["image1"].ToString() + "'";
                //else
                //    json += ",'brochure':''";

                if (dt3.Rows[i]["rating"].ToString() != "") //user rate this product exist
                    json += ",'rating':true";
                else
                    json += ",'rating':false";




                json += ",'attributes':[";
                //querry = " SELECT attribute.id, attribute.product_id,attribute.size_id,attribute.color_id,attribute.subcategory_id, color.color,color.color_code, size.size, subcategory.name as subcategoryname, attribute.mrp, attribute.image1, attribute.image2, attribute.image3, attribute.image4, attribute.image5, attribute.activestatus  ";
                //querry += " ,isnull((SELECT top 1 product_id FROM   tbl_catlog_wishlist where product_id=attribute.product_id and color_id=attribute.color_id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as wishlist ";
                //querry += " FROM   tbl_catlog_product_attribute attribute ";
                //querry += " INNER JOIN tbl_catlog_subcategory subcategory ON attribute.subcategory_id = subcategory.id  ";
                //querry += " INNER JOIN tbl_catlog_size size ON attribute.size_id = size.id  ";
                //querry += " INNER JOIN tbl_catlog_color color ON attribute.color_id = color.id  ";
                //querry += " where attribute.activestatus='1' and attribute.product_id='" + dt3.Rows[i]["id"].ToString() + "' and (','+state+',' like '%," + state + ",%') ";
                //querry += " order by attribute.display_order asc ";

                querry = " SELECT attribute.id, attribute.product_id,attribute.size_id,attribute.color_id,attribute.subcategory_id, color.color,color.color_code, size.size, subcategory.name as subcategoryname, attribute.mrp, attribute.image1, attribute.image2, attribute.image3, attribute.image4, attribute.image5, attribute.activestatus  ";
                querry += " ,isnull(w.product_id,'') as wishlist   ";
                querry += " FROM   tbl_catlog_product_attribute attribute ";
                querry += " INNER JOIN tbl_catlog_subcategory subcategory ON attribute.subcategory_id = subcategory.id  ";
                querry += " INNER JOIN tbl_catlog_size size ON attribute.size_id = size.id  ";
                querry += " INNER JOIN tbl_catlog_color color ON attribute.color_id = color.id  ";
                querry += " LEFT JOIN tbl_catlog_wishlist w on w.product_id=attribute.product_id and w.color_id=attribute.color_id and w.user_id='" + user_id + "' and w.user_type='" + user_type + "'  ";
                querry += " where attribute.activestatus='1' and attribute.product_id='" + dt3.Rows[i]["id"].ToString() + "' and (','+state+',' like '%," + state + ",%') ";
                querry += " order by attribute.display_order asc ";
                DataSet ds1 = cc.joinselect(querry);
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < ds1.Tables[0].Rows.Count; j++)
                    {
                        json += "{'id':'" + ds1.Tables[0].Rows[j]["id"].ToString() + "'";
                        json += ",'color':'" + ds1.Tables[0].Rows[j]["color"].ToString() + "'";
                        json += ",'color_code':'" + ds1.Tables[0].Rows[j]["color_code"].ToString() + "'";
                        json += ",'color_id':'" + ds1.Tables[0].Rows[j]["color_id"].ToString() + "'";
                        json += ",'size':'" + ds1.Tables[0].Rows[j]["size"].ToString() + "'";
                        json += ",'size_id':'" + ds1.Tables[0].Rows[j]["size_id"].ToString() + "'";
                        json += ",'subcategoryname':'" + ds1.Tables[0].Rows[j]["subcategoryname"].ToString() + "'";
                        json += ",'subcategory_id':'" + ds1.Tables[0].Rows[j]["subcategory_id"].ToString() + "'";
                        json += ",'mrp':'" + ds1.Tables[0].Rows[j]["mrp"].ToString() + "'";
                        json += ",'images':[";
                        json += "{'image':''}";
                        if (ds1.Tables[0].Rows[j]["image1"].ToString() != "")
                            json += ",{'image':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image1"].ToString()) + "'}";
                        if (ds1.Tables[0].Rows[j]["image2"].ToString() != "")
                            json += ",{'image':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image2"].ToString()) + "'}";
                        if (ds1.Tables[0].Rows[j]["image3"].ToString() != "")
                            json += ",{'image':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image3"].ToString()) + "'}";
                        if (ds1.Tables[0].Rows[j]["image4"].ToString() != "")
                            json += ",{'image':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image4"].ToString()) + "'}";
                        json += "]";

                        if (ds1.Tables[0].Rows[j]["image5"].ToString() != "")
                            json += ",'brochure':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image5"].ToString()) + "'";
                        else
                            json += ",'brochure':''";

                        if (ds1.Tables[0].Rows[j]["wishlist"].ToString() != "") //user wishlist this product exist
                            json += ",'wishlist':true";
                        else
                            json += ",'wishlist':false";

                        json += "},";
                    }
                    json = json.Remove(json.Length - 1);
                }
                json += "]},";
                ds1.Dispose();
            }
            json = json.Remove(json.Length - 1);
        }
        json += "]";
        dt3.Dispose();


        //////trending products
        ////querry = " SELECT top 10 p.id ,p.name,  p.art_no,p.category_id,p.construction_id,p.brand_id,  ";
        ////querry += " c.name as categoryname, ";
        ////querry += " con.name as constructionname,   ";
        ////querry += " b.name as brandname,p.state,p.is_trending,p.is_newlaunch,p.description,p.image1  ";
        ////querry += " ,isnull((SELECT top 1 mrp FROM   tbl_catlog_product_attribute where product_id=p.id and isdisplay='1'),'') as mrp ";
        ////querry += "  ,isnull((SELECT top 1 product_id FROM   tbl_catlog_rating where product_id=p.id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as rating ";
        //////querry += " ,isnull((SELECT top 1 product_id FROM   tbl_catlog_wishlist where product_id=p.id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as wishlist ";
        ////querry += " from tbl_catlog_product p    ";
        ////querry += " INNER JOIN tbl_catlog_category c ON p.category_id = c.id ";
        ////querry += " INNER JOIN tbl_catlog_brand b ON p.brand_id = b.id ";
        ////querry += " INNER JOIN tbl_catlog_construction con ON p.construction_id = con.id ";
        ////querry += " where (1=1) and p.activestatus='1' and p.id in (select product_id from tbl_catlog_product_attribute where activestatus='1' and (','+state+',' like '%," + state + ",%')) and p.is_trending='1'";
        ////querry += "  order by p.id desc";


        ////trending products
        //querry = " SELECT top 10 p.id ,p.name,  p.art_no,p.category_id,p.construction_id,p.brand_id,  ";
        //querry += " c.name as categoryname, ";
        //querry += " con.name as constructionname,   ";
        //querry += " b.name as brandname,p.state,p.is_trending,p.is_newlaunch,p.description,p.image1  ";
        //querry += " ,isnull((SELECT top 1 mrp FROM   tbl_catlog_product_attribute where product_id=p.id and isdisplay='1'),'') as mrp ";
        //querry += "  ,isnull((SELECT top 1 product_id FROM   tbl_catlog_rating where product_id=p.id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as rating ";
        ////querry += " ,isnull((SELECT top 1 product_id FROM   tbl_catlog_wishlist where product_id=p.id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as wishlist ";
        //querry += " from tbl_catlog_product p    ";
        //querry += " INNER JOIN tbl_catlog_category c ON p.category_id = c.id ";
        //querry += " INNER JOIN tbl_catlog_brand b ON p.brand_id = b.id ";
        //querry += " INNER JOIN tbl_catlog_construction con ON p.construction_id = con.id ";
        //querry += " where (1=1) and p.activestatus='1' and p.id in (select product_id from tbl_catlog_product_attribute where activestatus='1' and (','+state+',' like '%," + state + ",%')  and (','+new_launch_state+',' like '%," + state + ",%') )";
        //querry += "  order by p.id desc";
        //DataTable dt5 = cc.joinselect1(querry);
        ////Response.Write(querry);
        //json += ",'trendingproduct':[";
        //if (dt5.Rows.Count > 0)
        //{
        //    for (int i = 0; i < dt5.Rows.Count; i++)
        //    {

        //        json += "{'id':'" + dt5.Rows[i]["id"].ToString() + "'";
        //        json += ",'name':'" + dt5.Rows[i]["name"].ToString() + "'";
        //        json += ",'art_no':'" + dt5.Rows[i]["art_no"].ToString() + "'";
        //        json += ",'categoryname':'" + dt5.Rows[i]["categoryname"].ToString() + "'";
        //        json += ",'category_id':'" + dt5.Rows[i]["category_id"].ToString() + "'";
        //        json += ",'brandname':'" + dt5.Rows[i]["brandname"].ToString() + "'";
        //        json += ",'brand_id':'" + dt5.Rows[i]["brand_id"].ToString() + "'";
        //        json += ",'constructionname':'" + dt5.Rows[i]["constructionname"].ToString() + "'";
        //        json += ",'construction_id':'" + dt5.Rows[i]["construction_id"].ToString() + "'";
        //        json += ",'mrp':'" + dt5.Rows[i]["mrp"].ToString() + "'";
        //        json += ",'description':'" + dt5.Rows[i]["description"].ToString() + "'";

        //        //if (dt5.Rows[i]["image1"].ToString() != "")
        //        //    json += ",'brochure':'" + url + "/uploads/catlog/product-brochure/" + dt5.Rows[i]["image1"].ToString() + "'";
        //        //else
        //        //    json += ",'brochure':''";

        //        if (dt5.Rows[i]["rating"].ToString() != "") //user rate this product exist
        //            json += ",'rating':true";
        //        else
        //            json += ",'rating':false";




        //        json += ",'attributes':[";
        //        querry = " SELECT attribute.id, attribute.product_id,attribute.size_id,attribute.color_id,attribute.subcategory_id, color.color,color.color_code, size.size, subcategory.name as subcategoryname, attribute.mrp, attribute.image1, attribute.image2, attribute.image3, attribute.image4, attribute.image5, attribute.activestatus  ";
        //        querry += " ,isnull((SELECT top 1 product_id FROM   tbl_catlog_wishlist where product_id=attribute.product_id and color_id=attribute.color_id and user_id='" + user_id + "' and user_type='" + user_type + "'),'') as wishlist ";
        //        querry += " FROM   tbl_catlog_product_attribute attribute ";
        //        querry += " INNER JOIN tbl_catlog_subcategory subcategory ON attribute.subcategory_id = subcategory.id  ";
        //        querry += " INNER JOIN tbl_catlog_size size ON attribute.size_id = size.id  ";
        //        querry += " INNER JOIN tbl_catlog_color color ON attribute.color_id = color.id  ";
        //        querry += " where attribute.activestatus='1' and attribute.product_id='" + dt5.Rows[i]["id"].ToString() + "' and (','+state+',' like '%," + state + ",%') ";
        //        querry += " order by attribute.display_order asc ";
        //        DataSet ds1 = cc.joinselect(querry);
        //        if (ds1.Tables[0].Rows.Count > 0)
        //        {
        //            for (int j = 0; j < ds1.Tables[0].Rows.Count; j++)
        //            {
        //                json += "{'id':'" + ds1.Tables[0].Rows[j]["id"].ToString() + "'";
        //                json += ",'color':'" + ds1.Tables[0].Rows[j]["color"].ToString() + "'";
        //                json += ",'color_code':'" + ds1.Tables[0].Rows[j]["color_code"].ToString() + "'";
        //                json += ",'color_id':'" + ds1.Tables[0].Rows[j]["color_id"].ToString() + "'";
        //                json += ",'size':'" + ds1.Tables[0].Rows[j]["size"].ToString() + "'";
        //                json += ",'size_id':'" + ds1.Tables[0].Rows[j]["size_id"].ToString() + "'";
        //                json += ",'subcategoryname':'" + ds1.Tables[0].Rows[j]["subcategoryname"].ToString() + "'";
        //                json += ",'subcategory_id':'" + ds1.Tables[0].Rows[j]["subcategory_id"].ToString() + "'";
        //                json += ",'mrp':'" + ds1.Tables[0].Rows[j]["mrp"].ToString() + "'";
        //                json += ",'images':[";
        //                json += "{'image':''}";
        //                if (ds1.Tables[0].Rows[j]["image1"].ToString() != "")
        //                    json += ",{'image':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image1"].ToString()) + "'}";
        //                if (ds1.Tables[0].Rows[j]["image2"].ToString() != "")
        //                    json += ",{'image':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image2"].ToString()) + "'}";
        //                if (ds1.Tables[0].Rows[j]["image3"].ToString() != "")
        //                    json += ",{'image':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image3"].ToString()) + "'}";
        //                if (ds1.Tables[0].Rows[j]["image4"].ToString() != "")
        //                    json += ",{'image':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image4"].ToString()) + "'}";
        //                json += "]";

        //                if (ds1.Tables[0].Rows[j]["image5"].ToString() != "")
        //                    json += ",'brochure':'" + url + "/uploads/catlog/product/" + Uri.EscapeUriString(ds1.Tables[0].Rows[j]["image5"].ToString()) + "'";
        //                else
        //                    json += ",'brochure':''";

        //                if (ds1.Tables[0].Rows[j]["wishlist"].ToString() != "") //user wishlist this product exist
        //                    json += ",'wishlist':true";
        //                else
        //                    json += ",'wishlist':false";

        //                json += "},";
        //            }
        //            json = json.Remove(json.Length - 1);
        //        }
        //        json += "]},";
        //        ds1.Dispose();
        //    }
        //    json = json.Remove(json.Length - 1);
        //}
        //json += "]";
        //dt5.Dispose();

        json += ",'trendingproduct':[";
        json += "{'id':''";
        json += ",'name':''";
        json += ",'art_no':''";
        json += ",'categoryname':''";
        json += ",'category_id':''";
        json += ",'brandname':''";
        json += ",'brand_id':''";
        json += ",'constructionname':''";
        json += ",'construction_id':''";
        json += ",'mrp':''";
        json += ",'description':''";
        json += ",'rating':true";
        json += ",'attributes':[";
        json += "{'id':''";
        json += ",'color':''";
        json += ",'color_code':''";
        json += ",'color_id':''";
        json += ",'size':''";
        json += ",'size_id':''";
        json += ",'subcategoryname':''";
        json += ",'subcategory_id':''";
        json += ",'mrp':''";
        json += ",'images':[";
        json += "{'image':''}";
        json += "]";        
        json += ",'brochure':''";
        json += ",'wishlist':true";    
        json += "}]";
        json += "}]";



        //brand
        querry = " SELECT id, name, logo FROM tbl_catlog_brand ";
        if(state.ToLower()=="tamilnadu")
            querry += " where id not in(19,2,22) ";
        else
            querry += " where id not in(18,19,2,22) ";

        if (d2r == "d2r")
        {
            querry += " and id in (27,5) ";
        }
        querry += " order by disp_order asc ";


        DataTable dt4 = cc.joinselect1(querry);

        if (user_type.ToLower() == "dealer" || user_type.ToLower() == "subdealer")
        {
            //get only visible brands products
            var carton_rows = dt4.AsEnumerable().Where(r => mybrandIds.Contains(r["id"].ToString()));
            if (carton_rows.Any())
                dt4 = carton_rows.CopyToDataTable();
        }



        json += ",'brand':[";
        if (dt4.Rows.Count > 0)
        {
            for (int i = 0; i < dt4.Rows.Count; i++)
            {
                json += "{'id':'" + dt4.Rows[i]["id"].ToString() + "'";
                json += ",'name':'" + dt4.Rows[i]["name"].ToString() + "'";
                json += ",'logo':'" + url + "/uploads/catlog/brand/" + Uri.EscapeUriString(dt4.Rows[i]["logo"].ToString()) + "'";
                json += "},";
            }
            json = json.Remove(json.Length - 1);
        }
        json += "]";
        dt4.Dispose();


        date = serverdate.time().ToString();

        //        //newlaunch
        //        querry = "";
        //        querry = @" SELECT id, name,FORMAT (startdate, 'dd/MM/yyyy')startdate, FORMAT (enddate, 'dd/MM/yyyy')enddate, isnull(quantity,'')quantity, state, activestatus, addedon, intimation_count 
        //                    FROM     dbo.tbl_catlog_newlaunch n 
        //                    where activestatus=1 and (','+state+',' like '%," + state + @",%') 
        //                    and (convert(date,startdate) <= convert(date,'" + date + "') and convert(date,enddate) >= convert(date,'" + date + @"')) 
        //and id in(select newlaunch_id from tbl_catlog_newlaunch_artno where activestatus=1)
        //";
        //        DataTable dt6 = cc.joinselect1(querry);
        //        json += ",'newlauch':[";
        //        if (dt6.Rows.Count > 0)
        //        {

        //            json += "{'id':'" + dt6.Rows[0]["id"].ToString() + "'";
        //            json += ",'startdate':'" + dt6.Rows[0]["startdate"].ToString() + "'";
        //            json += ",'enddate':'" + dt6.Rows[0]["enddate"].ToString() + "'";
        //            json += ",'quantity':'" + dt6.Rows[0]["quantity"].ToString() + "'";
        //            json += "}";
        //        }
        //        json += "]";
        //        dt6.Dispose();

        json += ",'newlauch':[";
            json += "{'id':''";
            json += ",'startdate':''";
            json += ",'enddate':''";
            json += ",'quantity':''";
            json += "}";
        json += "]";


        if (user_type.ToLower() == "customer")
        {
            // retailer stores near by
            //select top 5 r.id,r.name,r.mobile,r.state,r.district,r.location,r.address,r.pincode,r.latitude,r.longitude,isnull(r.image1,'')rimage, isnull(convert(decimal(18,2),(ACOS(SIN(PI()*(convert(float,'" + lattitude + "'))/180.0)*SIN(PI()*(convert(float,nullif(r.latitude,'')))/180.0)+COS(PI()*(convert(float,'" + lattitude + "'))/180.0)*COS(PI()*(convert(float,nullif(r.latitude,'')))/180.0)*COS(PI()*(convert(float,nullif(r.longitude,'')))/180.0-PI()*(convert(float,'" + longitude + "'))/180.0))*6371)),'0')distance from tbl_retailers r where r.isapproved=1 and r.delete_status<>1 and ACOS(SIN(PI()*(convert(float,'11.2588'))/180.0)*SIN(PI()*(convert(float,r.latitude))/180.0)+COS(PI()*(convert(float,'11.2588'))/180.0)*COS(PI()*(convert(float,r.latitude))/180.0)*COS(PI()*(convert(float,r.longitude))/180.0-PI()*(convert(float,'75.7804'))/180.0))*6371<9

            //     ACOS(SIN(PI()*@lat1/180.0)*SIN(PI()*@lat2/180.0)+COS(PI()*@lat1/180.0)*COS(PI()*@lat2/180.0)*COS(PI()*@lon2/180.0-PI()*@lon1/180.0))*6371
            bool custdataFlag = false;
            if (!String.IsNullOrEmpty(lattitude) && !String.IsNullOrEmpty(longitude))
            {
                querry = "";
                querry = @"select top 3 r.id,r.name,rsc.discount,r.mobile,r.state,r.district,r.location,r.address,r.pincode,r.latitude,r.longitude,isnull(r.image1,'')rimage, isnull(convert(decimal(18,2),(ACOS(SIN(PI()*(convert(float,'" + lattitude + "'))/180.0)*SIN(PI()*(convert(float,nullif(r.latitude,'')))/180.0)+COS(PI()*(convert(float,'" + lattitude + "'))/180.0)*COS(PI()*(convert(float,nullif(r.latitude,'')))/180.0)*COS(PI()*(convert(float,nullif(r.longitude,'')))/180.0-PI()*(convert(float,'" + longitude + "'))/180.0))*6371)),'0')distance,r.homedelivery_status from tbl_retailers r left join tbl_retailer_scheme2025 rsc on r.id=rsc.retailer_id where r.isapproved=1 and r.delete_status<>1 and ACOS(SIN(PI()*(convert(float,'" + lattitude + "'))/180.0)*SIN(PI()*(convert(float,r.latitude))/180.0)+COS(PI()*(convert(float,'" + lattitude + "'))/180.0)*COS(PI()*(convert(float,r.latitude))/180.0)*COS(PI()*(convert(float,r.longitude))/180.0-PI()*(convert(float,'" + longitude + "'))/180.0))*6371<10  order by distance asc ";
                DataTable dt8 = cc.joinselect1(querry);

                if (dt8.Rows.Count > 0)
                {
                    custdataFlag = true;
                    json += ",'stores':[";
                    for (int i = 0; i < dt8.Rows.Count; i++)
                    {
                        json += "{'id':'" + dt8.Rows[i]["id"].ToString() + "'";
                        json += ",'name':'" + dt8.Rows[i]["name"].ToString() + "'";
                        json += ",'mobile':'" + dt8.Rows[i]["mobile"].ToString() + "'";
                        json += ",'state':'" + dt8.Rows[i]["state"].ToString() + "'";
                        json += ",'district':'" + dt8.Rows[i]["district"].ToString() + "'";
                        json += ",'location':'" + dt8.Rows[i]["location"].ToString() + "'";
                        json += ",'address':'" + dt8.Rows[i]["address"].ToString() + "'";
                        json += ",'pincode':'" + dt8.Rows[i]["pincode"].ToString() + "'";
                        json += ",'latitude':'" + dt8.Rows[i]["latitude"].ToString() + "'";
                        json += ",'longitude':'" + dt8.Rows[i]["longitude"].ToString() + "'";
                        json += ",'distance':'" + dt8.Rows[i]["distance"].ToString() + "'";
                        json += ",'homedelivery_status':'" + dt8.Rows[i]["homedelivery_status"].ToString() + "'";
                        json += ",'discount_percentage':'" + dt8.Rows[i]["discount"].ToString() + "'";
                        //json += ",'rimage':'" + (string.IsNullOrEmpty(dt8.Rows[i]["rimage"].ToString()) ? (url + "/uploads/profile/retailer/store-512.png") : (url + "/uploads/profile/retailer/store-512.png")) + "'";
                        json += ",'rimage':'" + (string.IsNullOrEmpty(dt8.Rows[i]["rimage"].ToString()) ? "" : (url + "/uploads/profile/retailer/" + dt8.Rows[i]["rimage"].ToString())) + "'";
                        json += "},";
                    }
                    json = json.Remove(json.Length - 1);

                    json += "]";
                }
                dt8.Dispose();
            }
            if (!custdataFlag)
            {
                querry = "";
                querry = @"select top 3 r.id,rsc.discount,r.name,r.mobile,r.state,r.district,r.location,r.address,r.pincode,r.latitude,r.longitude,isnull(r.image1,'')rimage,r.homedelivery_status from tbl_retailers r left join tbl_retailer_scheme2025 rsc on r.id=rsc.retailer_id inner join tbl_catalog_customer c on c.state = r.state and  c.district=r.district and c.id ='" + user_id + "' where r.isapproved=1 and r.delete_status<>1 ";
                DataTable dt7 = cc.joinselect1(querry);
                json += ",'stores':[";
                if (dt7.Rows.Count > 0)
                {
                    for (int i = 0; i < dt7.Rows.Count; i++)
                    {
                        json += "{'id':'" + dt7.Rows[i]["id"].ToString() + "'";
                        json += ",'name':'" + dt7.Rows[i]["name"].ToString() + "'";
                        json += ",'mobile':'" + dt7.Rows[i]["mobile"].ToString() + "'";
                        json += ",'state':'" + dt7.Rows[i]["state"].ToString() + "'";
                        json += ",'district':'" + dt7.Rows[i]["district"].ToString() + "'";
                        json += ",'location':'" + dt7.Rows[i]["location"].ToString() + "'";
                        json += ",'address':'" + dt7.Rows[i]["address"].ToString() + "'";
                        json += ",'pincode':'" + dt7.Rows[i]["pincode"].ToString() + "'";
                        json += ",'latitude':'" + dt7.Rows[i]["latitude"].ToString() + "'";
                        json += ",'longitude':'" + dt7.Rows[i]["longitude"].ToString() + "'";
                        json += ",'distance':''";
                        json += ",'homedelivery_status':'" + dt7.Rows[i]["homedelivery_status"].ToString() + "'";
                        json += ",'discount_percentage':'" + dt7.Rows[i]["discount"].ToString() + "'";
                        json += ",'rimage':'" + (string.IsNullOrEmpty(dt7.Rows[i]["rimage"].ToString()) ? "" : (url + "/uploads/profile/retailer/" + dt7.Rows[i]["rimage"].ToString())) + "'";
                        // json += ",'rimage':'" + (string.IsNullOrEmpty(dt7.Rows[i]["rimage"].ToString()) ? (url + "/uploads/profile/retailer/store-512.png") : (url + "/uploads/profile/retailer/store-512.png")) + "'";
                        json += "},";
                    }
                    json = json.Remove(json.Length - 1);

                }
                dt7.Dispose();
                json += "]";
            }
        }


        json += "}]}";

        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
    public DataSet getexceldata(string path)
    {
        //checking to whome order taking menu should enable
        string conString = "";
        string excelPath = Server.MapPath(path);
        string strFileType = ".xlsx";
        //Connection String to Excel Workbooks
        if (strFileType.Trim() == ".xls")
        {
            conString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
        }
        else if (strFileType.Trim() == ".xlsx")
        {
            conString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
        }
        string query = "SELECT * FROM [Sheet1$]";
        OleDbConnection conn = new OleDbConnection(conString);
        if (conn.State == ConnectionState.Closed)
            conn.Open();
        OleDbCommand cmd = new OleDbCommand(query, conn);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataSet dsq = new DataSet();
        da.Fill(dsq);

        conn.Close();
        conn.Dispose();
        cmd.Dispose();
        da.Dispose();

        return dsq;
    }

}