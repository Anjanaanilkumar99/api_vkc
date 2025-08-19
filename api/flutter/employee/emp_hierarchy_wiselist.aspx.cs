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
    string querry, url, employee_id,date1,id, d1, d2;
    GetBaseURL objbaseurl = new GetBaseURL();
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        //to get all employees under me
        if (Request.Form["user_id"] != null && Request.Form["user_desig_id"] != null && Request.Form["heirarchy_id"] != null)
        {
            id = Request.Form["user_id"].ToString();
            //d1 = Request.Form["frmdate"].ToString();
            //d2 =Convert.ToDateTime(Request.Form["todate"].ToString()).AddDays(1).ToString();
           emp();
        } 
    }

    public void emp()
    {
        //Response.Write("hgfhf");
        //return;
        //DateTime d1 = new DateTime(Convert.ToInt32(yr), Convert.ToInt32(mn), 1);
        //string date = " between cast('" + d1.Month + "-" + d1.Day + "-" + d1.Year + "' as date) and cast('" + d1.AddMonths(1).Month + "-" + d1.Day + "-" + d1.AddMonths(1).Year + "' as date) ";

        //string date = " between cast('" + d1 +"' as date) and cast('" + d2 + "' as date) ";
        string cond = "";

        if (Request.Form["heirarchy_id"].ToString() != "All")
        {

            cond = "and designation_id =" + Request.Form["heirarchy_id"].ToString() + "";
           
            if (Request.Form["user_desig_id"].ToString() == "41")
                cond += " and reportingperson_id=" + id + " ";
        }
        else
        {
            if (Request.Form["user_desig_id"].ToString() == "46")
            {
                cond = "and designation_id in(6,30,41,42,45)";
            }
            else if (Request.Form["user_desig_id"].ToString() == "30")
            {
                cond = "and designation_id in(6,41,42,45)";
            }
            else if (Request.Form["user_desig_id"].ToString() == "6")
            {
                cond = "and designation_id in(41,42,45)";
            }
            else if (Request.Form["user_desig_id"].ToString() == "42")
            {
                cond = "and designation_id in(41,45)";
            }
            else if (Request.Form["user_desig_id"].ToString() == "41")
            {
                cond = "and designation_id in(45) ";
            }
        }

        //string st = Request.Form["state"].ToString();
        //string st1 = Request.Form["state"].ToString();
        //for (int i=0;i<5;i++)
        //{
        //    st = st.Replace(",","' or state='");
        //    st1 = st1.Replace(",", "' or e.state='");
        //}

        querry = @"SELECT e.id,e.name,code,mobile,state,district,profile_image,d.name desig FROM tbl_employee e 
left join  tbl_emp_designation d on e.designation_id=d.id 
                        where e.activestatus='1' and block_status='0'  " + cond + @"
                        ORDER BY e.name ASC ";



        //Response.Write(querry);
        //return;

        DataSet ds = cc.joinselect(querry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true, 'emp':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string img = "";
              
                json += @"{'id':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString() + @"'
                    ,'name':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").TrimEnd() + @"'
,'code':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString() + @"'
,'mobile':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString() + @"'
,'state':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString() + @"'
,'district':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(5).ToString() + @"'
,'photo':'" + img + @"'
,'designation':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(7).ToString() + @"'


                    },";
            }
            json = json.Remove(json.Length - 1);
            json += "]}";
        }
        else
        {
            json += "{'status':false,'Message' :'No Employees Found'}";
        }
        ds.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}