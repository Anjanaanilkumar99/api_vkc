using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    CommFuncs commFuncs = new CommFuncs();

    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        insert();
    }

    public class DataResponse
    {
        public string datacollection_id;

        public string user_type;
        public string answer;
        public string user_id;

        public string id;
    }
    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        string querry = "";
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string message = "";
        string json = "";

        // Validation
        if (!string.IsNullOrEmpty(data.answer) && data.answer.Length > 100)
        {
            json = "{'status':false,'Message':'answer exceeds 100 characters.'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        // Check if answer already submitted for this datacollection_id
        string checkQuery = "SELECT COUNT(*) FROM tbl_scheme_datacollected WHERE datacollection_id = '" + data.datacollection_id + "' and user_type='"+data.user_type+"' and user_id='"+data.user_id+"'";
        DataSet ds = cc.joinselect(checkQuery);

        if (ds.Tables[0].Rows.Count > 0 && Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
        {
            json = "{'status':false,'Message':'This question has already been answered'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        // Insert the new answer
        querry = @"INSERT INTO tbl_scheme_datacollected 
                (datacollection_id, user_type, user_id, answer, added_on) 
                VALUES 
                ('" + data.datacollection_id + "','" + data.user_type + "','" + data.user_id + "','" + data.answer.Replace("'", "''") + "', GETDATE())";

        int status = cc.Insert(querry);

        if (status > 0)
        {
            message = "Data added successfully.";
            json = "{'status':true,'Message':'" + message + "'}";
        }
        else
        {
            json = "{'status':false,'Message':'Oops! Something went wrong'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}