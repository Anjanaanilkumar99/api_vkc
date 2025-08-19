using Newtonsoft.Json;
using System;
using System.Data;
using System.IO;
using System.Web;

public partial class api_country_add : System.Web.UI.Page
{
    CommFuncs commFuncs = new CommFuncs();

    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        Insert();
    }

    public class DataResponse
    {
        public int emp_id_to_remove { get; set; }
        public string emp_name_to_remove { get; set; }
        public int emp_id_to_add { get; set; }
        public string emp_name_to_add { get; set; }
        public string remark { get; set; }
        public int addedby { get; set; }
        public int task_id { get; set; }
        public int id { get; set; }


    }

    public void Insert()
    {
       
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();
        DataResponse data = JsonConvert.DeserializeObject<DataResponse>(bodyText);
       
        string qry = "";
        int count = 0;
        string message = "";

        string querry1 = "";

        querry1 = "UPDATE tbl_task_member SET";

        if (data.emp_id_to_add!=null)
        {
            querry1 += " emp_id = " + data.emp_id_to_add;
        }

        querry1 += " WHERE id = " + data.id; 

        message = "Data updated successfully.";

        int status = cc.Insert(querry1);

        string activityMessage = "Transferred the task from '"
                         + (data.emp_name_to_remove != null ? data.emp_name_to_remove.Replace("'", "''") : "")
                         + "' to '"
                         + (data.emp_name_to_add != null ? data.emp_name_to_add.Replace("'", "''") : "")
                         + "' due to '"
                         + (data.remark != null ? data.remark.Replace("'", "''") : "")
                         + "'";

        // Log the activity
        commFuncs.activity(data.task_id,activityMessage, "transfer",data.addedby, "","");

        if (status > 0)
        {
            json = "{'status':true,'Message' :'" + message + "'}";
        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Something went wrong'}";
        }

        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();
    }

}
