using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    CommFuncs CommFuncs = new CommFuncs();
    string json;
    static string querry;
    string name = "", mobile = "",email="",location="",district="",state="",no_of_emp="";
    string id = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        string uname = "", id = "", type = "";
        id = Request.Form["id"].ToString();
        uname = Request.Form["uname"].ToString();
        type = Request.Form["type"].ToString();
        getdata(id,uname,type);       
    }
    public void getdata(string id,string uname,string type)
    {
        string querry1 = @"SELECT  * FROM tbl_sales_admin_login WHERE username='"+uname+"' and type='"+type+"' and id='"+id+"'";
        DataSet ds = cc.joinselect(querry1);        
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'name':'" + ds.Tables[0].Rows[i]["username"].ToString() + "','id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "','mobile':'','email':'','district':'','state':'" + ds.Tables[0].Rows[i]["state"].ToString() + "','active_status':'1','role_id':'4','role':'salesadmin','hierarchy_id':'5','hierarchy':'salesadmin',";
                json += "'privilage':[{'privilage_id': '10','module': 'tickets','menu': 'tickets'}]";               
                json += "},";
            }
            json = json.TrimEnd(',');
            json += "]}";
            ds.Dispose();
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
            json = "{'status':false,'Message' :'No data found!'}";

        ds.Dispose();

        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();

    }

}