using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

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

        activity();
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
        public string type;

        public int task_id;
        public string remark;
        public string added_on;

        public int id;
    }

    public void activity()
    {
        //string a = "username=admin&password=123";
        //string b = EncodeDecode.base64Encode(a);
        //Response.Write(b);
        //return;
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        List<DataResponse> dataResponses = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
        string message = "";
        int status = 0;

        try
        {
            // Initialize the SQL query
            StringBuilder queryBuilder = new StringBuilder();

            foreach (var data in dataResponses)
            {

               string querry=@"INSERT INTO tbl_activity (task_id, remark, type, added_on) 
                                          VALUES ('" + data.task_id + "', '" + data.remark + "', '" + data.type + "', GETDATE());";
                message = "Data added successfully.";


            }

            // Execute the combined query
            status = cc.Insert(queryBuilder.ToString());

            // Construct the JSON response based on status
            var response = new
            {
                status = status > 0,
                Message = status > 0 ? message : "Oops! Something went wrong"
            };

            // Convert the response to JSON and write it to the output
            string json = JsonConvert.SerializeObject(response);
            HttpContext.Current.Response.ContentType = "application/json";
            HttpContext.Current.Response.Output.Write(json);
        }
        catch (Exception ex)
        {
            // Handle exceptions by sending an error message in JSON format
            var errorResponse = new
            {
                status = false,
                Message = "An error occurred: " + ex.Message
            };

            string json = JsonConvert.SerializeObject(errorResponse);
            HttpContext.Current.Response.ContentType = "application/json";
            HttpContext.Current.Response.Output.Write(json);
        }
        finally
        {
            HttpContext.Current.Response.End();
        }
    }

}