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
        public int taskgroup_id { get; set; }
        public string status { get; set; }
        public string emp_id { get; set; }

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
       
            querry1 = "update tbl_taskgroup set";
            bool isFirstField = true;

            if (!string.IsNullOrEmpty(data.status))
            {
                querry1 += " status = '" + data.status + "'";
                isFirstField = false; // First field added
            }

        querry1 += " where id = " + data.taskgroup_id;

        message = "Data updated successfully.";

        string emp_id = "";
        int status = cc.Insert(querry1);
        string getMembers = "SELECT emp_id FROM tbl_taskgroup_member WHERE taskgroup_id = '" + data.taskgroup_id + "' AND emp_id NOT IN (" + data.emp_id + ")";
        DataSet ds = cc.joinselect(getMembers);
       
        if (ds.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                emp_id += row["emp_id"].ToString() + ",";
            }
        }
        emp_id = emp_id.TrimEnd(',');
       

        string fcm = "";
        var test = @"select fcm from tbl_employee where id in (" + emp_id + ")";
      
        DataSet dss = cc.joinselect(test);
        if (dss.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                fcm = dss.Tables[0].Rows[0]["fcm"].ToString();
               
                //send pushnoti
                string param = @"{
  'title': 'taskgroup status has been changed',
  'body': 'taskgroup status has been changed',
  'deviceToken': 'epHGIx3FSfiB0lACoR-ykh:APA91bGVlC-ut8EzSTmS0N4uhAxwbwlTZDpD-LtawvnTXrzEmcvbfQm0voUz-mYmJOh43Pegeh5wdcUqDEulWJlQeV2ZDkTukoiY_uVPDI-164JFp01cwt8',
  'topic': ''
}";
                param = param.Replace("'", "\"");
                 var result = commFuncs.ApiCall(param, "");
                //send pushnoti end
            }

        }
       
        //  var members = cc.GetList(getMembersQuery);
        // commFuncs.notification("create", "added a taskgroup", empid);

        if (status > 0)
        {
            // json = "{'status':true,'Message' :'Data updated successfully.'}";
            json = "{'status':true,'Message' :'" + message + "'}";

            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
        else
            json = "{'status':false,'Message' :'Oops! Something went wrong'}";


        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }

}
