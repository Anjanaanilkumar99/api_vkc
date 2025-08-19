using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
     string querry, task_id, status;
   
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getdata();
    }

    public void getdata()
    {

        string querry1 = @"SELECT n.*, e.name FROM tbl_flutter_notification n
LEFT JOIN tbl_employee e ON n.user_id = e.id
where n.delete_status=0 order by id desc";

        DataSet ds = cc.joinselect(querry1);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string imagePath = ds.Tables[0].Rows[i]["image"].ToString() ?? "";
                string path = imagePath != ""
                    ? "https://" + HttpContext.Current.Request.Url.Authority + "/uploads/push_notification/" + imagePath
                    : "";
                json += "{'date':'" + ds.Tables[0].Rows[i]["date"].ToString() +
         "','id':'" + ds.Tables[0].Rows[i]["id"].ToString() +
         "','title':'" + ds.Tables[0].Rows[i]["title"].ToString().Replace("\"", "") +
         "','description':'" + ds.Tables[0].Rows[i]["description"].ToString().Replace("\"", "") +
         "','image':'" + ds.Tables[0].Rows[i]["image"].ToString() +
         "','image_path':'" + path +
         "','user_type':'" + ds.Tables[0].Rows[i]["user_type"].ToString() +
         "','user_id':'" + ds.Tables[0].Rows[i]["user_id"].ToString() +
         "','notification_type':'" + ds.Tables[0].Rows[i]["notification_type"].ToString() +
         "','created_by':'" + ds.Tables[0].Rows[i]["created_by"].ToString() +
         "','emp_name':'" + ds.Tables[0].Rows[i]["name"].ToString() + "'},";


            }
            json = json.TrimEnd(','); 
            json += "]}";

            json = json.Replace("'", "\""); 
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            json = "{'status':false,'Message' :'No data found!'}";
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}