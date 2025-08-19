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

    public void checkqr()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        List<DataResponse> dataResponses = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);

        var qr_codes = dataResponses.Select(data => new { data.sub_carton, data.user_type }).Distinct().ToList();

        string qr_codeFormatted = string.Join("','", qr_codes.Select(x => x.sub_carton));
        string user_typeFormatted = string.Join("','", qr_codes.Select(x => x.user_type));

        string query = @"SELECT DISTINCT sub_carton 
                     FROM tbl_scheme_transfer 
                     WHERE sub_carton='"+qr_codeFormatted+@"' 
                         AND user_type='"+user_typeFormatted+@"'";
    
    DataSet ds = cc.joinselect(query);

        List<string> existingQrCodes = new List<string>();
        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow row in ds.Tables[0].Rows)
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
