using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class manage_dashboard : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    CountryData objCountry = new CountryData();
    Getserverdate serverdate = new Getserverdate();
    static string querry, condition;
    protected void Page_Load(object sender, EventArgs e)
    {        

        if (!IsPostBack)
        {
            Countrydrop();
            Statedrop();
            Districtdrop();
            ShopTypedrop();
            LocationTypedrop();
            ShopCategorydrop();
            if (Request.QueryString.Count > 0)
            {
                txt_mob.Enabled = false;
                assign();
                Button1.Text = "Update";
            }
        }
    }
    public void ShopCategorydrop()
    {
        querry = " select name from tbl_shop_category order by disp_order asc";
        drp_shopcat.Items.Clear();
        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
            drp_shopcat.DataSource = dt.DefaultView;
            drp_shopcat.DataTextField = "name";
            drp_shopcat.DataValueField = "name";
            drp_shopcat.DataBind();
        }
        //ddl_shop_category.Items.Insert(0, new ListItem("Please Select", ""));
    }

    public void ShopTypedrop()
    {
        querry = " select name from tbl_shop_type order by disp_order asc";
        drp_type.Items.Clear();
        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
            drp_type.DataSource = dt.DefaultView;
            drp_type.DataTextField = "name";
            drp_type.DataValueField = "name";
            drp_type.DataBind();
        }
        drp_type.Items.Insert(0, new ListItem("Please Select", ""));
    }

    public void LocationTypedrop()
    {
        querry = " select name from tbl_location_type order by disp_order asc";
        drp_loctype.Items.Clear();
        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
            drp_loctype.DataSource = dt.DefaultView;
            drp_loctype.DataTextField = "name";
            drp_loctype.DataValueField = "name";
            drp_loctype.DataBind();
        }
        drp_loctype.Items.Insert(0, new ListItem("Please Select", ""));
    }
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

    public void assign()
    {
        querry = "select * from tbl_retailers";
        condition = "and id='" + safesql.SafeSqlLiterall(Request.QueryString[0].ToString(), 2) + "'";
        DataSet dsc = cc.select(querry, condition);
        if (dsc.Tables[0].Rows.Count > 0)
        {
            txt_name.Value = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(1).ToString();
            //txtcode.Text = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();
            txt_cperson.Value = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(4).ToString();
            txt_mob.Text = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(5).ToString();
            txt_land.Text = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(6).ToString();
            txt_email.Text = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(7).ToString();
            txt_pin.Text = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(10).ToString();
            txt_loc.Text = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(11).ToString();
            txt_address.Text = "" + dsc.Tables[0].Rows[0].ItemArray.GetValue(12).ToString().Replace("<br/>", "\r\n");
            ddl_country.SelectedValue = dsc.Tables[0].Rows[0].ItemArray.GetValue(22).ToString().ToUpper();
            Statedrop();
            ddl_state.SelectedValue = dsc.Tables[0].Rows[0].ItemArray.GetValue(8).ToString().ToUpper();
            Districtdrop();
            ddl_district.SelectedValue = dsc.Tables[0].Rows[0].ItemArray.GetValue(9).ToString().ToUpper();

            drp_veriftstatus.SelectedValue = dsc.Tables[0].Rows[0]["verify_status"].ToString();
            

            drp_type.SelectedValue = dsc.Tables[0].Rows[0]["shop_type"].ToString();
            drp_loctype.SelectedValue = dsc.Tables[0].Rows[0]["location_type"].ToString();
            drp_shopcat.SelectedValue = dsc.Tables[0].Rows[0]["shop_category"].ToString();
            drp_block.SelectedValue = dsc.Tables[0].Rows[0]["block_status"].ToString().ToUpper();
            drp_billing.SelectedValue = dsc.Tables[0].Rows[0]["billing"].ToString();
            drp_pay_type.SelectedValue = dsc.Tables[0].Rows[0]["payment"].ToString();
            txt_creditlimit.Text = dsc.Tables[0].Rows[0]["credit_limit"].ToString();
        }
        else
        {
            Response.Redirect("add_retailer.aspx");
        }
    }
    //public void manager()
    //{
    //    querry = "select id,name from tbl_employee where activestatus='1' and (role_id<>'1' or role_id<>'2' or role_id<>'5' or role_id is null) and (delete_status is null or delete_status='0') order by name asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_manager.DataSource = ds1.Tables[0].DefaultView;
    //    drp_manager.DataTextField = "name";
    //    drp_manager.DataValueField = "id";
    //    drp_manager.DataBind();
    //    drp_manager.Items.Add(new ListItem("Select Manager", ""));
    //    drp_manager.SelectedValue = "";


    //    drp_claimmanager.DataSource = ds1.Tables[0].DefaultView;
    //    drp_claimmanager.DataTextField = "name";
    //    drp_claimmanager.DataValueField = "id";
    //    drp_claimmanager.DataBind();
    //    drp_claimmanager.Items.Add(new ListItem("Select Claim Manager", ""));
    //    drp_claimmanager.SelectedValue = "";
    //}
    //public void key()
    //{
    //    querry = "select id,name from tbl_emp_responsibility where activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_resp.DataSource = ds1.Tables[0].DefaultView;
    //    drp_resp.DataTextField = "name";
    //    drp_resp.DataValueField = "id";
    //    drp_resp.DataBind();
    //}
    //public void role()
    //{
    //    querry = "select id,name from tbl_emp_role where name not in ('Super Admin','Admin') order by id asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_role.DataSource = ds1.Tables[0].DefaultView;
    //    drp_role.DataTextField = "name";
    //    drp_role.DataValueField = "id";
    //    drp_role.DataBind();
    //}
    //public void skill()
    //{
    //    querry = "select id,name from tbl_emp_skills where activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_skills.DataSource = ds1.Tables[0].DefaultView;
    //    drp_skills.DataTextField = "name";
    //    drp_skills.DataValueField = "id";
    //    drp_skills.DataBind();
    //}
    //public void zone()
    //{
    //    querry = "select id,name from tbl_emp_zone where activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_zone.DataSource = ds1.Tables[0].DefaultView;
    //    drp_zone.DataTextField = "name";
    //    drp_zone.DataValueField = "id";
    //    drp_zone.DataBind();
    //    drp_zone.Items.Add(new ListItem("Select Zone", ""));
    //    drp_zone.SelectedValue = "";
    //}
    //public void office()
    //{
    //    querry = "select id,name from tbl_emp_office where activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_office.DataSource = ds1.Tables[0].DefaultView;
    //    drp_office.DataTextField = "name";
    //    drp_office.DataValueField = "id";
    //    drp_office.DataBind();
    //    drp_office.Items.Add(new ListItem("Select Office", ""));
    //    drp_office.SelectedValue = "";
    //}
    //public void band()
    //{
    //    querry = "select id,name from tbl_emp_band where activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_jobband.DataSource = ds1.Tables[0].DefaultView;
    //    drp_jobband.DataTextField = "name";
    //    drp_jobband.DataValueField = "id";
    //    drp_jobband.DataBind();
    //    drp_jobband.Items.Add(new ListItem("Select Job Band", ""));
    //    drp_jobband.SelectedValue = "";
    //}
    //public void grade()
    //{
    //    querry = "select * from  tbl_emp_grade where band_id='"+drp_jobband.SelectedValue+"' and activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_grade.DataSource = ds1.Tables[0].DefaultView;
    //    drp_grade.DataTextField = "name";
    //    drp_grade.DataValueField = "id";
    //    drp_grade.DataBind();
    //    drp_grade.Items.Add(new ListItem("Select Grade", ""));
    //    drp_grade.SelectedValue = "";
    //}
    //public void desi()
    //{
    //    querry = "select id,name from tbl_emp_designation where activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_desi.DataSource = ds1.Tables[0].DefaultView;
    //    drp_desi.DataTextField = "name";
    //    drp_desi.DataValueField = "id";
    //    drp_desi.DataBind();
    //    drp_desi.Items.Add(new ListItem("Select Designation", ""));
    //    drp_desi.SelectedValue = "";
    //}
    //public void dept()
    //{
    //    querry = "select id,name from tbl_emp_department where activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_dept.DataSource = ds1.Tables[0].DefaultView;
    //    drp_dept.DataTextField = "name";
    //    drp_dept.DataValueField = "id";
    //    drp_dept.DataBind();
    //    drp_dept.Items.Add(new ListItem("Select Department", ""));
    //    drp_dept.SelectedValue = "";
    //}
    //public void divi()
    //{
    //    querry = "select id,name from tbl_emp_division where activestatus='1' order by disp_order asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_division.DataSource = ds1.Tables[0].DefaultView;
    //    drp_division.DataTextField = "name";
    //    drp_division.DataValueField = "id";
    //    drp_division.DataBind();
    //    drp_division.Items.Add(new ListItem("Select Division", ""));
    //    drp_division.SelectedValue = "";
    //}
    //public void religion()
    //{
    //    querry = "select id,name from tbl_religion order by name asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    drp_religion.DataSource = ds1.Tables[0].DefaultView;
    //    drp_religion.DataTextField = "name";
    //    drp_religion.DataValueField = "id";
    //    drp_religion.DataBind();
    //    drp_religion.Items.Add(new ListItem("Select Religion",""));
    //    drp_religion.SelectedValue = "";
    //}
    //public void dist()
    //{
    //    //querry = "select id,district from tbl_district where state='"+drp_state.SelectedItem.Text+"' order by district asc";
    //    //DataSet ds1 = cc.joinselect(querry);
    //    //drp_district.DataSource = ds1.Tables[0].DefaultView;
    //    //drp_district.DataTextField = "district";
    //    //drp_district.DataValueField = "district";
    //    //drp_district.DataBind();
    //    //drp_district.Items.Add(new ListItem("Select District", ""));
    //    //drp_district.SelectedValue = ""; 
    //}


    //protected void OnState_Changed(object sender, EventArgs e)
    //{
    //    district();
    //}

    //public void district()
    //{

    //    string state = "";
    //    for (int i = 0; i < chk_state.Items.Count; i++)
    //    {
    //        if (chk_state.Items[i].Selected)
    //        {
    //            state = state + chk_state.Items[i].Text + ",";
    //        }
    //    }
    //    state = state.TrimEnd(',');

    //    string state_copy = state;
    //    string state_count = state.Split(',').Length.ToString();
    //    List<string> datalist2 = state_copy.Split(',').ToList<string>();
    //    state_copy = string.Join(",", datalist2.Select(x => string.Format("'{0}'", x.Replace("'", "''"))));

    //    querry = " select district from tbl_district where state in(" + state_copy + ") order by district asc ";
    //    DataTable dt = cc.joinselect1(querry);
    //    chk_district.Items.Clear();
    //    if (dt.Rows.Count > 0)
    //    {
    //        chk_district.DataSource = dt.DefaultView;
    //        chk_district.DataTextField = "district";
    //        chk_district.DataValueField = "district";
    //        chk_district.DataBind();
    //        chkdistrictAll.Visible = true;
    //    }
    //    else
    //    {
    //        chkdistrictAll.Visible = false;
    //    }
    //}


    //public void dist1(string x)
    //{
    //    //drp_district.Items.Clear();
    //    //querry = "select id,district from tbl_district where state='" + drp_state.SelectedItem.Text + "' order by district asc";
        
    //    //DataSet ds2 = cc.joinselect(querry);
    //    //for(int i=0;i<ds2.Tables[0].Rows.Count;i++)
    //    //{
    //    //    drp_district.Items.Add(new ListItem(ds2.Tables[0].Rows[i].ItemArray.GetValue(1).ToString(), ds2.Tables[0].Rows[i].ItemArray.GetValue(1).ToString()));
    //    //}
    //    //drp_district.SelectedValue = x;
    //}
    //protected void drp_district_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    dist();
    //}
    //public void state()
    //{
    //    querry = "select id,state,state_code from tbl_state where country='india' order by state asc";
    //    DataSet ds1 = cc.joinselect(querry);
    //    //drp_state.DataSource = ds1.Tables[0].DefaultView;
    //    //drp_state.DataTextField = "state";
    //    //drp_state.DataValueField = "state";
    //    //drp_state.DataBind();

    //    chk_state.DataSource = ds1.Tables[0].DefaultView;
    //    chk_state.DataTextField = "state";
    //    chk_state.DataValueField = "state";
    //    chk_state.DataBind();
    //}
    protected void LinkButton1_Click(object sender, EventArgs e)
    {

        try
        {

            //------------------------------------------------------

            string ext = "";
            if (Button1.Text != "Submit")
                ext = " AND id<>" + safesql.SafeSqlLiterall(Request.QueryString[0].ToString(), 2);
            querry = " (SELECT id, mobile_approve_status, isapproved, 'retailer' AS regtype FROM  tbl_retailers WHERE (mobile like '%" + safesql.SafeSqlLiterall(txt_mob.Text.TrimEnd(' ').TrimStart(' '), 2) + "%' and delete_status='0')  " + ext + ")";
            querry += " UNION (SELECT id, mobile_approve_status, isapproved, 'dealer' AS regtype FROM  tbl_dealers WHERE (mobile like '%" + safesql.SafeSqlLiterall(txt_mob.Text.TrimEnd(' ').TrimStart(' '), 2) + "%' and delete_status='0')  )";
            querry += " UNION (SELECT id, mobile_approve_status, isapproved, 'sub dealer' AS regtype FROM  tbl_subdealers WHERE (mobile like '%" + safesql.SafeSqlLiterall(txt_mob.Text.TrimEnd(' ').TrimStart(' '), 2) + "%' and delete_status='0')  )";
            DataSet ds = cc.joinselect(querry);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string msg = " Mobile number already exist!";
                lblmsg.Text = "<div class='alert alert-danger border-0' role='alert'><strong>Oops!</strong> "+msg+"</div>";
               // Response.Write("<script>alert(" + msg + ")'</script>");
                return;
            }
            ds.Dispose();

            //------------------------------------------------------

            string verify_status = drp_veriftstatus.SelectedValue.ToString();


            string code = "";
            if (Button1.Text == "Submit")
            {
                //querry = "select top 1 code from tbl_retailers";
                //condition = " order by id desc";
                //DataSet dsc = cc.select(querry, condition);
                //if (dsc.Tables[0].Rows.Count > 0)
                //{
                //    string[] code1 = dsc.Tables[0].Rows[0].ItemArray.GetValue(0).ToString().Split('-');
                //    int code2 = Convert.ToInt32(code1[code1.Length - 1]) + 1;
                //    code = "R-" + ddl_country.SelectedValue.Trim(' ').Substring(0, 2) + "-" + ddl_state.SelectedValue.Trim(' ').Substring(0, 2) + "-" + code2.ToString().PadLeft(3, '0');
                //}
                //else
                //{
                //    code = "R-" + ddl_state.SelectedValue.Trim(' ').Substring(0, 2) + "-001";
                //}

                //querry = "insert into tbl_retailers(name, code, password, contact_person, mobile, landline, email, state, district, pincode, location, address, isapproved, addedby, addedon, addedtype, modifiedby, modifiedon, modifiedtype, mobile_approve_status, mobile_key, country, delete_status, delete_reason,verify_status,shop_type,location_type,shop_category,block_status)";
                //querry += "values('" + safesql.SafeSqlLiterall(txt_name.Value.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "','" + safesql.SafeSqlLiterall(code.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "','" + safesql.SafeSqlLiterall(code.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "','" + safesql.SafeSqlLiterall(txt_cperson.Value.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "','" + safesql.SafeSqlLiterall(txt_mob.Text.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "','" + safesql.SafeSqlLiterall(txt_land.Text, 2) + "','" + safesql.SafeSqlLiterall(txt_email.Text, 2) + "','" + safesql.SafeSqlLiterall(ddl_state.SelectedValue.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "','" + safesql.SafeSqlLiterall(ddl_district.SelectedValue, 2) + "','" + safesql.SafeSqlLiterall(txt_pin.Text.Replace("\r", "").Replace("\n", "").Replace("'", "`"), 2) + "','" + safesql.SafeSqlLiterall(txt_loc.Text.Replace("\r", "").Replace("\n", "").Replace("'", "`"), 2) + "','" + safesql.SafeSqlLiterall(txt_address.Text, 2).Replace("'", "`").Replace("\r\n", "<br/>") + "',1,'" + safesql.SafeSqlLiterall(Request.Cookies["username"].Value, 2) + "','" + DateTime.Now.AddHours(5).AddMinutes(30) + "','admin','" + safesql.SafeSqlLiterall(Request.Cookies["username"].Value, 2) + "','" + DateTime.Now.AddHours(5).AddMinutes(30) + "','admin',1,'','" + safesql.SafeSqlLiterall(ddl_country.SelectedValue.TrimEnd(' ').TrimStart(' '), 2) + "','0','','" + verify_status + "','" + drp_type.SelectedValue + "','" + drp_loctype.SelectedValue + "','" + drp_shopcat.SelectedValue + "','" + safesql.SafeSqlLiterall(drp_block.SelectedValue, 2) + "') ";
                //int q = cc.Insert(querry);
                //if (q > 0)
                //{
                //    txt_name.Value = "";
                //    //txtcode.Text = "";
                //    txt_cperson.Value = "";
                //    txt_mob.Text = "";
                //    txt_land.Text = "";
                //    txt_email.Text = "";
                //    ddl_state.SelectedValue = "";
                //    ddl_district.SelectedValue = "";
                //    txt_pin.Text = "";
                //    txt_loc.Text = "";
                //    txt_address.Text = "";
                //    ddl_country.SelectedValue = "";
                //    drp_type.SelectedValue = "";
                //    drp_loctype.SelectedValue = "";
                //    //ddl_shop_category.SelectedValue = "";
                //    drp_veriftstatus.SelectedValue ="0";
                //    string msg = "Retailer has been added successfully!";

                //    lblmsg.Text = "<div class='alert alert-success border-0' role='alert'><strong>Success!</strong> " + msg + "</div>";

                //}
            }
            else
            {
                string modifiedon = serverdate.time().ToString();

                querry = "update tbl_retailers set " +
                    "name='" + safesql.SafeSqlLiterall(txt_name.Value.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "'" +
                    ",contact_person='" + safesql.SafeSqlLiterall(txt_cperson.Value.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "'" +
                    ",mobile='" + safesql.SafeSqlLiterall(txt_mob.Text.Replace("\r", "").Replace("\n", "").Replace("'", "`").TrimEnd(' ').TrimStart(' '), 2) + "'" +
                    ",landline='" + safesql.SafeSqlLiterall(txt_land.Text, 2) + "',email='" + safesql.SafeSqlLiterall(txt_email.Text, 2) + "'" +
                    ",state='" + safesql.SafeSqlLiterall(ddl_state.SelectedValue.TrimEnd(' ').TrimStart(' '), 2) + "'" +
                    ",district='" + safesql.SafeSqlLiterall(ddl_district.SelectedValue, 2) + "'" +
                    ",pincode='" + safesql.SafeSqlLiterall(txt_pin.Text.Replace("\r", "").Replace("\n", "").Replace("'", "`"), 2) + "'" +
                    ",location='" + safesql.SafeSqlLiterall(txt_loc.Text.Replace("\r", "").Replace("\n", "").Replace("'", "`"), 2) + "'" +
                    ",address='" + safesql.SafeSqlLiterall(txt_address.Text, 2).Replace("'", "`").Replace("\r\n", "<br/>") + "'" +
                    ",modifiedby='" + safesql.SafeSqlLiterall(Request.Cookies["username"].Value, 2) + "'" +
                    //",modifiedon='" + DateTime.Now.AddHours(5).AddMinutes(30) + "'" +
                    ",modifiedtype='admin'" +
                    ",country='" + safesql.SafeSqlLiterall(ddl_country.SelectedValue, 2) + "'" +
                    ",verify_status='" + verify_status + "'" +
                    ",shop_type='" + drp_type.SelectedValue + "'" +
                    ",location_type='" + drp_loctype.SelectedValue + "' ";
                querry += " ,last_updatedby='Admin' ";
                querry += " ,last_updatedtype='Admin' ";
               // querry += " ,last_updatedon='" + modifiedon + "' ";
                querry += " ,shop_category='" + drp_shopcat.SelectedValue + "'";
                querry += " ,block_status='" + drp_block.SelectedValue + "'";
                querry += " ,billing='" + drp_billing.SelectedValue + "'";
                querry += " ,payment='" + drp_pay_type.SelectedValue + "'";
                querry += " ,credit_limit='" + txt_creditlimit.Text + "'";
                querry += " where id='" + safesql.SafeSqlLiterall(Request.QueryString[0].ToString(), 2) + "'";
                int q = cc.Insert(querry);
                //string msg = "Details has been updated successfully!";
                //Label lblmsg = (Label)Master.FindControl("lblmsg");
                //lblmsg.Text = "<div class='nNote nSuccess'><p>" + msg + "</p></div>";
               
                 //   Response.Write("<script>alert('Update successfully');window.location.assign('list_reta.aspx');</script>");

                lblmsg.Text = "<div class='alert alert-success border-0' role='alert'><strong>Success!</strong> Update successfully</div>";

            }

        }
        catch (Exception t)
        {
            Response.Write(t);
        }

       

        //string code = empcode;

        //if (Button1.Text == "Update")
        //{
        //    querry = @"update tbl_employee set 
        //            name='" + firstname + "',lastname='" + lastname + "',sap_code='"+sapcode+"',code='" + code + "',gender='" + gender + "',dob='" + dob + "',marriage='" + marriage + "',religion='" + religion + "',doj='" + doj + "'";
        //    querry += @",division_id='" + divi + "',department_id='" + dept + "',designation_id='" + desi + "',grade_id='" + grade + "',jobband_id='" + jobband + "',location='" + loc + "',office_id='" + office + "',address='" + address + "'";
        //    querry += @",reportingperson_id='" + manager + "',phone='" + phone + "',mobile='" + mobile + "',personal_email='" + pers_email + "',email='" + email + "',zone_id='" + zone + "',state='" + state + "',district='" + dist + "',responsibility='" + resp + "'";
        //    querry += @",claimhead_id='" + claimmanager + "',skills='" + skill + "',type='employee',role_id='" + roleid + "',claimadmin='" + drp_claimadmin.SelectedValue + "' where id='" + Request.QueryString[0].ToString() + "'";
        //    int q = cc.Insert(querry);

        //    if (q > 0)
        //    {
        //            Response.Redirect("add-employee-quali.aspx?id=" + Request.QueryString[0].ToString());
        //    }
        //    else
        //    { lblmsg.Text = "<div class='alert alert-danger border-0' role='alert'><strong>Oops!</strong> Something went wrong.</div>"; }

        //}
        //else
        //{


        //    querry = @"insert into tbl_employee ([name],[lastname],[sap_code],[gender],[dob],[marriage],[religion],[doj]
        //            ,[division_id],[department_id],[designation_id],[grade_id],[jobband_id],[location],[office_id],[address]
        //            ,[reportingperson_id],[phone],[mobile],[personal_email],[email],[zone_id],[state],[district],[responsibility]
        //            ,[skills],[password],[code],[addedon],[activestatus],[addedfrom],[addedby],[addedtype],[type],[role_id],[block_status],claimhead_id,claimadmin)

        //            values ('" + firstname + "','" + lastname + "','" + sapcode + "','" + gender + "','" + dob + "','" + marriage + "','" + religion + "','" + doj + "'";
        //    querry += @",'" + divi + "','" + dept + "','" + desi + "','" + grade + "','" + jobband + "','" + loc + "','" + office + "','" + address + "'";
        //    querry += @",'" + manager + "','" + phone + "','" + mobile + "','" + pers_email + "','" + email + "','" + zone + "','" + state + "','" + dist + "','" + resp + "'";
        //    querry += @",'" + skill + "','123456','" + code + "',getdate(),'1','Website-Parivarsubadmin','" + Request.Cookies["id"].Value + "','" + Request.Cookies["subtype"].Value + "','employee','" + roleid + "','0','" + claimmanager + "','" + drp_claimadmin.SelectedValue + "') ";
        //    int q = cc.Insert(querry);

        //    if (q > 0)
        //    {
        //        querry = "select top 1 id from tbl_employee where phone='" + phone + "' and mobile='" + mobile + "' and name='" + firstname + "' and email='" + email + "' and code='" + code + "' and addedby='" +Request.Cookies["id"].Value + "' order by id desc";
        //        DataSet ds1 = cc.joinselect(querry);
        //        if (ds1.Tables[0].Rows.Count > 0)
        //        {
        //            Response.Redirect("add-employee-quali.aspx?id=" + ds1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
        //        }
        //    }
        //    else
        //    { lblmsg.Text = "<div class='alert alert-danger border-0' role='alert'><strong>Oops!</strong> Something went wrong.</div>"; }
        //}
    }

    //protected void drp_jobband_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    grade();
    //}
}