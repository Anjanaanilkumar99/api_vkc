using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Security.Policy;

public partial class app_validate_login : System.Web.UI.Page
{
    GetBaseURL objbaseurl = new GetBaseURL();
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry, condition, artno="",color="",sizecode="",state="";
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["artno"] != null)
        {
            artno = Request.Form["artno"].ToString();
        }
        if (Request.Form["color"] != null)
        {
            color = Request.Form["color"].ToString();
        }
        if (Request.Form["sizecode"] != null)
        {
            sizecode = Request.Form["sizecode"].ToString();
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"].ToString();
        }
        Get();
    }
    public void Get()
    {
        if(artno.Length==3)
        {
            artno = "0" + artno;
        }
        querry = @"select p.id,p.name,p.brand_id,b.name brand_name,c.id catid,c.name cat,art_no,construction_id from tbl_catlog_product p
inner join tbl_catlog_brand b on p.brand_id=b.id 
inner join tbl_catlog_category c on p.category_id=c.id 
where p.art_no='" + artno+ @"'

select id color_id,color color_name from tbl_catlog_color where sap_code='" + color+ @"'
";
        DataSet ds = cc.joinselect(querry);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json += "{'status':true,'Message':'success'";
            json += ",'product_id':'" + ds.Tables[0].Rows[0]["id"].ToString() + "'";
            json += ",'product_name':'" + ds.Tables[0].Rows[0]["name"].ToString() + "'";
            json += ",'art_no':'" + ds.Tables[0].Rows[0]["art_no"].ToString() + "'";
            json += ",'category_id':'" + ds.Tables[0].Rows[0]["catid"].ToString() + "'";
            json += ",'category_name':'" + ds.Tables[0].Rows[0]["cat"].ToString() + "'";
            json += ",'brand_id':'" + ds.Tables[0].Rows[0]["brand_id"].ToString() + "'";
            json += ",'brand_name':'" + ds.Tables[0].Rows[0]["brand_name"].ToString() + "'";
            json += ",'construction_id':'" + ds.Tables[0].Rows[0]["construction_id"].ToString() + "'";

            json += ",'color_id':'" + ds.Tables[1].Rows[0]["color_id"].ToString() + "'";
            json += ",'color_name':'" + ds.Tables[1].Rows[0]["color_name"].ToString() + "'";


            querry = @"select s2.name,s2.id,s1.carton_size,s2.carton_quantity from tbl_catlog_sap_size s1
            inner join tbl_catlog_subcategory s2 on s1.subcategory_code=s2.sap_code
            where s1.sap_code='"+sizecode+@"' and s2.category_id=" + ds.Tables[0].Rows[0]["catid"].ToString() + "";
            DataSet ds1 = cc.joinselect(querry);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                json += ",'subcategory_id':'" + ds1.Tables[0].Rows[0]["id"].ToString() + "'";
                json += ",'subcategory':'" + ds1.Tables[0].Rows[0]["name"].ToString() + "'";
                json += ",'size':'" + ds1.Tables[0].Rows[0]["carton_size"].ToString() + "'";


                querry = @"select id from tbl_catlog_size where size='" + ds1.Tables[0].Rows[0]["carton_size"].ToString() + @"' 
                and category_id='" + ds.Tables[0].Rows[0]["catid"].ToString() + @"' and subcategory_id='" + ds1.Tables[0].Rows[0]["id"].ToString() + @"'";
                DataSet ds2 = cc.joinselect(querry);
                if (ds2.Tables[0].Rows.Count > 0)
                {
                    json += ",'size_id':'" + ds2.Tables[0].Rows[0]["id"].ToString() + "'";

                    querry = @"select mrp,image1 from tbl_catlog_product_attribute 
                where product_id='" + ds.Tables[0].Rows[0]["id"].ToString() + @"' and color_id=" + ds.Tables[1].Rows[0]["color_id"].ToString() + @" 
                and size_id='" + ds2.Tables[0].Rows[0]["id"].ToString() + @"' and subcategory_id='" + ds1.Tables[0].Rows[0]["id"].ToString() + @"' 
                and activestatus=1 and state like '%" + state + @"%'";
                    DataSet ds3 = cc.joinselect(querry);
                    if (ds3.Tables[0].Rows.Count > 0)
                    {
                        string url = objbaseurl.Geturl();


                        json += ",'mrp':'" + ds3.Tables[0].Rows[0]["mrp"].ToString() + "'";
                        json += ",'image':'" + url + "/uploads/catlog/product/" + ds3.Tables[0].Rows[0]["image1"].ToString() + "'";
                    }
                    else
                    {
                        noitem("Attribute");//return no item if no size
                    }
                    ds3.Dispose();
                }
                else
                {
                    noitem("Size");//return no item if no size
                }
                ds2.Dispose();




                querry = @"select carton_quantity from tbl_catlog_packing_assortment where brand_id='" + ds.Tables[0].Rows[0]["brand_id"].ToString() + @"' 
                and category_id='" + ds.Tables[0].Rows[0]["catid"].ToString() + @"' 
                and construction_id='" + ds.Tables[0].Rows[0]["construction_id"].ToString() + @"' 
                and subcategory_id='" + ds1.Tables[0].Rows[0]["id"].ToString() + @"'";
                DataSet ds4 = cc.joinselect(querry);
                if (ds4.Tables[0].Rows.Count > 0)
                {
                    json += ",'carton_quantity':'" + ds4.Tables[0].Rows[0]["carton_quantity"].ToString() + "'";                    
                }
                else
                {
                    if(ds1.Tables[0].Rows[0]["carton_quantity"].ToString()!="")
                    {
                        json += ",'carton_quantity':'" + ds1.Tables[0].Rows[0]["carton_quantity"].ToString() + "'";
                    }
                    else
                        noitem("Carton Quantity");//return no item if no size
                }
                ds4.Dispose();





            }
            else
            {
                noitem("Subcategory");//return no item if no subcategory
            }
            ds1.Dispose();

            json += "}";
        }
        else
        {
            json = "{'status':false,'Message':'No Item Found'}";
        }
        ds.Dispose();

        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
    public void noitem(string x)
    {
        json = "{'status':false,'Message':'No "+x+" Found'}";

        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }

    
}