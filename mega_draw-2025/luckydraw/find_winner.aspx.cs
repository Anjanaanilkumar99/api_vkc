using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Text;

public partial class customer_scheme_luckydraw_find_winner : System.Web.UI.Page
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

        if (!IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["scheme"]))
            {
                hf_scheme.Value = Request.QueryString["scheme"];
                BindDisplay();
                BindPrize();
            }
            else
                Response.Redirect("../luckydraw_list.aspx");
        }
    }

    public void BindDisplay()
    {
        string scheme_id = EncodeDecode.base64Decode(hf_scheme.Value);

        //string querry = "SELECT id,name,draw,draw_image1,draw_image2,draw_image3 from tbl_customer_scheme where  delete_status=0 and isnull(draw,'')!='' and id='" + scheme_id + "' order by date_to asc";
        //DataTable dt = cc.joinselect1(querry);
        //if (dt.Rows.Count > 0)
        //{
            //hf_draw.Value = EncodeDecode.base64Encode(dt.Rows[0]["draw"].ToString());
            hf_draw.Value = EncodeDecode.base64Encode("1");

        //}
        //else
        //    Response.Redirect("../luckydraw_list.aspx");

    }

    public void BindPrize()
    {
        string scheme_id = EncodeDecode.base64Decode(hf_scheme.Value);
        string draw = EncodeDecode.base64Decode(hf_draw.Value);//must change value according to week !!!!!!!!!!!!!!!!!!!!!!!!!important

        lbldrw.Text = "Lucky Draw";

        string querry = @" SELECT top 1 p.id, p.prize, p.type, p.total_quantity, p.weekly_quantity, p.image, p.display_order,
 count(w.id)winners
FROM     tbl_customer_scheme_prize p 
left join tbl_customer_scheme_prize_winners w on p.id=w.prize_id and w.scheme_id='" + scheme_id + "' and w.draw='" + draw + @"'
where p.type='mega' and p.scheme='"+ scheme_id + @"'
group by p.id, p.prize, p.type, p.total_quantity, p.weekly_quantity, p.image, p.display_order
having p.total_quantity>count(w.id)
order by display_order asc
";
        //        string querry = @" select * from (SELECT top 1 id, prize, type, total_quantity, weekly_quantity, image, display_order,
        //(select count(id) from tbl_customer_scheme_prize_winners
        //where scheme_id='" + scheme_id + "' and draw='" + draw + @"' and prize_id=p.id)winners
        //FROM     tbl_customer_scheme_prize p where type='weekly') as tb
        //where weekly_quantity>winners
        //order by display_order asc
        //";


        

        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
           
            ViewState["prize_id"] = dt.Rows[0]["id"].ToString();
            ViewState["weekly_quantity"] = dt.Rows[0]["weekly_quantity"].ToString();
            lbl_prizename.Text = dt.Rows[0]["prize"].ToString();
            lbl_prizename_modal.Text = dt.Rows[0]["prize"].ToString();
            if (dt.Rows[0]["image"].ToString() != "")
                lbl_prizeimage.Text = "<img class='price flip-vertical-right ' src='/uploads/customer_scheme/luckydraw/" + dt.Rows[0]["image"].ToString() + "' alt=''>";
        }
        else
        {
            Response.Redirect("winners.aspx?scheme="+hf_scheme.Value+ "&draw=" + hf_draw.Value + "");
            //Response.Redirect("thankyou.aspx");
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {

        string date = DateTime.Now.ToString();
        if (ViewState["prize_id"] != null && ViewState["weekly_quantity"] != null)
        {

            //Response.Redirect("dsf");

            Response.Redirect("draw_single.aspx?prize_id=" + EncodeDecode.base64Encode(ViewState["prize_id"].ToString())+ "&scheme=" + hf_scheme.Value);


            //            string querry = @" SELECT top 1 id
            //FROM     tbl_customer_scheme_prize_winners where prize_id='" + ViewState["prize_id"].ToString() + @"'";

            //            DataTable dt = cc.joinselect1(querry);
            //            if (dt.Rows.Count > 0)
            //            {
            //                Response.Write("<script>alert('Sorry already finded winners');</script>");
            //            }
            //            else
            //            {
            //                querry = @" insert into tbl_customer_scheme_prize_winners(scheme_id, prize_id, coupon_code,date, draw)

            //SELECT top " + ViewState["weekly_quantity"].ToString() + " scheme,'" + ViewState["prize_id"].ToString() + "',coupon_code,'" + date + "','" + draw + @"'
            //FROM     tbl_customer_scheme_retailer_sales
            //where scheme='" + scheme_id + @"' and coupon_code not in(select coupon_code from tbl_customer_scheme_prize_winners)
            //and addedon > (select top 1 date from tbl_customer_scheme_prize_winners order by id desc)
            //ORDER BY NEWID()
            //";

            //                int q = cc.Insert(querry);
            //                if (q > 0)
            //                {
            //                    BindWinners();
            //                    ClientScript.RegisterStartupScript(this.GetType(), "Pop", "openModal();", true);
            //                }
            //                else
            //                {
            //                    Response.Write("<script>alert('Failed..check coupon received customers count');</script>");
            //                }
            //            }
        }
        else
        {
            Response.Redirect("home.aspx");
        }

    }
   
//    public void BindWinners()
//    {
//        StringBuilder sb = new StringBuilder();

//        string querry = @"select id,scheme_id, prize_id, coupon_code,date, draw
//from tbl_customer_scheme_prize_winners where prize_id='" + ViewState["prize_id"].ToString() + @"'
//and draw='" + ViewState["draw"].ToString() + @"'
//order by id desc
//";
//        DataTable dt = cc.joinselect1(querry);
//        if (dt.Rows.Count > 0)
//        {
//            for (int i = 0; i < dt.Rows.Count; i++)
//            {
//                sb.Append(@" <li>
//               <span> " + dt.Rows[i]["coupon_code"].ToString() + @"</span>
//              </li>");
//            }
//            ltl_winners.Text = sb.ToString();
//        }
        
//    }
}