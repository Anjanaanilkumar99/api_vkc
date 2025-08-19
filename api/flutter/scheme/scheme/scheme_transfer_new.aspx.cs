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

        //extra fields
        public string extra_point;
        public string return_pair;


    }
    public void Insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        List<DataResponse> dataResponses = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
        var duplicateFields = new List<object>();
        var nonDuplicateData = new List<DataResponse>();

        var masterCartons = dataResponses.Where(data => !string.IsNullOrEmpty(data.master_carton)).Select(data => data.master_carton).Distinct().ToList();
        var subCartons = dataResponses.Select(data => data.sub_carton).Distinct().ToList();
        var uniqueIds = dataResponses.Select(data => data.unique_id).Distinct().ToList();
        var usertypes = dataResponses.Select(data => data.user_type).Distinct().ToList();

        string masterCartonsList = string.Join("','", masterCartons);
        string subCartonsList = string.Join("','", subCartons);
        string uniqueIdsList = string.Join("','", uniqueIds);
        string usertype = string.Join("','", usertypes);

        var existingMasterCartons = new List<string>();
        var existingSubCartons = new List<string>();
        var existingUniqueIds = new List<string>();

        string query = @"SELECT master_carton, sub_carton, unique_id FROM tbl_scheme_transfer WHERE (";

        if (masterCartons.Count == 1)
            query += " master_carton = '" + masterCartons[0] + "' OR ";
        else if (masterCartons.Count > 1)
            query += " master_carton IN ('" + masterCartonsList + "') OR ";

        if (subCartons.Count == 1)
            query += " sub_carton = '" + subCartons[0] + "' OR ";
        else if (subCartons.Count > 1)
            query += " sub_carton IN ('" + subCartonsList + "') OR ";

        if (uniqueIds.Count > 0)
            query += " unique_id IN ('" + uniqueIdsList + "') ";
        else
            query += " 1=0 ";

        query += ") AND user_type='" + usertype + "' AND delete_status = 0";

        DataSet ds = cc.joinselect(query);
        if (ds.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                if (!string.IsNullOrEmpty(row["master_carton"].ToString()))
                    existingMasterCartons.Add(row["master_carton"].ToString());
                if (!string.IsNullOrEmpty(row["sub_carton"].ToString()))
                    existingSubCartons.Add(row["sub_carton"].ToString());
                if (!string.IsNullOrEmpty(row["unique_id"].ToString()))
                    existingUniqueIds.Add(row["unique_id"].ToString());
            }
        }
        ds.Dispose();

        foreach (var data in dataResponses)
        {
            string querry = @"SELECT id FROM tbl_scheme WHERE claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) AND delete_status=0 AND states LIKE '%" + data.state.Trim() + @"%'";
            if (data.user_type.ToLower() == "subdealer") querry += " AND subdealer_point<>'0'";
            if (data.user_type.ToLower() == "retailer") querry += " AND retailer_point<>'0'";
            querry += " ORDER BY date_to ASC";

            DataSet ds1 = cc.joinselect(querry);
            var errorMessages = new List<string>();

            if (ds1.Tables[0].Rows.Count > 0)
            {
                bool isValidScheme = ds1.Tables[0].AsEnumerable()
                    .Any(row => row["id"].ToString().Trim() == data.scheme_id.Trim());

                if (!isValidScheme)
                    errorMessages.Add("Scheme ID mismatch");

                if (existingMasterCartons.Contains(data.master_carton)) errorMessages.Add("Master carton exists");
                if (existingSubCartons.Contains(data.sub_carton)) errorMessages.Add("Sub carton exists");
                if (existingUniqueIds.Contains(data.unique_id)) errorMessages.Add("Unique ID exists");

                if (errorMessages.Count > 0)
                {
                    if (errorMessages.Contains("Sub carton exists") &&
                        !string.IsNullOrEmpty(data.return_pair) && data.return_pair != "0" &&
                        !string.IsNullOrEmpty(data.extra_point))
                    {
                        string checkExistingQuery = @"SELECT return_pair, extra_point FROM tbl_scheme_transfer 
WHERE sub_carton = '" + data.sub_carton + @"' 
AND user_type = '" + data.user_type + @"' 
AND delete_status = 0";

                        DataSet dsCheck = cc.joinselect(checkExistingQuery);
                        if (dsCheck.Tables[0].Rows.Count > 0)
                        {
                            string existingReturnPair = dsCheck.Tables[0].Rows[0]["return_pair"].ToString();
                            string existingExtraPoint = dsCheck.Tables[0].Rows[0]["extra_point"].ToString();

                            if (existingReturnPair == data.return_pair && existingExtraPoint == data.extra_point)
                            {
                                Response.ContentType = "application/json";
                                Response.Write(JsonConvert.SerializeObject(new
                                {
                                    status = false,
                                    Message = "Already claimed this return_pair corresponding to this qr_code"
                                }));
                                Response.End(); return;
                            }
                        }

                        string updateQuery = @"UPDATE tbl_scheme_transfer 
SET return_pair = '" + data.return_pair + @"',
    extra_point = '" + data.extra_point + @"',
    return_status = 'pending'
WHERE sub_carton = '" + data.sub_carton + @"'
  AND user_type = '" + data.user_type + @"'
  AND delete_status = 0 and (return_status IS NULL OR return_status <> 'collected') and user_id='" + data.user_id+"'";

                        cc.Insert(updateQuery);

                        string finalResponseJson1;
                        finalResponseJson1 = JsonConvert.SerializeObject(new { status = true, Message = "Updated Successfully."});
                        Response.ContentType = "application/json";
                        Response.Write(finalResponseJson1);
                        Response.End();

                    }
                    else
                    {
                        duplicateFields.Add(new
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
                        });
                    }
                }
                else
                {
                    nonDuplicateData.Add(data);
                }
            }
            else
            {
                errorMessages.Add("Scheme not found");
                duplicateFields.Add(new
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
                });
            }

            if (nonDuplicateData.Count > 500)
            {
                Response.ContentType = "application/json";
                Response.Write(JsonConvert.SerializeObject(new
                {
                    status = false,
                    Message = "Limit reached. Maximum 500 records can be inserted at once.",
                    duplicates = duplicateFields
                }));
                Response.End(); return;
            }
        }

        var insertionErrors = new List<DataResponse>();
        if (duplicateFields.Count == 0)
        {
            foreach (var data in nonDuplicateData)
            {
                string returnStatusValue = data.return_pair != "0" && data.return_pair!="" ? "'pending'" : "NULL";

                string insertQuery = @"INSERT INTO tbl_scheme_transfer 
(scheme_id, user_id, user_type, added_by, added_type, remark, master_carton, sub_carton, art_no, color, size, sap_code, qty, unique_id, delete_status, compile_error, point, added_on, extra_point, return_pair, return_status) 
VALUES('" + data.scheme_id + "','" + data.user_id + "','" + data.user_type + "','" + data.added_by + "','" + data.added_type + "','" + data.remark + "','" + data.master_carton + "','" + data.sub_carton + "','" + data.art_no + "','" + data.color + "','" + data.size + "','" + data.sap_code + "','" + data.qty + "','" + data.unique_id + "',0,0,'" + data.point + "',getdate(),'" + data.extra_point + "','" + data.return_pair + "'," + returnStatusValue + ")";

                int status = cc.Insert(insertQuery);
                if (status == 0)
                {
                    insertionErrors.Add(data);
                }
                else
                {
//                    if (!string.IsNullOrEmpty(data.return_pair) && data.return_pair != "0")
//                    {
//                        ////                        string checkQuery = @"SELECT return_pair, extra_point FROM tbl_scheme_transfer 
//                        ////WHERE sub_carton = '" + data.sub_carton + @"' 
//                        ////AND user_type = '" + data.user_type + @"' 
//                        ////AND delete_status = 0";

//                        ////                        DataSet ds1 = cc.joinselect(checkQuery);
//                        ////                        if (ds1.Tables[0].Rows.Count > 0)
//                        ////                        {
//                        ////                            //string existingReturnPair = ds1.Tables[0].Rows[0]["return_pair"].ToString();
//                        ////                            //string existingExtraPoint = ds1.Tables[0].Rows[0]["extra_point"].ToString();

//                        ////                            //if (existingReturnPair == data.return_pair && existingExtraPoint == data.extra_point)
//                        ////                            //{
//                        ////                            //    Response.ContentType = "application/json";
//                        ////                            //    Response.Write(JsonConvert.SerializeObject(new
//                        ////                            //    {
//                        ////                            //        status = false,
//                        ////                            //        Message = "Already claimed this return_pair corresponding to this qr_code"
//                        ////                            //    }));
//                        ////                            //    Response.End(); return;
//                        ////                            //}
//                        ////                        }

//                        string updateQuery = @"UPDATE tbl_scheme_transfer 
//SET return_pair = '" + data.return_pair + @"', 
//extra_point = '" + data.extra_point + @"', 
//return_status = 'pending' 
//WHERE sub_carton = '" + data.sub_carton + @"' 
//AND user_id='" + data.user_id + @"' 
//AND user_type = '" + data.user_type + @"' 
//AND delete_status = 0";

//                        cc.Insert(updateQuery);
//                    }
                }
            }
        }

        string finalResponseJson;
        if (duplicateFields.Count > 0)
        {
            finalResponseJson = JsonConvert.SerializeObject(new { status = false, Message = "Duplicate fields found.", duplicates = duplicateFields });
        }
        else if (insertionErrors.Count > 0)
        {
            finalResponseJson = JsonConvert.SerializeObject(new { status = false, Message = "Failed to add data.", errors = insertionErrors });
        }
        else
        {
            finalResponseJson = JsonConvert.SerializeObject(new { status = true, Message = "Data added successfully." });
        }

        Response.ContentType = "application/json";
        Response.Write(finalResponseJson);
        Response.End();
    }

}