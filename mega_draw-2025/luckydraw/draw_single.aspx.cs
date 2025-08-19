using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;

public partial class customer_scheme_luckydraw_draw_single : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Request.Cookies["cs_id"].Value.ToString() == "")
            { Response.Redirect("default.aspx"); }
        }
        catch (Exception w) { Response.Redirect("../default.aspx"); }

        if (!string.IsNullOrEmpty(Request.QueryString["prize_id"])&& !string.IsNullOrEmpty(Request.QueryString["scheme"]))
        {
            hf_prize_id.Value = Request.QueryString["prize_id"];
            hf_scheme.Value = Request.QueryString["scheme"];
            BindDisplay();
            BindCount();
        }
        else
            Response.Redirect("home.aspx");
    }

    public void BindDisplay()
    {
        string scheme_id = EncodeDecode.base64Decode(hf_scheme.Value);

        StringBuilder sb = new StringBuilder();
        
        hf_draw.Value = EncodeDecode.base64Encode("1");
        sb.Append(@"<img src='lucky/logo.png' alt='' style='max-height:146px;'>");
        hf_state_code.Value = "FE,DF,PW,FB,VP,SA,VF,SF,AS,KL,DS,VY,QR,KP,MV,VS,DB,CP";



        ////string querry = "SELECT id,name,draw,draw_image1,draw_image2,draw_image3,states from tbl_customer_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and isnull(draw,'')!='' and id='" + scheme_id + "' order by date_to asc";
        //string querry = "SELECT id,name,draw,draw_image1,draw_image2,draw_image3,states from tbl_customer_scheme where delete_status=0 and isnull(draw,'')!='' and id='" + scheme_id + "' order by date_to asc";
        //DataTable dt = cc.joinselect1(querry);
        //if (dt.Rows.Count > 0)
        //{
        //    hf_draw.Value = EncodeDecode.base64Encode(dt.Rows[0]["draw"].ToString());

        //    sb.Append(@"<img src='images/"+ dt.Rows[0]["draw_image2"].ToString() + @"' alt=''>");

        //    var states = dt.Rows[0]["states"].ToString().Split(',');
        //    hf_state_count.Value = states.Length.ToString();

        //    string state = dt.Rows[0]["states"].ToString();

        //    List<string> datalist = state.Split(',').ToList<string>();
        //    string state_condition = string.Join(",", datalist.Select(x => string.Format("'{0}'", x.Replace("'", "''"))));

        //    querry = "select state_code from tbl_state where state in(" + state_condition + ")";
        //    DataTable dtcode = cc.joinselect1(querry);
        //    if (dtcode.Rows.Count > 0)
        //    {
        //        var list = dtcode.AsEnumerable().Select(rec => "" + rec.Field<string>("state_code") + "").ToArray();
        //        var codes = String.Join(",", list);
        //        hf_state_code.Value = codes;
        //    }

        //}
        //else
        //    Response.Redirect("../luckydraw_list.aspx");

        lbl_content.Text = sb.ToString();
    }


    public void BindCount()
    {
        string scheme_id = EncodeDecode.base64Decode(hf_scheme.Value);
        string draw = EncodeDecode.base64Decode(hf_draw.Value);//must change value according to week !!!!!!!!!!!!!!!!!!!!!!!!!important
        string prize_id = EncodeDecode.base64Decode(hf_prize_id.Value);
        //        string querry = @" select p.weekly_quantity,
        //(select count(id) from tbl_customer_scheme_prize_winners
        //where scheme_id='" + scheme_id + "' and draw='" + draw + @"' and prize_id=p.id)winners
        //from tbl_customer_scheme_prize p
        //where p.id='" + prize_id + @"'";

        string querry = @" select p.total_quantity,
(select count(id) from tbl_customer_scheme_prize_winners
where scheme_id='" + scheme_id + "' and draw='" + draw + @"' and prize_id=p.id)winners
from tbl_customer_scheme_prize p
where p.id='" + prize_id + @"'";
        //Response.Write(querry);



        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
            lbl_weekly_quantity.Text = dt.Rows[0]["total_quantity"].ToString();
            lbl_winners.Text = dt.Rows[0]["winners"].ToString();

            if (dt.Rows[0]["total_quantity"].ToString() == dt.Rows[0]["winners"].ToString())
                Response.Redirect("find_winner.aspx?scheme="+hf_scheme.Value);

        }
    }

    public class DataReturn
    {
        public string DataTable;
        public string Message;
        public bool Status;
        public int coupon_length;
    }

    [System.Web.Services.WebMethod]
    public static DataReturn Getlist(string prize_id,string scheme_id, string draw,  string last_num)
    {
        Country_DAL cc = new Country_DAL();
        DataReturn objdata = new DataReturn();
        scheme_id = EncodeDecode.base64Decode(scheme_id);
        draw = EncodeDecode.base64Decode(draw);//must change value according to week !!!!!!!!!!!!!!!!!!!!!!!!!important
        prize_id = EncodeDecode.base64Decode(prize_id);
        string date = DateTime.Now.ToString();

        if (last_num != "")
        {

            //            string querry = @" select weekly_quantity from tbl_customer_scheme_prize
            //where id='" + prize_id + @"' and weekly_quantity>
            //(select count(id) from tbl_customer_scheme_prize_winners
            //where scheme_id='" + scheme_id + "' and draw='" + draw + @"' and prize_id='" + prize_id + @"')";

            string querry = @" select total_quantity from tbl_customer_scheme_prize
where id='" + prize_id + @"' and total_quantity>
(select count(id) from tbl_customer_scheme_prize_winners
where scheme_id='" + scheme_id + "' and draw='" + draw + @"' and prize_id='" + prize_id + @"')";
            DataTable dt = cc.joinselect1(querry);
            if (dt.Rows.Count > 0)
            {
                string condition = "";

                //if (draw != "1") //draw 1 have no previous date in winners table.thats why this condition
                //  condition += " and addedon > (select top 1 date from tbl_customer_scheme_prize_winners where scheme_id='" + scheme_id + "' and draw!='" + draw + @"' order by id desc) ";

                //                querry = @" select top 1 coupon_code FROM     tbl_customer_scheme_retailer_sales
                //where scheme='" + scheme_id + @"'and coupon_code like '%" + last_num + @"' and coupon_code not in(select coupon_code from tbl_customer_scheme_prize_winners)
                //"+ condition + @"
                //and convert(date,addedon) !=convert(date,getdate())
                //ORDER BY NEWID() ";
                //
                //
                //                querry = @" select top 1 sub_carton as coupon,id FROM     tbl_scheme_transfer
                //where scheme_id='" + scheme_id + @"' and sub_carton like '%" + last_num + @"' and user_id not in (select distinct user_id from tbl_scheme_transfer where lucky_draw=1)
                //ORDER BY NEWID() ";


//                querry = @"SELECT TOP 1 t.sub_carton AS coupon, t.id
//FROM tbl_scheme_transfer t
//WHERE t.scheme_id = '" + scheme_id + @"'
//  AND t.sub_carton LIKE '%" + last_num + @"'
//  AND NOT EXISTS (
//    SELECT 1
//    FROM tbl_scheme_transfer t2
//    WHERE t.user_id = t2.user_id AND t2.lucky_draw = 1
//  )
//ORDER BY NEWID();";

                //random pick query faster than using newid()
                querry = @"SELECT top 1 sub_carton as coupon,id
FROM tbl_scheme_transfer
TABLESAMPLE (1 PERCENT)
where scheme_id='" + scheme_id + @"' and sub_carton like '%" + last_num + @"'
and user_id not in (select distinct user_id from tbl_scheme_transfer where lucky_draw=1)";


                DataTable dt1 = cc.joinselect1(querry);
                if (dt1.Rows.Count > 0)
                {
                    string coupon_code = dt1.Rows[0]["coupon"].ToString();

                    querry = @" insert into tbl_customer_scheme_prize_winners(scheme_id, prize_id, coupon_code,date, draw)
                    values('" + scheme_id + "','" + prize_id + "','" + coupon_code + "',getdate(),'" + draw + @"')";

                    querry += "update tbl_scheme_transfer set lucky_draw=1 where id=" + dt1.Rows[0]["id"].ToString();

                    int q = cc.Insert(querry);

                    //int q = 1;
                    if (q > 0)
                    {
                        int couponlength = coupon_code.Length;
                        string first_3letter = coupon_code.Substring(0, 2);

                        coupon_code = coupon_code.Replace(first_3letter, "");
                        ////coupon_code = coupon_code.Replace("KL/", "");

                        //coupon code has total 7 digit 
                        string last_digit = coupon_code.Substring(coupon_code.Length - 1);
                        string six_digit = coupon_code.Remove(coupon_code.Length - 1, 1);

                        objdata.Status = true;
                        objdata.DataTable = "<span class='num1 nbr' style='display:none;'></span><span class='num1 ltr l1'>" + first_3letter.Substring(0, 1) + "</span><span class='num1 ltr l2'>" + first_3letter.Substring(1, 1) + "</span><span class='count'>" + six_digit + "</span><span class='num1'>" + last_digit + "</span>";
                        //objdata.DataTable = "<span class='num1 nbr ltr l1'>" + first_3letter.Substring(0, 1) + "</span><span class='num1 nbr ltr l2'>" + first_3letter.Substring(1, 1) + "</span><span class='count'>" + six_digit + "</span><span class='num1'>" + last_digit + "</span>";
                        objdata.Message = "Success";
                        objdata.coupon_length = couponlength;

                    }
                    else
                    {
                        objdata.Status = true;
                        objdata.Message = "failed";
                    }

                }
                else
                {
                    objdata.Status = false;
                    objdata.Message = "No coupon code found end with " + last_num + " ";
                }


            }
            else
            {
                objdata.Status = false;
                objdata.Message = "Failed.Limit Exceed";
            }
        }
        else
        {
            objdata.Status = false;
            objdata.Message = "Please enter last number";
        }

        return objdata;
    }
}