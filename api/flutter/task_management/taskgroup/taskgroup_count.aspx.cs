using DocumentFormat.OpenXml.Vml.Office;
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
    static string querry, emp_id;

    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();
        getcounts();
    }

    public void getcounts()
    {
        string emp_id = "";

        if (Request.Form["emp_id"] != null)
        {
            emp_id = Request.Form["emp_id"];
        }

        // Initialize counts to 0
        int pendingcount = 0;
        int completedcount = 0;
        int notabletocomplete = 0;

        if (!string.IsNullOrEmpty(emp_id))
        {
            pendingcount = GetCount("select COUNT(t.id) as total_count from tbl_taskgroup t inner join tbl_taskgroup_member m on m.taskgroup_id=t.id where t.delete_status = 0 and m.emp_id = '"+emp_id+"' and t.status = 'Pending'");
            completedcount = GetCount("select COUNT(t.id) as total_count from tbl_taskgroup t inner join tbl_taskgroup_member m on m.taskgroup_id=t.id where t.delete_status = 0 and m.emp_id = '"+emp_id+"' and t.status = 'completed'");
            notabletocomplete = GetCount("select COUNT(t.id) as total_count from tbl_taskgroup t inner join tbl_taskgroup_member m on m.taskgroup_id=t.id where t.delete_status = 0 and m.emp_id ='"+emp_id+"' and t.status = 'not able to complete'");
        }
        else
        {
            // Return "No data found" when emp_id is not provided
            var noDataResponse = new
            {
                status = false,
                Message = "No data found!"
            };

            json = JsonConvert.SerializeObject(noDataResponse);
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
            return;
        }

        // Return success response with counts
        var data = new
        {
            status = true,
            Message = "Success.",
            data = new[]
            {
            new
            {
                pendingcount = pendingcount,
                completedcount = completedcount,
                notabletocomplete = notabletocomplete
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
        if (ds.Tables[0].Rows.Count > 0)
        {
            return Convert.ToInt32(ds.Tables[0].Rows[0]["total_count"]);
        }
        return 0;
    }




}
