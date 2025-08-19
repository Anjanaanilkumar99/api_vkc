using AjaxControlToolkit;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Activities;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Security.Cryptography;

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
        public string remark;
        public string reference_no;
        public int delete_status;
        public int user_id;
        public string deleted_on;
        public string id;
        public string topic;
        public string group_type;


        public List<group_members> group_members;

    }

    public class group_members
    {
        public string group_id;
        public string user_id;
        public string user_type;
        public string user_code;


    }


    public void insert()
    {
        CommFuncs CommFuncs = new CommFuncs();

        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        string message = "";
        string json = "";

        if (data != null && data.type == "add")
        {
            // Validate group_members presence and limit
            if (data.group_members == null || data.group_members.Count == 0)
            {
                Response.Write("{\"status\":false,\"Message\":\"Group members are required.\"}");
                Response.End();
                return;
            }

            if (data.group_members.Count > 1000)
            {
                Response.Write("{\"status\":false,\"Message\":\"Group members limit exceeded. Maximum 1000 members allowed.\"}");
                Response.End();
                return;
            }

            // Field validations
            if (!string.IsNullOrEmpty(data.name) && data.name.Length > 250)
            {
                Response.Write("{\"status\":false,\"Message\":\"Subject length exceeds 250 characters.\"}");
                Response.End();
                return;
            }

            if (!string.IsNullOrEmpty(data.topic) && data.topic.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"Topic length exceeds 100 characters.\"}");
                Response.End();
                return;
            }

            if (!string.IsNullOrEmpty(data.group_type) && data.group_type.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"Group Type length exceeds 100 characters.\"}");
                Response.End();
                return;
            }

            string query1 = @"INSERT INTO tbl_group (name, remark, reference_no, addedby, created_date, delete_status, topic, group_type)
            VALUES (
                '" + data.name.Replace("'", "''") + @"', 
                '" + data.remark.Replace("'", "''") + @"', 
                '" + data.reference_no.Replace("'", "''") + @"', 
                '" + data.user_id + @"', 
                GETDATE(), 
                0,
                '" + data.topic.Replace("'", "''") + @"', 
                '" + data.group_type.Replace("'", "''") + @"')";

            int status1 = cc.Insert(query1);

            if (status1 > 0)
            {
                string query2 = @"SELECT TOP 1 id FROM tbl_group WHERE name = '" + data.name.Replace("'", "''") + "' and reference_no='" + data.reference_no.Replace("'", "''") + "' ORDER BY id DESC";
                DataSet dss = cc.joinselect(query2);

                if (dss != null && dss.Tables.Count > 0 && dss.Tables[0].Rows.Count > 0)
                {
                    int groupid = Convert.ToInt32(dss.Tables[0].Rows[0]["id"]);

                    var values = new List<string>();
                    foreach (var item in data.group_members)
                    {
                        if (!string.IsNullOrEmpty(item.user_code) && !string.IsNullOrEmpty(item.user_type))
                        {
                            string getIdQuery = "";
                            string userTypeLower = item.user_type.ToLower();
                            string safeCode = item.user_code.Replace("'", "''");

                            if (userTypeLower == "dealer")
                                getIdQuery = "SELECT id FROM tbl_dealers WHERE code = '" + safeCode + "'";
                            else if (userTypeLower == "subdealer")
                                getIdQuery = "SELECT id FROM tbl_subdealers WHERE code = '" + safeCode + "'";
                            else if (userTypeLower == "retailer")
                                getIdQuery = "SELECT id FROM tbl_retailers WHERE code = '" + safeCode + "'";
                            else if (userTypeLower == "employee")
                                getIdQuery = "SELECT id FROM tbl_employee WHERE code = '" + safeCode + "'";

                            if (!string.IsNullOrEmpty(getIdQuery))
                            {
                                DataSet ds = cc.joinselect(getIdQuery);
                                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                {
                                    string user_id = ds.Tables[0].Rows[0]["id"].ToString();
                                    values.Add("('" + groupid + "', '" + user_id + "', '" + item.user_type + "', '" + safeCode + "')");
                                }
                            }
                        }
                    }

                    if (values.Count > 0)
                    {
                        string query3 = "INSERT INTO tbl_group_detail (group_id, user_id, user_type, user_code) VALUES " + string.Join(",", values);
                        cc.Insert(query3);
                    }

                    message = "Data added successfully.";
                    json = "{'status':true,'Message':'" + message + "'}";
                }
                else
                {
                    message = "Group inserted but failed to retrieve group ID.";
                    json = "{'status':false,'Message':'" + message + "'}";
                }
            }
            else
            {
                message = "Failed to insert task group.";
                json = "{'status':false,'Message':'" + message + "'}";
            }
        }
        else if (data.type == "edit")
        {
            // Field validations
            if (!string.IsNullOrEmpty(data.name) && data.name.Length > 250)
            {
                Response.Write("{\"status\":false,\"Message\":\"Subject length exceeds 250 characters.\"}");
                Response.End();
                return;
            }

            if (!string.IsNullOrEmpty(data.topic) && data.topic.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"Topic length exceeds 100 characters.\"}");
                Response.End();
                return;
            }

            if (!string.IsNullOrEmpty(data.group_type) && data.group_type.Length > 100)
            {
                Response.Write("{\"status\":false,\"Message\":\"Group Type length exceeds 100 characters.\"}");
                Response.End();
                return;
            }

            string query1 = "UPDATE tbl_group SET ";
            List<string> updateFields = new List<string>();

            if (!string.IsNullOrEmpty(data.name))
                updateFields.Add("name = '" + data.name.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.remark))
                updateFields.Add("remark = '" + data.remark.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.reference_no))
                updateFields.Add("reference_no = '" + data.reference_no.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.topic))
                updateFields.Add("topic = '" + data.topic.Replace("'", "''") + "'");

            if (!string.IsNullOrEmpty(data.group_type))
                updateFields.Add("group_type = '" + data.group_type.Replace("'", "''") + "'");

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

            if (data.group_members != null && data.group_members.Count > 0)
            {
                string deleteQuery = "DELETE FROM tbl_group_detail WHERE group_id = " + data.id;
                cc.Insert(deleteQuery);

                foreach (var item in data.group_members)
                {
                    string user_type = item.user_type.Replace("'", "''");
                    string usercode = item.user_code.Replace("'", "''");
                    string getIdQuery = "";

                    if (user_type.ToLower() == "dealer")
                        getIdQuery = "SELECT id FROM tbl_dealers WHERE code = '" + usercode + "'";
                    else if (user_type.ToLower() == "subdealer")
                        getIdQuery = "SELECT id FROM tbl_subdealers WHERE code = '" + usercode + "'";
                    else if (user_type.ToLower() == "retailer")
                        getIdQuery = "SELECT id FROM tbl_retailers WHERE code = '" + usercode + "'";
                    else if (user_type.ToLower() == "employee")
                        getIdQuery = "SELECT id FROM tbl_employee WHERE code = '" + usercode + "'";

                    if (!string.IsNullOrEmpty(getIdQuery))
                    {
                        DataSet ds = cc.joinselect(getIdQuery);
                        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            string user_id = ds.Tables[0].Rows[0]["id"].ToString();
                            string insertTermQuery = "INSERT INTO tbl_group_detail (group_id, user_id, user_type, user_code) VALUES (" + data.id + ", '" + user_id + "', '" + user_type + "','" + usercode + "')";
                            cc.Insert(insertTermQuery);
                        }
                    }
                }
            }

            json = "{'status':true,'Message':'" + message + "'}";
        }
        else if (data.type == "delete")
        {
            string query1 = @"UPDATE tbl_group
              SET delete_status = 1, deleted_on = GETDATE()  
              WHERE id = '" + data.id + "'";
            cc.Insert(query1);

            message = "Data deleted successfully.";
            json = "{'status':true,'Message':'" + message + "'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}