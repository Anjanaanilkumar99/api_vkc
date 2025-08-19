using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;

public partial class app_validate_login : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    
    string querry, gift_id, state, code, claimamount, type,userid, scheme_id="";
    string json;
  
    DateTime datetoday;

    protected void Page_Load(object sender, EventArgs e)
    {


        if (Request.Form["gift_id"] != null  && Request.Form["state"] != null && Request.Form["claimamount"] != null && Request.Form["type"] != null && Request.Form["userid"] != null)
        {
            gift_id = Request.Form["gift_id"].ToString();
            state = Request.Form["state"].ToString().TrimEnd(' ').TrimStart(' ');
           // code = Request.Form["code"].ToString();
            claimamount = Request.Form["claimamount"].ToString();
            type = Request.Form["type"].ToString();
            userid = Request.Form["userid"].ToString();

            if (Request.Form["scheme_id"] != null)
                scheme_id = Request.Form["scheme_id"].ToString();

            insert();
        }
           
    }
    public void insert()
    {


        string scheme = "", gift = "", advance_coupon = "", distributed = "", balance = "", scheme1 = "", scheme1_1 = "", scheme1_2 = "";
        querry = "SELECT name,date_frm,date_to,id from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state.TrimEnd(' ').TrimStart(' ') + "%'";

        if (scheme_id!="")
            querry += " and id='" + scheme_id + "'";

        if (Request.Form["type"].ToString().ToLower() == "subdealer")
        {
            querry += " and subdealer_point<>'0'";
        }
        if (Request.Form["type"].ToString().ToLower() == "retailer")
        {
            querry += " and retailer_point<>'0'";
        }
        querry += "order by date_to asc";
        DataSet dss = cc.joinselect(querry);
        if (dss.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < dss.Tables[0].Rows.Count; i++)
            {
                double totalclaimed=0.0;
                string point2 = "0"; string point = "0"; string point1 = "0";
                
                //get my point
                querry = "SELECT sum(point) from tbl_scheme_transfer where scheme_id='" + safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(3).ToString(), 2) + "' and user_type='" + type + "' and user_id='"+ userid + "' group by scheme_id";
                DataSet dss1 = cc.joinselect(querry);
                if (dss1.Tables[0].Rows.Count > 0)
                {
                    point = Math.Floor(Convert.ToDouble(dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString())).ToString();
                }
                dss1.Dispose();

                //claimed points
                querry = "SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_giftclaims WHERE (userid='" + userid + "') AND (usertype='" +type + "') and (claimstatus='Claimed') and scheme='" + safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(3).ToString(), 2) + "'";
                DataSet ds = cc.joinselect(querry);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    totalclaimed = Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray[0].ToString());
                }
                ds.Dispose();


                //new claim point
                double amount = Convert.ToDouble(Request.Form["claimamount"]);
                point2 = Math.Floor(Convert.ToDouble(point) - totalclaimed).ToString();

                double availability = Convert.ToDouble(point2) - amount;
                if (availability >= 0)
                {
                    querry = "update tbl_giftclaims set claimstatus='Claimed',modified_date=getdate()  where id=" + gift_id + "";
                    int c = cc.Insert(querry);
                    if (c > 0)
                    {
                        json = "{'status':true,'Message' :'Approved Successfully'}";
                    }
                    else
                    {
                        json = "{'status':false,'Message' :'Failed'}";
                    }
                }
                else
                {
                    json = "{'status':false,'Message' :'You do not have sufficient point to transfer'}";
                }               
            }
        }
        else
        {
            json = "{'status':false,'Message' :'You do not have scheme!'}";
        }


        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}