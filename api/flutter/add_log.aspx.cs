using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Globalization;
using System.IO;

public partial class api_catlog_add_rating : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry, product_id, user_id, user_type, comment, rating, date,flag,mob;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["user_id"] != null && Request.Form["user_type"] != null && Request.Form["flag"] != null && Request.Form["mobile"] != null)
        {
            mob = Request.Form["mobile"].ToString();
            user_id = Request.Form["user_id"].ToString();
            user_type = Request.Form["user_type"].ToString();
            flag = Request.Form["flag"].ToString();           
            insert();
        }
    }

    public void insert()
    {

        string path = Server.MapPath("../uploads/log.txt");

        // Add text to file
        using (TextWriter tw = new StreamWriter(path, true))
        {
            tw.Write(Environment.NewLine + ""+user_id+" - "+user_type +" - "+mob+" - "+flag);
        }

        json = "{'status':true,'Message' :'Inserted Successfully'}";
       


        json = json.Replace("'", "\"");


        Response.ContentType = "application/json";
        

        Response.Write(json);

        Response.End();
    }

}