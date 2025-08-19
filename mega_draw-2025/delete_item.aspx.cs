using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;

public partial class customer_scheme_delete_item : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                if (Request.QueryString.Count > 0)
                {
                    if (Request.QueryString.Count > 1)
                    {
       
                        if (Request.QueryString["type"] == "dealersales")
                        {
                            string querry = " select scheme,point,code from tbl_customer_scheme_dealer_sales where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "' ";
                            DataSet ds = cc.joinselect(querry);
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                string var_scheme = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                                //string var_code = Request.QueryString["code"];
                                string var_code = ds.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();//that item id recieved person code
                                double recieved_point = 0;
                                double transfer_point = 0;
                                querry = " select isnull(sum(COALESCE(point,0)),0) from tbl_customer_scheme_dealer_sales where code='" + var_code + "' and scheme='" + var_scheme + "'  ";
                                DataSet ds1 = cc.joinselect(querry);
                                if (ds1.Tables[0].Rows.Count > 0)
                                {
                                    recieved_point = Convert.ToDouble(ds1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                                }

                                querry = " select isnull(sum(COALESCE(point,0)),0) from tbl_customer_scheme_dealer_sales where addedby='" + var_code + "' and scheme='" + var_scheme + "'  ";
                                DataSet ds2 = cc.joinselect(querry);
                                if (ds2.Tables[0].Rows.Count > 0)
                                {
                                    transfer_point = Convert.ToDouble(ds2.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                                }

                                transfer_point = transfer_point + Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());

                                if (recieved_point >= transfer_point)
                                {
                                    querry = "delete from tbl_customer_scheme_dealer_sales where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                                    int q1 = cc.Insert(querry);
                                    Response.Write("<script>alert('Deleted successfully!');location.replace('view_dealer_salesreport.aspx?type=" + Request.QueryString["type1"] + "&code=" + Request.QueryString["code"] + "&state=" + Request.QueryString["state"] + "');</script>");
                                }
                                else
                                {
                                    Response.Write("<script>alert('Deletion restricted..please check balance and transferred e-coupons !');location.replace('view_dealer_salesreport.aspx');</script>");
                                }

                            }

                        }
                        if (Request.QueryString["type"] == "transfer")
                        {
                            string querry = " select scheme,point,code,coupon_received_type from tbl_customer_scheme_dealer_sales where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "' ";
                            DataSet ds = cc.joinselect(querry);
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                string var_scheme = ds.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                                //string var_code = Request.QueryString["code"];
                                string var_code = ds.Tables[0].Rows[0].ItemArray.GetValue(2).ToString();//that item id recieved person code
                                string var_type = ds.Tables[0].Rows[0].ItemArray.GetValue(3).ToString();//that item id recieved person type
                                double recieved_point = 0;
                                double transfer_point = 0;
                                querry = " select isnull(sum(COALESCE(point,0)),0) from tbl_customer_scheme_dealer_sales where code='" + var_code + "' and scheme='" + var_scheme + "'  ";
                                DataSet ds1 = cc.joinselect(querry);
                                if (ds1.Tables[0].Rows.Count > 0)
                                {
                                    recieved_point = Convert.ToDouble(ds1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                                }

                                querry = " select isnull(sum(COALESCE(point,0)),0) from tbl_customer_scheme_dealer_sales where addedby='" + var_code + "' and scheme='" + var_scheme + "'  ";
                                DataSet ds2 = cc.joinselect(querry);
                                if (ds2.Tables[0].Rows.Count > 0)
                                {
                                    transfer_point = Convert.ToDouble(ds2.Tables[0].Rows[0].ItemArray.GetValue(0).ToString());
                                }

                                double totalclaimed = totalclaimed_fn(var_code, var_type, var_scheme);//retailer case
                                transfer_point = transfer_point+ totalclaimed + Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray.GetValue(1).ToString());

                                if (recieved_point >= transfer_point)
                                {
                                    querry = "delete from tbl_customer_scheme_dealer_sales where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                                    int q1 = cc.Insert(querry);
                                    Response.Write("<script>alert('Deleted successfully!');location.replace('view_transfer_history_details.aspx?code=" + Request.QueryString["code"] + "&type=" + Request.QueryString["type1"] + "&scheme=" + Request.QueryString["scheme"] + "');</script>");
                                }
                                else
                                {
                                    Response.Write("<script>alert('Deletion restricted..please check balance and transferred e-coupons !');location.replace('view_transfer_history_details.aspx?code=" + Request.QueryString["code"] + "&type=" + Request.QueryString["type1"] + "&scheme=" + Request.QueryString["scheme"] + "');</script>");
                                }

                            }

                        }
                        if (Request.QueryString["type"] == "retailer_transfer")
                        {
                            string querry = "delete from tbl_customer_scheme_retailer_sales where id='" + safesql.SafeSqlLiterall(Request.QueryString["itemdell"].ToString(), 2) + "'";
                            int q1 = cc.Insert(querry);
                            Response.Write("<script>alert('Deleted successfully!');location.replace('view_transfer_history_details.aspx?code=" + Request.QueryString["code"] + "&type=" + Request.QueryString["type1"] + "');</script>");
                        }
                    }
                    else
                    {
                        Response.Redirect("dashboard.aspx");
                    }
                }
                else
                {
                    Response.Redirect("dashboard.aspx");
                }
            }
        }
        catch (Exception t)
        {
            Response.Write(t);
        }
    }


    public double totalclaimed_fn(string code, string type, string scheam_id)
    {
        double totalclaimed = 0;
        string querry = " SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_customer_scheme_retailer_sales WHERE (addedby='" + code + "') AND (addedtype='" + type + "') and scheme='" + scheam_id + "'";
        DataSet ds = cc.joinselect(querry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            totalclaimed = Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray[0].ToString());
        }
        ds.Dispose();

        return totalclaimed;
    }
}