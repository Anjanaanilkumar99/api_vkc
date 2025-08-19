using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class api_emp_view_reatilers : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, type="", state="", district="", pro_cat_flag="", addedby = "", addedtype = "", keyword = "", employee_priorty = "", employee_id="", code="", mobile="",location="",emp_retailer="";
    string json;
    int index, size;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }

        if (Request.Form["addedby"] != null && Request.Form["addedtype"] != null)
        {
            addedby = Request.Form["addedby"].ToString();
            addedtype = Request.Form["addedtype"].ToString();
        }

        if (Request.Form["employee_id"] != null)
        {
            employee_id = Request.Form["employee_id"].ToString();
        }

        if (Request.Form["employee_priorty"] != null)
        {
            employee_priorty = Request.Form["employee_priorty"].ToString();
        }

        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"].ToString();
        }

        if (Request.Form["code"] != null)
        {
            code = Request.Form["code"].ToString();
        }

        if (Request.Form["mobile"] != null)
        {
            mobile = Request.Form["mobile"].ToString();
        }

        if (Request.Form["location"] != null)
        {
            location = Request.Form["location"].ToString();
        }

        if (Request.Form["type"] != null)
        {
            type = Request.Form["type"].ToString();
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"].ToString();
        }

        if (Request.Form["emp_retailer"] != null) // to show only retailers created by this(employee_id) employye  
        {
            if (Request.Form["emp_retailer"].ToString() != "")
            {
                emp_retailer = Request.Form["emp_retailer"].ToString();
            }
        }
        //else
        //{
            if (Request.Form["district"] != null)
            {
                district = Request.Form["district"].ToString();
            }
        //}

        if (Request.Form["pro_cat_flag"] != null)//D2R or EBO checking
        {
            pro_cat_flag = Request.Form["pro_cat_flag"].ToString();
        }

        View();
    }


    public void View()
    {

        if (Request.Form["mobile_check"] != null)
        {
            querry = "";
            querry += " select id from tbl_subdealers where mobile='" + mobile + "'";
            querry += " union select id from tbl_dealers where mobile='" + mobile + "'";

            DataTable dt0 = cc.joinselect1(querry);
            if (dt0.Rows.Count > 0)
            {
                json = "{'status':false,'Message':'Mobile no already register as Dealer / Sub Dealer.'}";
                dt0.Dispose();
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
                return;
            }

        }


        if ((pro_cat_flag.ToLower() == "d2r" || pro_cat_flag.ToLower() == "ebo") && type != "retailer")
        {
            json = "{'status':false,'Message' :'No Items Exists'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }


        string search = "";

        //if (district != "")
        //{
        //    search += " and (district in ('" + district.Replace(",","','") + "') )  ";
        //}


        if (type == "" || type == "retailer")
        {
            if (employee_priorty != "")
            {
                search += " and priority_employee_id='" + employee_id + "' and employee_priorty='Yes'  ";
            }

            if(pro_cat_flag.ToLower()!="")
            {
                search += " and billing='"+ pro_cat_flag.ToLower() + "' ";
            }
            else
            {
                search += " and (billing='' or billing is null) ";
            }
        }

        if (type == "dealer")
        {            
                search += " and (code<>'C-TN-0333') ";
        }

        if (keyword != "")
        {
            search += " and (name like '%" + keyword + "%')  ";
        }

        if (code != "")
        {
            search += " and (code = '" + code + "')  ";
        }

        if (mobile != "")
        {
            search += " and (mobile like '%" + mobile + "%')  ";
        }

        if (location != "")
        {
            search += " and (location like '%" + location + "%')  ";
        }

        

        if (emp_retailer!="")
        { search += " and (employee_id ='" + employee_id + "')  "; }
        else
        {
            if (state != "")
            {
                search += " and state in ('" + state.Replace(",","','") + "')  ";
            }
        }

        if(addedby!="" && addedtype!="")
        {
            search += " and addedby ='" + addedby + "'  ";
            search += " and addedtype ='" + addedtype + "'  ";
        }

        
        querry = "";
        querry += "Select id, name, code, contact_person, mobile, landline, email, state, district, pincode, location, address,country,profile_image,order_approval ";

        if (type == "" || type == "retailer")
            querry += " ,verify_status,latitude,longitude, shop_type,shop_category,yrs_of_dealings,location_type,scheme_performance,image1,image2,billing,payment,credit_limit,gst_no     FROM     tbl_retailers r ";
        else if (type == "dealer")
            querry += " FROM     tbl_dealers r ";
        else if (type == "subdealer")
            querry += " ,verify_status,latitude,longitude,location_type,scheme_performance,image1,image2 FROM     tbl_subdealers r ";

        querry += " where (1=1) and delete_status='0' and isnull(block_status,'0')<>'1' and isapproved='1'  " + search + " ";
        querry += " order by id desc ";
        querry += " offset " + index * size + "  rows fetch next " + size + " rows only ";


        //Response.Write(querry);
        //return;

        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
            string querry1 = " Select count(id) ";

            if (type == "" || type == "retailer")
                querry1 += " FROM     tbl_retailers r ";
            else if (type == "dealer")
                querry1 += " FROM     tbl_dealers r ";
            else if (type == "subdealer")
                querry1 += " FROM     tbl_subdealers r ";

        
            querry1 += " where (1=1) and delete_status='0' and isnull(block_status,'0')<>'1' and isapproved='1'  " + search + " ";
            DataSet ds1 = cc.joinselect(querry1);

            json += "{'status':true,'Message':'success','Count':'" + ds1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() + "'";

            ds1.Dispose();

            json += ",'data':[";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
               

                json += "{'id':'" + dt.Rows[i]["id"].ToString() + "'";
                json += ",'name':'" + dt.Rows[i]["name"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'code':'" + dt.Rows[i]["code"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'contact_person':'" + dt.Rows[i]["contact_person"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'mobile':'" + dt.Rows[i]["mobile"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";                
                json += ",'checkin':''";
                json += ",'checkin_id':''";
                json += ",'last_checkin':''";
                json += ",'order_approval':'" + dt.Rows[i]["order_approval"].ToString() + "'";
                json += ",'state':'" + dt.Rows[i]["state"].ToString() + "'";
                json += ",'district':'" + dt.Rows[i]["district"].ToString() + "'";
                json += ",'pincode':'" + dt.Rows[i]["pincode"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";               
                json += ",'location':'" + dt.Rows[i]["location"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'landline':'" + dt.Rows[i]["landline"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'email':'" + dt.Rows[i]["email"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'country':'" + dt.Rows[i]["country"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";                                
                json += ",'profile_image':'" + dt.Rows[i]["profile_image"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";

                if (type == "" || type == "retailer")
                {
                    json += ",'type':'retailer'";
                    json += ",'payment_type':'" + dt.Rows[i]["payment"].ToString() + "'";
                    json += ",'credit_limit':'" + dt.Rows[i]["credit_limit"].ToString() + "'";
                    json += ",'gst_no':'" + dt.Rows[i]["gst_no"].ToString() + "'";
                    json += ",'d2r':'" + (dt.Rows[i]["billing"].ToString()=="direct" ? "yes" :"no") + "'";
                }
                else if (type == "dealer")
                    json += ",'type':'dealer'";
                else if (type == "subdealer")
                    json += ",'type':'subdealer'";

                if (type == "" || type == "retailer" || type == "subdealer")
                {
                    json += ",'latitude':'" + dt.Rows[i]["latitude"].ToString() + "'";
                    json += ",'longitude':'" + dt.Rows[i]["longitude"].ToString() + "'";
                    json += ",'verify_status':'" + dt.Rows[i]["verify_status"].ToString() + "'";
                    json += ",'location_type':'" + dt.Rows[i]["location_type"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                    json += ",'scheme_performance':'" + dt.Rows[i]["scheme_performance"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                    json += ",'image1':'" + dt.Rows[i]["image1"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                    json += ",'image2':'" + dt.Rows[i]["image2"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                }
                if (type == "" || type == "retailer")
                {
                    json += ",'shop_type':'" + dt.Rows[i]["shop_type"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                    json += ",'shop_category':'" + dt.Rows[i]["shop_category"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                    json += ",'yrs_of_dealings':'" + dt.Rows[i]["yrs_of_dealings"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                }

                json += "},";
            }
            json = json.Remove(json.Length - 1);
            json += "]}";
        }
        else
        {
            json = "{'status':false,'Message' :'No Items Exists'}";
        }
        dt.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}