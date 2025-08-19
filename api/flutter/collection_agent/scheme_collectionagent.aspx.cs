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

    public class DataResponse
    {
        public string type;

        public string name;
        public string phone_no;  
        public string username;  
        public string password;  
        public string user_id;  
        public string user_type;  
        public string id;
    }
    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        querry = "";
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string qry = "";
        int count = 0;
        string message = "";
        string querry1 = "";

        if (data.type == "add")
        {
            // validation
            if (!string.IsNullOrEmpty(data.name) && data.name.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"name length exceeds 100 characters.\"}");
                Response.End();
                return;
            }
            if (!string.IsNullOrEmpty(data.phone_no) && data.phone_no.Length > 15)
            {
                Response.Write("{\"status\":false,\"Message\":\"phone_no length exceeds 15 characters.\"}");
                Response.End();
                return;
            }
            if (!string.IsNullOrEmpty(data.username) && data.username.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"username exceeds 100 characters.\"}");
                Response.End();
                return;
            }
            if (!string.IsNullOrEmpty(data.password) && data.password.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"password length exceeds 100 characters.\"}");
                Response.End();
                return;
            }

            // check if username or password already exists
            string checkQuery = "SELECT COUNT(*) FROM tbl_scheme_collectionagent WHERE username = '" + data.username + "' AND password = '" + data.password + "'";
            DataSet ds = cc.joinselect(checkQuery);
            if (ds.Tables[0].Rows.Count > 0 && Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
            {
                Response.Write("{\"status\":false,\"Message\":\"Username or Password already exists.\"}");
                Response.End();
                return;
            }


            querry1 = @"insert into tbl_scheme_collectionagent 
                    (name, phone_no, username, password, added_by, added_type, addedon, delete_status) 
                    values('" + data.name + "','" + data.phone_no + "','" + data.username + "','" + data.password + "','" + data.user_id + "','" + data.user_type + "', GETDATE(), 0)";
            message = "Data added successfully.";
        }


        else if (data.type == "edit")
        {
            // validation
            if (!string.IsNullOrEmpty(data.name) && data.name.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"name length exceeds 100 characters.\"}");
                Response.End();
                return;
            }
            if (!string.IsNullOrEmpty(data.phone_no) && data.phone_no.Length > 15)
            {
                Response.Write("{\"status\":false,\"Message\":\"phone_no length exceeds 15 characters.\"}");
                Response.End();
                return;
            }
            if (!string.IsNullOrEmpty(data.username) && data.username.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"username exceeds 100 characters.\"}");
                Response.End();
                return;
            }
            if (!string.IsNullOrEmpty(data.password) && data.password.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"password length exceeds 100 characters.\"}");
                Response.End();
                return;
            }

            string query1 = "UPDATE tbl_scheme_collectionagent SET ";
            List<string> updateFields = new List<string>();

            if (!string.IsNullOrEmpty(data.name))
                updateFields.Add("name = '" + data.name.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.phone_no))
                updateFields.Add("phone_no = '" + data.phone_no.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.username))
                updateFields.Add("username = '" + data.username.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.password))
                updateFields.Add("password = '" + data.password.Replace("'", "''") + "'");

            if (updateFields.Count > 0)
            {
                query1 += string.Join(", ", updateFields);
                query1 += " WHERE id = " + data.id;
                cc.Insert(query1);
                message = "Data updated successfully.";
            }
            else
            {
                message = "No group fields provided to update.";
            }

            json = "{'status':true,'Message':'" + message + "'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }
        else if (data.type == "delete")
        {
            querry1 = @"update tbl_scheme_collectionagent set delete_status=1, deleted_by='" + data.user_id + "', deleted_on=GETDATE() where id=" + data.id;
            message = "Data deleted successfully.";
        }

        int status = cc.Insert(querry1);

        if (status > 0)
        {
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