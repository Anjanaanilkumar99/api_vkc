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
    static double totalclaimed;
    static string querry, gift_id, state, code, claimamount, type,userid, scheme_id="";
    string json;
  
    DateTime datetoday;

    protected void Page_Load(object sender, EventArgs e)
    {


        if (Request.Form["gift_id"] != null && Request.Form["code"] != null && Request.Form["state"] != null && Request.Form["claimamount"] != null && Request.Form["type"] != null && Request.Form["userid"] != null)
        {
            gift_id = Request.Form["gift_id"].ToString();
            state = Request.Form["state"].ToString().TrimEnd(' ').TrimStart(' ');
            code = Request.Form["code"].ToString();
            claimamount = Request.Form["claimamount"].ToString();
            type = Request.Form["type"].ToString();
            userid = Request.Form["userid"].ToString();

            if (Request.Form["scheme_id"] != null)
                scheme_id = Request.Form["scheme_id"].ToString();

        }
           
            insert();
     

      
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



                string point2 = "0"; string point = "0"; string point1 = "0";
                querry = "SELECT sum(point) from tbl_dealer_sales where scheme='" + safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(3).ToString(), 2) + "' and code='" + code + "' group by scheme";
                //50
                DataSet dss1 = cc.joinselect(querry);
                if (dss1.Tables[0].Rows.Count > 0)
                {
                    querry = "SELECT sum(point) from tbl_dealer_sales where scheme='" + safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(3).ToString(), 2) + "' and addedby='" + code + "' and addedtype='" + type + "' group by scheme";
                    DataSet dssd2 = cc.joinselect(querry);
                    if (dssd2.Tables[0].Rows.Count > 0)
                    {
                        point1 = dssd2.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                        point1 = Math.Floor(Convert.ToDouble(dssd2.Tables[0].Rows[0].ItemArray.GetValue(0).ToString())).ToString();
                    }

                    querry = " SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_giftclaims WHERE (userid='" + userid + "') AND (usertype='" +type + "') and (claimstatus='Claimed') and scheme='" + safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(3).ToString(), 2) + "'";
                    DataSet ds = cc.joinselect(querry);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        totalclaimed = Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray[0].ToString());
                    }
                    //50

                    point = dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    point = Math.Floor(Convert.ToDouble(dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString())).ToString();
                    double amount = Convert.ToDouble(Request.Form["claimamount"]);


                    point2 = Math.Floor(Convert.ToDouble(point) - Convert.ToDouble(point1)).ToString();//50

                    point2 = Math.Floor(Convert.ToDouble(point2) - totalclaimed).ToString();

                    double availability = Convert.ToDouble(point2) - amount;
                    if (availability >= 0)
                    {

                        querry = "update tbl_giftclaims set claimstatus='Claimed'  where id=" + gift_id + "";

                        int c = cc.Insert(querry);
                        if (c > 0)
                        {


                            json += "{'status':true,'Message' :'Approved Successfully'}";
                        }
                        else
                        {
                            json += "{'status':false,'Message' :'Failed'}";
                        }
                    }
                    else
                    {
                       
                        json += "{'status':false,'Message' :'You do not have sufficient point to transfer'}";


                    }
                }
                else
                {

                    json += "{'status':false,'Message' :'You do not have sufficient point to transfer'}";
                }

            }
        }






        //querry = "update tbl_giftclaims set claimstatus='Claimed' where id=" + gift_id + "";
     
        //    int c = cc.Insert(querry);
        //    if (c > 0)
        //    {
        //        json += "{'status':true,'Message' :'Approved Successfully'}";
               

        //    }
        //    else
        //    {
        //        json += "{'status':false,'Message' :'Failed'}";
        //    }
      
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}