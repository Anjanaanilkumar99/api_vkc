using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Services.Description;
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
    public void chk_tocken()
    {
        CommFuncs CommFuncs = new CommFuncs();

        string id = "";
        if (Request.Headers["Authorization"] != null)
        {
            id = CommFuncs.get_tocken_details(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
        }


        if (id == "Oops! Tocken Expired!")
        {
            json = "{'status':false,'Message' :'Oops! Tocken Expired!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
        else if (id != "")
        {

        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Unauthorised Access!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
    }
    public class DataResponse
    {
        public string type;

        public string coupon;
        public string prize;
        public string image;
        public string addedon;
        public string user_id;

        public string usertype;
        public string scheme;
        public string coupon_usertype;
        public string prize_type;
        public string modifiedon;
        public string id;


    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        List<DataResponse> DataResponse = JsonConvert.DeserializeObject<List<DataResponse>>(bodyText);
        string json = "";
        string message = "";
        int count = 0;

        foreach (var data in DataResponse)
        {
            string query = "";
            //var imageUrl = "../uploads/coupon/" + data.image;
            var imageUrl = "../uploads/coupon/" + data.coupon_usertype + "/" + data.image;


            if (data.type == "add")
            {
                query = @"
                INSERT INTO tbl_coupon_prizes
                (coupon, prize, image, addedby, addedon, addedtype, scheme, delete_status, coupon_usertype, prize_type) 
                VALUES
                ('" + data.coupon + "', '" + data.prize + "', '"+imageUrl+"', '" + data.usertype + "', GETDATE(), '" + data.usertype + "', '" + data.scheme + "', 0, '" + data.coupon_usertype + "', '" + data.prize_type + "')";
                message = "Data added successfully.";
            }
            else if (data.type == "edit")
            {
                string querry = "UPDATE tbl_coupon_prizes SET";
                bool isFirstField = true;

                if (!string.IsNullOrEmpty(data.coupon))
                {
                    querry += (isFirstField ? " " : ", ") + "coupon = '" + data.coupon + "'";
                    isFirstField = false;
                }

                if (!string.IsNullOrEmpty(data.prize))
                {
                    querry += (isFirstField ? " " : ", ") + "prize = '" + data.prize + "'";
                    isFirstField = false;
                }

                if (!string.IsNullOrEmpty(data.image))
                {
                    querry += (isFirstField ? " " : ", ") + "image = '" + data.image + "'";
                    isFirstField = false;
                }

                if (!string.IsNullOrEmpty(data.modifiedon))
                {
                    querry += (isFirstField ? " " : ", ") + "modifiedon = GETDATE()";
                    isFirstField = false;
                }
                if (!string.IsNullOrEmpty(data.usertype))
                {
                    querry += (isFirstField ? " " : ", ") + "modifiedby = '" + data.usertype + "'";
                    isFirstField = false;
                }
                if (!string.IsNullOrEmpty(data.usertype))
                {
                    querry += (isFirstField ? " " : ", ") + "modifiedtype = '" + data.usertype + "'";
                    isFirstField = false;
                }

                if (!string.IsNullOrEmpty(data.scheme))
                {
                    querry += (isFirstField ? " " : ", ") + "scheme = '" + data.scheme + "'";
                    isFirstField = false;
                }

                if (!string.IsNullOrEmpty(data.coupon_usertype))
                {
                    querry += (isFirstField ? " " : ", ") + "coupon_usertype = '" + data.coupon_usertype + "'";
                    isFirstField = false;
                }

                if (!string.IsNullOrEmpty(data.prize_type))
                {
                    querry += (isFirstField ? " " : ", ") + "prize_type = '" + data.prize_type + "'";
                    isFirstField = false;
                }

                querry += " WHERE id = " + data.id;

                query = querry; // Assign the query to `query` for further processing.
                message = "Data updated successfully.";
            }
            else if (data.type == "delete")
            {
                query = @"UPDATE tbl_coupon_prizes SET delete_status = 1 WHERE id = " + data.id;
                message = "Data deleted successfully.";
            }

            if (!string.IsNullOrEmpty(query)) // Check if query is valid before execution.
            {
                int status = cc.Insert(query);

                if (status > 0)
                {
                    count++;
                }
                else
                {
                    // If any operation fails, return a failed response.
                    json = "{'status':false,'Message' :'Failed to process data.'}";
                    json = json.Replace("'", "\"");
                    Response.ContentType = "application/json";
                    Response.Write(json);
                    Response.End();
                    return;
                }
            }
            else
            {
                continue;
            }
        }

        if (count > 0)
        {
            json = "{'status':true,'Message':'" + message + "'}";
        }
        else
        {
            json = "{'status':false,'Message':'No data was processed.'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }


}


