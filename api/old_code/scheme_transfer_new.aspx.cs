using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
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
        //chk_tocken();

        Insert();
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
        public string scheme_id;
        public string user_id;
        public string user_type;
        public string added_by;
        public string added_type;
        public string remark;
        public string master_carton;
        public string sub_carton;
        public string art_no;
        public string color;
        public string size;
        public string sap_code;
        public string qty;
        public string unique_id;
        public string id;
        public string type;
        public int compile_error;
        public string point;
        public string state;
    }
    public void Insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        List<DataResponse> dataResponses = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
        var duplicateFields = new List<object>();
        var nonDuplicateData = new List<DataResponse>();

        // Collect fields for duplication checks
        var masterCartons = new List<string>();
        if (dataResponses.Any(data => !string.IsNullOrEmpty(data.master_carton)))
        {
            masterCartons = dataResponses
                .Where(data => !string.IsNullOrEmpty(data.master_carton))
                .Select(data => data.master_carton)
                .Distinct()
                .ToList();
        }
        var subCartons = dataResponses.Select(data => data.sub_carton).Distinct().ToList();
        var uniqueIds = dataResponses.Select(data => data.unique_id).Distinct().ToList();

        var usertypes = dataResponses.Select(data => data.user_type).Distinct().ToList();

        // Prepare lists for SQL query
        string masterCartonsList = string.Join("','", masterCartons);
        string subCartonsList = string.Join("','", subCartons);
        string uniqueIdsList = string.Join("','", uniqueIds);
        string usertype = string.Join("','", usertypes);

        var existingMasterCartons = new List<string>();
        var existingSubCartons = new List<string>();
        var existingUniqueIds = new List<string>();


        List<string> conditions = new List<string>();

        if (masterCartons.Count == 1)
            conditions.Add("master_carton = '" + masterCartons[0] + "'");
        else if (masterCartons.Count > 1)
            conditions.Add("master_carton IN ('" + masterCartonsList + "')");

        if (subCartons.Count == 1)
            conditions.Add("sub_carton = '" + subCartons[0] + "'");
        else if (subCartons.Count > 1)
            conditions.Add("sub_carton IN ('" + subCartonsList + "')");

        if (uniqueIds.Count > 0)
            conditions.Add("unique_id IN ('" + uniqueIdsList + "')");
        else
            conditions.Add("1=0"); 

        string usertypeCondition = "";
        if (usertypes.Count == 1)
            usertypeCondition = "user_type = '" + usertypes[0] + "'";
        else if (usertypes.Count > 1)
            usertypeCondition = "user_type IN ('" + string.Join("','", usertypes) + "')";

        string query = @"
