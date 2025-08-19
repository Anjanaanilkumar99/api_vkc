using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class customer_scheme_Default : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry, condition;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
              
            }
            catch (Exception ex)
            {
            }
            finally
            {

            }
        }
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        string query = "select * from tbl_customer_scheme_login";
        string condition = " and username='" + safesql.SafeSqlLiterall(username.Value, 2) + "' ";
        DataSet ds = cc.select(query, condition);
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0].ItemArray.GetValue(2).ToString() == safesql.SafeSqlLiterall(userpassword.Value, 2))
            {
                FormsAuthentication.RedirectFromLoginPage(username.Value, true);
                HttpCookie ck1 = new HttpCookie("cs_username", username.Value);
                Response.Cookies.Add(ck1);
                string id = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                HttpCookie ck2 = new HttpCookie("cs_id", id);
                Response.Cookies.Add(ck2);

                HttpCookie ck3 = new HttpCookie("cs_role", ds.Tables[0].Rows[0]["role_id"].ToString());
                Response.Cookies.Add(ck3);

                Response.Redirect("luckydraw_list.aspx");

            }

            else
            {

                string msg = "Password is wrong!!!!";
                lblmsg.Text = "<div class='nNote nFailure'><p>" + msg + "</p></div>";
                lblmsg.CssClass = "error_msg";
            }

        }

        else
        {

            string msg = "Username Doesn't Exist!!!!";
            lblmsg.Text = "<div class='nNote nFailure'><p>" + msg + "</p></div>";
            lblmsg.CssClass = "error_msg";

        }
        ds.Dispose();
    }
}