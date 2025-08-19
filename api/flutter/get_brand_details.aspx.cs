using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using RestClient.Net.Abstractions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    string group_id = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["getdata"] == "1")
        {
            getdata();
        }
    }

    public void getdata()
    {

        DataSet dsq = getexceldata("~/uploads/lite_and_slipons.xlsx");

        DataTable dt = dsq.Tables[0];

        List<Dictionary<string, string>> dataList = new List<Dictionary<string, string>>();

        foreach (DataRow row in dt.Rows)
        {
            var dict = new Dictionary<string, string>();
            foreach (DataColumn col in dt.Columns)
            {
                dict[col.ColumnName] = row[col].ToString();
            }
            dataList.Add(dict);
        }

        var response = new
        {
            status = true,
            Message = "Success.",
            data = dataList
        };

        string json = new JavaScriptSerializer().Serialize(response);
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();


        dsq.Dispose();
            

            //string filePath = Server.MapPath("~/uploads/lite and slipons.xlsx");
            //DataTable dt = new DataTable();
            //dt.Columns.Add("Brand");
            //dt.Columns.Add("Article");

            //if (!File.Exists(filePath))
            //{
            //    string json = "{\"status\": false, \"Message\": \"File not found!\"}";
            //    Response.ContentType = "application/json";
            //    Response.Write(json);
            //    Response.End();
            //    return;
            //}

            //FileInfo file = new FileInfo(filePath);
            //using (ExcelPackage package = new ExcelPackage(file))
            //{
            //    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
            //    if (worksheet == null)
            //    {
            //        string json = "{\"status\": false, \"Message\": \"No worksheet found!\"}";
            //        Response.ContentType = "application/json";
            //        Response.Write(json);
            //        Response.End();
            //        return;
            //    }

            //    int rowCount = worksheet.Dimension.End.Row;

            //    for (int row = 2; row <= rowCount; row++) // Assuming first row is header
            //    {
            //        string brand = worksheet.Cells[row, 1].Text.Trim();
            //        string article = worksheet.Cells[row, 2].Text.Trim();

            //        if (!string.IsNullOrEmpty(brand) || !string.IsNullOrEmpty(article))
            //        {
            //            DataRow dr = dt.NewRow();
            //            dr["Brand"] = brand;
            //            dr["Article"] = article;
            //            dt.Rows.Add(dr);
            //        }
            //    }
            //}

            //if (dt.Rows.Count > 0)
            //{
            //    List<object> dataList = new List<object>();
            //    foreach (DataRow row in dt.Rows)
            //    {
            //        dataList.Add(new
            //        {
            //            art_no = row["Article"].ToString(),
            //            point = "", // Update this logic if needed
            //            brand = row["Brand"].ToString()
            //        });
            //    }

            //    var response = new
            //    {
            //        status = true,
            //        Message = "Success.",
            //        data = dataList
            //    };

            //    string json = new JavaScriptSerializer().Serialize(response);
            //    Response.ContentType = "application/json";
            //    Response.Write(json);
            //    Response.End();
            //}
            //else
            //{
            //    string json = "{\"status\": false, \"Message\": \"No data found!\"}";
            //    Response.ContentType = "application/json";
            //    Response.Write(json);
            //    Response.End();
            //}
        }

        public DataSet getexceldata(string path)
        {
            //checking to whome order taking menu should enable
            string conString = "";
            string excelPath = Server.MapPath(path);
            string strFileType = ".xlsx";
            //Connection String to Excel Workbooks
            if (strFileType.Trim() == ".xls")
            {
                conString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
            }
            else if (strFileType.Trim() == ".xlsx")
            {
                conString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
            }
            string query = "SELECT * FROM [Sheet1$]";
            OleDbConnection conn = new OleDbConnection(conString);
            if (conn.State == ConnectionState.Closed)
                conn.Open();
            OleDbCommand cmd = new OleDbCommand(query, conn);
            OleDbDataAdapter da = new OleDbDataAdapter(cmd);
            DataSet dsq = new DataSet();
            da.Fill(dsq);

            conn.Close();
            conn.Dispose();
            cmd.Dispose();
            da.Dispose();

            return dsq;
        }
    

}