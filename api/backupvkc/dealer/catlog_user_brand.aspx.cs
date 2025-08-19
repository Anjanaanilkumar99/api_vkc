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

    public class DataResponse
    {
        public string user_id { get; set; }
        public string user_type { get; set; }
        public string brand_id { get; set; }
        public string addedon { get; set; }
    }

    public void Insert()
    {
        try
        {
            // Read the input JSON
            string bodyText;
            using (var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream))
            {
                bodyText = bodyStream.ReadToEnd();
            }
            string json = bodyText;
            string destinationTableName = "tbl_catlog_user_brand";

            // Deserialize the input JSON into a list of DataResponse objects
            var dataList = JsonConvert.DeserializeObject<List<DataResponse>>(json);

            // Convert the list to a DataTable
            DataTable dataTable = ConvertListToDataTable(dataList);

            // Get distinct brand_ids from the input data
            var brand_idList = dataList.Select(data => data.brand_id).Distinct().ToList();
            string brand_ids = string.Join("','", brand_idList);

            // Loop through each DataResponse item and process the data
            foreach (var item in dataList)
            {
                string query = @"SELECT brand_id FROM tbl_catlog_user_brand WHERE user_id = '" + item.user_id + "' AND brand_id = '" + item.brand_id + "'";

                DataSet ds = cc.joinselect(query);

                // If brand_id exists, remove it from the DataTable
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    string brand_idToDelete = ds.Tables[0].Rows[0]["brand_id"].ToString();

                    // Remove rows from the DataTable where brand_id matches
                    for (int i = dataTable.Rows.Count - 1; i >= 0; i--)
                    {
                        if (dataTable.Rows[i]["brand_id"].ToString() == brand_idToDelete)
                        {
                            dataTable.Rows.RemoveAt(i);
                        }
                    }

                }
            }

            // Insert the remaining data in the DataTable into the database
            SaveDataTableToDatabase(dataTable, destinationTableName);

            // Return the JSON response
            string responseJson = JsonConvert.SerializeObject(new
            {
                status = true,
                Message = "Data added successfully."
            });

            Response.Write(responseJson);
            HttpContext.Current.ApplicationInstance.CompleteRequest(); // Corrected this line
        }
        catch (Exception ex)
        {
            string responseJson = JsonConvert.SerializeObject(new
            {
                status = false,
                Message = "failed.",
                Error = ex.Message
            });

            Response.Write(responseJson);
            HttpContext.Current.ApplicationInstance.CompleteRequest(); // Corrected this line
        }
    }

    public DataTable ConvertListToDataTable(List<DataResponse> dataList)
    {
        var dataTable = new DataTable();

        dataTable.Columns.Add(new DataColumn("user_id", typeof(string)));
        dataTable.Columns.Add(new DataColumn("user_type", typeof(string)));
        dataTable.Columns.Add(new DataColumn("brand_id", typeof(string)));
        dataTable.Columns.Add(new DataColumn("addedon", typeof(DateTime)));

        foreach (var item in dataList)
        {
            var row = dataTable.NewRow();
            row["user_id"] = item.user_id;
            row["user_type"] = item.user_type;
            row["brand_id"] = item.brand_id;
            row["addedon"] = DateTime.Now;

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
                objbulk.ColumnMappings.Add("user_id", "user_id");
                objbulk.ColumnMappings.Add("user_type", "user_type");
                objbulk.ColumnMappings.Add("brand_id", "brand_id");
                objbulk.ColumnMappings.Add("addedon", "addedon");
                objbulk.WriteToServer(dataTable);
            }
        }
    }
}
