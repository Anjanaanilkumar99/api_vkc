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
    string json, data = "", id = "", type = "", img_name = "";
    static string querry;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Reading the raw JSON data from the body of the request
        string requestBody = new StreamReader(Request.InputStream).ReadToEnd();

        // Deserialize the JSON into an object
        dynamic jsonData = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);

        if (jsonData == null || jsonData.images == null || jsonData.images.Count == 0)
        {
            json = "{'status':false, 'Message':'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        if (jsonData.data != null)
        {
            data = jsonData.data;
        }
        if (jsonData.id != null)
        {
            id = jsonData.id;
        }
        if (jsonData.type != null)
        {
            type = jsonData.type;
        }

        string folder = "";

        if (type == "attachment")
        {
            folder = "/uploads/task_attachment/" + id;
        }

        if (type == "push_notification")
        {
            folder = "/uploads/push_notification/" + id;
        }

        // Create the directory if it doesn't exist
        if (!Directory.Exists(Server.MapPath(folder)))
        {
            Directory.CreateDirectory(Server.MapPath(folder));
        }

        // Track success status for all images
        bool isSuccess = true;
        StringBuilder responseMessage = new StringBuilder();

        // Loop through each image in the `images` array and save it
        foreach (var image in jsonData.images)
        {
            string imgData = image.data;  // base64 string of the image
            string imageName = image.img_name;  // Image name

            if (!string.IsNullOrEmpty(imgData) && !string.IsNullOrEmpty(imageName))
            {
                try
                {
                    byte[] imgBytes = Convert.FromBase64String(imgData);

                    string imagePath = folder + "/" + imageName; // Generate image path
                    string savePath = Server.MapPath(imagePath);

                    // Save the byte array as an image file
                    File.WriteAllBytes(savePath, imgBytes);
                }
                catch (Exception ex)
                {
                    isSuccess = false;
                    responseMessage.Append("Error uploading image: " + imageName + ". ");
                }
            }
        }

        // Set the message once based on the success status
        if (isSuccess)
        {
            json = "{'status':true,'Message':' Images uploaded successfully.'}";
        }
        else
        {
            json = "{'status':false,'Message':'" + responseMessage.ToString() + "'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}
