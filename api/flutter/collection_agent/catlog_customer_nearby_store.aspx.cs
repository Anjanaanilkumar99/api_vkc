using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_catlog_customer_nearby_store : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    GetBaseURL objbaseurl = new GetBaseURL();
    Getserverdate serverdate = new Getserverdate();
    string querry, state,district, user_id, lattitude, longitude,size,index,type,kilometer, pro_cat_flag = "";
    string json, url;
    protected void Page_Load(object sender, EventArgs e)
    {
        url = objbaseurl.Geturl();
        if (Request.Form["state"] != null && Request.Form["user_id"] != null && Request.Form["district"] != null && Request.Form["size"] != null && Request.Form["index"] != null && Request.Form["type"] != null)
        {
            state = Request.Form["state"].ToString();
            user_id = Request.Form["user_id"].ToString();
            size = Request.Form["size"].ToString();
            index = Request.Form["index"].ToString();
            type = Request.Form["type"].ToString();


            if (Request.Form["kilometer"] != null)
                kilometer = Request.Form["kilometer"].ToString();
            if (Request.Form["latitude"] != null)
                lattitude = Request.Form["latitude"].ToString();
            if (Request.Form["longitude"] != null)
                longitude = Request.Form["longitude"].ToString();

            if (Request.Form["pro_cat_flag"] != null) //D2R or EBO Checking
            {
                pro_cat_flag = Request.Form["pro_cat_flag"].ToString();
            }

            Data();
        }
    }

    public void Data()
    {
        string d2r_cond = "";
        if (pro_cat_flag != "")//D2R or EBO checking
        {
            d2r_cond = " and isnull(r.billing,'')='"+ pro_cat_flag + "' ";
        }

        string zerofootprint_banner = "";


        if (type.ToLower() == "kilometer")
        {
            if (!String.IsNullOrEmpty(lattitude) && !String.IsNullOrEmpty(longitude))
            {
                if (String.IsNullOrEmpty(kilometer))
                    kilometer = "5";
                querry = "";
                querry = @"select sc.id schmid,r.id,r.name,'retailer' as type,r.mobile,r.state,r.district,r.location,r.address,r.pincode,r.latitude,r.longitude,sc.discount, 
                            isnull(r.image2,'')rimage,(case when nullif(r.latitude,'') is null then 1 else 0 end)lat, 
                            isnull(convert(decimal(18,2),(ACOS(SIN(PI()*(convert(float,'" + lattitude + "'))/180.0)*SIN(PI()*(convert(float,nullif(r.latitude,'')))/180.0)+COS(PI()*(convert(float,'" + lattitude + "'))/180.0)*COS(PI()*(convert(float,nullif(r.latitude,'')))/180.0)*COS(PI()*(convert(float,nullif(r.longitude,'')))/180.0-PI()*(convert(float,'" + longitude + @"'))/180.0))*6371)),'0')distance
                            ,r.homedelivery_status from tbl_retailers r 
                            left join tbl_retailer_scheme2025 sc on r.id=sc.retailer_id
                            where r.isapproved=1 and r.delete_status<>1 " + d2r_cond+@" 
                            and isnull(r.latitude,'')!='' and isnull(r.longitude,'')!='' 
                            and ACOS(SIN(PI()*(convert(float,'" + lattitude + "'))/180.0)*SIN(PI()*(convert(float,r.latitude))/180.0)+COS(PI()*(convert(float,'" + lattitude + "'))/180.0)*COS(PI()*(convert(float,r.latitude))/180.0)*COS(PI()*(convert(float,r.longitude))/180.0-PI()*(convert(float,'" + longitude + "'))/180.0))*6371<convert(float,'" + kilometer+"')";
                querry += " order by  lat asc, distance asc  offset {0} rows fetch next " + size + " rows only";
                querry = string.Format(querry, index);

                DataTable dt8 = cc.joinselect1(querry);

                if (dt8.Rows.Count > 0)
                {
                    json += "{'stores':[";
                    for (int i = 0; i < dt8.Rows.Count; i++)
                    {
                        if(dt8.Rows[i]["schmid"].ToString()!="")
                        {
                            zerofootprint_banner = "yes";
                        }
                        json += "{'id':'" + dt8.Rows[i]["id"].ToString() + "'";
                        json += ",'zerofootprint_banner':'" + zerofootprint_banner + "'";
                        json += ",'name':'" + dt8.Rows[i]["name"].ToString() + "'";
                        json += ",'mobile':'" + dt8.Rows[i]["mobile"].ToString() + "'";
                        json += ",'type':'" + dt8.Rows[i]["type"].ToString() + "'";
                        json += ",'state':'" + dt8.Rows[i]["state"].ToString() + "'";
                        json += ",'district':'" + dt8.Rows[i]["district"].ToString() + "'";
                        json += ",'location':'" + dt8.Rows[i]["location"].ToString() + "'";
                        json += ",'address':'" + dt8.Rows[i]["address"].ToString() + "'";
                        json += ",'pincode':'" + dt8.Rows[i]["pincode"].ToString() + "'";
                        json += ",'latitude':'" + dt8.Rows[i]["latitude"].ToString() + "'";
                        json += ",'longitude':'" + dt8.Rows[i]["longitude"].ToString() + "'";
                        json += ",'distance':'" + dt8.Rows[i]["distance"].ToString() + "'";
                        json += ",'homedelivery_status':'" + dt8.Rows[i]["homedelivery_status"].ToString() + "'";
                        json += ",'discount_percentage':'" + dt8.Rows[i]["discount"].ToString() + "'";

                        json += ",'rimage':'" + (string.IsNullOrEmpty(dt8.Rows[i]["rimage"].ToString())?"": (url + "/uploads/profile/retailer/" + dt8.Rows[i]["rimage"].ToString() ))+ "'";
                        json += "},";
                    }
                    json = json.Remove(json.Length - 1);

                    json += "]}";
                }
                else
                {
                    json = "{'status':false,'Message' :'No Items Exists'}";
                }

                dt8.Dispose();
            }
           
            
            else
            {
                json = "{'status':false,'Message' :'No Items Exists'}";
            }

        }
        else
        {
            querry = "";
            querry = @"select sc.id schmid,sc.discount,r.id,r.name,r.mobile,r.state,r.district,r.location,r.address,r.pincode,r.latitude,r.longitude,isnull(r.image1,'')rimage,(case when nullif(r.latitude,'') is null then 1 else 0 end)lat,isnull(convert(decimal(18,2),(ACOS(SIN(PI()*(convert(float,nullif('" + lattitude + @"','')))/180.0)*SIN(PI()*(convert(float,nullif(r.latitude,'')))/180.0)+COS(PI()*(convert(float,nullif('" + lattitude + @"','')))/180.0)*COS(PI()*(convert(float,nullif(r.latitude,'')))/180.0)*COS(PI()*(convert(float,nullif(r.longitude,'')))/180.0-PI()*(convert(float,nullif('" + longitude + @"','')))/180.0))*6371)),'0')distance,r.homedelivery_status 
                       from tbl_retailers r  
left join tbl_retailer_scheme2025 sc on r.id=sc.retailer_id
                        inner join tbl_catalog_customer c on c.state = r.state and c.id ='" + user_id + @"' 
                        where r.isapproved=1 and r.delete_status<>1 "+ d2r_cond+@" 
                        and isnull(r.latitude,'')!='' and isnull(r.longitude,'')!='' ";
            //querry = @"select r.id,r.name,r.mobile,r.state,r.district,r.location,r.address,r.pincode,r.latitude,r.longitude,isnull(r.image1,'')rimage,(case when nullif(r.latitude,'') is null then 1 else 0 end)lat,isnull(convert(decimal(18,2),(ACOS(SIN(PI()*(convert(float,nullif('" + lattitude + "','')))/180.0)*SIN(PI()*(convert(float,nullif(r.latitude,'')))/180.0)+COS(PI()*(convert(float,nullif('" + lattitude + "','')))/180.0)*COS(PI()*(convert(float,nullif(r.latitude,'')))/180.0)*COS(PI()*(convert(float,nullif(r.longitude,'')))/180.0-PI()*(convert(float,nullif('" + longitude + "','')))/180.0))*6371)),'0')distance,r.homedelivery_status from tbl_retailers r  inner join tbl_catalog_customer c on c.state = r.state and  c.district=r.district and c.id ='" + user_id + "' where r.isapproved=1 and r.delete_status<>1 and isnull(r.latitude,'')!='' and isnull(r.longitude,'')!='' ";
            querry += " order by lat asc, distance asc offset {0} rows fetch next " + size + " rows only";
            querry = string.Format(querry, index);
            DataTable dt7 = cc.joinselect1(querry);
            
            if (dt7.Rows.Count > 0)
            {
                json += "{'stores':[";
                for (int i = 0; i < dt7.Rows.Count; i++)
                {
                    if (dt7.Rows[i]["schmid"].ToString() != "")
                    {
                        zerofootprint_banner = "yes";
                    }
                    json += "{'id':'" + dt7.Rows[i]["id"].ToString() + "'";
                    json += ",'zerofootprint_banner':'" + zerofootprint_banner + "'";
                    json += ",'name':'" + dt7.Rows[i]["name"].ToString() + "'";
                    json += ",'mobile':'" + dt7.Rows[i]["mobile"].ToString() + "'";
                    json += ",'state':'" + dt7.Rows[i]["state"].ToString() + "'";
                    json += ",'district':'" + dt7.Rows[i]["district"].ToString() + "'";
                    json += ",'location':'" + dt7.Rows[i]["location"].ToString() + "'";
                    json += ",'address':'" + dt7.Rows[i]["address"].ToString() + "'";
                    json += ",'pincode':'" + dt7.Rows[i]["pincode"].ToString() + "'";
                    json += ",'latitude':'" + dt7.Rows[i]["latitude"].ToString() + "'";
                    json += ",'longitude':'" + dt7.Rows[i]["longitude"].ToString() + "'";
                    json += ",'distance':'" + dt7.Rows[i]["distance"].ToString() + "'";
                    json += ",'homedelivery_status':'" + dt7.Rows[i]["homedelivery_status"].ToString() + "'";
                    json += ",'discount_percentage':'" + dt7.Rows[i]["discount"].ToString() + "'";

                   // json += ",'rimage':'" + (string.IsNullOrEmpty(dt7.Rows[i]["rimage"].ToString()) ? (url + "/uploads/profile/retailer/store-512.png" ) : (url + "/uploads/profile/retailer/store-512.png" )) + "'";

                    json += ",'rimage':'" + (string.IsNullOrEmpty(dt7.Rows[i]["rimage"].ToString()) ? "" : (url + "/uploads/profile/retailer/" + dt7.Rows[i]["rimage"].ToString())) + "'";
                    json += "},";
                }
                json = json.Remove(json.Length - 1);
                json += "]}";
            }
            else
            {
                json = "{'status':false,'Message' :'No Items Exists'}";
            }
            dt7.Dispose();
        }
    


    //json += "}]}";

        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    
    }
}