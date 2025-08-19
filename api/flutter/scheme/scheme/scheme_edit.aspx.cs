using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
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
       // chk_tocken();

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
        public string name;
        public string date_frm;
        public string date_to;
        public string states;
        public string dealer_point;
        public string subdealer_point;
        public string retailer_point;
      
        public string id;

        public string modified_by;
        public string modified_on;
        public string modified_type;
        public string delete_status;
        public string country;

        public string actual_enddate_transfer;
        public string claim_date;
        public string banner;

    }


    public void insert()
    {

        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();


        string querry = "";
        List<DataResponse> DataResponse = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
        string message = "Data updated successfully.";
        string json = "";

        foreach (var data in DataResponse)
        {


            DataSet dss = cc.joinselect(querry);
            string query = @"
    UPDATE tbl_scheme 
    SET 
        name = '" + data.name + @"',
        date_frm = '" + data.date_frm + @"',
        date_to = '" + data.date_to + @"',
        states = '" + data.states + @"',
        dealer_point = '" + data.dealer_point + @"',
        subdealer_point = '" + data.subdealer_point + @"',
        retailer_point = '" + data.retailer_point + @"',
        modifiedby = '" + data.modified_by + @"',
        modifiedon = GETDATE(),
        modifiedtype = '" + data.modified_type + @"',
        country = '" + data.country + @"',
        actual_enddate_transfer = '" + data.actual_enddate_transfer + @"',
        claim_date = '" + data.claim_date + @"' ,
        banner = '" + data.banner + @"' 

    WHERE 
        id = '" + data.id + @"'";

            int status = cc.Insert(query);

            if (status > 0)
            {
                //json = "{'status':true,'Message' :'Data updated successfully.'}";

                json = "{'status':true,'Message' :'" + message + "'}";
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
            }
            else
                json = "{'status':false,'Message' :'Failed'}"; dss.Dispose();
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}


