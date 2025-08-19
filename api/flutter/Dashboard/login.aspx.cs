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
    GetBaseURL objbaseurl = new GetBaseURL();
    string querry, condition, username="", code="", password="",type="";
    string json, url;
    protected void Page_Load(object sender, EventArgs e)
    {
        url = objbaseurl.Geturl();
        if (Request.Form["type"].ToString() != null && Request.Form["password"].ToString() != null && Request.Form["username"].ToString() != null)
        {
            username = Request.Form["username"].ToString();
            password = Request.Form["password"].ToString();
            type = Request.Form["type"].ToString();

            login(username,password,type);
        }
        else
        {
            json = "{ 'status': [{'status':'Failure','Message' :'Please provide all details','otp':''}]}";
        }
    }
    public void login(string username, string password, string type)
    {
        string table = "", condition2="";
        if (Request.Form["type"].ToString().ToLower() == "retailer")
        {
            table = "tbl_retailers";
        }
        else if (Request.Form["type"].ToString().ToLower() == "subdealer")
        {
            table = "tbl_subdealers";
        }
        else
            table = "tbl_dealers";


        if (type.ToLower() == "retailer")//for retailers new fields
        {
            querry = "select id,password,name,code,isapproved,mobile_approve_status,state,contact_person,mobile,landline,email,district,pincode,location,address, country,profile_image,verify_status,homedelivery_status,sister_concern_id,order_approval from " + table;
        }
        else
        {
            querry = "select id,password,name,code,isapproved,mobile_approve_status,state,contact_person,mobile,landline,email,district,pincode,location,address, country,profile_image,'' sister_concern_id,order_approval from " + table;
        }

        try
        {
            int length = username.Length;
            if (length >= 10 && length <= 12)
            {
                condition2 = " or mobile like '%" + safesql.SafeSqlLiterall(username, 2) + "%'";
            }
        }
        catch (Exception r)
        {
        }

        string condition = " and (block_status=0 or block_status is null) and delete_status='0' and (code='" + safesql.SafeSqlLiterall(username.ToLower(), 2) + "' " + condition2 + " ) ";
        DataSet ds = cc.select(querry, condition);
        if (ds.Tables[0].Rows.Count > 0)
        {
            string country = ds.Tables[0].Rows[0].ItemArray.GetValue(15).ToString();

            if (ds.Tables[0].Rows[0].ItemArray.GetValue(4).ToString() == "1")
            {
                if (ds.Tables[0].Rows[0].ItemArray.GetValue(1).ToString().ToLower() == safesql.SafeSqlLiterall(password.ToLower(), 2))
                {
                    bool negative = CheckNegativePoint(ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), ds.Tables[0].Rows[0].ItemArray.GetValue(3).ToString(), type, ds.Tables[0].Rows[0].ItemArray.GetValue(6).ToString());
                    if (negative == true)
                    {
                        json = "{ 'status': [{'status':'Failure','Message' :'Please Contact Administrator. Phone:8589914400','otp':'1'}]}";
                    }
                    else
                    {
                        json = "{ 'status': [{'status':'Success','Message' :'Logged In Successfully.','code':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(3).ToString().ToUpper(), 2) + "'";
                        json += ",'type':'" + safesql.SafeSqlLiterall(type.ToString().ToLower(), 2) + "'";
                        json += ",'id':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "'";
                        json += ",'otp':'1',";
                        json += "'state':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(6).ToString(), 2) + "','name':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(2).ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd(), 2) + "'";
                         json += ",'contact_person':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(7).ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd(), 2)+ "'";
                        json += ",'mobile':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(8).ToString(), 2) + "'";
                        json += ",'landline':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(9).ToString(), 2) + "'";
                        json += ",'email':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(10).ToString(), 2) + "'";
                        json += ",'district':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(11).ToString(), 2) + "'";
                        json += ",'pincode':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(12).ToString(), 2) + "'";
                        json += ",'location':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(13).ToString().Replace("\r", "").Replace("\n", "").Replace("\t", ""), 2) + "'";
                        json += ",'address':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(14).ToString(), 2).Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                        json += ",'country':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(15).ToString(), 2) + "'";
                        json += ",'sister_concern_id':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0]["sister_concern_id"].ToString(), 2) + "'";
                        json += ",'order_approval_menu':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0]["order_approval"].ToString(), 2) + "'";

                        if (ds.Tables[0].Rows[0].ItemArray.GetValue(16).ToString() != "")
                            json += ",'profile_image':'" + url + "/uploads/profile/"+ type.ToLower() + "/" + ds.Tables[0].Rows[0].ItemArray.GetValue(16).ToString() + "'";
                        else
                            json += ",'profile_image':''";

                        if (type.ToLower() == "retailer")//for retailers new fields
                        {
                            json += ",'verify_status':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(17).ToString(), 2) + "'";
                            json += ",'homedelivery_status':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0]["homedelivery_status"].ToString(), 2) + "'";

                        }
			else
			   json += ",'homedelivery_status':'0'";


                        string state = ds.Tables[0].Rows[0].ItemArray.GetValue(6).ToString();

                        querry = " SELECT id,name,date_frm,actual_enddate_transfer,display_scheme from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state + "%'";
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
                            if (safesql.SafeSqlLiterall(dss.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) != "")
                            {
                                querry = " SELECT distinct(dealer) ";
                                querry += " FROM tbl_giftclaims AS g WHERE (userid = '" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "' and scheme = '" + safesql.SafeSqlLiterall(dss.Tables[0].Rows[0].ItemArray.GetValue(0).ToString(), 2) + "'  )  ";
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
                        dss.Dispose();
                        json += "}]}";
                    }
                }
                else
                {
                    json = "{ 'status': [{'status':'Failure','Message' :'Incorrect Password','otp':'1'}]}";
                }
            }
            else
            {
                if (ds.Tables[0].Rows[0].ItemArray.GetValue(5).ToString() != "1")
                {
                    Random rnd = new Random();
                    int mkey = rnd.Next(100000, 999999);
                    string mobile_key = mkey.ToString();

                    int cou = 0;
                    querry = "";
                    int length = username.Length;
                    if (length >= 10 && length <= 12)
                        querry = "UPDATE " + table + " SET mobile_key='" + mobile_key + "' WHERE delete_status='0' and mobile like '%" + safesql.SafeSqlLiterall(username, 2) + "%'";
                    else
                        querry = "UPDATE " + table + " SET mobile_key='" + mobile_key + "' WHERE delete_status='0' and code='" + safesql.SafeSqlLiterall(username.ToLower(), 2) + "'";
                    int q = cc.Insert(querry);
                    if (q > 0)
                    {
                        //sms
                        sendsms(ds.Tables[0].Rows[0].ItemArray.GetValue(8).ToString(), mobile_key,country);
                        //sms

                        json = "{ 'status': [{'status':'Failure','Message' :'Please verify your mobile number using code send to mobile number !','otp':'0'}]}";
                    }
                    else
                    {
                        json = "{'status':false,'Message' :'Error in mobile verification check !!','otp':'1'}";
                    }
                }
                else
                {
                    json = "{ 'status': [{'status':'Failure','Message' :'Please wait for admin to approve your profile','otp':'1'}]}";
                }
            }

        }
        else
        {
            json = "{ 'status': [{'status':'Failure','Message' :'Username Does not Exist','otp':'1'}]}";
        }
        ds.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }

    public bool CheckNegativePoint(string userid, string code, string type, string state)
    {
        querry = " SELECT id,name,date_frm,actual_enddate_transfer,display_scheme from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state + "%'";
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
            string scheme = dss.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();

            double totalclaimed = 0;

            querry = " SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_giftclaims WHERE (userid='" + userid + "') AND (usertype='" + type + "') and (claimstatus='Claimed') and scheme='" + scheme + "' ";
            DataSet dsc = cc.joinselect(querry);
            if (dsc.Tables[0].Rows.Count > 0)
            {
                totalclaimed = Convert.ToDouble(dsc.Tables[0].Rows[0].ItemArray[0].ToString());
            }
            dsc.Dispose();

            double recieved_point = 0;
            double transfer_point = 0;
            double balance_point = 0;

            querry = "SELECT isnull(sum(point),0) from tbl_dealer_sales where scheme='" + scheme + "' and code='" + code + "' ";
            DataSet dss1 = cc.joinselect(querry);
            if (dss1.Tables[0].Rows.Count > 0)
            {
                recieved_point = Math.Floor(Convert.ToDouble(dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString()));
            }
            dss1.Dispose();


            querry = "SELECT isnull(sum(point),0) from tbl_dealer_sales where scheme='" + scheme + "' and addedby='" + code + "' and addedtype='" + type + "' ";
            DataSet dssd2 = cc.joinselect(querry);
            if (dssd2.Tables[0].Rows.Count > 0)
            {
                transfer_point = Math.Floor(Convert.ToDouble(dssd2.Tables[0].Rows[0].ItemArray.GetValue(0).ToString()));
            }
            dssd2.Dispose();

            balance_point = Math.Floor(recieved_point - transfer_point);
            balance_point = Math.Floor(balance_point - totalclaimed);
            dss.Dispose();
            if (balance_point < 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        else
        {
            dss.Dispose();
            return false;
        }
        
    }

    public void sendsms(string mob, string code, string coun)
    {
        if (coun.ToLower().ToString() == "sri lanka")
        {
            if (mob.Length == 9)
            {

                string smsmessage = code + " is your OTP for  VKC Parivar registration. ";
                System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://sms.textware.lk:5000/sms/send_sms.php?username=vkc_group&password=Vkc72Grp&src=VKC-PARIVAR&dst=" + mob + "&msg=" + smsmessage + "&dr=1");
                //System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://bhashsms.com/api/sendmsg.php?user=9995312906&pass=ayyappan65&sender=vkcpar&phone=" + mob + "&text=" + smsmessage + "&priority=ndnd&stype=normal");
                System.Net.HttpWebResponse myResp = (System.Net.HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                string responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();
            }
        }
        else //else if (coun.ToLower().ToString() == "india")
        {
            if (mob.Length == 10)
            {

                string smsmessage = code + " is your OTP for  VKC Parivar registration. ";
                System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://api.msg91.com/api/sendhttp.php?country=91&sender=VKCPAR&route=4&mobiles=" + mob + "&authkey=251526AWfmFcuHRsH5c10ef6a&message=" + smsmessage + "");
                //System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://bhashsms.com/api/sendmsg.php?user=9995312906&pass=ayyappan65&sender=vkcpar&phone=" + mob + "&text=" + smsmessage + "&priority=ndnd&stype=normal");
                System.Net.HttpWebResponse myResp = (System.Net.HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                string responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();
            }
        }
    }
}