using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.PerformanceData;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class manage_dashboard : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    CountryData objCountry = new CountryData();

    static string querry, condition;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Countrydrop();
            Statedrop();
            Districtdrop();


        }


    }

    //protected void LinkButton1_Click(object sender, EventArgs e)
    //{
    //    lblmsg.Text = "";

    //        querry = "select id from tbl_religion11 where name='" + safesql.SafeSqlLiterall(txt_name.Value, 2) + "' ";
    //        DataSet ds1 = cc.joinselect(querry);
    //    if (ds1.Tables[0].Rows.Count > 0)
    //    {
    //        string msg = "Religion already exist.";
    //        lblmsg.Text = @"<div class='alert alert-danger border-0' role='alert'>
    //                            <strong>Oh snap!</strong> " + msg;
    //        lblmsg.Text += "</div>";
    //    }
    //    else
    //    {
    //        querry = "insert into tbl_religion11 (name) values";
    //        querry += "('" + safesql.SafeSqlLiterall(txt_name.Value, 2) + "'";
    //        querry += ")";
    //        int q = cc.Insert(querry);
    //        if (q > 0)
    //        {
    //            lblmsg.Text += "<div class='alert alert-success border-0' role='alert'><strong>Well done!</strong> Data added successfully.</div>";
    //            txt_name.Value = "";
    //        }
    //        else
    //        { lblmsg.Text = "<div class='alert alert-danger border-0' role='alert'><strong>Oops!</strong> Something went wrong.</div>"; }
    //    }
        
        
    //}

    protected void Country_SelectedIndexChanged(object sender, EventArgs e)
    {

        Statedrop();
        Districtdrop();
    }

    protected void State_SelectedIndexChanged(object sender, EventArgs e)
    {
        Districtdrop();
    }

    public void Countrydrop()
    {
        string condition = "";
        DataTable dt = objCountry.getCountry(condition);
        ddl_country.Items.Clear();
        if (dt != null)
        {
            ddl_country.DataSource = dt.DefaultView;
            ddl_country.DataTextField = "country";
            ddl_country.DataValueField = "country";
            ddl_country.DataBind();
        }
        ddl_country.Items.Insert(0, new ListItem("Please Select", ""));
    }

    public void Statedrop()
    {
        string condition = "country='" + ddl_country.SelectedValue + "'";
        DataTable dt = objCountry.getState(condition);
        ddl_state.Items.Clear();
        if (dt != null)
        {
            ddl_state.DataSource = dt.DefaultView;
            ddl_state.DataTextField = "state";
            ddl_state.DataValueField = "state";
            ddl_state.DataBind();
        }
        ddl_state.Items.Insert(0, new ListItem("Please Select", ""));
    }

    public void Districtdrop()
    {
        string condition = "state='" + ddl_state.SelectedValue + "'";
        DataTable dt = objCountry.getDistrict(condition);
        ddl_district.Items.Clear();
        if (dt != null)
        {
            ddl_district.DataSource = dt.DefaultView;
            ddl_district.DataTextField = "district";
            ddl_district.DataValueField = "district";
            ddl_district.DataBind();
        }
        ddl_district.Items.Insert(0, new ListItem("Please Select", ""));
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        //string query = @"
        //        INSERT INTO tbl_ebo_request
        //        (name, email, mobile,address,district,state,country,addedon,status) 
        //        VALUES
        //        ('" + txt_name.value+ "'" +
        //        ", '" + txt_email.Text + "', '" + txt_mobile.Text + "','" + txt_address.Text + "','" + ddl_district.SelectedValue + "','" + ddl_state.SelectedValue + "','" + ddl_country.SelectedValue + "'" +
        //        ", GETDATE(),'pending')";
        //int status = cc.Insert(query);
        //if (status /> 0)
        //{
        //    txt_name = "";
        //    txt_email.Text = "";
        //    txt_mobile.Text = "";
        //    txt_address.Text = "";
        //    ddl_district.SelectedValue = "";
        //    ddl_state.SelectedValue = "";
        //    ddl_country.SelectedValue = "";

        //    Response.Redirect("success/2");
        //}

      string  querry = "insert into tbl_ebo_request  (name, email, mobile,address,district,state,country,addedon,status) values";
        querry += "('" + safesql.SafeSqlLiterall(txt_name.Value, 2) + "','" + safesql.SafeSqlLiterall(txt_name.Value, 2) + "','" + safesql.SafeSqlLiterall(txt_name.Value, 2) + "','" + safesql.SafeSqlLiterall(txt_name.Value, 2) + "'";
        querry += ")";
        int q = cc.Insert(querry);

        if (q>0)
        {
           // txt_name = "";
         

            Response.Redirect("success/2");
        }

    }
}