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
        public string type;

        public string name;
        public string date;
        public string time;
        public string id;
        public int delete_status;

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

            string querry1 = "";
            if (data.type == "add")
            {
                querry1 = @"insert into tbl_priority (name,date,time,delete_status) values('" + data.name + "','" + data.date + "','"+data.time+"',0)";
                message = "Data added successfully.";


            }
        else if (data.type == "edit")
        {
            querry1 = "update tbl_priority set";
            bool isFirstField = true;

            if (!string.IsNullOrEmpty(data.name))
            {
                querry1 += " name = '" + data.name + "'";
                isFirstField = false; // First field added
            }

            if (!string.IsNullOrEmpty(data.date))
            {
                if (!isFirstField)
                {
                    querry1 += ",";
                }
                querry1 += " date = '" + data.date + "'";
            }
            if (!string.IsNullOrEmpty(data.time))
            {
                if (!isFirstField)
                {
                    querry1 += ",";
                }
                querry1 += " time = '" + data.time + "'";
            }

            querry1 += " where id = " + data.id;

            message = "Data updated successfully.";
        }


        else if (data.type == "delete")
            {
            querry1 = @"update tbl_priority set delete_status=1 where id='" + data.id + "' ";

            message = "Data deleted successfully.";

            }
            int status = cc.Insert(querry1);
            if (status > 0)
            {
                // json = "{'status':true,'Message' :'Data updated successfully.'}";
                json = "{'status':true,'Message' :'" + message + "'}";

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