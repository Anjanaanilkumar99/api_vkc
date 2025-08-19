using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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
     string querry;
    string user_id = "", user_type = "",scheme_id="";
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

  
    public void insert()
    {
        if (Request.Form["user_id"] != null)
        {
            user_id = Request.Form["user_id"];
        }
        if (Request.Form["user_type"] != null)
        {
            user_type = Request.Form["user_type"];
        }
        if (Request.Form["scheme_id"] != null)
        {
            scheme_id = Request.Form["scheme_id"];
        }




        string querry1 = "update tbl_scheme_images set is_uploaded_complete=1 where user_id='"+ user_id + "' and user_type='"+user_type+"' and scheme_id='"+ scheme_id + "'";


            int status = cc.Insert(querry1);
            if (status > 0)
            {
                json = "{'status':true,'Message' :'Data updated successfully'}";

                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
            }
            else
                json = "{'status':false,'Message' :'Oops! Something went wrong'}";


            json = json.Replace("'", "\"");

            Response.ContentType = "application/json";

            Response.Write(json);

            Response.End();
        }
    }
