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
        if (Request.Form["password"].ToString() != null && Request.Form["username"].ToString() != null)
        {
            username = Request.Form["username"].ToString();
            password = Request.Form["password"].ToString();
            login(username, password);
        }
        else
        {
            json = "{ 'status': [{'status':'Failure','Message' :'Please provide all details','otp':''}]}";
        }
    }
    public void login(string username, string password)
    {

        //checking claim aapprove admin login or not
        if ((username == "claimadmin1" && password == "VKC123") || (username == "claimadmin2" && password == "VKC321") || (username == "claimadmin3" && password == "VKC231") || (username == "claimadmin4" && password == "VKC123") || (username == "claimadmin5" && password == "VKC123"))
        {
            json = "{ 'status': [{'status':'Success','Message' :'Logged In Successfully.','code':''";
            json += ",'type':'claimadmin'";
            json += ",'id':'" + username + "'";
            json += ",'otp':'',";
            json += "'name':'" + username + "'";
            json += ",'password':'" + password + "'";
            json += ",'mobile':''";
            json += ",'email':''";
            json += ",'state':''";
            json += ",'district':''";
            json += ",'department_id':''";
            json += ",'department':''";
            json += ",'designation_id':''";
            json += ",'designation':''";
            json += ",'reportingperson_id':''";
            json += ",'reportingperson':''";
            json += ",'office_id':''";
            json += ",'office':''";
            json += ",'activestatus':''";
            json += ",'country':'INDIA'";
            json += ",'iam_a_reporting_person':'no'";
            json += ",'emp_type':''";
            json += "}]}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }


        






        string condition2 = "";

        querry = "SELECT id, name, code, password, mobile, email, state, district  ";
        querry += " ,department_id,isnull((select name from tbl_emp_department where id=tbl_employee.department_id),'')department  ";
        querry += " ,designation_id,isnull((select name from tbl_emp_designation where id=tbl_employee.designation_id),'')designation  ";
        querry += " ,reportingperson_id,isnull((select name from tbl_employee where id=tbl_employee.reportingperson_id),'')reportingperson  ";
        querry += " ,office_id,isnull((select name from tbl_emp_office where id=tbl_employee.office_id),'')office  ";
        querry += " ,addedon, activestatus,type,role_id,dealer_id,dealer_type,block_status,emp_type from tbl_employee";
        try
        {
            int length = username.Length;
            if (length >= 10 && length <= 12)
            {
                condition2 = " or mobile like '%" + safesql.SafeSqlLiterall(username, 2) + "%'";
            }
        }
        catch (Exception r)
        {
        }

        string condition = " and activestatus='1' and (code='" + safesql.SafeSqlLiterall(username.ToLower(), 2) + "' " + condition2 + " ) ";



        DataSet ds = cc.select(querry, condition);
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0].ItemArray.GetValue(3).ToString().ToLower() == safesql.SafeSqlLiterall(password.ToLower(), 2))
            {

                if (ds.Tables[0].Rows[0]["block_status"].ToString().ToLower() == "1")
                {
                    json = "{ 'status': [{'status':'Failure','Message' :'Your account is blocked. Contact Administrator','otp':'1'}]}";
                    ds.Dispose();
                    json = json.Replace("'", "\"");
                    Response.ContentType = "application/json";
                    Response.Write(json);
                    Response.End();
                    return;
                }



                json = "{ 'status': [{'status':'Success','Message' :'Logged In Successfully.','code':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0]["code"].ToString().ToUpper(), 2) + "'";
                json += ",'type':'" + ds.Tables[0].Rows[0]["type"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";//employee,dealer_employee,subdealer_employee
                json += ",'id':'" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0]["id"].ToString(), 2).Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'otp':'1',";
                json += "'name':'" + ds.Tables[0].Rows[0]["name"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'password':'" + ds.Tables[0].Rows[0]["password"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'mobile':'" + ds.Tables[0].Rows[0]["mobile"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'email':'" + ds.Tables[0].Rows[0]["email"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                string[] Str_state = ds.Tables[0].Rows[0]["state"].ToString().Split(',');
                json += ",'state':'" + Str_state[0].Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                string[] Str_district = ds.Tables[0].Rows[0]["district"].ToString().Split(',');
                json += ",'district':'" + Str_district[0].Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'department_id':'" + ds.Tables[0].Rows[0]["department_id"].ToString() + "'";
                json += ",'department':'" + ds.Tables[0].Rows[0]["department"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'designation_id':'" + ds.Tables[0].Rows[0]["designation_id"].ToString() + "'";
                json += ",'designation':'" + ds.Tables[0].Rows[0]["designation"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'reportingperson_id':'" + ds.Tables[0].Rows[0]["reportingperson_id"].ToString() + "'";
                json += ",'reportingperson':'" + ds.Tables[0].Rows[0]["reportingperson"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'office_id':'" + ds.Tables[0].Rows[0]["office_id"].ToString() + "'";
                json += ",'office':'" + ds.Tables[0].Rows[0]["office"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'activestatus':'" + ds.Tables[0].Rows[0]["activestatus"].ToString() + "'";
                json += ",'country':'INDIA'";
                json += ",'Role':'" + ds.Tables[0].Rows[0]["role_id"].ToString().Replace("'", "`").Replace("\"", "").Replace("<br/>", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";

                json += ",'emp_dealer_type':'" + ds.Tables[0].Rows[0]["dealer_type"].ToString() + "'";
                json += ",'emp_dealer_id':'" + ds.Tables[0].Rows[0]["dealer_id"].ToString() + "'";
                json += ",'emp_type':'" + ds.Tables[0].Rows[0]["emp_type"].ToString() + "'";

                //if(ds.Tables[0].Rows[0]["role_id"].ToString()=="3")
                //{
                //    json += ",'Role':'ZSM'";
                //}
                //else if (ds.Tables[0].Rows[0]["role_id"].ToString() == "4")
                //{
                //    json += ",'Role':'ASM'";
                //}
                //else if (ds.Tables[0].Rows[0]["role_id"].ToString() == "9")
                //{
                //    json += ",'Role':'TSM'";
                //}
                //else if (ds.Tables[0].Rows[0]["role_id"].ToString() == "10")
                //{
                //    json += ",'Role':'TSE'";
                //}
                //else
                //{
                //    json += ",'Role':''";
                //}

                querry = " select id from tbl_employee where activestatus='1' and block_status='0' and reportingperson_id=" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0]["id"].ToString(), 2);
                DataSet ds1 = cc.joinselect(querry);
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    json += ",'iam_a_reporting_person':'yes'";// used to enable my team button in app
                }
                else
                {
                    if (ds.Tables[0].Rows[0]["designation_id"].ToString() == "6" || ds.Tables[0].Rows[0]["designation_id"].ToString() == "30" || ds.Tables[0].Rows[0]["designation_id"].ToString() == "42" || ds.Tables[0].Rows[0]["designation_id"].ToString() == "46")// enable my team button in app fro zsm,rsm,asm,tsm
                    {
                        json += ",'iam_a_reporting_person':'yes'";
                    }
                    else
                    {
                        json += ",'iam_a_reporting_person':'no'";
                    }                        
                }
                ds1.Dispose();


                querry = " select id from tbl_employee where activestatus='1' and block_status='0' and claimhead_id=" + safesql.SafeSqlLiterall(ds.Tables[0].Rows[0]["id"].ToString(), 2);
                DataSet ds11 = cc.joinselect(querry);
                if (ds11.Tables[0].Rows.Count > 0)
                {
                    json += ",'claim_head':'yes'";
                }
                else
                { json += ",'claim_head':'no'"; }
                ds11.Dispose();


                //event registration menu open only for this employees
                json += @",'event_reg_menu':[
                            {'code':'VKC01015'},
                            {'code':'VKC01016'}
                           ]";




                json += "}]}";

            }
            else
            {
                json = "{ 'status': [{'status':'Failure','Message' :'Incorrect Password','otp':'1'}]}";
            }

        }
        else
        {
            json = "{ 'status': [{'status':'Failure','Message' :'Username Does not Exist','otp':'1'}]}";
        }
        ds.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }


}