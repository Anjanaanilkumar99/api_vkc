using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    protected void Page_Load(object sender, EventArgs e)
    {
        //chk_tocken();

        insert();
    }
    public void chk_tocken()
    {
        CommFuncs CommFuncs = new CommFuncs();

        string id = "";
        if (Request.Headers["Authorization"] != null)
        {
            id = CommFuncs.get_tocken_details(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
        }


        if (id == "Oops! Tocken Expired!")
        {
            json = "{'status':false,'Message' :'Oops! Tocken Expired!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
        else if (id != "")
        {

        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Unauthorised Access!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
    }
    public class DataResponse
    {
       
        public string id;


    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText); // Deserialize as a single object
        string json = "";
        string message = "";

        if (data != null)
        {
            string checkQuery = "SELECT COUNT(*) AS claimCount FROM tbl_giftclaims WHERE prizeid = '" + data.id + "' AND claimstatus = 'Claimed'";
            DataSet ds = cc.joinselect(checkQuery);
            int claimedCount = 0;

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                claimedCount = Convert.ToInt32(ds.Tables[0].Rows[0]["claimCount"]);
            }

            if (claimedCount > 0)
            {
                message = "This prize has already been claimed and cannot be deleted.";
                json = "{'status':false,'Message':'" + message + "'}";
            }
            else
            {
                string query = "UPDATE tbl_coupon_prizes SET delete_status = 1 WHERE id = " + data.id;
                int status = cc.Insert(query); // Execute query

                if (status > 0)
                {
                    message = "Data deleted successfully.";
                    json = "{'status':true,'Message':'" + message + "'}";
                }
                else
                {
                    message = "Deletion failed.";
                    json = "{'status':false,'Message':'" + message + "'}";
                }
            }
        }
        else
        {
            message = "Invalid data.";
            json = "{'status':false,'Message':'" + message + "'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}


