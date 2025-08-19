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
    static string querry, search;
    int count = 0;

    static DataTable dtable;
    double received, transfered, clamed, res;
    DataSet ds1;
    protected void Page_Load(object sender, EventArgs e)
    {

        Label lblheading = (Label)Master.FindControl("lblheading");
        lblheading.Text = "View Unclaimed counts";

        if (!IsPostBack)
        {

            state();
            scheme();
        }

    }
    public void state()
    {
        querry = "SELECT distinct(state) from tbl_retailers union SELECT distinct(state) from tbl_dealers union SELECT distinct(state) from tbl_retailers  order by state asc";
        DataSet dss = cc.joinselect(querry);
        drp_state.Items.Clear();
        if (dss.Tables[0].Rows.Count > 0)
        {

            drp_state.DataSource = dss.Tables[0].DefaultView;
            drp_state.DataTextField = "state";
            drp_state.DataValueField = "state";
            drp_state.DataBind();
            //drp_state.Items.Insert(0, new ListItem("All STATE", ""));
        }
        else
            drp_state.Items.Insert(0, new ListItem("No State Found", ""));
        dss.Dispose();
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
        string schemeid = "";

        lbl_employee.Text = "";
        search = "";
       

        schemeid = drpe_scheme.SelectedValue;


        string type1 = "",dbname="";
        querry = @"select r.name,r.code,r.mobile,r.password,r.district,r.location 
,(select isnull(sum(point),0) from tbl_dealer_sales where scheme = '" + schemeid + @"' and code=r.code ) received
,(select isnull(sum(point),0) from tbl_dealer_sales where scheme = '" + schemeid + @"' and addedby=r.code ) transfered";

        if (drp_type.SelectedValue == "dealer")
        {
            dbname = " tbl_dealers";
            type1 = "dealer";
        }
        else if (drp_type.SelectedValue == "subdealer")
        {
            dbname = " tbl_subdealers";
            type1 = "subdealer";
        }
        else if (drp_type.SelectedValue == "retailer")
        {
            dbname = " tbl_retailers";
            type1 = "retailer";
        }

        querry += @",(select isnull(sum(no_of_coupons),0) from tbl_giftclaims where usertype='" + type1 + "' and scheme = '" + schemeid + @"' and userid=r.id and claimstatus='Claimed' ) claimed";

        querry += @" from "+dbname+ @" r  where (1=1) and (r.state = '" + drp_state.SelectedItem + @"') ";


        DataSet ds = cc.joinselect(querry);



        if (ds.Tables[0].Rows.Count > 0)
        {

            lbl_employee.Text += "<table cellpadding='0' cellspacing='0' border='0' class='dTable'>";
            lbl_employee.Text += "<thead>";
            lbl_employee.Text += "<tr>";
            lbl_employee.Text += "<th>SL. No.<span class='sorting' style='display: block;'></span></th>";
            lbl_employee.Text += " <th>Name</th>";
            lbl_employee.Text += " <th>Code</th>";
            lbl_employee.Text += " <th>Mobile</th>";
            lbl_employee.Text += " <th>Password</th>";
            lbl_employee.Text += " <th>District</th>";
            lbl_employee.Text += " <th>Location</th>";
            lbl_employee.Text += " <th>Received Points</th>";
            lbl_employee.Text += " <th>Balance</th>";
          
            lbl_employee.Text += "</tr>";
            lbl_employee.Text += "</thead>";
            lbl_employee.Text += "<tbody>";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string password = "";
                received = Convert.ToDouble(ds.Tables[0].Rows[i].ItemArray.GetValue(6));
                password = ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString();                
                clamed = Convert.ToDouble(ds.Tables[0].Rows[i].ItemArray[8].ToString());                   
                transfered = Convert.ToDouble(ds.Tables[0].Rows[i].ItemArray.GetValue(7));


                if (drp_type.SelectedValue == "retailer")
                {
                    res = received - clamed;
                }
                else
                {
                    double bal = received - transfered;
                    res = bal - clamed;
                }
                if (res > 0)
                {
                    count++;
                    lbl_employee.Text += "<tr class='gradeX'>";
                    lbl_employee.Text += "<td>" + count + "</td>";

                    lbl_employee.Text += "<td>" + ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString() + "</td>";
                    lbl_employee.Text += "<td>" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString() + "</td>";

                    lbl_employee.Text += "<td>" + ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString() + "</td>";
                    lbl_employee.Text += "<td>" + password + "</td>";
                    lbl_employee.Text += "<td>" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString() + "</td>";
                    lbl_employee.Text += "<td>" + ds.Tables[0].Rows[i].ItemArray.GetValue(5).ToString() + "</td>";
                    lbl_employee.Text += "<td>" + Math.Round(received, 2) + "</td>";
                    lbl_employee.Text += "<td>" + Math.Round(res, 2) + "</td>";

                   

                    lbl_employee.Text += "</tr>";
                }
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
        print();
    }
    public void print()
    {
        string password = "";
        string schemeid = "";

       


        schemeid = drpe_scheme.SelectedValue;



        DataSet dssn = new DataSet();
        DataTable dt1;
        DataRow dr;
        DataColumn districtCoulumn;
        DataColumn codeCoulumn;
        DataColumn nameCoulumn;
        DataColumn mobile;
        DataColumn location;
        DataColumn balance;
        DataColumn receivedpoints;
        DataColumn passwords;


        string search = "";




        string type1 = "", dbname = "";
        querry = @"select r.name,r.code,r.mobile,r.password,r.district,r.location 
,(select isnull(sum(point),0) from tbl_dealer_sales where scheme = '" + schemeid + @"' and code=r.code ) received
,(select isnull(sum(point),0) from tbl_dealer_sales where scheme = '" + schemeid + @"' and addedby=r.code ) transfered";

        if (drp_type.SelectedValue == "dealer")
        {
            dbname = " tbl_dealers";
            type1 = "dealer";
        }
        else if (drp_type.SelectedValue == "subdealer")
        {
            dbname = " tbl_subdealers";
            type1 = "subdealer";
        }
        else if (drp_type.SelectedValue == "retailer")
        {
            dbname = " tbl_retailers";
            type1 = "retailer";
        }

        querry += @",(select isnull(sum(no_of_coupons),0) from tbl_giftclaims where usertype='" + type1 + "' and scheme = '" + schemeid + @"' and userid=r.id and claimstatus='Claimed' ) claimed";

        querry += @" from " + dbname + @" r  where (1=1) and (r.state = '" + drp_state.SelectedItem + @"') ";



        DataSet ds = cc.joinselect(querry);

        if (ds.Tables[0].Rows.Count > 0)
        {
            dt1 = new DataTable();
            nameCoulumn = new DataColumn("name", Type.GetType("System.String"));

            mobile = new DataColumn("mobile", Type.GetType("System.String"));
            codeCoulumn = new DataColumn("code", Type.GetType("System.String"));
            districtCoulumn = new DataColumn("district", Type.GetType("System.String"));
            location = new DataColumn("location", Type.GetType("System.String"));
            balance = new DataColumn("balance", Type.GetType("System.String"));
            receivedpoints = new DataColumn("receivedpoints", Type.GetType("System.String"));
            passwords = new DataColumn("passwords", Type.GetType("System.String"));
            
            dt1.Columns.Add(nameCoulumn);

            dt1.Columns.Add(mobile);
            dt1.Columns.Add(codeCoulumn);
            dt1.Columns.Add(districtCoulumn);
            dt1.Columns.Add(location);
            dt1.Columns.Add(balance);
            dt1.Columns.Add(receivedpoints);
            dt1.Columns.Add(passwords);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string user = "";

                received = Convert.ToDouble(ds.Tables[0].Rows[i].ItemArray.GetValue(6));
                password = ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString();
                clamed = Convert.ToDouble(ds.Tables[0].Rows[i].ItemArray[8].ToString());
                transfered = Convert.ToDouble(ds.Tables[0].Rows[i].ItemArray.GetValue(7));


                if (drp_type.SelectedValue == "retailer")
                {
                    res = received - clamed;
                }
                else
                {
                    double bal = received - transfered;
                    res = bal - clamed;
                }
                if (res > 0)
                {

                    dr = dt1.NewRow();
                    dr["name"] = ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString();

                    dr["mobile"] = ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString();
                    dr["code"] = ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString();
                    dr["district"] = ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString();
                    dr["location"] = ds.Tables[0].Rows[i].ItemArray.GetValue(5).ToString();
                    dr["balance"] = Math.Round(res, 2);
                    dr["receivedpoints"] = Math.Round(received, 2);
                    dr["passwords"] = password;


                    dt1.Rows.Add(dr);
                }
               

            }

            dssn.Tables.Add(dt1);


        }



        //ds = cc.joinselect(querry);


        if (dssn.Tables[0].Rows.Count>0)
        {

            string[] columns = { "name", "code", "mobile", "passwords", "district", "location", "receivedpoints", "balance" };
            DataTable dt = new DataView(dssn.Tables[0]).ToTable(false, columns);

            dt.Columns["name"].ColumnName = "Name";
            dt.Columns["code"].ColumnName = "Code";
            dt.Columns["mobile"].ColumnName = "Mobile";
            dt.Columns["passwords"].ColumnName = "Password";
            dt.Columns["district"].ColumnName = "District";
            dt.Columns["location"].ColumnName = "Location";
            dt.Columns["receivedpoints"].ColumnName = "Received Points";
            dt.Columns["balance"].ColumnName = "Balance";

            ExcelDownload ed = new ExcelDownload();
            ed.Download(dt, "Unclaimed_List");
        }
        //Response.Clear();
        //Response.AddHeader("content-disposition", "attachment;filename=Unclaimed_List.xls");
        //Response.ContentType = "application/vnd.ms-xls";

        //Repeater Repeater1 = new Repeater();
        //Repeater1.DataSource = dssn;
        //Repeater1.HeaderTemplate = new MyTemplate(ListItemType.Header, dssn);
        //Repeater1.ItemTemplate = new MyTemplate(ListItemType.Item, dssn);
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
    //    DataSet dssn;
    //    string mobileto;
    //    static int ctr;
    //    public MyTemplate(ListItemType type, DataSet dssn)
    //    {
    //        this.type = type;
    //        this.dssn = dssn;
    //        ctr = 0;
    //    }
    //    public void InstantiateIn(Control container)
    //    {
    //        string delay = "No Delay";
    //        switch (type)
    //        {
    //            case ListItemType.Header:
    //                lc = new LiteralControl("<table border='1'><thead style='border-style:2px solid #dfdfdf;'><tr style='border-style:2px solid #dfdfdf;'><th>Name</th><th>Code</th><th>Mobile</th><th>Password</th><th>District</th><th>Location</th><th>Received Points</th><th>Balance</th></tr>");
    //                break;
    //            case ListItemType.Item:
    //                lc = new LiteralControl(" <tr><td>" + dssn.Tables[0].Rows[ctr]["name"] + "</td><td>" + dssn.Tables[0].Rows[ctr]["code"] + "</td><td>" + dssn.Tables[0].Rows[ctr]["mobile"] + "</td><td>" + dssn.Tables[0].Rows[ctr]["passwords"] + "</td><td>" + dssn.Tables[0].Rows[ctr]["district"] + "</td><td>" + dssn.Tables[0].Rows[ctr]["location"] + "</td><td>" + dssn.Tables[0].Rows[ctr]["receivedpoints"] + "</td><td>" + dssn.Tables[0].Rows[ctr]["balance"] + "</td></tr>");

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