SELECT master_carton, sub_carton, unique_id 
FROM tbl_scheme_transfer 
WHERE (" + string.Join(" OR ", conditions) + @") 
AND " + usertypeCondition + @" 
AND delete_status = 0";


        DataSet ds = cc.joinselect(query);

      

        if (ds.Tables[0].Rows.Count > 0)
        {
            for(int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[i]["master_carton"].ToString()!="")
                {
                    existingMasterCartons.Add(ds.Tables[0].Rows[i]["master_carton"].ToString());
                }
                if (ds.Tables[0].Rows[i]["sub_carton"].ToString() != "")
                {
                    existingSubCartons.Add(ds.Tables[0].Rows[i]["sub_carton"].ToString());
                }
                if (ds.Tables[0].Rows[i]["unique_id"].ToString() != "")
                {
                    existingUniqueIds.Add(ds.Tables[0].Rows[i]["unique_id"].ToString());
                }
            }
        }
        ds.Dispose();
       

        foreach (var data in dataResponses)
        {
            string querry = @"SELECT id FROM tbl_scheme WHERE claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) AND delete_status=0 AND states LIKE '%" + data.state.TrimEnd(' ').TrimStart(' ') + @"%'";

            if (data.user_type.ToLower() == "subdealer")
            {
                querry += " AND subdealer_point<>'0'";
            }
            if (data.user_type.ToLower() == "retailer")
            {
                querry += " AND retailer_point<>'0' ";
            }
            querry += " ORDER BY date_to ASC";

            DataSet ds1 = cc.joinselect(querry);
            var errorMessages = new List<string>();

            if (ds1.Tables[0].Rows.Count > 0)
            {
                var schemeId = ds1.Tables[0].Rows[0]["id"].ToString();

                if (data.scheme_id != schemeId)
                    errorMessages.Add("Scheme ID mismatch");

                if (existingMasterCartons.Contains(data.master_carton))
                    errorMessages.Add("Master carton exists");
                if (existingSubCartons.Contains(data.sub_carton))
                    errorMessages.Add("Sub carton exists");
                if (existingUniqueIds.Contains(data.unique_id))
                    errorMessages.Add("Unique ID exists");

                if (errorMessages.Count > 0)
                {
                    var duplicateData = new
                    {
                        data.scheme_id,
                        data.user_id,
                        data.user_type,
                        data.added_by,
                        data.added_type,
                        data.remark,
                        data.master_carton,
                        data.sub_carton,
                        data.art_no,
                        data.color,
                        data.size,
                        data.sap_code,
                        data.qty,
                        data.unique_id,
                        data.point,
                        data.state,
                        error = string.Join(" / ", errorMessages)
                    };

                    duplicateFields.Add(duplicateData);
                }
                else
                {
                    nonDuplicateData.Add(data);
                }
            }
            else
            {
                errorMessages.Add("Scheme not found");
                var duplicateData = new
                {
                    data.scheme_id,
                    data.user_id,
                    data.user_type,
                    data.added_by,
                    data.added_type,
                    data.remark,
                    data.master_carton,
                    data.sub_carton,
                    data.art_no,
                    data.color,
                    data.size,
                    data.sap_code,
                    data.qty,
                    data.unique_id,
                    data.point,
                    data.state,

                    error = string.Join(" / ", errorMessages)
                };

                duplicateFields.Add(duplicateData);
            }

            if (nonDuplicateData.Count > 500)
            {
                // Limit exceeded, return message
                string responseJson = JsonConvert.SerializeObject(new
                {
                    status = false,
                    Message = "Limit reached. Maximum 500 records can be inserted at once.",
                    duplicates = duplicateFields
                });

                Response.ContentType = "application/json";
                Response.Write(responseJson);
                Response.End();
                return;  // Stop further execution since we are at the limit
            }
        }


        // Insert non-duplicate data into the database
        var insertionErrors = new List<DataResponse>();

        if (duplicateFields.Count == 0)
        {

            foreach (var data in nonDuplicateData)
            {
                string insertQuery = @" INSERT INTO tbl_scheme_transfer (scheme_id, user_id, user_type, added_by, added_type, remark, master_carton, sub_carton, art_no, color, size, sap_code, qty, unique_id, delete_status, compile_error,point,added_on) 
    VALUES('" + data.scheme_id + "','" + data.user_id + "','" + data.user_type + "','" + data.added_by + "','" + data.added_type + "','" + data.remark + "','" + data.master_carton + "','" + data.sub_carton + "','" + data.art_no + "','" + data.color + "','" + data.size + "','" + data.sap_code + "','" + data.qty + "','" + data.unique_id + "',0,0,'" + data.point + "',getdate()) ";
                
                int status = cc.Insert(insertQuery);

                if (status == 0)
                {
                    insertionErrors.Add(data);
                }
            }
           
        }

        // Prepare the final JSON response
        string finalResponseJson;
        if (duplicateFields.Count > 0)
        {
            finalResponseJson = JsonConvert.SerializeObject(new
            {
                status = false,
                Message = "Duplicate fields found.",
                duplicates = duplicateFields
            });
        }
        else if (insertionErrors.Count > 0)
        {
            finalResponseJson = JsonConvert.SerializeObject(new
            {
                status = false,
                Message = "Failed to add data.",
                errors = insertionErrors
            });
        }
        else
        {
            finalResponseJson = JsonConvert.SerializeObject(new
            {
                status = true,
                Message = "Data added successfully."
            });
        }

        Response.ContentType = "application/json";
        Response.Write(finalResponseJson);
        Response.End();
    }

}