using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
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
    public class DataResponse
    {
        public string id;
     }


    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        string message = "Data deleted successfully.";
        string cannotDeleteMessage = "Cannot delete data as it is already claimed.";
        string json = "";

        // Deserialize the input data (single object instead of a list)
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);

        if (data != null)
        {
            // Check if the scheme is claimed for the given scheme_id and user_id
            string checkQuery = @"
        SELECT COUNT(1)
        FROM tbl_giftclaims g
        INNER JOIN tbl_scheme_transfer s
        ON g.scheme = s.scheme_id
        WHERE s.id = '" + data.id + @"'
        AND g.claimstatus = 'claimed'
        AND s.user_id = g.userid";

            DataSet dss = cc.joinselect(checkQuery);

            // Check if the claimstatus is 'claimed'
            bool isClaimed = dss != null && dss.Tables.Count > 0 && dss.Tables[0].Rows.Count > 0
                             && Convert.ToInt32(dss.Tables[0].Rows[0][0]) > 0;

            if (isClaimed)
            {
                // If claimstatus is 'claimed', send a failure response
                json = "{'status':false,'Message' :'" + cannotDeleteMessage + "'}";
                json = json.Replace("'", "\"");
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.End();
                return;
            }

            // Proceed with deletion if no 'claimed' entry is found
            string deleteQuery = @"
        DELETE FROM tbl_scheme_transfer 
        WHERE id = '" + data.id + @"'";

            int status = cc.Insert(deleteQuery);

            if (status > 0)
            {
                json = "{'status':true,'Message' :'" + message + "'}";
            }
            else
            {
                json = "{'status':false,'Message' :'Failed to delete data.'}";
            }

            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
        {
            // Handle invalid or null input
            json = "{'status':false,'Message' :'Invalid input data.'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }

}


