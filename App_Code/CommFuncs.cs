using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for CommFuncs
/// </summary>
public class CommFuncs
{
    Country_DAL cc = new Country_DAL();

    public CommFuncs()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public int ConvertToInt(Object obj)
        {
            int RetVal = 0;
            try
            {
                if (obj.ToString().Trim() != "")
                    RetVal = int.Parse(obj.ToString());
            }
            catch { }
            return RetVal;
        }
    public Int64 ConvertToInt64(Object obj)
        {
            Int64 RetVal = 0;
            try
            {

                if (obj.ToString().Trim() != "")
                    RetVal = Int64.Parse(obj.ToString());
            }
            catch { }
            return RetVal;
        }


    public double ConvertToNumber_Double(Object obj)
        {
            double RetVal = 0;
            try
            {
                if (obj.ToString().Trim() != "")
                    RetVal = double.Parse(obj.ToString());
            }
            catch { }
            return RetVal;
        }
    public Decimal ConvertToNumber_Dec(Object obj)
        {
            Decimal RetVal = 0;
            try
            {
                if (obj.ToString().Trim() != "")
                    RetVal = Decimal.Parse(obj.ToString());
            }
            catch { }
            return RetVal;
        }
    public String ConvertToString(Object obj)
        {
            String RetVal = "";
            try
            {
                if (String.IsNullOrEmpty(obj.ToString()) == true)
                    RetVal = "";
                else
                    RetVal = obj.ToString();
            }
            catch { RetVal = ""; }
            return RetVal;
        }


    public DateTime FormatDate(String vDate, String vFormat)
    {
        DateTime dt = DateTime.Now;

        try { dt = DateTime.Parse(vDate); }
        catch { }
        try { return DateTime.Parse(dt.ToString(vFormat)); }
        catch { return DateTime.Now; }
    }
    public string generate_tocken()
    {
        // Generate a new GUID
        Guid enc_key = Guid.NewGuid();

        // Format the GUID and add the prefix
        string ordernoString = "tocken" + enc_key.ToString().Replace("-", "").Substring(0, 10);

        // Check if the generated order number exists in the database
        string querry = @"select id from tbl_subadmin where enc_key='" + ordernoString + "' ";
        DataSet ds = cc.joinselect(querry);

        // If a duplicate is found, generate a new order number
        if (ds.Tables[0].Rows.Count > 0)
        {
            return generate_tocken();
        }

        // Return the unique order number
        return ordernoString;
    }
    public string get_tocken_details(string enc_key)
    {
        string querry = @"select * from tbl_subadmin where enc_key='" + enc_key + "'";
        DataSet ds = cc.joinselect(querry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (Convert.ToDateTime(ds.Tables[0].Rows[0]["enc_key_date"].ToString()).ToString("dd-MM-yyyy") == DateTime.Now.ToString("dd-MM-yyyy"))
            {
                return ds.Tables[0].Rows[0]["id"].ToString();
            }
            else
                return "Oops! Tocken Expired!";
        }
        else
            return "";
    }

    public void activity(int task_id, string remark, string type, int addedby, string filename,string taskgroup_id)
    {
        remark = remark.Replace("'", "''");
        type = type.Replace("'", "''");
        filename = filename.Replace("'", "''");
        string querry = @"INSERT INTO tbl_activity (task_id, remark, type,date,addedby,filename,taskgroup_id) 
                          VALUES ('" + task_id + "', '" + remark + "', '" + type + "', GETDATE(),'" + addedby + "','" + filename + "','"+taskgroup_id+"');";
        int status = cc.Insert(querry);

    }

    public void notification(string title, string description, int user_id, int created_by)
    {
        string querry = @"INSERT INTO tbl_flutter_notification (date, title,description,delete_status,user_type,user_id,notification_type,created_by) 
                         VALUES (GETDATE(), '" + title + "', '" + description + "',0,'employee','" + user_id + "','fcm','" + created_by + "');";
        int status = cc.Insert(querry);

    }

    public string ApiCall(string postData, string api)
    {


        //string apiUrl = "https://pushnotification.vkcparivar.com/api/Message/SendMessageAsync";
        //string apiUrl = "https://rlfmc.gitdgtl.com/api/Message/SendMessageAsync";
        //string apiUrl = "http://staggingrlfmc.gitdgtl.com/api/Message/SendMessageAsync";
        string apiUrl = "http://localhost:7273/api/Message/SendMessageAsync";




        var httpWebRequest = (HttpWebRequest)WebRequest.Create(apiUrl);
        //var Paramdata = Encoding.ASCII.GetBytes(postData);
        var Paramdata = Encoding.UTF8.GetBytes(postData);


        //var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(postData);
        //var not_id = (string)jsonObj["content"]["payload"]["type_id"];
        


        httpWebRequest.Method = "POST";
        httpWebRequest.ContentType = "application/json";
        httpWebRequest.ContentLength = Paramdata.Length;
        using (var stream = httpWebRequest.GetRequestStream())
        {
            stream.Write(Paramdata, 0, Paramdata.Length);
        }
        var result = "";
        try
        {
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                result = streamReader.ReadToEnd();
            }
            httpResponse.Close();
        }
        catch (WebException ex)
        {
            var httpResponse = ex.Response as HttpWebResponse;
            if (httpResponse != null)
            {
                if (httpResponse.StatusCode == HttpStatusCode.BadRequest)
                {
                    //// Handle bad request error
                    //Response.Write("Bad request: "+httpResponse.StatusDescription);
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                    }
                    httpResponse.Close();
                }
                else
                {
                    // Handle other HTTP errors
                    // Response.Write("HTTP error: " + httpResponse.StatusCode + "-" + httpResponse.StatusDescription);
                }
            }
            else
            {
                // Handle other types of WebExceptions
                //Response.Write("WebException: " + ex.Message);
            }
        }


        return result;
    }


}