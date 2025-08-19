using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    CommFuncs commFuncs = new CommFuncs();

    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        insert();
    }


    public void insert()
    {
        HttpContext context = HttpContext.Current;
        string json = "";

        try
        {
            string userId = context.Request.Form["user_id"];
            string userType = context.Request.Form["user_type"];
            string schemeId = context.Request.Form["scheme_id"];
            string createdBy = context.Request.Form["created_by"];
            string createdUserType = context.Request.Form["created_usertype"];

            // Step 1: Check if user record exists in tbl_scheme_images
            string checkQuery = "SELECT TOP 1 * FROM tbl_scheme_images WHERE user_id = '" + userId + "'";
            DataSet ds = cc.joinselect(checkQuery);

            DataTable dt = null;
            if (ds != null && ds.Tables.Count > 0)
                dt = ds.Tables[0];
            else
                dt = new DataTable();

            // Step 2: Prepare folder for images
            string folder = "/uploads/scheme_images/" + schemeId;
            string serverFolderPath = context.Server.MapPath(folder);
            if (!Directory.Exists(serverFolderPath))
                Directory.CreateDirectory(serverFolderPath);

            // Step 3: Process images & save names
            string[] imageNamesForDB = new string[5];
            for (int i = 0; i < 5; i++)
            {
                string providedImageName = context.Request.Form["image" + (i + 1)];
                HttpPostedFile file = context.Request.Files["file" + (i + 1)];

                if (!string.IsNullOrEmpty(providedImageName) && file != null && file.ContentLength > 0)
                {
                    string ext = Path.GetExtension(file.FileName);
                    if (!Path.HasExtension(providedImageName))
                        providedImageName += ext;
                }

                imageNamesForDB[i] = providedImageName ?? "";

                if (file != null && file.ContentLength > 0)
                {
                    string physicalFileName = string.IsNullOrEmpty(providedImageName)
                        ? Path.GetFileName(file.FileName)
                        : providedImageName;

                    string savePath = Path.Combine(serverFolderPath, physicalFileName);
                    file.SaveAs(savePath);
                }
            }
            if (dt.Rows.Count > 0)
            {
                DataRow existingRow = dt.Rows[0];

                // For each image, if new name is empty, keep old value
                string img1 = string.IsNullOrEmpty(imageNamesForDB[0]) ? existingRow["image1"].ToString() : imageNamesForDB[0];
                string img2 = string.IsNullOrEmpty(imageNamesForDB[1]) ? existingRow["image2"].ToString() : imageNamesForDB[1];
                string img3 = string.IsNullOrEmpty(imageNamesForDB[2]) ? existingRow["image3"].ToString() : imageNamesForDB[2];
                string img4 = string.IsNullOrEmpty(imageNamesForDB[3]) ? existingRow["image4"].ToString() : imageNamesForDB[3];
                string img5 = string.IsNullOrEmpty(imageNamesForDB[4]) ? existingRow["image5"].ToString() : imageNamesForDB[4];

                string updateQuery = @"
        UPDATE tbl_scheme_images SET 
            image1 = '" + img1 + @"',
            image2 = '" + img2 + @"',
            image3 = '" + img3 + @"',
            image4 = '" + img4 + @"',
            image5 = '" + img5 + @"'
        WHERE user_id = '" + userId + "'";

                cc.Insert(updateQuery);

                json = "{\"status\":true, \"Message\":\"Image updated successfully\"}";
            }

            else
            {
                // Insert new record
                string insertQuery = @"
            INSERT INTO tbl_scheme_images 
            (user_id, user_type, scheme_id, created_by, added_on, delete_status, created_usertype, image1, image2, image3, image4, image5) 
            VALUES 
            ('" + userId + "','" + userType + "','" + schemeId + "','" + createdBy + "', GETDATE(), 0, '" + createdUserType + "', " +
                    "'" + imageNamesForDB[0] + "', '" + imageNamesForDB[1] + "', '" + imageNamesForDB[2] + "', '" + imageNamesForDB[3] + "', '" + imageNamesForDB[4] + "')";

                cc.Insert(insertQuery);

                json = "{\"status\":true, \"Message\":\"Data added successfully.\"}";
            }
        }
        catch (Exception ex)
        {
            json = "{\"status\":false, \"Message\":\"Error: " + ex.Message.Replace("\"", "'") + "\"}";
        }

        context.Response.Clear();
        context.Response.ContentType = "application/json";
        context.Response.Write(json);
        context.Response.Flush();
        context.Response.SuppressContent = true;
        context.ApplicationInstance.CompleteRequest();
    }

}