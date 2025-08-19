using Newtonsoft.Json;
using RestClient.Net.Abstractions;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for Push_order_to_sap
/// </summary>
public class Push_order_to_sap
{
    Country_DAL cc = new Country_DAL();
    Getserverdate serverdate = new Getserverdate();
    public Push_order_to_sap()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public string PushSingleOrder(string order_no)
    {
        try
        {
            string querry = "", json = "", search = "";

            string date = serverdate.time().ToString();

            querry = @"
select FORMAT (addedon, 'yyyy-MM-dd')addedon
,case when user_type='dealer' then isnull((select code from tbl_dealers where id=e.user_id),'') 
      when  user_type='subdealer' then isnull((select code from tbl_subdealers where id=e.user_id),'') end code
,enquiry_no,sap_itemcode,dealer_approved_quantity,sap_whscode
from tbl_catlog_product_enquiry e
where enquiry_no='" + order_no + @"' and general_status='processed' and dealer_approved_quantity>0 and (sap_status<>'success' or sap_status is null or sap_status='')
";
            DataSet ds = cc.joinselect(querry);
            DataTable dt1 = ds.Tables[0];
            if (dt1.Rows.Count > 0)
            {

                json += "{";
                json += "'DocumentDate':'" + dt1.Rows[0]["addedon"].ToString() + "'";
                json += ",'DocumentDueDate':'" + dt1.Rows[0]["addedon"].ToString() + "'";
                json += ",'CustomerCode':'" + dt1.Rows[0]["code"].ToString() + "'";
                json += ",'Remarks':''";
                json += ",'ParivarOrderId':'" + dt1.Rows[0]["enquiry_no"].ToString() + "'";
                json += ",'LineItems':[";
                int chk = 0;
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    chk++;
                    json += "{";
                    json += "'ItemCode':'" + dt1.Rows[i]["sap_itemcode"].ToString() + "'";
                    json += ",'Quantity':" + dt1.Rows[i]["dealer_approved_quantity"].ToString() + "";
                    json += ",'WarehouseCode':'" + dt1.Rows[i]["sap_whscode"].ToString() + "'";
                    json += ",'ParivarOrderId':'" + dt1.Rows[i]["enquiry_no"].ToString() + "'";
                    json += ",'ParivarLineId':'" + (i + 1) + "'";
                    json += "},";
                }
                if (chk > 0)
                {
                    json = json.Remove(json.Length - 1);
                }
                json += "]";
                json += "}";

            }
            else
            {
                //Response.Write("nodata");
            }
            json = json.Replace("'", "\"");




            var result = ApiCall(json, "sales-order");

            DataResponse response = JsonConvert.DeserializeObject<DataResponse>(result);

            //HttpContext.Current.Response.Write(" " + json+"<br/><br/>");

            querry = "";
          
            querry += " update tbl_catlog_product_enquiry set sap_status='" + response.status + "'";
            querry += ",sap_status_code='" + response.requestId + "',sap_message='" + response.message.Replace("'", "`") + "',sap_date=getdate()";
            querry += ",sap_update_from='Auto Sync'";
            querry += " where enquiry_no='" + response.parivarId + "' and isnull(sap_status,'')=''  ";

            querry += " insert into tbl_catlog_product_enquiry_sap_response(status, message, refkey, miplkey, addedon,sap_update_from) ";
            querry += " values('" + response.status + "', '" + response.message.Replace("'", "`") + "', '" + response.parivarId + "', '" + response.requestId + "', getdate(),'Auto Sync') ";
            
            int c = cc.Insert(querry);

           // HttpContext.Current.Response.Write("asdsadasd: "+ result);
          

            return ""+ response.status;
        }
        catch (Exception e)
        {
            return "error";
        }
    }

    public class DataResponse
    {
        public string parivarId;
        public string status;
        public string requestId;
        public string message;
        public string timestamp;
        //public List<Data> data;
    }


    public class Data
    {
        public int status;
        public string message;
        public string refkey;
        public string miplkey;
    }

    public string ApiCall(string postData, string api)
    {

        string apiUrl = "http://117.247.179.120:9050/parivar-api/v2/";
        //string apiUrl = "http://117.247.179.120:9099/parivar-api";


        var httpWebRequest = (HttpWebRequest)WebRequest.Create(apiUrl + "/" + api);

        var Paramdata = Encoding.ASCII.GetBytes(postData);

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