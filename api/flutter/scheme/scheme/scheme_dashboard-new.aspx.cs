using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Data.OleDb;

public partial class api_scheme_data_new : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry = "", table = "";
    string userid = "", type = "";
    string json = "";
    int index, size;
    //double totalclaimed;
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((Request.Form["user_id"] != null) && (Request.Form["type"] != null) && (Request.Form["state"] != null) && (Request.Form["code"] != null))
        {

            userid = Request.Form["user_id"].ToString();
            type = Request.Form["type"].ToString(); // retailer, subdealer
            send();
        }
    }

    public void send()
    {
       
        string state = "", code="", sister_concern_id = "";

       // state = Request.Form["state"].ToString().TrimEnd(' ').TrimStart(' ');
        code = Request.Form["code"].ToString();

        if (type.ToLower() != "retailer")
        {
            json = "{'status':false,'Message' :'User type mismatch. Please try again!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }

       

        querry = " SELECT state from tbl_retailers where id=" + Request.Form["user_id"].ToString() + " and code='"+code+"'";
        DataSet dss2 = cc.joinselect(querry);
        if (dss2.Tables[0].Rows.Count > 0)
        {
            state = safesql.SafeSqlLiterall(dss2.Tables[0].Rows[0]["state"].ToString(), 2);
        }
        else
        {
                json = "{'status':false,'Message' :'State not found. Please try again!'}";
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
        }
        dss2.Dispose();


        //---------------to identify the point with this artno------
        //DataSet dsq1 = getexceldata("~/uploads/lite_and_slipons.xlsx");

        //DataTable dt = dsq1.Tables[0];

        //List<Dictionary<string, string>> dataList = new List<Dictionary<string, string>>();

        //foreach (DataRow row in dt.Rows)
        //{
        //    var dict = new Dictionary<string, string>();
        //    foreach (DataColumn col in dt.Columns)
        //    {
        //        dict[col.ColumnName] = row[col].ToString();
        //    }
        //    dataList.Add(dict);
        //}
        //string art_no_point = "";


        //for (int i = 0; i < 10; i++) 
        //{
        //    art_no_point += "{'art_no':'','brand':'','point':''},";
        //}
        //art_no_point = art_no_point.TrimEnd(',');


        DataSet dsq1 = getexceldata("~/uploads/lite_and_slipons.xlsx");
        DataTable dt = dsq1.Tables[0];

       // List<Dictionary<string, string, string>> dataList = new List<Dictionary<str*/ing, string,string>>();
        string art_no_point = "";

        foreach (DataRow row in dt.Rows)
        {


            string artNo = row["Article"].ToString();
            string brand = row["Brand"].ToString();
            string point = row["Point"].ToString();

            //foreach (DataColumn col in dt.Columns)
            //{
            //    dict[col.ColumnName] = row[col].ToString();
            //}
            //dataList.Add(dict);

            art_no_point += @"{'art_no':'" + artNo + "','brand':'" + brand + "','Point':'" + point + "'},";

        }

        art_no_point = art_no_point.TrimEnd(',');


        //-------------



        querry = " SELECT top 1 id,name,date_frm,actual_enddate_transfer,display_scheme,claim_date,date_to,dealer_point,subdealer_point,retailer_point from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state.TrimEnd(' ').TrimStart(' ') + "%' ";
        //querry = "SELECT TOP 1 id, name, date_frm, " +
        //"actual_enddate_transfer, display_scheme, claim_date, date_to, dealer_point, " +
        //"subdealer_point, retailer_point, states FROM tbl_scheme WHERE delete_status = 0 " +
        //"AND EXISTS (SELECT 1 FROM STRING_SPLIT(tbl_scheme.states, ',') " +
        //"AS split_states WHERE split_states.value = '"+state+"')";
       
        if (type.ToLower() == "subdealer")
        {
            querry += " AND subdealer_point <> '0'";
        }
        if (type.ToLower() == "retailer")
        {
            querry += " AND retailer_point <> '0'";
        }

        // Append ORDER BY only once at the end
        querry += " ORDER BY claim_date DESC";

        DataSet dss = cc.joinselect(querry);
       
        if (dss.Tables[0].Rows.Count > 0)
            {
                json = "{ 'status':true,'art_no_point':["+ art_no_point + "],'schemes': [";

                for (int i = 0; i < dss.Tables[0].Rows.Count; i++)
                {
                    string scheam_id = safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(0).ToString(), 2);
                    string display_scheme = safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(4).ToString(), 2);
                    string dfrm = Convert.ToDateTime(dss.Tables[0].Rows[i].ItemArray.GetValue(2)).ToString("dd MMM yyyy");
                    string dto = Convert.ToDateTime(dss.Tables[0].Rows[i].ItemArray.GetValue(3)).ToString("dd MMM yyyy");
                    string trasfer_end = Convert.ToDateTime(dss.Tables[0].Rows[i].ItemArray.GetValue(6)).ToString("dd MMM yyyy");
                    string claim_date = Convert.ToDateTime(dss.Tables[0].Rows[i].ItemArray.GetValue(5)).ToString("dd MMM yyyy");
                    string dealer_point = dss.Tables[0].Rows[i]["dealer_point"].ToString();
                    string subdealer_point = dss.Tables[0].Rows[i]["subdealer_point"].ToString();
                    string retailer_point = dss.Tables[0].Rows[i]["retailer_point"].ToString();


                    string point = "0";
                    querry = " SELECT isnull(sum(point),0) from tbl_scheme_transfer where scheme_id='" + scheam_id + "' and user_id ='" + Request.Form["user_id"].ToString() + "' and user_type='" + Request.Form["type"].ToString() + "'"; //total coupon
                    DataSet dss1 = cc.joinselect(querry);
                    if (dss1.Tables[0].Rows.Count > 0)
                    {
                        point = dss1.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                    }
                    dss1.Dispose();
              
                //extra point
                string extrapoint = "0";
                string querry1 = "SELECT ISNULL(SUM(extra_point), 0) AS extra_point FROM tbl_scheme_transfer WHERE isnull(return_status,'')='collected' AND scheme_id='" + scheam_id + "' AND user_id ='" + Request.Form["user_id"].ToString() + "' AND user_type='" + Request.Form["type"].ToString() + "'";

                DataSet dss3 = cc.joinselect(querry1);
                if (dss3.Tables[0].Rows.Count > 0)
                {
                    extrapoint = dss3.Tables[0].Rows[0].ItemArray.GetValue(0).ToString();
                }
                dss3.Dispose();
                //

                //   //collection pending
                string collection_pending = "0";
                string querry2 = "SELECT ISNULL(COUNT(id), 0) FROM tbl_scheme_transfer WHERE isnull(return_status,'')='pending' AND scheme_id='" + scheam_id + "' AND user_id ='" + Request.Form["user_id"].ToString() + "' AND user_type='" + Request.Form["type"].ToString() + "'   AND return_pair IS NOT NULL  AND return_pair != 0";

                DataSet dss4 = cc.joinselect(querry2);
                if (dss4.Tables[0].Rows.Count > 0)
                {
                    collection_pending = dss4.Tables[0].Rows[0][0].ToString();
                }
                dss4.Dispose();

                //

                //totalclaimed_fn(scheam_id);

                double totalclaimed = 0;
                querry = " SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_giftclaims WHERE (userid='" + Request.Form["user_id"].ToString() + "') AND (usertype='" + Request.Form["type"].ToString() + "') and (claimstatus='Claimed') and scheme='" + scheam_id + "'";
                DataSet dsq = cc.joinselect(querry);
                if (dsq.Tables[0].Rows.Count > 0)
                {
                    totalclaimed = Convert.ToDouble(dsq.Tables[0].Rows[0].ItemArray[0].ToString());
                }
                dsq.Dispose();

                

                point = Convert.ToDouble(point).ToString();
              

                    string CouponGifts = dss.Tables[0].Rows[i].ItemArray.GetValue(1).ToString();

                    #region prize_check
                    bool gift_exists = false;
                    bool cash_exists = false;
                    querry = "select id,prize_type from tbl_coupon_prizes where delete_status=0 and scheme='" + scheam_id + "' and coupon_usertype='" + safesql.SafeSqlLiterall(Request.Form["type"].ToString(), 2) + "' order by coupon asc";
                    DataTable dtpri = cc.joinselect1(querry);
                    {
                        gift_exists = dtpri.Select().ToList().Exists(row => row["prize_type"].ToString().ToLower() == "gift");
                        cash_exists = dtpri.Select().ToList().Exists(row => row["prize_type"].ToString().ToLower() == "cash");
                    }
                    dtpri.Dispose();
                #endregion
                
                
               

                json += "{'schemeid':'" + scheam_id + "','schemename':'" + CouponGifts + "','schemefrom':'" + dfrm + "','schemeto':'" + dto + "','trasfr_end_date':'" + trasfer_end + "'";
                    json += ",'dealer_point':'" + dealer_point + "'";
                    json += ",'subdealer_point':'" + subdealer_point + "'";
                    json += ",'retailer_point':'" + retailer_point + "'";
                    json += ",'totalcoupon':'" + point + "'";
                    json += ",'extra_point':'" + extrapoint + "'";
                    json += ",'collection_pending':'" + collection_pending + "'";
                    json += ",'totalclaimed':'" + Math.Floor(totalclaimed).ToString() + "'";
                    json += ",'gift_exists':'" + gift_exists + "','cash_exists':'" + cash_exists + "','claim_date':'" + claim_date + "'";

                if(state.ToLower()=="andhra pradesh" )
                    json += ",'reward levels':'120,210,300,450,600,750,900,1200,1500,1800,2100,2400,3000,4500,6000,9000,12000,15000,18000,30000'";

                if (state.ToLower() == "Telengana")
                    json += ",'reward levels':'120,210,300,450,600,750,900,1200,1500,1800,2100,2400,3000,4500,6000,9000,12000,15000,18000,30000'";

                else if (state.ToLower() == "tamilnadu")
                    //json += ",'reward levels':'120,210,300,450,600,750,900,1200,1500,1800,2100,2400,3000,3600,4500,6000,9000,12000,15000,18000,24000,30000'";
                    json += ",'reward levels':'750,1000,2000,3000,4000,5000,6000,7000,8000,9000,10000,15000,20000,25000,30000,35000,40000,45000,50000,60000,70000,85000,100000'";
                else if (state.ToLower() == "kerala")
                    //json += ",'reward levels':'120,210,300,450,600,750,900,1200,1500,1800,2100,2400,3000,4500,6000'";
                    json += ",'reward levels':'750,1000,2000,3000,4000,5000,6000,7000,8000,9000,10000,15000,20000,25000,30000,35000,40000,45000,50000,60000,70000,85000,100000'";

                else if (state.ToLower() == "karnataka")
                    json += ",'reward levels':'750,1000,2000,3000,4000,5000,6000,7000,8000,9000,10000,15000,20000,25000,30000,35000,40000,45000,50000,60000,70000,85000,100000'";


                else if (state.ToLower() == "delhi" ||
         state.ToLower() == "rajasthan" ||
         state.ToLower() == "uttarakhand" ||
         state.ToLower() == "uttarpradesh")

                    json += ",'reward levels':'150,300,450,600,900,1200,1500,1800,2250,2700,3300,3900,4500,6000,7500,9000,10500,12000,15000,18000,21000'";


                    json += "},";
                }
                json = json.Remove(json.Length - 1);
                json += "]}";
            }
            else
            {
                json = "{'status':false,'Message' :'No scheme found !'}";
            }
            dss.Dispose();

       
       

        json = json.Replace("'", "\"");


        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();

    }

    public DataSet getexceldata(string path)
    {
        //checking to whome order taking menu should enable
        string conString = "";
        string excelPath = Server.MapPath(path);
        string strFileType = ".xlsx";
        //Connection String to Excel Workbooks
        if (strFileType.Trim() == ".xls")
        {
            conString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
        }
        else if (strFileType.Trim() == ".xlsx")
        {
            conString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
        }
        string query = "SELECT * FROM [Sheet1$]";
        OleDbConnection conn = new OleDbConnection(conString);
        if (conn.State == ConnectionState.Closed)
            conn.Open();
        OleDbCommand cmd = new OleDbCommand(query, conn);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataSet dsq = new DataSet();
        da.Fill(dsq);

        conn.Close();
        conn.Dispose();
        cmd.Dispose();
        da.Dispose();

        return dsq;
    }


    //public void totalclaimed_fn(string scheam_id)
    //{
    //    totalclaimed = 0;
    //    querry = " SELECT ISNULL(SUM(no_of_coupons),'0') FROM tbl_giftclaims WHERE (userid='" + Request.Form["user_id"].ToString() + "') AND (usertype='" + Request.Form["type"].ToString() + "') and (claimstatus='Claimed') and scheme='" + scheam_id + "'";
    //    DataSet ds = cc.joinselect(querry);
    //    if (ds.Tables[0].Rows.Count > 0)
    //    {
    //        totalclaimed = Convert.ToDouble(ds.Tables[0].Rows[0].ItemArray[0].ToString());
    //    }
    //    ds.Dispose();

    //}
}