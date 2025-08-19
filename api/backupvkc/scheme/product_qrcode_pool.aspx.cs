using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;
using System.Configuration;
using System.IO;
using System.Web;
using System.Linq;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        // Set the response to avoid unnecessary HTML being added
        Response.Clear();
        Response.ContentType = "application/json";

        Insert();
    }

    // Override the Render method to suppress HTML output
    public override void RenderControl(System.Web.UI.HtmlTextWriter writer)
    {
        // Do nothing here to prevent HTML rendering
    }

    //private void RespondWithJson(bool status, string message)
    //{
    //    var response = new
    //    {
    //        status = status,
    //        Message = message
    //    };

    //    string json = JsonConvert.SerializeObject(response);

    //    Response.Write(json);
    //    // Use CompleteRequest to end the response without throwing a ThreadAbortException
    //    HttpContext.Current.ApplicationInstance.CompleteRequest();
    //}

    public class DataResponse
    {
        public string qr_code { get; set; }
        public string addedby { get; set; }
        public string addedtype { get; set; }
        public string uniqueid { get; set; }
    }

    public void Insert()
    {
        try
        {
            string bodyText;
            using (var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream))
            {
                bodyText = bodyStream.ReadToEnd();
            }
            string json = bodyText; string destinationTableName = "tbl_product_qrcode_pool";


                var dataList = JsonConvert.DeserializeObject<List<DataResponse>>(json);
                DataTable dataTable = ConvertListToDataTable(dataList);


                //check qrcode exist in db or not

                //get all qrcode by coma seperate
                var qr_codes = dataList.Select(data => data.qr_code).Distinct().ToList();
                string qr_code = string.Join("','", qr_codes);

                //find and delete qrcode exist in db
                string query = @"SELECT distinct qr_code FROM tbl_product_qrcode_pool WHERE qr_code in('" + qr_code + "')";
                DataSet ds = cc.joinselect(query);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dataRow in ds.Tables[0].Rows)
                    {
                        string qrCodeToDelete = dataRow["qr_code"].ToString();

                        // Find all rows in the DataTable that contain the qr_code and delete them
                        for (int i = dataTable.Rows.Count - 1; i >= 0; i--)
                        {
                            if (dataTable.Rows[i]["qr_code"].ToString() == qrCodeToDelete)
                            {
                                dataTable.Rows.RemoveAt(i);
                            }
                        }
                    }
                }


                SaveDataTableToDatabase(dataTable, destinationTableName);


                string responseJson;
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    responseJson = JsonConvert.SerializeObject(new
                    {
                        status = false,
                        Message = "QR already scanned.",
                        duplicates = ds.Tables[0]
                    });
                }
                else
                {
                    responseJson = JsonConvert.SerializeObject(new
                    {
                        status = true,
                        Message = "Data added successfully."
                    });
                }

                Response.ContentType = "application/json";
                Response.Write(responseJson);
                Response.End();


          
        }
        catch (Exception ex)
        {
            string responseJson;
            responseJson = JsonConvert.SerializeObject(new
            {
                status = false,
                Message = "Something went wrong."
            });
        }
    }
    public DataTable ConvertListToDataTable(List<DataResponse> dataList)
    {
        var dataTable = new DataTable();

        dataTable.Columns.Add(new DataColumn("qr_code", typeof(string)));
        dataTable.Columns.Add(new DataColumn("subdealer", typeof(int)));
        dataTable.Columns.Add(new DataColumn("dealer", typeof(int)));
        dataTable.Columns.Add(new DataColumn("retailer", typeof(int)));
        dataTable.Columns.Add(new DataColumn("addedon", typeof(DateTime)));
        dataTable.Columns.Add(new DataColumn("addedby", typeof(string)));
        dataTable.Columns.Add(new DataColumn("addedtype", typeof(string)));
        dataTable.Columns.Add(new DataColumn("uniqueid", typeof(string)));

        foreach (var item in dataList)
        {
            var row = dataTable.NewRow();
            row["qr_code"] = item.qr_code;
            row["subdealer"] = 0;
            row["dealer"] = 0;
            row["retailer"] = 0;
            row["addedon"] = DateTime.Now;
            row["addedby"] = item.addedby;
            row["addedtype"] = item.addedtype;
            row["uniqueid"] = item.uniqueid;

            dataTable.Rows.Add(row);
        }

        return dataTable;
    }

    public void SaveDataTableToDatabase(DataTable dataTable, string destinationTableName)
    {
        string sqlconn = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        using (SqlConnection con = new SqlConnection(sqlconn))
        {
            using (SqlBulkCopy objbulk = new SqlBulkCopy(con))
            {
                objbulk.DestinationTableName = destinationTableName;
                con.Open();
                objbulk.ColumnMappings.Add("qr_code", "qr_code");
                objbulk.ColumnMappings.Add("subdealer", "subdealer");
                objbulk.ColumnMappings.Add("dealer", "dealer");
                objbulk.ColumnMappings.Add("retailer", "retailer");
                objbulk.ColumnMappings.Add("addedon", "addedon");
                objbulk.ColumnMappings.Add("addedby", "addedby");
                objbulk.ColumnMappings.Add("addedtype", "addedtype");
                objbulk.ColumnMappings.Add("uniqueid", "uniqueid");
                objbulk.WriteToServer(dataTable);
            }
        }
    }

}
