using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI;
using DocumentFormat.OpenXml.Drawing.Charts;
using Newtonsoft.Json.Linq;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();

    protected void Page_Load(object sender, EventArgs e)
    {
        getdata();
    }

    public string getdata()
    {
        string json = "";

        // Read the JSON input
        string requestBody = new StreamReader(Request.InputStream).ReadToEnd();

        if (string.IsNullOrWhiteSpace(requestBody))
        {
            return "{\"status\":false,\"Message\":\"Invalid request data!\"}";
        }

        // Parse JSON input as an array
        JArray requestData = JArray.Parse(requestBody);

        if (requestData.Count == 0)
        {
            return "{\"status\":false,\"Message\":\"No data provided!\"}";
        }

        // Construct WHERE conditions
        string query = "SELECT * FROM tbl_sap_stock_new WHERE ";

        List<string> conditions = new List<string>();

        foreach (JObject obj in requestData)
        {
          
            List<string> subConditions = new List<string>();

          


            if (obj["art_no"] != null)
            {
                subConditions.Add("art_no = '" + obj["art_no"].ToString() + "'");
            }
            if (obj["subcat_sapcode"] != null)
            {
                subConditions.Add("subcat_sapcode = '" + obj["subcat_sapcode"].ToString() + "'");
            }
            if (obj["color_sapcode"] != null)
            {
                subConditions.Add("color_sapcode = '" + obj["color_sapcode"].ToString() + "'");
            }
            //if (obj["size_sapcode"] != null)
            //{
            //    subConditions.Add("size_sapcode = '" + obj["size_sapcode"].ToString() + "'");
            //}
            if (obj["size"] != null)
            {
                subConditions.Add("size = '" + obj["size"].ToString() + "'");
            }
            
            if (obj["flag"] != null)
            {
                if (obj["flag"].ToString().ToLower() != "d2r")
                {
                    if (obj["state"] != null)
                    {
                        subConditions.Add("state = '" + obj["state"].ToString() + "'");
                    }
                }

                subConditions.Add("isnull(flag,'') = '" + obj["flag"].ToString() + "'");
            }

            if (subConditions.Count > 0)
            {
                conditions.Add("(" + string.Join(" AND ", subConditions) + ")");
            }
        }

        if (conditions.Count == 0)
        {
            return "{\"status\":false,\"Message\":\"Invalid filter criteria!\"}";
        }

        query += string.Join(" OR ", conditions);

        // Execute query
        DataSet ds = cc.joinselect(query);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{\"status\":true,\"Message\":\"Success.\",\"data\":[";

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                json += "{\"art_no\":\"" + row["art_no"].ToString() + "\",";
                json += "\"subcat_sapcode\":\"" + row["subcat_sapcode"].ToString() + "\",";
                json += "\"color_sapcode\":\"" + row["color_sapcode"].ToString() + "\",";
                json += "\"size_sapcode\":\"" + row["size_sapcode"].ToString() + "\",";
                json += "\"size\":\"" + row["size"].ToString() + "\",";
                json += "\"state_code\":\"" + row["state_code"].ToString() + "\",";
                json += "\"state\":\"" + row["state"].ToString() + "\",";
                json += "\"stock\":\"" + row["stock"].ToString() + "\",";
                json += "\"sizeCatName\":\"" + row["sizeCatName"].ToString() + "\",";
                json += "\"ItemCode\":\"" + row["ItemCode"].ToString() + "\",";
                json += "\"WhsCode\":\"" + row["WhsCode"].ToString() + "\",";
                json += "\"Price\":\"" + row["Price"].ToString() + "\",";
                json += "\"flag\":\"" + row["flag"].ToString() + "\"},";
            }

            json = json.TrimEnd(',') + "]}"; // Remove last comma and close JSON array properly

            ds.Dispose();
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            ds.Dispose();
            json = "{'status':false,'Message':'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }

        return json;
    }
}
