using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;

public partial class api_view_state : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string querry, country;
    string json;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["survey_data"] != null && Request.Form["survey_id"] != null 
            && Request.Form["user_id"] != null && Request.Form["user_type"] != null 
            && Request.Form["emp_id"] != null && Request.Form["round"] != null)
          add();
    }

    public void add()
    {
        string imagepath = "", images = "";
        HttpFileCollection MyFileCollection = Request.Files;
        if (MyFileCollection.Count > 0) // currently used for only 1 img for surver 4
        {
            string folder = "../uploads/survey_parivar/" + Request.Form["survey_name"] + "/" + Request.Form["retailer_id"];
            if (!Directory.Exists(Server.MapPath(folder)))
                System.IO.Directory.CreateDirectory(Server.MapPath(folder));
            for (int i = 0; i < MyFileCollection.Count; i++)
            {
                string oimg = "q_"+Request.Form["survey_details_id"] + "_" + MyFileCollection[i].FileName;
                imagepath = folder + "/" + oimg;
                // Save the File
                MyFileCollection[i].SaveAs(Server.MapPath(imagepath));
            }
        }

        if(Request.Form["survey_id"].ToString()=="4" || Request.Form["survey_id"].ToString()=="5" || Request.Form["survey_id"].ToString() == "10")
            imagepath= "~"+imagepath+"";

            string[] data = Request.Form["survey_data"].ToString().Replace("'","`").Split('~');



        querry = @" insert into tbl_survey_details (survey_id,emp_id,user_id,user_type,addedon,round,q1,q2,q3,q4,q5,q6,q7,q8,q9,q10,q11,q12,q13,q14,q15,q16,q17,q18,q19,q20,q21,q22,q23,q24,q25,q26,q27,q28,q29,q30) values 
                    (
                    " + Request.Form["survey_id"].ToString() + @",
                    " + Request.Form["emp_id"].ToString() + @",
                    " + Request.Form["user_id"].ToString() + @",
                    '" + Request.Form["user_type"].ToString() + @"',getdate(),
                    " + Request.Form["round"].ToString() + @",
                    '" + data[0] + @"',
                    '" + data[1] + @"',
                    '" + data[2] + @"',
                    '" + data[3] + @"',
                    '" + data[4] + @"',
                    '" + data[5] + @"',
                    '" + data[6] + @"',
                    '" + data[7] + @"',
                    '" + data[8] + @"',
                    '" + data[9] + @"',
                    '" + data[10] + @"',
                    '" + data[11] + @"',
                    '" + data[12] + @"',
                    '" + data[13] + @"',";

        if (Request.Form["survey_id"].ToString() == "4")
            querry += @"'" + data[14] + "" + imagepath + @"',";
        else
            querry += @"'" + data[14] + "',";

        querry += @"'" + data[15] + @"',
                    '" + data[16] + @"',";

        if (Request.Form["survey_id"].ToString() == "10")
            querry += @"'" + data[17] + "" + imagepath + @"',";
        else
            querry += @"'" + data[17] + "',";

        if (Request.Form["survey_id"].ToString() == "5")
            querry += @"'" + data[18] + "" + imagepath + @"',";
        else
            querry += @"'" + data[18] + "',";

        querry += @"'" + data[19] + @"'";

        if (data.Length > 21)
        {
            querry += @",'" + data[20] + @"',
                    '" + data[21] + @"',
                    '" + data[22] + @"',
                    '" + data[23] + @"',
                    '" + data[24] + @"',
                    '" + data[25] + @"',
                    '" + data[26] + @"',
                    '" + data[27] + @"',
                    '" + data[28] + @"',
                    '" + data[29] + @"'";
        }
        else
        {
            querry += @",'','','','','','','','','',''";
        }
        querry += @") ";

        //Response.Write(querry);
        //return;


        int a = cc.Insert(querry);
        if (a > 0)
        {
            querry = @" select top 1 id from tbl_survey_details where 
                        survey_id=" + Request.Form["survey_id"].ToString() + @" and 
                        emp_id=" + Request.Form["emp_id"].ToString() + @" and
                        user_id=" + Request.Form["user_id"].ToString() + @" and
                        user_type='" + Request.Form["user_type"].ToString() + @"' and
                        round='" + Request.Form["round"].ToString() + @"' 
                        order by id desc";
            //Response.Write(querry);
            //return;
            DataSet ds = cc.joinselect(querry);
            if (ds.Tables[0].Rows.Count > 0)
            {
                json += "{'status':true,'Message':'success','id':'"+ ds.Tables[0].Rows[0]["id"].ToString() + "'}";
            }
            ds.Dispose();
        }
        else
        {
            json = "{'status':false,'Message' :'Something went wrong!'}";
        }


        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}