using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DocumentFormat.OpenXml.ExtendedProperties;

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

        //updates

        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            if ("10" != "") json += ",{'Role':'BUSINESS DEVELOPMENT EXECUTIVE','ID':'10'}";
            if ("6" != "") json += ",{'Role':'AREA SALES MANAGER','ID':'6'}";
            if ("24" != "") json += ",{'Role':'JUNIOR EXECUTIVE - BUSINESS DEVELOPMENT- HEALTH & HYGIENE','ID':'24'}";
            if ("" != "") json += ",{'Role':'SAFETY OFFICER','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            if ("78" != "") json += ",{'Role':'SENIOR EXECUTIVE - FINANCE','ID':'78'}";
            if ("" != "") json += ",{'Role':'EXECUTIVE - FINANCE','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "97")
        {
            json += "{'Role':'All','ID':'All'}";

            if ("" != "") json += ",{'Role':'FOOTWEAR DESIGNER','ID':''}";  // This won't be added
            if ("19" != "") json += ",{'Role':'GRAPHIC DESIGNER','ID':'19'}";
            if ("" != "") json += ",{'Role':'JUNIOR EXECUTIVE - PRODUCT DEVELOPMENT & MANAGEMENT','ID':''}";  // This won't be added
            if ("" != "") json += ",{'Role':'MANAGEMENT TRAINEE - PRODUCT DEVELOPMENT & MANAGEMENT','ID':''}";  // This won't be added
        }

        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            if ("" != "") json += ",{'Role':'SAP SUPPORT DATA MANAGEMENT','ID':''}";
            if ("" != "") json += ",{'Role':'SAP DEVELOPMENT SUPPORT','ID':''}";
            if ("" != "") json += ",{'Role':'JUNIOR EXECUTIVE - SAP','ID':''}";
            if ("" != "") json += ",{'Role':'EXECUTIVE TRAINEE - SAP','ID':''}";
            if ("28" != "") json += ",{'Role':'MANAGEMENT TRAINEE','ID':'28'}";
        }
        else if (Request.Form["designation_id"].ToString() == "86")
        {
            json += "{'Role':'All','ID':'All'}";
            if ("" != "") json += ",{'Role':'LAB IN CHARGE','ID':''}";
            if ("" != "") json += ",{'Role':'MAINTENANCE LEAD','ID':''}";
          
        }
        else if (Request.Form["designation_id"].ToString() == "98")
        {
            json += "{'Role':'All','ID':'All'}";
            if ("6" != "") json += ",{'Role':'AREA SALES MANAGER','ID':'6'}";
            if ("33" != "") json += ",{'Role':'SALES OPERATIONS SUPPORT','ID':'33'}";
            if ("32" != "") json += ",{'Role':'SALES COORDINATOR','ID':'32'}";
            if ("" != "") json += ",{'Role':'ZONAL HEAD','ID':''}";
            if ("" != "") json += ",{'Role':'MIS SUPPORT','ID':''}";
            if ("30" != "") json += ",{'Role':'REGIONAL SALES MANAGER','ID':'30'}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'BILLING & FINANCE SUPPORT','ID':'72'}";
            json += ",{'Role':'DSM (DEPOT) & STOCK ALLOCATION LEAD','ID':'40'}";
            json += ",{'Role':'BILLING & FINANCE SUPPORT LEAD','ID':'81'}";
            json += ",{'Role':'STOCK ALLOCATION LEAD','ID':'82'}";
            json += ",{'Role':'LOGISTICS SUPPORT','ID':'27'}";
            json += ",{'Role':'LEAD - MIS','ID':'83'}";
            json += ",{'Role':'SALES & PRODUCTION COORDINATOR','ID':'84'}";
            json += ",{'Role':'DSM LEAD','ID':'85'}";
            //json += ",{'Role':'PROCUREMENT PLANNING& INVENTORY CONTROL LEAD','ID':''}";
            //json += ",{'Role':'PROCUREMENT SUPPORT','ID':''}";
            json += ",{'Role':'SALES PLANNING LEAD','ID':'35'}";
            json += ",{'Role':'SALES PLANNING SUPPORT','ID':'36'}";
            //json += ",{'Role':'STOCK ALLOCATION SUPPORT','ID':''}";
            //json += ",{'Role':'MIS SUPPORT','ID':''}";
            //json += ",{'Role':'ASSISTANT MANAGER - MM','ID':''}";
            //json += ",{'Role':'MM SUPPORT','ID':''}";
            //json += ",{'Role':'EXECUTIVE TRAINEE  - MATERIALS PLANNING & MIS','ID':''}";
            //json += ",{'Role':'PROCUREMENT PLANNING& INVENTORY CONTROL SUPPORT','ID':''}";
            //json += ",{'Role':'MM LEAD','ID':''}";
        }

        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'FRONT OFFICE AND GUEST RELATION','ID':''}";
            json += ",{'Role':'ADMIN ASSISTANT','ID':'77'}";

        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'CLAIM COORDINATOR','ID':''}";

        }
        else if (Request.Form["designation_id"].ToString() == "73")
        {
            json += "{'Role':'All','ID':'All'}";
            if ("" != "") json += ",{'Role':'OPERATIONAL FINANCE LEAD','ID':''}";
            if ("" != "") json += ",{'Role':'DIVISION FINANCE LEAD','ID':''}";
            if ("78" != "") json += ",{'Role':'SENIOR EXECUTIVE - FINANCE','ID':'78'}";
            if ("" != "") json += ",{'Role':'TAXATION SUPPORT','ID':''}";
            if ("" != "") json += ",{'Role':'SALES PLANNING & OPERATIONS LEAD','ID':''}";
            if ("" != "") json += ",{'Role':'LEAD FINANCE OPERATIONS & TAX COMPLIANCE','ID':''}";
            if ("" != "") json += ",{'Role':'COST ACCOUNTANT','ID':''}";
            if ("" != "") json += ",{'Role':'EXECUTIVE - COSTING & MIS','ID':''}";
            if ("" != "") json += ",{'Role':'SENIOR EXECUTIVE - COSTING & MIS','ID':''}";
            if ("" != "") json += ",{'Role':'DEPUTY MANAGER - FINANCE','ID':''}";
        }


        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            if ("26" != "") json += ",{'Role':'LOGISTICS LEAD','ID':'26'}";
            if ("32" != "") json += ",{'Role':'SALES COORDINATOR','ID':'32'}";
        }
        else if (Request.Form["designation_id"].ToString() == "94")
        {
            json += "{'Role':'All','ID':'All'}";
            if ("" != "") json += ",{'Role':'FOOTWEAR DESIGNER','ID':''}";
            if ("19" != "") json += ",{'Role':'GRAPHIC DESIGNER','ID':'19'}";
            if ("97" != "") json += ",{'Role':'LEAD - GENTS CATEGORY','ID':'97'}";
            if ("" != "") json += ",{'Role':'COORDINATOR - GENTS CATEGORY','ID':''}";
            if ("90" != "") json += ",{'Role':'JUNIOR EXECUTIVE - PRODUCT DEVELOPMENT & MANAGEMENT','ID':'90'}";
            if ("103" != "") json += ",{'Role':'EXECUTIVE - PDM','ID':'103'}";
            if ("" != "") json += ",{'Role':'COSTING SUPPORT - PDM','ID':''}";
            if ("" != "") json += ",{'Role':'MANAGEMENT TRAINEE - PRODUCT DEVELOPMENT & MANAGEMENT','ID':''}";
            if ("" != "") json += ",{'Role':'MM LEAD','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "95")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'FOOTWEAR DESIGNER','ID':''}";
            json += ",{'Role':'GRAPHIC DESIGNER','ID':'19'}";
            json += ",{'Role':'LEAD - GENTS CATEGORY','ID':'97'}";
            //json += ",{'Role':'COORDINATOR - GENTS CATEGORY','ID':''}";
            //json += ",{'Role':'JUNIOR EXECUTIVE - PRODUCT DEVELOPMENT & MANAGEMENT','ID':''}";
            //json += ",{'Role':'EXECUTIVE - PDM','ID':''}";
            //json += ",{'Role':'COSTING SUPPORT - PDM','ID':''}";
            //json += ",{'Role':'MANAGEMENT TRAINEE - PRODUCT DEVELOPMENT & MANAGEMENT','ID':''}";
            //json += ",{'Role':'MM LEAD','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "93")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'LEAD PRODUCT COSTING - LADIES','ID':''}";
            //json += ",{'Role':'FOOTWEAR DESIGNER','ID':''}";
            json += ",{'Role':'JUNIOR EXECUTIVE - PRODUCT DEVELOPMENT & MANAGEMENT','ID':'90'}";
            //json += ",{'Role':'PATTERN DEVELOPER','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'COMPENSATION & BENEFIT LEAD','ID':''}";
            //json += ",{'Role':'PAY ROLL ASSISTANT - HR','ID':''}";
            //json += ",{'Role':'TA SUPPORT','ID':''}";
            //json += ",{'Role':'OD & TRAINING SUPPORT','ID':''}";
            //json += ",{'Role':'HR GENERALIST','ID':''}";
            //json += ",{'Role':'LEAD - IR & ER','ID':''}";
            //json += ",{'Role':'LEAD - HR OPERATIONS & SHARED SERVICES','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "87")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'QUALITY ASSURANCE SUPPORT','ID':''}";
            json += ",{'Role':'ASSISTANT MANAGER - POS','ID':'89'}";
            json += ",{'Role':'DATA ANALYST','ID':'13'}";
            json += ",{'Role':'PRODUCT OUTSOURCING SUPPORT','ID':'88'}";
            json += ",{'Role':'GRAPHIC DESIGNER','ID':'19'}";
            //json += ",{'Role':'PRODUCT OUTSOURCE SUPPORT','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "30")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'AREA SALES MANAGER','ID':'6'}";
            json += ",{'Role':'TERRITORY SALES MANAGER','ID':'42'}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'DIVISION OUTSOURCING SUPPORT','ID':''}";
        }

        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'FINANCE SUPPORT','ID':'18'}";
            //json += ",{'Role':'EXECUTIVE - FINANCE','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "6")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'TERRITORY SALES MANAGER','ID':'42'}";
            json += ",{'Role':'TERRITORY SALES EXECUTIVE','ID':'41'}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'IT SUPPORT','ID':''}";
            //json += ",{'Role':'NETWORK EXECUTIVE','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'SALES PLANNING & OPERATIONS SUPPORT','ID':''}";
            json += ",{'Role':'DATA ANALYST','ID':'13'}";
            json += ",{'Role':'SALES OFFICER','ID':'65'}";
            //json += ",{'Role':'STORE SUPERVISOR','ID':''}";
            //json += ",{'Role':'STORE IN CHARGE','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "7")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'JUNIOR EXECUTIVE - MARKETING','ID':'102'}";
            json += ",{'Role':'EXECUTIVE - MARKETING','ID':'79'}";
        }
        else if (Request.Form["designation_id"].ToString() == "92")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'COORDINATOR - PDM','ID':'96'}";
            json += ",{'Role':'DATA ANALYST','ID':'13'}";
            //json += ",{'Role':'PLANNING COORDINATOR','ID':''}";
            //json += ",{'Role':'COORDINATOR - SALES ALLOCATION','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "91")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'EXECUTIVE - PDM','ID':''}";
            //json += ",{'Role':'MANAGEMENT TRAINEE - PRODUCT DEVELOPMENT & MANAGEMENT','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'FRONT OFFICE AND GUEST RELATION','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            //json += ",{'Role':'PRODUCTION PLANNING & ANALYTICS SUPPORT','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "77")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'TERRITORY SALES MANAGER','ID':'42'}";
        }
        else if (Request.Form["designation_id"].ToString() == "")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'AREA SALES MANAGER','ID':'6'}";
            json += ",{'Role':'REGIONAL SALES MANAGER','ID':'30'}";
            //json += ",{'Role':'KEY ACCOUNTS MANAGER','ID':''}";
        }
        else if (Request.Form["designation_id"].ToString() == "42")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'TERRITORY SALES EXECUTIVE','ID':'41'}";
        }

        else if (Request.Form["designation_id"].ToString() == "99")
        {
            json += "{'Role':'All','ID':'All'}";
            json += ",{'Role':'SALES OPERATIONS SUPPORT','ID':'33'}";
            json += ",{'Role':'BRAND DESIGNER','ID':'100'}";
            json += ",{'Role':'GRAPHIC DESIGNER','ID':'19'}";
            json += ",{'Role':'ASSISTANT MANAGER - MARKETING','ID':'7'}";
            json += ",{'Role':'EXECUTIVE - MARKETING','ID':'79'}";
            //json += ",{'Role':'EXECUTIVE DESIGNER BRAND','ID':''}";
            json += ",{'Role':'APPLICATION SUPPORT','ID':'80'}";
            //json += ",{'Role':'MIS SUPPORT','ID':''}";
            //json += ",{'Role':'VIDEO & MOTION DESIGNER','ID':''}";
            json += ",{'Role':'MANAGEMENT TRAINEE','ID':'28'}";
            //json += ",{'Role':'MANAGEMENT TRAINEE - MARKETING','ID':''}";
            json += ",{'Role':'JUNIOR EXECUTIVE - MARKETING','ID':'102'}";
            //json += ",{'Role':'EBO LEAD','ID':''}";

        }


        //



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