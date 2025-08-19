using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using iTextSharp.text.html.simpleparser;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json, data = "", id = "", type = "", attachment = "";
    static string querry;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Reading the raw JSON data from the body of the request
        string requestBody = new StreamReader(Request.InputStream).ReadToEnd();

        // Deserialize the JSON into an object
        dynamic jsonData = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);

        if (jsonData == null || jsonData.attachment == null || jsonData.attachment.Count == 0)
        {
              string Json = "{\"status\":false, \"Message\":\"No data found!\"}";
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        string id = jsonData.id != null ? jsonData.id.ToString() : "";
        string type = jsonData.type != null ? jsonData.type.ToString() : "";
        var attachment = jsonData.attachment;

        // Set folder path
        string folder = "/uploads/ticket_attachment/" + type + "/" + id + "/";

        // Create the directory if it doesn't exist
        string serverFolderPath = Server.MapPath(folder);
        if (!Directory.Exists(serverFolderPath))
        {
            Directory.CreateDirectory(serverFolderPath);
        }

        bool isSuccess = true;
        StringBuilder responseMessage = new StringBuilder();

        // Loop through each attachment and save it
        foreach (var image in attachment)
        {
            string imgData = image.data;  // base64 string of the image
            string imageName = image.attachment;  // Image name

            if (!string.IsNullOrEmpty(imgData) && !string.IsNullOrEmpty(imageName))
            {
                try
                {
                    byte[] imgBytes = Convert.FromBase64String(imgData);
                    string imagePath = Path.Combine(serverFolderPath, imageName); // Generate full path

                    // Save the byte array as an image file
                    File.WriteAllBytes(imagePath, imgBytes);
                }
                catch (Exception ex)
                {
                    isSuccess = false;
                    responseMessage.Append("Error uploading image: ").Append(imageName).Append(". ");
                }
            }
        }

        // Prepare response JSON
        string responseJson = isSuccess
            ? "{\"status\":true, \"Message\":\"Images uploaded successfully.\"}"
            : "{\"status\":false, \"Message\":\"" + responseMessage.ToString() + "\"}";

        Response.ContentType = "application/json";
        Response.Write(responseJson);
        Response.End();
    }

}
