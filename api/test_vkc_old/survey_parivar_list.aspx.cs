using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class api_view_state : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, country;
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
            Data();
    }

    public void Data()
    {
        string key = "";
        if (Request.Form["visibility"] != null)
        {
            key = " and visibility="+ Request.Form["visibility"].ToString();
        }
        else
        {
            key = " and visibility=1";
        }
        if (Request.Form["state"] != null)
        {
            if (Request.Form["state"].ToString().ToLower() == "kerala")
            {
                //key += " and id in (7,8,9)";
                key += " and id in (13)";

            }
            else if (Request.Form["state"].ToString().ToLower() == "gujarat")
            {
                key += " and id in (2,3,9) ";
            }
            else if (Request.Form["state"].ToString().ToLower() == "karnataka")
            {
                key += " and id in (13) ";
               // key += " and id in (2,5) ";
            }
            else if (Request.Form["state"].ToString().ToLower() == "west bengal")
            {
                key += " and id in (13) ";
                // key += " and id in (2,5) ";
            }
            else if (Request.Form["state"].ToString().ToLower() == "madhya pradesh")
            {
                key += " and id in (2,3,9) ";
            }
            else if (Request.Form["state"].ToString().ToLower() == "tamilnadu")
            {
                //key += " and id in (6,9,10)";
                //key += " and id in (7)";
                key += " and id in (12,13)";
            }
            else if (Request.Form["state"].ToString().ToLower() == "andhra pradesh")
            {
                key += " and id in (2,5,9)";
            }
            else if (Request.Form["state"].ToString().ToLower() == "maharashtra")
            {
                key += " and id in (2,3,9)";
            }
            else if (Request.Form["state"].ToString().ToLower() == "punjab" ||
Request.Form["state"].ToString().ToLower() == "rajasthan" ||
Request.Form["state"].ToString().ToLower() == "delhi" ||
Request.Form["state"].ToString().ToLower() == "haryana" ||
Request.Form["state"].ToString().ToLower() == "jammu & kashmir" ||
Request.Form["state"].ToString().ToLower() == "uttarakhand" ||
Request.Form["state"].ToString().ToLower() == "himachal pradesh")
            {
                key += " and id in (1,2,9)";
            }
            else
            {
                key += " and id in (1,2)";
            }                
        }

        querry = " select id,name from vkcparivar.tbl_survey where (1=1) " + key;
        querry += "  order by id asc";
        DataSet ds = cc.joinselect(querry);

        //Response.Write(querry);

        if (ds.Tables[0].Rows.Count > 0)
        {
            json += "{'status':true,'Message':'success','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "'";
                json += ",'survey':'" + ds.Tables[0].Rows[i]["name"].ToString() + "'";
                json += "},";
            }
            json = json.Remove(json.Length - 1);
            json += "]}";
        }
        else
        {
            json = "{'status':false,'Message' :'No data found !'}";
        }


        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}