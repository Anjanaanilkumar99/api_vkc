using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class api_select_dealers_new : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry, code, scheme_id;
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((Request.Form["scheme_id"] != null) && (Request.Form["code"] != null))
        {
            scheme_id = Request.Form["scheme_id"].ToString();
            code = Request.Form["code"].ToString();
            dealers();
        }


    }
    public void dealers()
    {
        querry = "select distinct(s.addedby) ";

        querry += " ,(CASE addedtype WHEN 'dealer' THEN (SELECT name+'~'+mobile+'~'+district+'/'+location FROM tbl_dealers WHERE code=s.addedby and delete_status=0) ELSE (SELECT name+'~'+mobile+'~'+district+'/'+location FROM tbl_subdealers WHERE code=s.addedby and delete_status=0) END) AS added";
        querry += " ,(CASE addedtype WHEN 'dealer' THEN (SELECT id FROM tbl_dealers WHERE code=s.addedby and delete_status=0) ELSE (SELECT id FROM tbl_subdealers WHERE code=s.addedby and delete_status=0) END) AS addedid";
        querry += " ,s.addedtype";
        querry += " from tbl_dealer_sales s where  addedby<>'admin' and s.code='" + code + "' and s.scheme in (" + scheme_id + ") group by s.addedby,addedtype";   
        DataSet ds = cc.joinselect(querry);
        //Response.Write(querry);
        //return;
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true, 'dealers':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'id':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString() + "','name':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().Split('~')[0] + "','location':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().Split('~')[2].Replace("'", "`").Replace("\r", "").Replace("\n", "").Replace("\t", "").TrimEnd() + "','mobile':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().Split('~')[1] + "'";
                json += ",'type':'" + ds.Tables[0].Rows[i]["addedtype"].ToString() + "'";
                //querry = "select distinct(s.addedby) ";
                //querry += " ,(CASE addedtype WHEN 'dealer' THEN (SELECT name FROM tbl_dealers WHERE code=s.addedby) ELSE (SELECT name FROM tbl_subdealers WHERE code=s.addedby) END) AS added";
                //querry += " ,(CASE addedtype WHEN 'dealer' THEN (SELECT id FROM tbl_dealers WHERE code=s.addedby) ELSE (SELECT id FROM tbl_subdealers WHERE code=s.addedby) END) AS addedid";
                //querry += " from tbl_dealer_sales s where s.code='" + ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString() + "' and s.scheme in (" + scheme_id + ") group by s.addedby,addedtype";

                //DataSet dss = cc.joinselect(querry);
                //if (dss.Tables[0].Rows.Count > 0)
                //{

                //    string subs_dealer_id = "";
                //    string subs_dealer_name = "";

                //    for (int j = 0; j < dss.Tables[0].Rows.Count; j++)
                //    {

                //        subs_dealer_id += "" + dss.Tables[0].Rows[j].ItemArray.GetValue(2).ToString() + "~";
                //        subs_dealer_name += "" + dss.Tables[0].Rows[j].ItemArray.GetValue(1).ToString() + "~";
                //    }

                //    json += ",'subdealer_dealer_id':'" + subs_dealer_id.TrimEnd('~') + "'";
                //    json += ",'subdealer_dealer':'" + subs_dealer_name.TrimEnd('~') + "'";

                //}

                json += "},";
            }
            json = json.Remove(json.Length - 1);
            json += "]}";
        }
        else
        {
            json += "{'status':false,'Message' :'No Dealers Found'}";
        }

        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}