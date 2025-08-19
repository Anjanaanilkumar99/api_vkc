using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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
        public string task_id;

        public string status;

    }
    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        querry = "";

        string qry = "";
        int count = 0;
        string message = "";


        string querry1 = "update tbl_task set";
        bool isFirstField = true;

        // Check if data.name is not null or empty and add it to the query
        if (!string.IsNullOrEmpty(data.status))
        {
            querry1 += " status = '" + data.status + "'";
            isFirstField = false; // First field added
        }
        if (!isFirstField)
        {
            querry1 += " WHERE id = " + data.task_id;
            cc.joinselect(querry1); // Execute the update query

            // Insert into tbl_activity for task update
            cc.joinselect(querry1); // Execute the insert query for activity



            int status = cc.Insert(querry1);
            if (status > 0)
            {
                // json = "{'status':true,'Message' :'Data updated successfully.'}";
                json = "{'status':true,'Message' :'Data updated successfully'}";

                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
            }
            else
                json = "{'status':false,'Message' :'Oops! Something went wrong'}";


            json = json.Replace("'", "\"");

            Response.ContentType = "application/json";

            Response.Write(json);

            Response.End();
        }
    }
}