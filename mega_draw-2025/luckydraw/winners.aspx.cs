using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Text.RegularExpressions;
using System.Drawing.Drawing2D;
using System.Net;
using System.Web.Services;
using System.Data.OleDb;
using System.Text;

public partial class customer_scheme_luckydraw_winners : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["scheme"]) && !string.IsNullOrEmpty(Request.QueryString["draw"]))
            {
                hf_scheme.Value = Request.QueryString["scheme"];
                hf_draw.Value = Request.QueryString["draw"];
                BindWinners();
            }
        }
    }

    public void BindWinners()
    {
        string scheme_id = EncodeDecode.base64Decode(hf_scheme.Value);
        string draw = EncodeDecode.base64Decode(hf_draw.Value);//must change value according to week !!!!!!!!!!!!!!!!!!!!!!!!!important

        string querry = @" SELECT p.id, p.prize, p.type, p.total_quantity, p.weekly_quantity, p.image, p.display_order,w.coupon_code
FROM     tbl_customer_scheme_prize p 
inner join tbl_customer_scheme_prize_winners w on p.id=w.prize_id and w.scheme_id='" + scheme_id + "' and w.draw='" + draw + @"' 
order by display_order asc
";
        DataTable dt_main = cc.joinselect1(querry);

        DataTable dt = dt_main.DefaultView.ToTable(true, "id", "prize", "image");

        StringBuilder sb = new StringBuilder();
        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string prize_id = dt.Rows[i]["id"].ToString();

                sb.Append(@"<li>
    <div class='price_box text_flip'>
        <img src='/uploads/customer_scheme/luckydraw/" + dt.Rows[i]["image"].ToString() + @"' alt=''>
        <div class='footer text-center'>
       <h3>" + dt.Rows[i]["prize"].ToString() + @"</h3>
            <div class='coupon_code'>
                Coupon Code
            </div>
 <ol class='coupon_list'>
");

                DataTable dt_sub = dt_main.AsEnumerable()
                .Where(r => r["id"].ToString() == dt.Rows[i]["id"].ToString())
                .CopyToDataTable();
                if (dt_sub.Rows.Count > 0)
                {
                    for (int j = 0; j < dt_sub.Rows.Count; j++)
                    {
                        sb.Append("<li>" + dt_sub.Rows[j]["coupon_code"].ToString() + "</li>");
                    }
                }
                sb.Append(@"
</ol>
</div>
</div>
</li>");

                //if (dt.Rows[0]["image"].ToString() != "")
                //    lbl_prizeimage.Text = "<img class='price flip-vertical-right ' src='/uploads/customer_scheme/luckydraw/" + dt.Rows[0]["image"].ToString() + "' alt=''>";
            }

            ltl_content.Text = sb.ToString();
        }
        else
        {
            Response.Redirect("home.aspx");
        }
    }
}