using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;

public partial class customer_scheme_luckydraw_go : System.Web.UI.Page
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
            }
            else
                Response.Redirect("../luckydraw_list.aspx");
        }
    }

    public void BindDisplay()
    {
        string scheme_id = EncodeDecode.base64Decode(hf_scheme.Value);

        StringBuilder sb = new StringBuilder();

        string querry = "SELECT id,name,draw,draw_image1,draw_image2,draw_image3 from tbl_customer_scheme where  delete_status=0 and isnull(draw,'')!='' and id='" + scheme_id + "' order by date_to asc";
        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
            sb.Append(@"
           <div class='container text-center'>
                <div>
                    <img class='logo' src='images/" + dt.Rows[0]["draw_image2"].ToString() + @"' alt=''>
                    <div>
                        <img class='bg_all' src='images/" + dt.Rows[0]["draw_image3"].ToString() + @"' alt=''>
                    </div>
                    <div style='margin-top: 3em;'>
                        <a class='btn-lucky' href='find_winner.aspx?scheme=" + hf_scheme.Value + @"'>Go !</a>
                    </div>
                </div>
            </div>
");

        }
        else
            Response.Redirect("../luckydraw_list.aspx");

        lbl_content.Text = sb.ToString();
    }
}