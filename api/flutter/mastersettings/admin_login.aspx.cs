using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data;
using System.IO;
//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    CommFuncs com = new CommFuncs();

    string json;
    static string querry;

    protected void Page_Load(object sender, EventArgs e)
    {
        string data = "";
        if (Request.Form["data"] != null)
        {
            try
            {
                data = EncodeDecode.base64Decode(Request.Form["data"]);
            }
            catch (Exception ex)
            {
                json = "{'status':false,'Message' :'Oops! Something went wrong!'}";

                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
                return;
            }


            string username = data.Split('&')[0].Replace("username=", "").Replace("amp;", "&");
            string password = data.Split('&')[1].Replace("password=", "").Replace("amp;", "&");
            //  string role = data.Split('&')[2].Replace("role=", "");
            getdata(username, password);
            //Response.Write(data);
            //return;
        }

    }


    public void getdata(string username, string password)
    {
        string curdate = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";
        string query = @"
    SELECT s.id, s.username,s.type, s.role_id, s.enc_key, s.enc_key_date, r.name AS role, r.hierarchy_id
    FROM tbl_subadmin s
    INNER JOIN tbl_flutter_role r ON r.id = s.role_id
    WHERE s.username = '" + username + "'  AND s.password = '" + password + "' AND s.delete_status = 0";

      
    DataSet ds = cc.joinselect(query);
     
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["enc_key_date"].ToString()) &&
                DateTime.Parse(ds.Tables[0].Rows[0]["enc_key_date"].ToString()).ToString("yyyy-MM-dd") == DateTime.Parse(curdate).ToString("yyyy-MM-dd"))
            {
                json = "{'status':true,'Message' :'Successfully logged in','data':[";
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    json += "{'role':'" + ds.Tables[0].Rows[i]["role"].ToString() +
                            "','enc_key':'" + ds.Tables[0].Rows[i]["enc_key"].ToString() +
                              "','type':'" + ds.Tables[0].Rows[i]["type"].ToString() +

                            "','hierarchy_id':'" + ds.Tables[0].Rows[i]["hierarchy_id"].ToString() + "'},";
                }
                json = json.TrimEnd(',');
                json += "]}";
            }
            else
            {
                var tok = com.generate_tocken();
                json = "{'status':true,'Message' :'Successfully logged in','data':[";
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string updateQuery = "UPDATE tbl_subadmin SET enc_key = '" + tok + "', enc_key_date = '" + curdate + "' WHERE id = '" + ds.Tables[0].Rows[i]["id"].ToString() + "'";
                    int status1 = cc.Insert(updateQuery);
                    json += "{'role':'" + ds.Tables[0].Rows[i]["role"].ToString() +
                            "','enc_key':'" + tok +
                            "','hierarchy_id':'" + ds.Tables[0].Rows[i]["hierarchy_id"].ToString() + "'},";
                }
                json = json.TrimEnd(',');
                json += "]}";
            }
        }
        else
        {
            json = "{'status':false,'Message' :'User does not exist'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}