using Newtonsoft.Json;
using System;
using System.Data;
using System.Web;
using System.Web.UI;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;

    protected void Page_Load(object sender, EventArgs e)
    {
       // chk_tocken();
        getcounts();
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

    public void getcounts()
    {
        int retailer_shop_count = GetCount("select count(*) as total_count from tbl_retailer_scheme2025 where delete_status=0 and status='approved'");
        int return_scanned_pair_count = GetCount("select count(*) as total_count from tbl_retailer_scheme2025 rs left join tbl_scheme_transfer st on  rs.retailer_id = st.user_id   AND st.scheme_id = '142' where st.delete_status=0 and st.return_pair!=0");
        int collected_footwear_count = GetCount("select isnull(sum(weight),0) as total_count from tbl_retailer_scheme2025_returncollected");
        int collection_history_count = GetCount("select count(*) as total_count from tbl_retailer_scheme2025 rs left join tbl_scheme_transfer st on  rs.retailer_id = st.user_id   AND st.scheme_id = '142' where st.return_status='pending'");
        int return_pair_count = GetCount(@"
    SELECT ISNULL(SUM(st.return_pair), 0) AS total_count
    FROM tbl_retailer_scheme2025 rs
    LEFT JOIN tbl_scheme_transfer st 
        ON rs.retailer_id = st.user_id 
       AND st.scheme_id = '142'
    WHERE st.return_status = 'collected'");

        var data = new
        {
            status = true,
            Message = "Success.",
            data = new[]
            {
            new
            {
                retailer_shop_count = retailer_shop_count,
                return_scanned_pair_count = return_scanned_pair_count,
                collected_footwear_count = collected_footwear_count,
                collection_history_count = collection_history_count,
                return_pair_count=return_pair_count
            }
        }
        };

        json = JsonConvert.SerializeObject(data);
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

    private int GetCount(string query)
    {
        DataSet ds = cc.joinselect(query);
        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            object val = ds.Tables[0].Rows[0]["total_count"];
            if (val != DBNull.Value && !string.IsNullOrEmpty(val.ToString()))
            {
                return Convert.ToInt32(val);
            }
        }
        return 0;
    }

}
