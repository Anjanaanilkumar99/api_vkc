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


        chk_tocken();
    }
    public void chk_tocken()
    {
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
        }
        else if (id != "")
        {


            getdata(id);

        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Unauthorised Access!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            //HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
    public void getdata(string empid)
    {

       
        string querry1 = @"SELECT  
        s.id,
        s.username,
        e.email,
        e.mobile,
e.code,
r.hierarchy_id,
h.name as hierarchy,
e.state,e.district,e.activestatus,s.role_id,r.name as role
    FROM
	tbl_subadmin s 
left join 
        tbl_employee e on e.id=s.emp_id
   left join tbl_flutter_role r on r.id=s.role_id
   left join tbl_flutter_hierarchy h on h.id=r.hierarchy_id

    WHERE s.delete_status=0";

        querry1 += "AND s.id = '" + empid + "' ";
        
             DataSet ds = cc.joinselect(querry1);
        
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true,'Message' :'Success.','data':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'name':'" + ds.Tables[0].Rows[i]["username"].ToString() + "','id':'" + ds.Tables[0].Rows[i]["id"].ToString() + "','mobile':'" + ds.Tables[0].Rows[i]["mobile"].ToString() + "','email':'" + ds.Tables[0].Rows[i]["email"].ToString() + "','district':'" + ds.Tables[0].Rows[i]["district"].ToString() + "','state':'" + ds.Tables[0].Rows[i]["state"].ToString() + "','active_status':'" + ds.Tables[0].Rows[i]["activestatus"].ToString() + "','role_id':'" + ds.Tables[0].Rows[i]["role_id"].ToString() + "','role':'" + ds.Tables[0].Rows[i]["role"].ToString() + "','hierarchy_id':'" + ds.Tables[0].Rows[i]["hierarchy_id"].ToString() + "','hierarchy':'" + ds.Tables[0].Rows[i]["hierarchy"].ToString() + "',";
                json += "'privilage':[";
                string query2 = @"select distinct rp.privilage_id,fp.module,fp.menu
from
tbl_subadmin s
left join tbl_flutter_role_privilage rp on rp.role_id=s.role_id
left join tbl_flutter_privilage fp on fp.id=rp.privilage_id
		where s.role_id='" + ds.Tables[0].Rows[i]["role_id"].ToString() + "'";
                DataSet dss = cc.joinselect(query2);
                if (dss.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < dss.Tables[0].Rows.Count; j++)
                    {
                        json += "{'privilage_id':'" + dss.Tables[0].Rows[j]["privilage_id"].ToString() + "','module':'" + dss.Tables[0].Rows[j]["module"].ToString() + "','menu':'" + dss.Tables[0].Rows[j]["menu"].ToString() + "'},";
                        //json += "{'id':'" + dss.Tables[0].Rows[j]["id"].ToString() + "'},";

                    }
                    json = json.TrimEnd(',');
                }
                json += "]";
                dss.Dispose();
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