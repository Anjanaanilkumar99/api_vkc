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

        public string retailer_id;
        public string collectionagent_id;
        public string discount;  
        public string discount_value;  
        public string status;  
        public string user_id;  
        public string user_type;  
        public string id;
        public string scheme_id;
        public string user_state;
        public string answer1;
        public string answer2;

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
            int retailerid;
            if (!int.TryParse(data.retailer_id, out retailerid))
            {
                var responseObj = new
                {
                    status = false,
                    Message = "retailer_id must be an integer."
                };

                string json = JsonConvert.SerializeObject(responseObj);
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
                return;
            }

            // Check if retailer is already added
            string checkQuery = "SELECT COUNT(*) FROM tbl_retailer_scheme2025 WHERE retailer_id = '" + data.retailer_id + "' AND delete_status = 0";
            DataSet ds = cc.joinselect(checkQuery);

            if (ds != null && ds.Tables[0].Rows.Count > 0 && Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
            {
                var responseObj = new
                {
                    status = false,
                    Message = "Retailer already exists."
                };

                string json = JsonConvert.SerializeObject(responseObj);
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
                return;
            }

            string schemeid = "0";
            if (data.scheme_id == "")
            {                
                querry = @" SELECT top 1 id from tbl_scheme 
where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 
and states like '%" + data.user_state.TrimEnd(' ').TrimStart(' ') + "%' ";
                if (data.user_type.ToLower() == "subdealer")
                {
                    querry += " AND subdealer_point <> '0'";
                }
                if (data.user_type.ToLower() == "retailer")
                {
                    querry += " AND retailer_point <> '0'";
                }
                querry += " ORDER BY claim_date DESC";

                DataSet dss = cc.joinselect(querry);
                if (dss.Tables[0].Rows.Count > 0)
                {
                    schemeid = dss.Tables[0].Rows[0]["id"].ToString();
                }
                else
                {
                    var responseObj = new
                    {
                        status = false,
                        Message = "No active scheme found."
                    };
                    string json = JsonConvert.SerializeObject(responseObj);
                    Response.ContentType = "application/json";
                    Response.Write(json);
                    Response.End();
                    return;
                }
                dss.Dispose();
            }
            else
            {
                schemeid = data.scheme_id;
                
            }

            querry1 = @"insert into tbl_retailer_scheme2025 
                    (retailer_id, collectionagent_id, discount, discount_value, status, added_by, added_type, addedon, delete_status,scheme_id,answer1,answer2) 
                    values('" + data.retailer_id + "','" + data.collectionagent_id + "','" + data.discount + "','" + data.discount_value + "','pending','" + data.user_id + "','" + data.user_type + "', GETDATE(), 0,'"+schemeid+"','"+data.answer1+"','"+data.answer2+"')";
            message = "Data added successfully.";

        }
        else if (data.type == "edit")
        {
            // validation
           
            string query1 = "UPDATE tbl_retailer_scheme2025 SET ";
            List<string> updateFields = new List<string>();

            if (!string.IsNullOrEmpty(data.retailer_id))
                updateFields.Add("retailer_id = '" + data.retailer_id + "'");

            if (!string.IsNullOrEmpty(data.scheme_id))
                updateFields.Add("scheme_id = '" + data.scheme_id + "'");

            if (!string.IsNullOrEmpty(data.collectionagent_id))
                updateFields.Add("collectionagent_id = '" + data.collectionagent_id + "'");

            if (!string.IsNullOrEmpty(data.discount))
                updateFields.Add("discount = '" + data.discount+"'");
            if (!string.IsNullOrEmpty(data.discount_value))
                updateFields.Add("discount_value = '" + data.discount_value + "'");
            if (!string.IsNullOrEmpty(data.answer1))
                updateFields.Add("answer1 = '" + data.answer1 + "'");
            if (!string.IsNullOrEmpty(data.answer2))
                updateFields.Add("answer2 = '" + data.answer2 + "'");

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
            querry1 = @"update tbl_retailer_scheme2025 set delete_status=1, deleted_by='" + data.user_id + "', deleted_on=GETDATE() where id=" + data.id;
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