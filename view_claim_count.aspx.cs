using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using Image = System.Drawing.Image;
using System.Drawing;
using AjaxControlToolkit;


public partial class manage_dashboard1 : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry,search;

    static DataTable dtable;

    protected void Page_Load(object sender, EventArgs e)
    {
        
        Label lblheading = (Label)Master.FindControl("lblheading");
        lblheading.Text = "View Claim counts";
      
        if (!IsPostBack)
        {
            scheme();
        }
        
    }

    public void scheme()
    {
        //24032021 rahul as per Sooraj's request claim_date condition replaced with gift dispatch date
        //querry = "SELECT name,id from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 order by date_to asc";
        querry = "SELECT name,id from tbl_scheme where gift_dispatch_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 order by date_to asc";
        DataSet dss = cc.joinselect(querry);
        drpe_scheme.DataSource = dss.Tables[0].DefaultView;
        drpe_scheme.DataTextField = "name";
        drpe_scheme.DataValueField = "id";
        drpe_scheme.DataBind();
    }
    public void view()
    {
        lbl_employee.Text = "";
        search = "";

        if (drpe_scheme.SelectedValue != "")
        {
            search += " and (c.scheme = '" + drpe_scheme.SelectedValue + "')";
        }

        if (ddl_prizetype.SelectedValue != "")
        {
            search += " and (c.prize_type = '" + ddl_prizetype.SelectedValue + "')";
        }

        querry = " SELECT c.prize, c.coupon AS prizecoupon, COALESCE (NULLIF (ms.count, ''), '0') AS count, c.id,c.prize_type  FROM  tbl_coupon_prizes AS c ";
        querry += " OUTER APPLY ( SELECT COALESCE (NULLIF (SUM(prizecount), ''), '0') AS count FROM tbl_giftclaims WHERE (prizeid = c.id) and (claimstatus='Claimed') ) AS ms ";
        querry += " WHERE (c.coupon_usertype = '" + drp_type.SelectedValue + "') and c.delete_status='0' " + search + " ";
        DataSet ds = cc.joinselect(querry);
      
        if (ds.Tables[0].Rows.Count > 0)
        {
            
            lbl_employee.Text += "<table cellpadding='0' cellspacing='0' border='0' class='dTable'>";
            lbl_employee.Text += "<thead>";
            lbl_employee.Text += "<tr>";
            lbl_employee.Text += "<th>SL. No.<span class='sorting' style='display: block;'></span></th>";
            lbl_employee.Text += " <th>Prize</th>";
            lbl_employee.Text += " <th>Prize Type</th>";
            lbl_employee.Text += " <th>Claim count</th>";
            lbl_employee.Text += "</tr>";
            lbl_employee.Text += "</thead>";
            lbl_employee.Text += "<tbody>";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                lbl_employee.Text += "<tr class='gradeX'>";
                lbl_employee.Text += "<td>" + (i + 1) + "</td>";
                lbl_employee.Text += "<td><a href='view_claim_details.aspx?id=" + EncodeDecode.base64Encode(ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString()) + "' title='View Details'>";
                lbl_employee.Text += ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString();
                lbl_employee.Text += "<br/><font color='brown'>(" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString() + ")</font></a></td>";
                lbl_employee.Text += "<td>" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString() + "</td>";
                lbl_employee.Text += "<td><a href='view_claim_details.aspx?id=" + EncodeDecode.base64Encode(ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString()) + "' title='View Details'>";
                lbl_employee.Text +=  ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString() + "</a></td>";
                lbl_employee.Text += "</tr>";
            }
            lbl_employee.Text += "</tbody>";
            lbl_employee.Text += "</table>";
        }
        else
        {
            lbl_employee.Text = "<div style='padding-left:15px;'> No Record Found </div>";
        }
        ds.Dispose();
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        view();
    }
    protected void lnkdwnld_Click(object sender, EventArgs e)
    {

        search = "";
        if (ddl_prizetype.SelectedValue != "")
        {
            search += " and (prize_type = '" + ddl_prizetype.SelectedValue + "')";
        }


        querry = " SELECT  userid,(select name from tbl_retailers where id=g.userid) as retailername,(select mobile from tbl_retailers where id=g.userid) as retailermobile,(select code from tbl_retailers where id=g.userid) as retailercode,(select state from tbl_retailers where id=g.userid) as state,(select district from tbl_retailers where id=g.userid) as district, prizecount AS prizecount, usertype,dealer,no_of_coupons,id,(case when dealer_type='dealer' then (select name from tbl_dealers where id=g.dealer) when dealer_type='subdealer' then (select name from tbl_subdealers where id=g.dealer) end) as dealername,(case when dealer_type='dealer' then (select mobile from  tbl_dealers where id=g.dealer) when dealer_type='subdealer' then (select mobile from  tbl_subdealers where id=g.dealer) end) as dealermobile ,(select prize from tbl_coupon_prizes where id=g.prizeid) as prize,g.prize_type  FROM tbl_giftclaims AS g WHERE  claimstatus='Claimed' and  scheme='" + drpe_scheme.SelectedValue+"' and usertype='"+drp_type.SelectedValue+"' "+ search + "";



        DataSet ds = cc.joinselect(querry);


        if (ds.Tables[0].Rows.Count>0)
        {

            string[] columns = { "retailername", "retailermobile", "retailercode", "state", "district", "dealername", "dealermobile",
        "prize","prize_type","prizecount" };
            DataTable dt = new DataView(ds.Tables[0]).ToTable(false, columns);

            dt.Columns["retailername"].ColumnName = "Retailer Name";
            dt.Columns["retailermobile"].ColumnName = "Mobile";
            dt.Columns["retailercode"].ColumnName = "Code";
            dt.Columns["state"].ColumnName = "State";
            dt.Columns["district"].ColumnName = "District";
            dt.Columns["dealername"].ColumnName = "Dealer Name";
            dt.Columns["dealermobile"].ColumnName = "Dealer Mobile";
            dt.Columns["prize"].ColumnName = "Prize";
            dt.Columns["prize_type"].ColumnName = "Prize Type";
            dt.Columns["prizecount"].ColumnName = "Prize Count";
           
              ExcelDownload ed = new ExcelDownload();
            ed.Download(dt, "Claim");
        }

        //Response.ContentType = "application/vnd.ms-xls";

        //Repeater Repeater1 = new Repeater();
        //Repeater1.DataSource = ds;
        //Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, ds);
        //Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, ds);
        //Repeater1.FooterTemplate = new MyTemplate(ListItemType.Footer, null);
        //Repeater1.DataBind();

        //System.IO.StringWriter stringWrite = new System.IO.StringWriter();
        //System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
        //Repeater1.RenderControl(htmlWrite);
        //Response.Write(stringWrite.ToString());
        //Response.End();
    }

    //public class MyTemplate : ITemplate
    //{
    //    ListItemType type;
    //    LiteralControl lc;
    //    DataSet ds;
    //    static int ctr;
    //    public MyTemplate(ListItemType type, DataSet ds)
    //    {
    //        this.type = type;
    //        this.ds = ds;
    //        ctr = 0;
    //    }
    //    public void InstantiateIn(Control container)
    //    {
    //        switch (type)
    //        {
    //            case ListItemType.Header:
    //                lc = new LiteralControl("<table border='1'><thead style='border-style:2px solid #dfdfdf;'><tr style='border-style:2px solid #dfdfdf;'><th>Retailer Name</th><th>Mobile</th><th>Code</th><th>Location</th><th>Dealer Name</th><th>Dealer Mobile</th><th>Prize</th><th>Prize Type</th><th>Prize Count</th></tr>");
    //                break;
    //            case ListItemType.Item:
    //                lc = new LiteralControl(" <tr><td>" + ds.Tables[0].Rows[ctr]["retailername"] + "</td><td>" + ds.Tables[0].Rows[ctr]["retailermobile"] + "</td><td>" + ds.Tables[0].Rows[ctr]["retailercode"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state"] + "," + ds.Tables[0].Rows[ctr]["district"] + "</td><td>" + ds.Tables[0].Rows[ctr]["dealername"] + "</td><td>" + ds.Tables[0].Rows[ctr]["dealermobile"] + "</td><td>" + ds.Tables[0].Rows[ctr]["prize"] + "</td><td>" + ds.Tables[0].Rows[ctr]["prize_type"] + "</td><td>" + ds.Tables[0].Rows[ctr]["prizecount"] + "</td></tr>");
                   
    //                ctr++;
    //                break;
    //            case ListItemType.Footer:
    //                lc = new LiteralControl("</table>");
    //                ctr = 0;
    //                break;
    //        }

    //        container.Controls.Add(lc);
    //    }
    //}
}