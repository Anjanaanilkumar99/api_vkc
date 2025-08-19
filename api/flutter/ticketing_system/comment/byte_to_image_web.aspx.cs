using System;
using System.Collections.Generic;
using System.IO;
using System.Web;

public partial class api_country_add : System.Web.UI.Page
{
    protected void UploadFile(object sender, EventArgs e)
    {
        if (Request.Files.Count > 0)
        {
            List<object> uploadedFiles = new List<object>();

            foreach (string file in Request.Files)
            {
                HttpPostedFile postedFile = Request.Files[file];
                string filePath = Server.MapPath("~/Uploads/" + postedFile.FileName);
                postedFile.SaveAs(filePath);

                uploadedFiles.Add(new
                {
                    type = Request.Form["type"],
                    ticket_comment_id = Request.Form["ticket_comment_id"],
                    attachment_type = Request.Form["attachment_type"],
                    attachments = postedFile.FileName,
                    file_type = Request.Form["file_type"]
                });
            }

            Response.ContentType = "application/json";
            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                status = true,
                message = "File uploaded successfully.",
                data = uploadedFiles
            }));
            Response.End();
        }
        else
        {
            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(new { status = false, message = "No file received." }));
            Response.End();
        }
    }

}
