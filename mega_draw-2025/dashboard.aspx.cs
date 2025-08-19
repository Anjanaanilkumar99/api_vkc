using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;


public partial class customer_scheme_dashboard : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            scheme();
            BindData();
        }
    }

    public void scheme()
    {
        string querry = "SELECT name,id from tbl_customer_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 order by display_order asc";
        DataSet dss = cc.joinselect(querry);
        drp_scheme.DataSource = dss.Tables[0].DefaultView;
        drp_scheme.DataTextField = "name";
        drp_scheme.DataValueField = "id";
        drp_scheme.DataBind();
        dss.Dispose();
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        BindData();
    }

    public void BindData()
    {
        string search = "";

        search += " and s.scheme='" + drp_scheme.SelectedValue + "' ";

        string date = txtfrm.Value.Trim();
        string date1 = txtto.Value.Trim();
        if (date != "")
            date = DateTime.ParseExact(date, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");

        if (date1 != "")
            date1 = DateTime.ParseExact(date1, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");

        if (date != "" && date1 != "")
            search += " and convert(date,s.addedon) between convert(date,'" + date + "') and convert(date,'" + date1 + "')";

        string querry = @"
SELECT r.district,sum(no_of_coupons)coupons
FROM     dbo.tbl_customer_scheme_retailer_sales s
inner join tbl_retailers r on s.addedby=r.code
where (1=1) " + search + @"
group by district
";
        StringBuilder sb = new StringBuilder();

        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sb.Append(@"
<div class='col-lg-3'>
    <div class='card'>
        <div class='card-header'>
            <div class='row align-items-center'>
                <div class='col'>
                    <h4 class='card-title'>" + dt.Rows[i]["district"].ToString() + @"</h4>
                </div><!--end col-->
                <div class='col-auto'>
                    <!--<a href='#' class='btn btn-sm btn-outline-light d-inline-block'>View All</a>-->
                </div>
            </div>  <!--end row-->
        </div><!--end card-header-->

        <div class='card-body my-1'>
            <div class='row'>
                <div class='col'>
                    <div class='media'>
                        <i data-feather='gift' class='align-self-center icon-md text-secondary me-2'></i>
                        <div class='media-body align-self-center'>
                            <h6 class='m-0 font-24'>" + dt.Rows[i]["coupons"].ToString() + @"</h6>
                            <p class='text-muted mb-0 lnght'>Coupons</p>
                        </div><!--end media body-->
                    </div>
                </div><!--end col-->

            </div><!--end row-->
        </div><!--end card-body-->
    </div><!--end card-->
</div><!-- end col--> ");
            }

        }
        else
        {
            sb.Append(@"<h3 style='margin-top: 75px;text-align:center;'>No Data Found</h3>");
        }

        ltlContent.Text = sb.ToString();
    }
}