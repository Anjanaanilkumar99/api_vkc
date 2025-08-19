using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class api_emp_view_claim1 : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, url, employee_id,mn,yr;
    GetBaseURL objbaseurl = new GetBaseURL();
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        url = objbaseurl.Geturl();
        if (Request.Form["employee_id"] != null)
        {
            employee_id = Request.Form["employee_id"].ToString();
            Data();
        }
    }

    public void Data()
    {
        querry = " SELECT *, CONVERT (TIME, checkoutdate - checkindate) as workhour1 ";
        querry += " FROM    tbl_emp_attendance_parivar ";
        querry += " where emp_id='" + employee_id + "' and cast(checkindate as date) = cast(getdate() as date) ";


        DataSet ds = cc.joinselect(querry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message':'success','data':[";

            int i = 0;
                        json += "{'id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "'";
                        json += ",'emp_id':'" + ds.Tables[0].Rows[i]["emp_id"].ToString() + "'";
            if (ds.Tables[0].Rows[i]["checkindate"].ToString() != "") { 
            json += ",'checkindate':'" + Convert.ToDateTime(ds.Tables[0].Rows[i]["checkindate"].ToString()).ToString("yyyy-MM-dd HH:mm:ss") + "'";
            }
            else
            {
                json += ",'checkindate':'" + ds.Tables[0].Rows[i]["checkindate"].ToString() + "'";
            }
            //json += ",'checkindate':'" + ds.Tables[0].Rows[i]["checkindate"].ToString() + "'";
            json += ",'checkin_lat':'" + ds.Tables[0].Rows[i]["checkin_lat"].ToString() + "'";
                        json += ",'checkin_long':'" + ds.Tables[0].Rows[i]["checkin_long"].ToString() + "'";
                        json += ",'checkin_loc':'" + ds.Tables[0].Rows[i]["checkin_loc"].ToString() + "'";

            if (ds.Tables[0].Rows[i]["checkoutdate"].ToString()!="")
            {
                //json += ",'checkoutdate':'" + ds.Tables[0].Rows[i]["checkoutdate"].ToString() + "'";
                json += ",'checkoutdate':'" + Convert.ToDateTime(ds.Tables[0].Rows[i]["checkoutdate"].ToString()).ToString("yyyy-MM-dd HH:mm:ss") + "'";
            }

            else
                json += ",'checkoutdate':'" + ds.Tables[0].Rows[i]["checkoutdate"].ToString() + "'";

                        json += ",'checkout_lat':'" + ds.Tables[0].Rows[i]["checkout_lat"].ToString() + "'";
                        json += ",'checkout_long':'" + ds.Tables[0].Rows[i]["checkout_long"].ToString() + "'";
                        json += ",'checkout_loc':'" + ds.Tables[0].Rows[i]["checkout_loc"].ToString() + "'";
                        json += ",'workhour':'" + ds.Tables[0].Rows[i]["workhour1"].ToString() + "'";
                        if (ds.Tables[0].Rows[i]["photo"].ToString() != "")
                            json += ",'photo':'" + url + "/uploads/emp_attend_photo/" + ds.Tables[0].Rows[i]["photo"].ToString() + "'";
                        else
                            json += ",'photo':''";
                        json += ",'remark':'" + ds.Tables[0].Rows[i]["remark"].ToString() + "'";
                        json += "},";

                       
            json = json.Remove(json.Length - 1);

            string count = "0";
            querry = " select count(id) from tbl_emp_retailer_checkin_parivar where employee_id='" + employee_id + "' and checkout is null ";
            DataTable dt1 = cc.joinselect1(querry);
            if (dt1.Rows.Count > 0)
            {
                count = dt1.Rows[0].ItemArray.GetValue(0).ToString();
            }
            dt1.Dispose();

            json += "],'checkout_pending' : '"+count+"'}";
        }
        else
        {
            string count = "0";
            querry = " select count(id) from tbl_emp_retailer_checkin_parivar where employee_id='" + employee_id + "' and checkout is null ";
            DataTable dt1 = cc.joinselect1(querry);
            if (dt1.Rows.Count > 0)
            {
                count = dt1.Rows[0].ItemArray.GetValue(0).ToString();
            }
            dt1.Dispose();
            json = "{'status':false,'Message' :'No data found !','checkout_pending' : '" + count + "'}";
        }
        ds.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}