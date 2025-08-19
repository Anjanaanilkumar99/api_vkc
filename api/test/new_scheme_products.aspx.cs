using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;

public partial class app_validate_login : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry, special_order_progroup= "new_scheme";
    string json; int index = 0, size = 50;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }


        string state="";

        if (Request.Form["special_order_progroup"] != null)//pro group flag name
        {
            special_order_progroup = Request.Form["special_order_progroup"].ToString().TrimEnd();
        }

        if (Request.Form["state"] != null)//mission5050 pro group id
        {
            state=  Request.Form["state"].ToString();
            pro(state);
        }
        
    }
    public void pro(string state)
    {
//        //get all products ids
//        querry = @"select p1.products from 
//tbl_mission5050_pro_group p1
//where id=" + id;
//        DataSet ds1 = cc.joinselect(querry);
//        if (ds1.Tables[0].Rows.Count > 0)
//        {


            //seting all data in ds4
            querry = @"select carton_quantity,brand_id,category_id,construction_id,subcategory_id from tbl_catlog_packing_assortment";
            DataSet ds4 = cc.joinselect(querry);


        //string ids = ds1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString().TrimEnd(',');


        string art_no = "",cond="",cond1="";
        if (Request.Form["art_no"] != null)
        {
            cond = " and p.art_no='"+Request.Form["art_no"].ToString()+"'";
        }
        else
        {
            if (Request.Form["pro_id"] != null && Request.Form["color_id"] != null)
            {
                cond = " and p.id='" + Request.Form["pro_id"].ToString() + "' and c.id='" + Request.Form["color_id"].ToString() + "'";
            }
        }


		if (Request.Form["progroup_state"] != null)//state filter added in the pro group excel
		{
			cond1 = " and g.state like '%"+ Request.Form["progroup_state"].ToString()+"%' ";			
		}


        //get all products details and set it in a dataset ds
        //        querry = @"select distinct p.id,p.name,p.art_no,b.name brand,mrp,a.image1,a.color_id color_id,a.id attid,c.color,s.size
        //,p.category_id catid ,c1.name cat,p.construction_id, p.brand_id,a.subcategory_id,a.size_id,s1.name subcatname,s1.carton_quantity
        //,g.order_no,ISNULL(cast(st.stock as int),0)+ISNULL(cast(g.other3 as int),0) stock,g.other1,g.other2,g.other4
        //from 
        //tbl_catlog_product_attribute a 
        //inner join tbl_pro_group g on a.id=g.att_ids and g.flag='"+ special_order_progroup + @"' 
        //inner join tbl_catlog_product p on a.product_id=p.id 
        //inner join tbl_catlog_brand b ON p.brand_id = b.id
        //inner join tbl_catlog_color c on a.color_id=c.id
        //inner join tbl_catlog_size s on a.size_id=s.id
        //inner join tbl_catlog_category c1 on p.category_id=c1.id
        //inner join tbl_catlog_subcategory s1 on a.subcategory_id=s1.id
        //left join tbl_sap_stock st on a.color_sap=st.color_sapcode and a.size_sap=st.size_sapcode and a.subcat_sap=st.subcat_sapcode and p.art_no=st.art_no and st.state='" + state+@"'
        // where  p.activestatus='1' and a.activestatus='1'  "+cond+@"
        // order by art_no asc";

        querry = @"select distinct p.id,p.name,p.art_no,b.name brand,mrp,a.image1,a.color_id color_id,a.id attid,c.color,s.size
,p.category_id catid ,c1.name cat,p.construction_id, p.brand_id,a.subcategory_id,a.size_id,s1.name subcatname,s1.carton_quantity
,g.order_no";
        if (special_order_progroup.ToLower() == "event")
        {
            querry += @",ISNULL(cast(g.other3 as int),0) stock";
        }
        else
        {
            querry += @",ISNULL(sum(cast(st.stock as int)),0)+ISNULL(cast(g.other3 as int),0) stock";
        }
        querry += @",cast(g.other1 as int) other1,g.other2,g.other4,g.discount
from 
tbl_catlog_product_attribute a 
inner join tbl_pro_group g on a.id=g.att_ids and g.flag='" + special_order_progroup + @"'  "+cond1+@"
inner join tbl_catlog_product p on a.product_id=p.id 
inner join tbl_catlog_brand b ON p.brand_id = b.id
inner join tbl_catlog_color c on a.color_id=c.id
inner join tbl_catlog_size s on a.size_id=s.id
inner join tbl_catlog_category c1 on p.category_id=c1.id
inner join tbl_catlog_subcategory s1 on a.subcategory_id=s1.id
left join tbl_sap_stock_new st on a.color_sap=st.color_sapcode and a.size_sap=st.size_sapcode and a.subcat_sap=st.subcat_sapcode and p.art_no=st.art_no and st.state='" + state + @"'
 where  p.activestatus='1' and a.activestatus='1'  " + cond + @"

group by p.id,p.name,p.art_no,b.name,mrp,a.image1,a.color_id,a.id,c.color,s.size
,p.category_id ,c1.name,p.construction_id, p.brand_id,a.subcategory_id,a.size_id,s1.name,s1.carton_quantity,g.order_no,g.other1,g.other2,g.other4,g.other3,g.discount

 order by g.order_no asc";

        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            querry += " offset " + index * size + "  rows fetch next " + size + " rows only ";
        }


        //Response.Write(querry);
        //return;

        DataSet ds = cc.joinselect(querry);
            if (ds.Tables[0].Rows.Count > 0)
            {


            


            //fetch distict product id and color values to group sizes(we need to show distict pro with color > click on that all sizes should list]
            System.Data.DataTable dtt1 = new System.Data.DataTable();
                var rows = ds.Tables[0].AsEnumerable()
                .GroupBy(r => new { id =r.Field<int>("id"), color_id = r.Field<string>("color_id") })
                .Select(group => group.First())
                .OrderBy(x => x.Field<int?>("order_no")?? 0);
                if (rows.Any())
                {
                    dtt1 = rows.CopyToDataTable();
                }

                json = "{'status':true, 'products':[";
                for (int i = 0; i < dtt1.Rows.Count; i++)
                {
                    

                    json += @"{
                              'pro_id':'" + dtt1.Rows[i].ItemArray.GetValue(0).ToString() + @"'
                              ,'name':'" + dtt1.Rows[i].ItemArray.GetValue(1).ToString() + @"'
                              ,'art_no':'" + dtt1.Rows[i].ItemArray.GetValue(2).ToString() + @"'
                              ,'category_id':'" + dtt1.Rows[i]["catid"].ToString() + @"'
                              ,'category_name':'" + dtt1.Rows[i]["cat"].ToString() + @"'
                              ,'brand_id':'" + dtt1.Rows[i]["brand_id"].ToString() + @"'
                              ,'construction_id':'" + dtt1.Rows[i]["construction_id"].ToString() + @"'                              
                              ,'brand':'" + dtt1.Rows[i].ItemArray.GetValue(3).ToString() + @"'
                              ,'attributes':[";


                //fetch all sizes of this color and product
                System.Data.DataTable dtt2 = new System.Data.DataTable();
                    var rows1 = ds.Tables[0].AsEnumerable()
                    .Where(r => r["id"].ToString().Trim().ToLower() == dtt1.Rows[i].ItemArray.GetValue(0).ToString()
                && r["color_id"].ToString().Trim().ToLower() == dtt1.Rows[i]["color_id"].ToString())
                    .OrderBy(x => x.Field<int?>("order_no") ?? 0);
                if (rows1.Any())
                    {
                        dtt2 = rows1.CopyToDataTable();
                        for (int j = 0; j < dtt2.Rows.Count; j++)
                        {
                            string img = "";
                            if (dtt2.Rows[j]["image1"].ToString() != "")
                                img = "http://vkcparivar.com/uploads/catlog/product/" + Uri.EscapeUriString(dtt2.Rows[j]["image1"].ToString()) + "";

                            //get this from subcategory
                            string carton_qty = dtt2.Rows[j]["carton_quantity"].ToString();


                        //get carton qty from packing assortment
                        System.Data.DataTable dtt3 = new System.Data.DataTable();
                            var rows3 = ds4.Tables[0].AsEnumerable()
                            .Where(r => r["brand_id"].ToString().Trim().ToLower() == dtt1.Rows[i]["brand_id"].ToString()
                            && r["category_id"].ToString().Trim().ToLower() == dtt1.Rows[i]["catid"].ToString()
                            && r["construction_id"].ToString().Trim().ToLower() == dtt1.Rows[i]["construction_id"].ToString()
                            && r["subcategory_id"].ToString().Trim().ToLower() == dtt2.Rows[j]["subcategory_id"].ToString()
                            );
                            if (rows3.Any())
                            {
                                dtt3 = rows3.CopyToDataTable();
                                carton_qty = dtt3.Rows[0]["carton_quantity"].ToString();
                            }
                            dtt3.Dispose();

                                


                            json += @"{'attribute_id':'" + dtt2.Rows[j].ItemArray.GetValue(6).ToString() + @"'
                              ,'subcategory_id':'" + dtt2.Rows[j]["subcategory_id"].ToString() + @"'
                              ,'subcategory_name':'" + dtt2.Rows[j]["subcatname"].ToString() + @"'
                              ,'carton_quantity':'" + carton_qty + @"'
                              ,'mrp':'" + dtt2.Rows[j].ItemArray.GetValue(4).ToString() + @"'
                              ,'image':'" + img + @"'
                              ,'color':'" + dtt2.Rows[j].ItemArray.GetValue(8).ToString() + @"'
                              ,'size':'" + dtt2.Rows[j].ItemArray.GetValue(9).ToString() + @"'
                              ,'size_id':'" + dtt2.Rows[j]["size_id"].ToString() + @"'
                              ,'color_id':'" + dtt2.Rows[j].ItemArray.GetValue(6).ToString() + @"'
                              ,'att_id':'" + dtt2.Rows[j].ItemArray.GetValue(7).ToString() + @"'
                              ,'stock':'" + dtt2.Rows[j]["stock"].ToString() + @"'
                              ,'other1':'" + dtt2.Rows[j]["other1"].ToString() + @"'
                              ,'other2':'" + dtt2.Rows[j]["other2"].ToString() + @"'
                              ,'other4':'" + dtt2.Rows[j]["other4"].ToString() + @"'
                              ,'discount':'" + dtt2.Rows[j]["discount"].ToString() + @"'
                              },";
                        }
                        json = json.TrimEnd(',');
                    }
                    dtt2.Dispose();


                    json += @"]},";
                   
                }
                json = json.Remove(json.Length - 1);
                json += "]}";
                dtt1.Dispose();
            }
            else
            {
                json += "{'status':false,'Message' :'No Data Found'}";
            }
        ds4.Dispose();
            ds.Tables[0].Dispose();
        //}
        //else
        //{
        //    json += "{'status':false,'Message' :'No Data Found'}";
        //}
        //ds1.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}