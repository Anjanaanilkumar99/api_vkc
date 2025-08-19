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
        public string taskgroup_id;
        public string added_on;
        public int delete_status;
        public string deleted_on;
       // public int sort_no;
        public string id;
    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string querry1 = "";
        string message = "";
        string json = "";

        if (data.type == "add")
        {
            querry1 = @"insert into tbl_board (name, taskgroup_id, added_on, delete_status, sort_no) 
                    output inserted.id 
                    values('" + data.name + "', '" + data.taskgroup_id + "', GETDATE(), 0,(SELECT ISNULL(MAX(sort_no), -1) + 1 FROM tbl_board))";
            message = "Data added successfully.";

            // Execute the query and get the affected record ID
            DataSet result = cc.joinselect(querry1);

            if (result.Tables[0].Rows.Count > 0)
            {
                string newId = result.Tables[0].Rows[0]["id"].ToString();

                // Fetch the data for the newly added record
                string querry2 = @"SELECT id, name, taskgroup_id, added_on, delete_status, sort_no 
                               FROM tbl_board 
                               WHERE id = " + newId;
                DataSet ds1 = cc.joinselect(querry2);

                if (ds1.Tables[0].Rows.Count > 0)
                {
                    // Build JSON response with the newly added record data
                    json = "{'status':true,'Message':'" + message + "','data':[";
                    json += "{'id':'" + ds1.Tables[0].Rows[0]["id"].ToString() + "',";
                    json += "'name':'" + ds1.Tables[0].Rows[0]["name"].ToString() + "',";
                    json += "'taskgroup_id':'" + ds1.Tables[0].Rows[0]["taskgroup_id"].ToString() + "',";
                   // json += "'added_on':'" + ds1.Tables[0].Rows[0]["added_on"].ToString() + "',";
                   // json += "'delete_status':'" + ds1.Tables[0].Rows[0]["delete_status"].ToString() + "',";
                    json += "'sort_no':'" + ds1.Tables[0].Rows[0]["sort_no"].ToString() + "'}";
                    json += "]}";
                }
                else
                {
                    json = "{'status':false,'Message':'Failed to fetch added data.'}";
                }
                ds1.Dispose();
            }
            else
            {
                json = "{'status':false,'Message':'Failed to add data.'}";
            }
        }
        else if (data.type == "edit")
        {
            querry1 = @"update tbl_board 
                    set name = '" + data.name + "', taskgroup_id = '" + data.taskgroup_id + "' where id = " + data.id;
            int status = cc.Insert(querry1);

            if (status > 0)
            {
                message = "Data updated successfully.";
                json = "{'status':true,'Message':'" + message + "'}";
            }
            else
            {
                json = "{'status':false,'Message':'Failed to update data.'}";
            }
        }
        else if (data.type == "delete")
        {
            querry1 = @"update tbl_board 
                    set delete_status = 1, deleted_on = GETDATE() 
                    where id = '" + data.id + "'";
            int status = cc.Insert(querry1);

            if (status > 0)
            {
                message = "Data deleted successfully.";
                json = "{'status':true,'Message':'" + message + "'}";
            }
            else
            {
                json = "{'status':false,'Message':'Failed to delete data.'}";
            }
        }

        // Final JSON formatting
        json = json.Replace("'", "\"");

        // Set response content type and write JSON
        Response.ContentType = "application/json";
        Response.Write(json);

        Response.End();
    }

}