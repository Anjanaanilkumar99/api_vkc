using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;

public partial class manage_delete_item : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                if (Request.QueryString.Count > 0)
                {
                    if (Request.QueryString.Count > 1)
                    {
                        if (Request.QueryString["type"] == "dealers")
                        {
                            //string querry = "delete from tbl_dealers where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            //int q1 = cc.Insert(querry);
                            string querry = "update tbl_dealers set delete_status='1' where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('view_dealer.aspx');</script>");
                            //Response.Write("<script>alert('Deleted successfully!');location.replace('view_dealer.aspx?state=" + Request.QueryString["state"] + "');</script>");
                        }
                        if (Request.QueryString["type"] == "syndealers")
                        {

                            string querry = "select sd.id,sd.sync_dealers_id from tbl_sync_dealers sd where sd.dealer=" + Request.QueryString["did"] + "";

                            DataSet ds = cc.joinselect(querry);

                            if (ds.Tables[0].Rows.Count > 0)
                            {

                                string dealers = ds.Tables[0].Rows[0].ItemArray[1].ToString().Replace("," + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "", "");

                                querry = "update tbl_sync_dealers set sync_dealers_id='" + dealers + "' where dealer='" + safesql.SafeSqlLiterall(Request.QueryString["did"], 2) + "'";

                                int q = cc.Insert(querry);
                                if (q > 0)
                                {
                                    Response.Write("<script>alert('Deleted successfully!');location.replace('sync_mul_dealers.aspx?did=" + Request.QueryString["did"] + "&dcode=" + Request.QueryString["dcode"] + "');</script>");

                                }

                            }
                            //string querry = "delete from tbl_sync_dealers where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            //int q1 = cc.Insert(querry);
                            //Response.Write("<script>alert('Deleted successfully!');location.replace('sync_mul_dealers.aspx?did=" + Request.QueryString["did"] + "&dcode=" + Request.QueryString["dcode"] + "');</script>");

                        }
                        else if (Request.QueryString["type"] == "mygift")
                        {
                            string querry = "delete from tbl_giftclaims where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);

                            string pid = Request.QueryString["prize"].ToString();
                            Response.Write("<script>alert('Deleted successfully!');location.replace('view_claim_details.aspx?id=" + pid + "');</script>");


                        }
                        else if (Request.QueryString["type"] == "dealer_price")
                        {
                            string querry = "delete from tbl_catlog_dealer_price where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemid"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('catlog_dealer_price.aspx');</script>");
                        }
                        else if (Request.QueryString["type"] == "subdealers")
                        {
                            //string querry = "delete from tbl_subdealers where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            //int q1 = cc.Insert(querry);
                            string querry = "update tbl_subdealers set delete_status='1' where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            if (Request.QueryString["page"] == "subdealerapprove")
                            {
                                Response.Write("<script>alert('Deleted successfully!');location.replace('approve_subdealer.aspx');</script>");
                            }
                            else
                                Response.Write("<script>alert('Deleted successfully!');location.replace('view_subdealer.aspx?state=" + Request.QueryString["state"] + "');</script>");
                        }


                        else if (Request.QueryString["type"] == "subdealerapprove")
                        {
                            string querry = "update tbl_subdealers set isapproved=1 where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);




                            querry = "select name, mobile, password from tbl_subdealers where  id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            DataSet ds = cc.joinselect(querry);
                            if (ds.Tables[0].Rows.Count > 0)
                            {

                                int j = 0;
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    string name = ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString();
                                    string username = ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().Replace(" ", "");
                                    string password = ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString();

                                    string mob = ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString();

                                    //string message = "Dear Sir,";
                                    //message += "\nWe are happy to invite you to the VKC incentive scheme 2018-19.Please login to your VKC PARIVAR account.";

                                    //message += "\nUsername:" + username + "";
                                    //message += "\nPassword:" + password + "";



                                    //if (username.Length == 10)
                                    //{
                                    //    j++;

                                    //    string smsmessage = message;

                                    //    System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://api.msg91.com/api/sendhttp.php?country=91&sender=VKCPAR&route=4&mobiles=" + username + "&authkey=251526AWfmFcuHRsH5c10ef6a&message=" + smsmessage + "");
                                    //    System.Net.HttpWebResponse myResp = (System.Net.HttpWebResponse)myReq.GetResponse();
                                    //    System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                                    //    string responseString = respStreamReader.ReadToEnd();
                                    //    respStreamReader.Close();
                                    //    myResp.Close();





                                    //}


                                    if (Request.QueryString["country"].ToLower().ToString() == "sri lanka")
                                    {
                                        if (mob.Length == 9)
                                        {


                                            string smsmessage = "Your password has been changed successfully.Please login to your VKC PARIVAR account.";

                                            smsmessage += "\nUsername:" + mob + "";
                                            smsmessage += "\nPassword:" + password + "";


                                            //string smsmessage = code + " is your OTP for  VKC Parivar registration. ";
                                            System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://sms.textware.lk:5000/sms/send_sms.php?username=vkc_group&password=Vkc72Grp&src=VKC-PARIVAR&dst=" + mob + "&msg=" + smsmessage + "&dr=1");
                                            //System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://bhashsms.com/api/sendmsg.php?user=9995312906&pass=ayyappan65&sender=vkcpar&phone=" + mob + "&text=" + smsmessage + "&priority=ndnd&stype=normal");
                                            System.Net.HttpWebResponse myResp = (System.Net.HttpWebResponse)myReq.GetResponse();
                                            System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                                            string responseString = respStreamReader.ReadToEnd();
                                            respStreamReader.Close();
                                            myResp.Close();
                                        }
                                    }
                                    else if (Request.QueryString["country"].ToLower().ToString() == "india")
                                    {
                                        if (mob.Length == 10)
                                        {
                                            string smsmessage = "Your password has been changed successfully.Please login to your VKC PARIVAR account.";

                                            smsmessage += "\nUsername:" + mob + "";
                                            smsmessage += "\nPassword:" + password + "";

                                            //string smsmessage = code + " is your OTP for  VKC Parivar registration. ";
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

                                if (j > 0)
                                {
                                    string msg = j + " Message sent || " + querry;
                                    Label lblmsg = (Label)Master.FindControl("lblmsg");
                                    lblmsg.Text = "<div class='nNote nSuccess'><p>" + msg + "</p></div>";
                                }






                                Response.Write("<script>alert('Approved successfully!');location.replace('approve_subdealer.aspx');</script>");
                            }
                        }
                        else if (Request.QueryString["type"] == "retailer")
                        {
                            //string querry = "delete from tbl_retailers where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            //int q1 = cc.Insert(querry);
                            string querry = "update tbl_retailers set delete_status='1' where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            if (Request.QueryString["page"] == "retailerapprove")
                            {
                                Response.Write("<script>alert('Deleted successfully!');location.replace('approve_retailer.aspx');</script>");
                            }
                            else
                                Response.Write("<script>alert('Deleted successfully!');location.replace('view_retailer.aspx?state=" + Request.QueryString["state"] + "&country=" + Request.QueryString["country"] + "');</script>");
                        }
                        else if (Request.QueryString["type"] == "surveydel")
                        {
                            string querry = "delete from tbl_survey where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);

                            Response.Write("<script>alert('Deleted successfully!');location.replace('view_retaileroutlets.aspx?me_id=" + Request.QueryString["me_id"] + "');</script>");
                        }
                        else if (Request.QueryString["type"] == "retailerapprove")
                        {
                            string querry = "update tbl_retailers set isapproved=1 where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);



                            querry = "select name, mobile, password from tbl_retailers where  id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            DataSet ds = cc.joinselect(querry);
                            if (ds.Tables[0].Rows.Count > 0)
                            {

                                int j = 0;
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    string name = ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString();
                                    string username = ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().Replace(" ", "");
                                    string password = ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString();
                                    string mob = ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString();



                                    if (Request.QueryString["country"].ToLower().ToString() == "sri lanka")
                                    {
                                        if (mob.Length == 9)
                                        {


                                            string smsmessage = "Your password has been changed successfully.Please login to your VKC PARIVAR account.";

                                            smsmessage += "\nUsername:" + mob + "";
                                            smsmessage += "\nPassword:" + password + "";


                                            //string smsmessage = code + " is your OTP for  VKC Parivar registration. ";
                                            System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://sms.textware.lk:5000/sms/send_sms.php?username=vkc_group&password=Vkc72Grp&src=VKC-PARIVAR&dst=" + mob + "&msg=" + smsmessage + "&dr=1");
                                            //System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("http://bhashsms.com/api/sendmsg.php?user=9995312906&pass=ayyappan65&sender=vkcpar&phone=" + mob + "&text=" + smsmessage + "&priority=ndnd&stype=normal");
                                            System.Net.HttpWebResponse myResp = (System.Net.HttpWebResponse)myReq.GetResponse();
                                            System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                                            string responseString = respStreamReader.ReadToEnd();
                                            respStreamReader.Close();
                                            myResp.Close();
                                        }
                                    }
                                    else if (Request.QueryString["country"].ToLower().ToString() == "india")
                                    {
                                        if (mob.Length == 10)
                                        {
                                            string smsmessage = "Your password has been changed successfully.Please login to your VKC PARIVAR account.";

                                            smsmessage += "\nUsername:" + mob + "";
                                            smsmessage += "\nPassword:" + password + "";

                                            //string smsmessage = code + " is your OTP for  VKC Parivar registration. ";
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

                                if (j > 0)
                                {
                                    string msg = j + " Message sent || " + querry;
                                    Label lblmsg = (Label)Master.FindControl("lblmsg");
                                    lblmsg.Text = "<div class='nNote nSuccess'><p>" + msg + "</p></div>";
                                }




                                Response.Write("<script>alert('Approved successfully!');location.replace('approve_retailer.aspx');</script>");

                            }
                        }

                        else if (Request.QueryString["type"] == "factory")
                        {
                            string querry = "delete from tbl_factory where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('view_factory.aspx');</script>");
                        }
                        else if (Request.QueryString["type"] == "rclaim")
                        {
                            string querry = "delete from tbl_giftclaims where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('retailers_claim_list.aspx?id=" + Request.QueryString["dealer_id"] + "&scheme=" + Request.QueryString["scheme"] + "');</script>");
                        }
                        else if (Request.QueryString["type"] == "rclaimedlist")
                        {
                            string querry = "delete from tbl_giftclaims where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('retailers_claimed_list.aspx?id=" + Request.QueryString["dealer_id"] + "&scheme=" + Request.QueryString["scheme"] + "');</script>");
                        }




                        else if (Request.QueryString["type"] == "scheme")
                        {
                            string querry = "update tbl_scheme set delete_status=1 where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('scheme.aspx');</script>");
                        }
                        else if (Request.QueryString["type"] == "scheme_offer")
                        {
                            string querry = "update tbl_scheme_offer set delete_status=1 where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('scheme_offer.aspx?offerid=" + Request.QueryString["offerid"] + "');</script>");
                        }
                        else if (Request.QueryString["type"] == "adv_coupon")
                        {
                            string querry = "delete from tbl_advance_coupon where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('add_advance_coupon.aspx');</script>");
                        }
                        else if (Request.QueryString["type"] == "dealersales1")
                        {
                            string querry = "delete from tbl_dealer_sales where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');</script>");

                            // Response.Write("<script>alert('Deleted successfully!');location.replace('view_dealer_salesreport.aspx?scheme=" + Request.QueryString["scheme"] + "&state=" + Request.QueryString["state"] + "&fdate=" + Request.QueryString["fdate"] + "&tdate=" + Request.QueryString["tdate"] + "');</script>");
                        }
                        else if (Request.QueryString["type"] == "dealersales")
                        {
                            string querry = " select scheme,point,code from tbl_dealer_sales where id='"+ safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "' ";
                            DataSet ds = cc.joinselect(querry);
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                string var_scheme = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                                //string var_code = Request.QueryString["code"];
                                string var_code = ds.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();//that item id recieved person code
                                double recieved_point = 0;
                                double transfer_point = 0;
                                querry = " select isnull(sum(COALESCE(point,0)),0) from tbl_dealer_sales where code='" + var_code + "' and scheme='" + var_scheme + "'  ";
                                DataSet ds1 = cc.joinselect(querry);
                                if (ds1.Tables[0].Rows.Count > 0)
                                {
                                    recieved_point = Convert.ToDouble(ds1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                                }

                                querry = " select isnull(sum(COALESCE(point,0)),0) from tbl_dealer_sales where addedby='" + var_code + "' and scheme='" + var_scheme + "'  ";
                                DataSet ds2 = cc.joinselect(querry);
                                if (ds2.Tables[0].Rows.Count > 0)
                                {
                                    transfer_point = Convert.ToDouble(ds2.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                                }

                                transfer_point = transfer_point + Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());

                                if (recieved_point >= transfer_point)
                                {
                                    querry = "delete from tbl_dealer_sales where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                                    int q1 = cc.Insert(querry);
                                    Response.Write("<script>alert('Deleted successfully!');location.replace('view_salesreport.aspx?type=" + Request.QueryString["type1"] + "&code=" + Request.QueryString["code"] + "&state=" + Request.QueryString["state"] + "');</script>");
                                }
                                else
                                {
                                    Response.Write("<script>alert('Deletion restricted..please check balance and transferred e-coupons !');location.replace('view_dealer_salesreport.aspx');</script>");
                                }

                            }                        

                        }
                        else if (Request.QueryString["deltype"] == "tcoupon")
                        {
                            string querry = "delete from tbl_dealer_sales where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('transfered-coupons.aspx?type=" + Request.QueryString["type"] + "&code=" + Request.QueryString["code"] + "&state=" + Request.QueryString["state"] + "&id=" + Request.QueryString["id"] + "&scheme=" + Request.QueryString["scheme"] + "');</script>");
                        }
                        else if (Request.QueryString["deltype"] == "msg")
                        {
                            string querry = "delete from tbl_message where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('add_scheme_msg.aspx');</script>");
                        }

                        //else if (Request.QueryString["type"] == "products")
                        //{
                        //    string querry = "delete from tbl_products where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                        //    int q1 = cc.Insert(querry);
                        //    querry = "delete from tbl_product_mrp where product_id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                        //    q1 = cc.Insert(querry);
                        //    querry = "delete from tbl_product_image where product_id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                        //    q1 = cc.Insert(querry);

                        //    try
                        //    {
                        //        var dir = new DirectoryInfo(Server.MapPath("../uploads/products/" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2)));

                        //        dir.Delete(true);
                        //    }
                        //    catch (Exception rr)
                        //    {
                        //    }

                        //    Response.Write("<script>alert('Deleted successfully!');location.replace('view_products.aspx');</script>");
                        //}



                        else if (Request.QueryString.Count == 3)
                        {



                            if (Request.QueryString["type"] == "coupon_prizes")
                            {
                                string querry = "update tbl_coupon_prizes set delete_status=1 where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                                int q1 = cc.Insert(querry);
                                if (Request.QueryString["page"] == "dea")
                                {
                                    Response.Write("<script>alert('Deleted successfully!');location.replace('coupon_prizes_dealer.aspx');</script>");
                                }
                                else if (Request.QueryString["page"] == "sub")
                                {
                                    Response.Write("<script>alert('Deleted successfully!');location.replace('coupon_prizes_subdealer.aspx');</script>");
                                }
                                else
                                {
                                    Response.Write("<script>alert('Deleted successfully!');location.replace('coupon_prizes_retailer.aspx');</script>");
                                }
                            }
                            //if (Request.QueryString["type"] == "packing")
                            //{
                            //    string querry = "delete from tbl_packing where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            //    int q1 = cc.Insert(querry);
                            //    Response.Write("<script>alert('Deleted successfully!');location.replace('add_packing.aspx?id=" + Request.QueryString["id"].ToString() + "');</script>");
                            //}


                        }


                    }
                   
                    else
                    {
                        Response.Redirect("dashboard.aspx");
                    }
                }
                else
                {
                    Response.Redirect("dashboard.aspx");
                }
            }
        }
        catch (Exception t)
        {
            Response.Write(t);
        }
    }
}