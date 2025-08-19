using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;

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
       
        public string quantity;
        public string collectionagent_id;  
        public string retailer_id;  
        public string image;
        public string data;
        public string id;
        public string scheme_id;
        public string weight;
      
    }
    public void insert()
    {
        string quantity = HttpContext.Current.Request.Form["quantity"];
        string collectionagent_id = HttpContext.Current.Request.Form["collectionagent_id"];
        string retailer_id = HttpContext.Current.Request.Form["retailer_id"];
        string scheme_id = HttpContext.Current.Request.Form["scheme_id"];
        string weight = HttpContext.Current.Request.Form["weight"];
        HttpPostedFile imageFile = HttpContext.Current.Request.Files["image"];

        string json = "";
        int pro_id = 0;
        bool isSuccess = true;
        StringBuilder responseMessage = new StringBuilder();

        if (!string.IsNullOrEmpty(quantity) && !string.IsNullOrEmpty(collectionagent_id) &&
            !string.IsNullOrEmpty(retailer_id) && !string.IsNullOrEmpty(scheme_id) && imageFile != null && imageFile.ContentLength > 0)
        {
            try
            {
                string folder = "/uploads/collection_agent/";
                string serverFolderPath = HttpContext.Current.Server.MapPath(folder);

                if (!Directory.Exists(serverFolderPath))
                {
                    Directory.CreateDirectory(serverFolderPath);
                }

                string imageName = Path.GetFileName(imageFile.FileName);
                string filePath = Path.Combine(serverFolderPath, imageName);
                string dbFilePath = folder + imageName;

                imageFile.SaveAs(filePath); // Save the uploaded file

                // Begin DB Transaction
                string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        string querryInsert = @"INSERT INTO tbl_retailer_scheme2025_returncollected 
                        (quantity, collectionagent_id, retailer_id, image, added_on, scheme_id,weight) 
                        VALUES (@quantity, @collectionagent_id, @retailer_id, @image, GETDATE(), @scheme_id,@weight)";

                        using (SqlCommand cmdInsert = new SqlCommand(querryInsert, conn, transaction))
                        {
                            cmdInsert.Parameters.AddWithValue("@quantity", quantity);
                            cmdInsert.Parameters.AddWithValue("@collectionagent_id", collectionagent_id);
                            cmdInsert.Parameters.AddWithValue("@retailer_id", retailer_id);
                            cmdInsert.Parameters.AddWithValue("@image", imageName); // save only name
                            cmdInsert.Parameters.AddWithValue("@scheme_id", scheme_id);
                            cmdInsert.Parameters.AddWithValue("@weight", weight);

                            int status = cmdInsert.ExecuteNonQuery();

                            if (status > 0)
                            {
                                // Get last inserted ID
                                string query2 = @"SELECT TOP 1 id FROM tbl_retailer_scheme2025_returncollected 
                                WHERE quantity = @quantity AND retailer_id = @retailer_id 
                                AND collectionagent_id = @collectionagent_id AND scheme_id = @scheme_id
                                ORDER BY id DESC";

                                using (SqlCommand cmdGetId = new SqlCommand(query2, conn, transaction))
                                {
                                    cmdGetId.Parameters.AddWithValue("@quantity", quantity);
                                    cmdGetId.Parameters.AddWithValue("@retailer_id", retailer_id);
                                    cmdGetId.Parameters.AddWithValue("@collectionagent_id", collectionagent_id);
                                    cmdGetId.Parameters.AddWithValue("@scheme_id", scheme_id);
                                    cmdGetId.Parameters.AddWithValue("@weight", weight);

                                    object result = cmdGetId.ExecuteScalar();
                                    if (result != null)
                                    {
                                        pro_id = Convert.ToInt32(result);
                                    }
                                }

                                string getPendingRows = @"SELECT TOP " + quantity + @" id 
                                FROM tbl_scheme_transfer 
                                WHERE user_id = @user_id AND user_type = 'retailer' 
                                AND return_status = 'pending' AND scheme_id = @scheme_id
                                 AND return_pair IS NOT NULL 
                                AND return_pair != 0
                                ORDER BY id ASC";

                           

                                using (SqlCommand cmdSelect = new SqlCommand(getPendingRows, conn, transaction))
                                {
                                    cmdSelect.Parameters.AddWithValue("@user_id", retailer_id);
                                    cmdSelect.Parameters.AddWithValue("@scheme_id", scheme_id);

                                    SqlDataAdapter da = new SqlDataAdapter(cmdSelect);
                                    DataSet dsPending = new DataSet();
                                    da.Fill(dsPending);

                                    if (dsPending.Tables.Count > 0 && dsPending.Tables[0].Rows.Count > 0)
                                    {
                                        foreach (DataRow row in dsPending.Tables[0].Rows)
                                        {
                                            string rowId = row["id"].ToString();

                                            string updateQuery = @"UPDATE tbl_scheme_transfer 
                                            SET claim_id = @claim_id, claim_date = GETDATE(), return_status = 'collected' 
                                            WHERE id = @id";

                                            using (SqlCommand cmdUpdate = new SqlCommand(updateQuery, conn, transaction))
                                            {
                                                cmdUpdate.Parameters.AddWithValue("@claim_id", pro_id);
                                                cmdUpdate.Parameters.AddWithValue("@id", rowId);
                                                cmdUpdate.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }

                                transaction.Commit();
                                json = "{'status':true,'Message':'Data added successfully.'}";
                            }
                            else
                            {
                                transaction.Rollback();
                                isSuccess = false;
                                responseMessage.Append("Failed to insert product data.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        isSuccess = false;
                        responseMessage.Append("Transaction error: ").Append(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                isSuccess = false;
                responseMessage.Append("Error uploading image: ").Append(ex.Message);
            }
        }
        else
        {
            isSuccess = false;
            responseMessage.Append("Missing one or more required fields.");
        }

        if (!isSuccess)
        {
            json = "{'status':false,'Message':'" + responseMessage.ToString() + "'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}