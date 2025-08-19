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

    }

    public void checkqr()
    {
        // Read the request body
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        // Deserialize the JSON into a list of DataResponse objects
        List<DataResponse> dataResponses = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);

        // Extract distinct QR codes and user types
        var qr_codes = dataResponses.Select(data => new { data.qr_code, data.user_type }).Distinct().ToList();

        // Prepare a formatted list for the SQL query
        string qr_codeFormatted = string.Join("','", qr_codes.Select(x => x.qr_code));
        string user_typeFormatted = string.Join("','", qr_codes.Select(x => x.user_type));

        // SQL query to check for existing QR codes and user types in the database
        string query = @"SELECT DISTINCT sub_carton 
                     FROM tbl_scheme_transfer 
                     WHERE sub_carton IN ('" + qr_codeFormatted + @"') 
                         AND user_type IN('" + user_typeFormatted + "')";
    
    DataSet ds = cc.joinselect(query);

        // Collect existing QR codes from the database
        List<string> existingQrCodes = new List<string>();
        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                existingQrCodes.Add(row["sub_carton"].ToString());
            }
        }

        // Prepare the response JSON
        string responseJson;
        if (existingQrCodes.Count > 0)
        {
            // If QR codes exist, send a failure response with duplicates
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
            // If no QR codes exist, send a success response
            responseJson = JsonConvert.SerializeObject(new
            {
                status = true,
                Message = "Success"
            });
        }

        // Send the JSON response
        Response.ContentType = "application/json";
        Response.Write(responseJson);
        Response.End();
    }



}
