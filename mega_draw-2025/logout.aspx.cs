using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class customer_scheme_logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["cs_id"] != null)
        {
            Response.ExpiresAbsolute = DateTime.Now;
            Response.Expires = 0;
            Response.CacheControl = "no-cache";

            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();
            System.Web.Security.FormsAuthentication.SignOut();

            HttpCookie myCookie = new HttpCookie("cs_id");
            myCookie.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(myCookie);

            HttpCookie myCookie1 = new HttpCookie("cs_username");
            myCookie1.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(myCookie1);

            Response.Redirect("Default.aspx");
        }
        else
            Response.Redirect("Default.aspx");
    }
}