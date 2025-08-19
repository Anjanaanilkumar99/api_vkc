using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;

public partial class api_transfer_ecoupons_request_subdealer : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, name, invodate, invono, qty, code, type, scheme, ucode, utype, date, brand = "", brand_new = "", state="", country="", photo="", addedvia="";
    int dealer_point_qty = 1; double points = 0.00; double mypoint = 0.00; double topoint = 0.00; double totpoint = 0.00;

    string json;
    DataSet dsso;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["brand_new"] != null)
        {
            brand_new = Request.Form["brand_new"].ToString();
        }

        if (Request.Form["code"] != null && Request.Form["name"] != null && Request.Form["type"] != null && Request.Form["scheme"] != null && Request.Form["invodate"] != null && Request.Form["invono"] != null && Request.Form["qty"] != null && Request.Form["ucode"] != null && Request.Form["utype"] != null)
        {

            code = Request.Form["code"].ToString();
            name = Request.Form["name"].ToString();
            type = Request.Form["type"].ToString();

            invodate = Request.Form["invodate"].ToString();
            invono = Request.Form["invono"].ToString();
            qty = Request.Form["qty"].ToString();
            scheme = Request.Form["scheme"].ToString();
            ucode = Request.Form["ucode"].ToString();
            utype = Request.Form["utype"].ToString();
            if (Request.Form["brand"] != null)
                brand = Request.Form["brand"].ToString();

            state = Request.Form["state"].ToString();
            country = Request.Form["country"].ToString();

            date = DateTime.Now.ToString();

            if (Request.Form["photo"] != null)//in app this field not coming..it will come in web
                photo = Request.Form["photo"].ToString();

            if (Request.Form["addedvia"] != null)//mobile or web
                addedvia = Request.Form["addedvia"].ToString();
            else
                addedvia = "mobile";


            querry = "SELECT id from tbl_scheme where id='" + safesql.SafeSqlLiterall(scheme, 2) + "' and date_to >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and new_incentive_scheme=1 ";
            querry += " and states like '%" + safesql.SafeSqlLiterall(state.TrimEnd(' ').TrimStart(' '), 2) + "%'";
            dsso = cc.joinselect(querry);
            if (dsso.Tables[0].Rows.Count == 0)
            {
                json = "{'status':false,'Message' :'Scheme selection error. Please reselect the scheme.!'}";
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
                return;
            }


            transfer();
        }
    }
    public void transfer()
    {
        string offer = "";
        int dealer_point_qty = 1, cou = 0;
        double point = 0.00;
        string[] states = { };




        
        string fname = "";
        HttpFileCollection MyFileCollection = Request.Files;
        if (MyFileCollection.Count > 0)
        {
            for (int i = 0; i < MyFileCollection.Count; i++)
            {
                
                fname = MyFileCollection[i].FileName;//mjk.jpg
                string fext = Path.GetExtension(fname);//.jpg
                //string ImageName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();

                if (fext.ToLower() == ".jpg" || fext.ToLower() == ".png" || fext.ToLower() == ".gif" || fext.ToLower() == ".bmp" || fext.ToLower() == ".jpeg")
                {
                    string fpath = "../uploads/subdealer_request/";
                    if (!Directory.Exists(Server.MapPath(fpath)))
                        System.IO.Directory.CreateDirectory(Server.MapPath("../uploads/subdealer_request/"));

                    //fname = "" + ImageName + "_" + fname + "";
                    //if (File.Exists(Server.MapPath(fpath + fname)))
                    //    fname = fname.Replace(fext, "") + "_1" + fext;

                    //if (i == 0)
                    //    image1 = fname;
                    //else if (i == 1)
                    //    image2 = fname;
                    //else
                    //    image3 = fname;

                    MyFileCollection[i].SaveAs(Server.MapPath(fpath + fname));
                    photo += fname + ",";
                }
            }
        }

        photo = photo.TrimEnd(',');



        string select = "";
        if (safesql.SafeSqlLiterall(type, 2) == "subdealer")
        {
            select = "subdealer_point";
        }
        else if (safesql.SafeSqlLiterall(type, 2) == "retailer")
        {
            select = "retailer_point";
        }

        querry = "SELECT " + safesql.SafeSqlLiterall(select, 2) + " from tbl_scheme where id='" + safesql.SafeSqlLiterall(scheme, 2) + "'";
        DataSet dss1 = cc.joinselect(querry);
        if (dss1.Tables[0].Rows.Count > 0)
        {
            dealer_point_qty = Convert.ToInt32(dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());//12
            querry = "SELECT id,article_no,dealer_point,date_frm,date_to,brand,category from tbl_scheme_offer where scheme_id='" + safesql.SafeSqlLiterall(scheme, 2) + "' and brand='" + brand + "'  and delete_status='0'";
            dsso = cc.joinselect(querry);
        }
        else
        {
            cou = 1;
            json = "{'status':false,'Message' :'Please enter dealer coupon management in scheme!'}";
        }
        dss1.Dispose();


        offer = "1 coupon:" + dealer_point_qty + "Pairs";
        if (cou == 0)
        {


            if (Request.Form["brand"] == null)
            {


                point = Convert.ToDouble(safesql.SafeSqlLiterall(qty, 2)) / Convert.ToDouble(dealer_point_qty);
                point = Math.Round(Convert.ToDouble(point), 2);

            }
            else
            {

                if (dsso.Tables[0].Rows.Count > 0)
                {



                    if (brand.Replace(" ", "").ToLower() == dsso.Tables[0].Rows[0].ItemArray.GetValue(5).ToString().Replace(" ", "").ToLower())
                    {


                        DateTime startdate = Convert.ToDateTime(dsso.Tables[0].Rows[0].ItemArray.GetValue(3).ToString());
                        DateTime enddate = Convert.ToDateTime(dsso.Tables[0].Rows[0].ItemArray.GetValue(4).ToString());
                        DateTime invoicedate = Convert.ToDateTime(invodate);


                        if (invoicedate >= startdate && invoicedate <= enddate)
                        {
                            offer = "1 coupon:" + dsso.Tables[0].Rows[0].ItemArray.GetValue(2).ToString() + "Pairs ~ from " + Convert.ToDateTime(dsso.Tables[0].Rows[0].ItemArray.GetValue(3)).ToString("dd/MMM/yyyy") + " to " + Convert.ToDateTime(dsso.Tables[0].Rows[0].ItemArray.GetValue(4)).ToString("dd/MMM/yyyy") + "";
                            int dealer_point_qty1 = Convert.ToInt32(dsso.Tables[0].Rows[0].ItemArray.GetValue(2).ToString());
                            point = Convert.ToDouble(qty) / Convert.ToDouble(dealer_point_qty1);
                            point = Math.Round(Convert.ToDouble(point), 2);


                        }
                        else
                        {

                            point = Convert.ToDouble(qty) / Convert.ToDouble(dealer_point_qty);
                            point = Math.Round(Convert.ToDouble(point), 2);

                        }

                    }
                    else
                    {

                        point = Convert.ToDouble(qty) / Convert.ToDouble(dealer_point_qty);
                        point = Math.Round(Convert.ToDouble(point), 2);

                    }

                }
                else
                {

                    point = Convert.ToDouble(qty) / Convert.ToDouble(dealer_point_qty);
                    point = Math.Round(Convert.ToDouble(point), 2);

                    //Response.Write("<br/>5: " + point);
                }
            }





            //if (Convert.ToDouble(point) <= Convert.ToDouble(point2))
            //{
            //querry = " SELECT id FROM tbl_subdealer_sales_request  WHERE scheme='"+scheme+"' and inv_no='" + safesql.SafeSqlLiterall(invono, 2) + "' AND addedby='" + safesql.SafeSqlLiterall(ucode, 2) + "' AND addedtype='" + safesql.SafeSqlLiterall(utype, 2) + "' and  approved_status<>'rejected'";

            querry = " SELECT id FROM tbl_subdealer_sales_request  WHERE scheme='" + scheme + "' and inv_no='" + safesql.SafeSqlLiterall(invono, 2) + "' AND code='" + safesql.SafeSqlLiterall(code, 2) + "'  and  approved_status<>'rejected'";
            DataSet ds1 = cc.joinselect(querry);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                json = "{'status':false,'Message' :'Invoice number already exist!'}";
            }
            else
            {
                querry = " INSERT INTO tbl_subdealer_sales_request (name, code, company, transport, inv_date, inv_no, sales, [case], pair, state, status_code, addedby, addedon, addedtype, modifiedby, modifiedon, modifiedtype, scheme, point,coupon_received_type,brand,addedvia,brand_new,offer,approved_status,country,photo)";
                querry += " VALUES('" + safesql.SafeSqlLiterall(name, 2) + "','" + safesql.SafeSqlLiterall(code, 2) + "' ,'', ''";
                querry += " ,'" + safesql.SafeSqlLiterall(invodate, 2) + "','" + safesql.SafeSqlLiterall(invono, 2) + "','" + safesql.SafeSqlLiterall(qty, 2) + "'";
                querry += " ,'','','" + state + "',''";
                querry += " ,'" + safesql.SafeSqlLiterall(ucode, 2) + "','" + date + "','" + safesql.SafeSqlLiterall(utype, 2) + "'";
                querry += " ,'" + safesql.SafeSqlLiterall(ucode, 2) + "','" + date + "','" + safesql.SafeSqlLiterall(utype, 2) + "'";
                querry += " ,'" + safesql.SafeSqlLiterall(scheme, 2) + "','" + point + "','" + safesql.SafeSqlLiterall(type, 2) + "','" + brand + "','" + addedvia + "','" + brand_new + "','" + offer + "','Pending','" + country + "','" + photo + "'";
                querry += " )";
                int c = cc.Insert(querry);
                if (c > 0)
                {

                    json = "{'status':true,'Message' :'Details has been added successfully!','Point' :'" + point + "'}";
                }
                else
                {
                    json = "{'status':false,'Message' :'Error in adding !'}";
                }
            }
            //}
            //else
            //{
            //    json = "{'status':false,'Message' :'You dont have sufficient e-coupon balance in " + brand + " for transfering! Balance: " + point2 + "'}";
            //}

        }

        else
            json = "{'status':false,'Message' :'Something went wrong, Try again later !'}";



        json = json.Replace("'", "\"");


        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }


}