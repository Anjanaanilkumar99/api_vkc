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
        public string sort_no;

        public string task_id;

    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string updateQuery = "";
        string incrementQuery = "";
        string message = "";

        if (!string.IsNullOrEmpty(data.sort_no) && !string.IsNullOrEmpty(data.task_id))
        {
            // Step 1: Update the sort_no for the specified board_id
            updateQuery = @"UPDATE tbl_task 
                        SET sort_no = " + data.sort_no + @" 
                        WHERE id = " + data.task_id;

            int status = cc.Insert(updateQuery);

            if (status > 0)
            {
                // Step 2: Increment sort_no for other rows starting from the updated sort_no
                incrementQuery = @"UPDATE tbl_task 
                               SET sort_no = sort_no + 1 
                               WHERE sort_no >= " + data.sort_no + @" 
                               AND id != " + data.task_id;

                cc.Insert(incrementQuery);

                message = "Sort number updated and adjusted successfully.";
                string json = "{'status':true,'Message':'" + message + "'}";
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
            }
            else
            {
                message = "Failed to update sort number.";
                string json = "{'status':false,'Message':'" + message + "'}";
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
            }
        }
        else
        {
            message = "Invalid input. Please provide both sort_no and board_id.";
            string json = "{'status':false,'Message':'" + message + "'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}