using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class api_emp_login : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, condition, username = "", code = "", password = "", type = "";
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["designation_id"].ToString() != null)
        {            
            login();
        }
        else
        {
            json = "{ 'status': [{'status':'Failure','Message' :'Please provide all details'}]}";
        }
    }
    public void login()
    {
        
        
       json = "{'status':'Success','Message' :'Success','Roles':[";
          if (Request.Form["user_id"].ToString() == "223")
        {

            string querry = @"select * from  tbl_emp_designation where activestatus=1";
            DataSet dssn = cc.joinselect(querry);
            if (dssn.Tables[0].Rows.Count > 0)
            {
                //json = "{'status':'Success','Message' :'Success.','Roles':[";
                for (int i = 0; i < dssn.Tables[0].Rows.Count; i++)
                {

                    json += "{'Role':'" + dssn.Tables[0].Rows[i]["name"].ToString() +
                        "','ID':'" + dssn.Tables[0].Rows[i]["id"].ToString() + "' },";
                }
                json = json.TrimEnd(',');

            }



        }

        else  if (Request.Form["designation_id"].ToString() == "46")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'REGIONAL SALES MANAGER','ID':'30'}";
            json += ",{'Role':'AREA SALES MANAGER','ID':'6'}";
            json += ",{'Role':'TERRITORY SALES MANAGER','ID':'42'}";
            json += ",{'Role':'TERRITORY SALES EXECUTIVE','ID':'41'}";
            json += ",{'Role':'RETAIL SALES EXECUTIVE','ID':'45'}";

        }
        else if (Request.Form["designation_id"].ToString() == "30")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'AREA SALES MANAGER','ID':'6'}";
            json += ",{'Role':'TERRITORY SALES MANAGER','ID':'42'}";
            json += ",{'Role':'TERRITORY SALES EXECUTIVE','ID':'41'}";
            json += ",{'Role':'RETAIL SALES EXECUTIVE','ID':'45'}";

        }
        else if (Request.Form["designation_id"].ToString() == "6")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'TERRITORY SALES MANAGER','ID':'42'}";
            json += ",{'Role':'TERRITORY SALES EXECUTIVE','ID':'41'}";
            json += ",{'Role':'RETAIL SALES EXECUTIVE','ID':'45'}";

        }
        else if (Request.Form["designation_id"].ToString() == "42")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'TERRITORY SALES EXECUTIVE','ID':'41'}";
            json += ",{'Role':'RETAIL SALES EXECUTIVE','ID':'45'}";
        }
        else if (Request.Form["designation_id"].ToString() == "41")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'RETAIL SALES EXECUTIVE','ID':'45'}";
        }
        json += "]";
        if (Request.Form["user_id"] != null)
        {
            if (Request.Form["user_id"] == "222" || Request.Form["user_id"] == "223")
            {
                json += ",'states':'ANDAMAN & NICOBAR ISLAND,ANDHRA PRADESH,ARUNACHAL PRADESH,ASSAM,BIHAR,CHHATTISGARH,DELHI,GUJARAT,HARYANA,JAMMU & KASHMIR,JHARKHAND,KARNATAKA,KERALA,MADHYA PRADESH,MAHARASHTRA,MANIPUR,MEGHALAYA,NAGALAND,ODISHA,PUNJAB,RAJASTHAN,TAMILNADU,TELANGANA,TRIPURA,UTTAR PRADESH,UTTARAKHAND,WEST BENGAL'";
            }
            else
            {
                querry = "SELECT state from tbl_employee where id=" + Request.Form["user_id"];
                DataSet ds = cc.joinselect(querry);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    json += ",'states':'" + ds.Tables[0].Rows[0]["state"].ToString() + "'";
                }
                else
                {
                    json += ",'states':''";
                }
            }
        }
        else
        {
            json += ",'states':''";
        }
        json += "}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
           
    }


}