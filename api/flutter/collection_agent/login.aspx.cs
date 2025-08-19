using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry, data = "";


    protected void Page_Load(object sender, EventArgs e)
    {
        string username = Request.Form["username"];
        string password = Request.Form["password"];

        if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
        {
            getdata(username, password);
        }
        else
        {
            var responseObj = new
            {
                status = false,
                Message = "username and password are required."
            };

            string json = JsonConvert.SerializeObject(responseObj);
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

    public void getdata(string username, string password)
    {
        string query = @"
        SELECT id, name, phone_no, username, password
        FROM tbl_scheme_collectionagent
        WHERE username = '" + username + "' AND password = '" + password + "'";

        DataSet ds = cc.joinselect(query);

        if (ds.Tables[0].Rows.Count > 0)
        {
            var responseList = new List<object>();

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                responseList.Add(new
                {
                    status = "Success",
                    Message = "Logged In Successfully.",
                    code= "",
                    type= "collection_agent",
                    id= ds.Tables[0].Rows[i]["id"].ToString(),
                    otp= "",
                    name = ds.Tables[0].Rows[i]["name"].ToString(),
                    password= ds.Tables[0].Rows[i]["password"].ToString(),
                    mobile= ds.Tables[0].Rows[i]["phone_no"].ToString(),
                    email= "",
                    state= "",
                    district= "",
                    department_id= "",
                    department= "",
                    designation_id= "",
                    designation="",
                    reportingperson_id="",
                    reportingperson= "",
                    office_id= "5",
                    office= "",
                    activestatus= "1",
                    country= "INDIA",
                    Role= "",
                    emp_dealer_type= "",
                    emp_dealer_id="",
                    emp_type= "",
                    iam_a_reporting_person= "",
                    claim_head= ""
                  

                });
            }

            var responseObj = new
            {
                status = responseList
            };

            string json = JsonConvert.SerializeObject(responseObj);
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            var errorList = new List<object>
        {
            new {
                status = "Failed",
                Message = "User does not exist"
               
            }
        };

            var errorObj = new
            {
                status = errorList
            };

            string json = JsonConvert.SerializeObject(errorObj);
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}




