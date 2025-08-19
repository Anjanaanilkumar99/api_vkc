
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;

using System.Text;

using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{

    CommFuncs commFuncs = new CommFuncs();

    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        insert();
    }


    public class DataResponse
    {
        public int scheme_id;
        public int dealer_id;
        public string dealer_type;
        public int emp_id;

        public string addedon;
        public string q1;
        public string q2;
        public string q3;
        public string q4;
        public string q5;
        public string latitude;
        public string longitude;
        public string gps_location; 

    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText); // Assuming DataResponse is a single object, not a list.

        string queryCheck = "";
        string queryInsert = "";
        string message = "";
        string json = "";

        bool isSuccess = true;

        queryCheck = @"SELECT * 
                   FROM tbl_emp_scheme_scanned_retailers 
                   WHERE scheme_id = '" + data.scheme_id + @"' 
                     AND dealer_id = '" + data.dealer_id + @"' 
                     AND dealer_type = '" + data.dealer_type + "'";

        //deleting duplicates
        //        queryCheck += @"delete from tbl_emp_scheme_scanned_retailers where id in(
        //SELECT max(id) 
        //FROM tbl_emp_scheme_scanned_retailers
        //GROUP BY emp_id,scheme_id,dealer_id,dealer_type,q1,q2,q3,q4,q5,latitude,longitude,gps_location
        //HAVING COUNT(*) > 1
        //)";

       
            DataSet ds1 = cc.joinselect(queryCheck); 

        if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
        {
            // Data already exists, set message and return response
            message = "Already issued!";
            isSuccess = false;
        }
        else
        {

            string state = "", scheam_id="",table="tbl_retailers";
            string type = data.dealer_type;


            if (type.ToLower() == "subdealer")
            {
                table = "tbl_subdealers";
            }
            if (type.ToLower() == "dealer")
            {
                table = "tbl_dealers";
            }

            querry = " SELECT state from "+table+" where id=" + data.dealer_id;           
            DataSet dss1 = cc.joinselect(querry);
            if (dss1.Tables[0].Rows.Count > 0)
            {
                state = safesql.SafeSqlLiterall(dss1.Tables[0].Rows[0]["state"].ToString(), 2);
            }
            dss1.dispose();

            querry = " SELECT top 1 id,name,date_frm,actual_enddate_transfer,display_scheme,claim_date,date_to,dealer_point,subdealer_point,retailer_point from tbl_scheme where claim_date >= CAST(CURRENT_TIMESTAMP AS DATE) and delete_status=0 and states like '%" + state.TrimEnd(' ').TrimStart(' ') + "%' ";
            if (type.ToLower() == "subdealer")
            {
                querry += " and subdealer_point<>'0'";
            }
            if (type.ToLower() == "retailer")
            {
                querry += " and retailer_point<>'0' ";
            }
            querry += "order by date_to desc";
            DataSet dss = cc.joinselect(querry);
            if (dss.Tables[0].Rows.Count > 0)
            {
                scheam_id = safesql.SafeSqlLiterall(dss.Tables[0].Rows[i].ItemArray.GetValue(0).ToString(), 2);
            }
            dss.dispose();

            if(scheam_id != data.scheme_id)
            {
                json = "{'status':false,'Message':'Scheme Mismatch!'}";

                // Format and send single JSON response
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
            }


                // Insert new data
                queryInsert = @"INSERT INTO tbl_emp_scheme_scanned_retailers 
                        (scheme_id, dealer_id, dealer_type, emp_id, addedon, q1, q2, q3, q4, q5,latitude,longitude,gps_location) 
                        VALUES ('" + data.scheme_id + "','" + data.dealer_id + "','" + data.dealer_type + "','" + data.emp_id + "', GETDATE(),'" + data.q1 + "','" + data.q2 + "','" + data.q3 + "','" + data.q4 + "','" + data.q5 + "','"+data.latitude+"','"+data.longitude+"','"+data.gps_location+"')";



            queryCheck = @"BEGIN TRANSACTION;
IF NOT EXISTS (SELECT * 
                   FROM tbl_emp_scheme_scanned_retailers 
                   WHERE scheme_id = '" + data.scheme_id + @"' 
                     AND dealer_id = '" + data.dealer_id + @"' 
                     AND dealer_type = '" + data.dealer_type + @"')
BEGIN
    "+ queryInsert + @";
END;

COMMIT;";

            int status = cc.Insert(queryCheck); // Assuming this method inserts the query.

            if (status <= 0)
            {
                isSuccess = false;
                message = "Oops! Something went wrong.";
            }
            else
            {
                message = "Data added successfully.";
            }
        }

        // Send the response after processing the data
        if (isSuccess)
        {
            json = "{'status':true,'Message':'" + message + "'}";
        }
        else
        {
            json = "{'status':false,'Message':'" + message + "'}";
        }

        // Format and send single JSON response
        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}