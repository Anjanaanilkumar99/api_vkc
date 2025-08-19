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
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json,data="",id="",type="", img_name="", coupon_usertype="", attachment1="",data1="", attachment2="",data2="",attachment3="",data3="";
    static string querry;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["data"] != null)
        {
            data = Request.Form["data"];
        }
        if (Request.Form["id"] != null)
        {
            id = Request.Form["id"];
        }
        if (Request.Form["type"] != null)
        {
            type = Request.Form["type"];
        }
        if (Request.Form["img_name"] != null)
        {
            img_name = Request.Form["img_name"];
        }

        if (Request.Form["coupon_usertype"] != null)
        {
            coupon_usertype = Request.Form["coupon_usertype"];
        }

        if (Request.Form["attachment1"] != null)
        {
            attachment1 = Request.Form["attachment1"];
        }
        if (Request.Form["data1"] != null)
        {
            data1 = Request.Form["data1"];
        }

        if (Request.Form["attachment2"] != null)
        {
            attachment2 = Request.Form["attachment2"];
        }
        if (Request.Form["data2"] != null)
        {
            data2 = Request.Form["data2"];
        }

        if (Request.Form["attachment3"] != null)
        {
            attachment3 = Request.Form["attachment3"];
        }
        if (Request.Form["data3"] != null)
        {
            data3 = Request.Form["data3"];
        }

        string folder = "";
        if (type == "banner")
        {
            folder = "../../../uploads/scheme/";
        }
        else if (type == "coupon")
        {
            folder = "../../../uploads/coupon/" + coupon_usertype + "/";
        }
        else if (type == "push_notification")
        {
            folder = "../../../uploads/push_notification/";
        }

        if (!Directory.Exists(Server.MapPath(folder)))
        {
            Directory.CreateDirectory(Server.MapPath(folder));
        }

        if (folder != "")
        {
            byte[] imgBytes = Convert.FromBase64String(data);
            string countryImagePath = folder + "/" + img_name;

            string savePath = Server.MapPath(countryImagePath);
            File.WriteAllBytes(savePath, imgBytes);

            // Define physical path for attachments
            string physicalPath = Server.MapPath("../../../uploads/push_notification/");

            if (!Directory.Exists(physicalPath))
            {
                Directory.CreateDirectory(physicalPath);
            }

            // Save attachment 1
            if (!string.IsNullOrEmpty(data1) && !string.IsNullOrEmpty(attachment1))
            {
                byte[] fileBytes1 = Convert.FromBase64String(data1);
                string attachPath1 = Path.Combine(physicalPath, attachment1);
                File.WriteAllBytes(attachPath1, fileBytes1);
            }

            // Save attachment 2
            if (!string.IsNullOrEmpty(data2) && !string.IsNullOrEmpty(attachment2))
            {
                byte[] fileBytes2 = Convert.FromBase64String(data2);
                string attachPath2 = Path.Combine(physicalPath, attachment2);
                File.WriteAllBytes(attachPath2, fileBytes2);
            }

            if (!string.IsNullOrEmpty(data3) && !string.IsNullOrEmpty(attachment3))
            {
                byte[] fileBytes2 = Convert.FromBase64String(data3);
                string attachPath2 = Path.Combine(physicalPath, attachment3);
                File.WriteAllBytes(attachPath2, fileBytes2);
            }

            if (type == "banner")
            {
                string imagePath = countryImagePath.Replace("../", "").Replace("//", "/").Replace("\\", "/");
                string path = "";
                if (imagePath != "")
                    path = "http://" + HttpContext.Current.Request.Url.Authority + "/" + imagePath;

                json = "{'status':true,'Message' :'Image Uploaded Successfully','data':[{'img':'" + path + "'}]}";
            }
            else
            {
                json = "{'status':true,'Message' :'Image Uploaded Successfully'}";
            }
        }
        else
        {
            json = "{'status':true,'Message' :'folder doesnot exist!'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

    public byte[] imageToByteArray(System.Drawing.Image imageIn)
    {
        MemoryStream ms = new MemoryStream();
        imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
        return ms.ToArray();
    }

    public Image byteArrayToImage(byte[] byteArrayIn)
    {
        MemoryStream ms = new MemoryStream(byteArrayIn);
        Image returnImage = Image.FromStream(ms);
        return returnImage;
    }


}