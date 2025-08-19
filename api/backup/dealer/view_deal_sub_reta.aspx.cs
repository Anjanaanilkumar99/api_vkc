using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class api_emp_view_reatilers : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, type="", state="", district="", addedby = "", addedtype = "", keyword = "", employee_priorty = "", employee_id="", code="", mobile="",location="",emp_retailer="";
    string json;
    int index, size;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }
        if (Request.Form["keyword"] != null)
        {
            keyword = Request.Form["keyword"].ToString();
        }

        if (Request.Form["type"] != null)
        {
            type = Request.Form["type"].ToString();
        }
        if (Request.Form["state"] != null)
        {
            state = Request.Form["state"].ToString();
        }
        if (Request.Form["district"] != null)
        {
            district = Request.Form["district"].ToString();
        }
        View();
    }


    public void View()
    {

        string search = "";
        if (keyword != "")
        {
            search += " and (name like '%" + keyword + "%' or code = '" + keyword + "' or mobile like '%" + keyword + "%' or location like '%" + keyword + "%')  ";
        }
        if (state != "")
        {
            search += " and state in ('" + state.Replace(",", "','") + "')  ";
        }
        if (district != "")
        {
            search += " and (district in ('" + district.Replace(",", "','") + "') )  ";
        }



        querry = "";
        querry += "Select id, name, code, contact_person, mobile, state, district, pincode, location, address,country";

        if (type == "retailer")
            querry += " FROM tbl_retailers r ";
        else if (type == "dealer")
            querry += " FROM tbl_dealers r ";
        else if (type == "subdealer")
            querry += " FROM tbl_subdealers r ";

        querry += " where (1=1) and delete_status='0' and isapproved='1'  " + search + " ";
        querry += " order by id desc ";
        querry += " offset " + index * size + "  rows fetch next " + size + " rows only ";


        DataTable dt = cc.joinselect1(querry);
        if (dt.Rows.Count > 0)
        {
            string querry1 = " Select count(id) ";

            if (type == "" || type == "retailer")
                querry1 += " FROM tbl_retailers r ";
            else if (type == "dealer")
                querry1 += " FROM tbl_dealers r ";
            else if (type == "subdealer")
                querry1 += " FROM tbl_subdealers r ";

        
            querry1 += " where (1=1) and delete_status='0' and isapproved='1'  " + search + " ";
            DataSet ds1 = cc.joinselect(querry1);

            json += "{'status':true,'Message':'success','Count':'" + ds1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString() + "'";

            ds1.Dispose();

            json += ",'data':[";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
               

                json += "{'id':'" + dt.Rows[i]["id"].ToString() + "'";
                json += ",'name':'" + dt.Rows[i]["name"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'code':'" + dt.Rows[i]["code"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'contact_person':'" + dt.Rows[i]["contact_person"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'mobile':'" + dt.Rows[i]["mobile"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";                               
                json += ",'state':'" + dt.Rows[i]["state"].ToString() + "'";
                json += ",'district':'" + dt.Rows[i]["district"].ToString() + "'";
                json += ",'pincode':'" + dt.Rows[i]["pincode"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";               
                json += ",'location':'" + dt.Rows[i]["location"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";
                json += ",'country':'" + dt.Rows[i]["country"].ToString().Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "'";                                
                
                if (type == "retailer")
                    json += ",'type':'retailer'";
                else if (type == "dealer")
                    json += ",'type':'dealer'";
                else if (type == "subdealer")
                    json += ",'type':'subdealer'";

               
                json += "},";
            }
            json = json.Remove(json.Length - 1);
            json += "]}";
        }
        else
        {
            json = "{'status':false,'Message' :'No Items Exists'}";
        }
        dt.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}