using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;

public partial class app_validate_login : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry;
    string json, dealer_id = "", dealer_type = "", pro_id = "", subcat_id="", color_id="", itmsize="";
    int index=0, size=50;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.Form["dealer_id"] != null && Request.Form["dealer_type"] != null && Request.Form["pro_id"] != null && Request.Form["color_id"] != null)
        {
            dealer_id = Request.Form["dealer_id"].ToString();
            pro_id = Request.Form["pro_id"].ToString();
            dealer_type = Request.Form["dealer_type"].ToString();
			color_id = Request.Form["color_id"].ToString();
			stock();
		}       

    }
    public void stock()
    {
        DataSet ds = new DataSet();
        
            querry = @" select * from tbl_dealer_stock where dealer_type='" + dealer_type+"' " +
            "and dealer_id='" +dealer_id+@"' 
			 and product_id='" + pro_id + @"' 
		     and color_id='" +color_id + @"'";
           
            ds = cc.joinselect(querry);
            if (ds.Tables[0].Rows.Count > 0)
            {
                json = "{'status':true, 'content':[";
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    json += "{'proid':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString() + "'" +
                            ",'colorid':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString().ToUpper() + "'" +                           
                            ",'size':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(5).ToString() + "'" +
                            ",'stock':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(6).ToString() + "'" +
                            "},";
                }
                json = json.Remove(json.Length - 1);
                json += "]}";
            }
            else
            {
                json += "{'status':false,'Message' :'No data Found'}";
            }
        
        
       
        ds.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }

}