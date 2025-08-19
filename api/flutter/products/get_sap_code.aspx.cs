using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DocumentFormat.OpenXml.Drawing.Charts;

public partial class app_validate_login : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry;
    string json, state = "", art_no = "", subcat_id="", color_id="", itmsize="", pro_cat_flag = "";
    int index=0, size=50;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["pro_cat_flag"] != null)
            pro_cat_flag = Request.Form["pro_cat_flag"].ToString();

        if (Request.Form["art_no"] != null)           
            art_no = Request.Form["art_no"].ToString();            
      
        if (Request.Form["subcat_id"] != null && Request.Form["color_id"] != null && Request.Form["itmsize"] != null)
        {
            subcat_id = Request.Form["subcat_id"].ToString();
            color_id = Request.Form["color_id"].ToString();
            itmsize = Request.Form["itmsize"].ToString(); 
        }

        sapcode();
    }
    public void sapcode()
    {

        querry = @"select distinct p.art_no,a.color_sap,a.size_sap,a.subcat_sap,s.size from tbl_catlog_product_attribute a 
inner join tbl_catlog_product p on a.product_id=p.id
inner join tbl_catlog_size s on a.size_id=s.id where (1=1) ";
        if (art_no != "")
            querry += " and p.art_no='" + art_no + "' ";

        //if (pro_cat_flag.ToLower() == "d2r")
        //{
        //    querry += " and isnull(flag,'')='" + pro_cat_flag + "' ";
        //}


        if (subcat_id != "" && color_id!="" && itmsize!="")
        {
            querry += " and a.subcategory_id=" + subcat_id+" ";
            querry += " and a.color_id=" + color_id + " ";
            querry += " and s.size='" + itmsize + "'";
        }
        


        DataSet ds = cc.joinselect(querry);
        //Response.Write(querry);
        //return;
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true, 'content':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'artNo':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString() + "'" +                        
                        ",'color':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().ToUpper() + "'" +
                        ",'sizeCode':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString() + "'" +
                        ",'size':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString() + "'" +                        
                        ",'subcat':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString() + "'" +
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