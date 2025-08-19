using System;
using System.Data.SqlClient;
using Newtonsoft.Json;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Linq;
using System.Data;
using System.Xml;
using iTextSharp.text;
using ClosedXML.Excel;
using System.Activities.Expressions;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    // Collect existing values
    static Dictionary<string, string> existingqr_code = new Dictionary<string, string>();
    protected void Page_Load(object sender, EventArgs e)
    {
        checkqr();
    }

    public class DataResponse
    {
        public string qr_code { get; set; }
        public string user_type { get; set; }

        public string is_return_pair { get; set; }
        public string user_id { get; set; }


    }

    public void checkqr()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        List<DataResponse> dataResponses = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);

        //  Check if is_return_pair == "yes"
        if (dataResponses.Any(x => x.is_return_pair != null && x.is_return_pair.ToLower() == "yes"))
        {
            var returnPairEntries = dataResponses
                .Where(x => x.is_return_pair.ToLower() == "yes")
                .Select(x => new { x.qr_code, x.user_type, x.user_id })
                .Distinct()
                .ToList();

            foreach (var entry in returnPairEntries)
            {
                // If user_id not provided → Success
                if (string.IsNullOrEmpty(entry.user_id))
                {
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new
                    {
                        status = true,
                        Message = "Success"
                    }));
                    Response.End();
                    return;
                }

                string query = @"
        SELECT sub_carton, user_type, user_id 
        FROM tbl_scheme_transfer 
        WHERE sub_carton = '" + entry.qr_code + @"' 
          AND user_type = '" + entry.user_type + @"'
          AND delete_status = 0";

                DataSet ds = cc.joinselect(query);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    // Matching record found
                    string dbUserId = ds.Tables[0].Rows[0]["user_id"].ToString();

                    if (dbUserId != entry.user_id)
                    {
                        // user_id mismatch → already used
                        Response.ContentType = "application/json";
                        Response.Write(JsonConvert.SerializeObject(new
                        {
                            status = false,
                            Message = "already used"
                        }));
                        Response.End();
                        return;
                    }
                }
            }

            // All records are valid → return success
            Response.ContentType = "application/json";
            Response.Write(JsonConvert.SerializeObject(new
            {
                status = true,
                Message = "Success"
            }));
            Response.End();
            return;
        }

        // Existing logic stays
        var qr_codes = dataResponses.Select(data => new { data.qr_code, data.user_type }).Distinct().ToList();
        string qr_codeFormatted = string.Join("','", qr_codes.Select(x => x.qr_code));
        string user_typeFormatted = string.Join("','", qr_codes.Select(x => x.user_type));

        string queryExisting = @"SELECT DISTINCT sub_carton 
                         FROM tbl_scheme_transfer 
                         WHERE sub_carton='" + qr_codeFormatted + @"'
                         AND user_type='" + user_typeFormatted + @"'";

        DataSet dsOld = cc.joinselect(queryExisting);

        List<string> existingQrCodes = new List<string>();
        if (dsOld != null && dsOld.Tables.Count > 0 && dsOld.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow row in dsOld.Tables[0].Rows)
            {
                existingQrCodes.Add(row["sub_carton"].ToString());
            }
        }

        string responseJson;
        if (existingQrCodes.Count > 0)
        {
            var duplicates = existingQrCodes.Select(existingQr => new
            {
                qrcode = existingQr,
                msg = "Already exists"
            }).ToList();

            responseJson = JsonConvert.SerializeObject(new
            {
                status = false,
                Message = "failed.",
                duplicates
            });
        }
        else
        {
            responseJson = JsonConvert.SerializeObject(new
            {
                status = true,
                Message = "Success"
            });
        }

        Response.ContentType = "application/json";
        Response.Write(responseJson);
        Response.End();
    }



}
