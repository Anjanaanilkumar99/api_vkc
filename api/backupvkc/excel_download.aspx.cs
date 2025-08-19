using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    string added_on = "";
    string scheme_id = "", pro_id = "", user_id = "", from_date = "", to_date, user_type="";


    protected void Page_Load(object sender, EventArgs e)
    {
        //chk_tocken();

        getdata();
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

    public void getdata()
    {
        if (Request.QueryString["pro_id"] != null)
        {
            pro_id = Request.QueryString["pro_id"];
        }

       
        string query1;

        query1 = @"SELECT 
    l.created_user_id AS employee_id, 
    l.time_spent,
	t.taskname,
e.name
FROM 
    tbl_log_time l
	left join tbl_task t on l.task_id=t.id
		left join tbl_employee e on l.created_user_id=e.id

WHERE 
    task_id IN (
        2506, 2507, 2508, 2509, 2511, 2512, 2513, 2515, 2516, 2525, 
        2540, 2541, 2542, 2543, 2544, 2545, 2546, 2547, 2548, 2549, 
        2550, 2551, 2552, 2553, 2554, 2555, 2608, 2620, 2622, 2626, 
        2707, 2710, 2711, 2712, 2713, 2714, 2715, 2716, 2717, 2718, 
        2721, 2722, 2723, 2724, 2725, 2726, 2727, 2728, 2732, 2741, 
        2746, 2747, 2748, 2755, 2756, 2757, 2758, 2759, 2760, 2761, 
        2764, 2765, 2766, 2767, 2768, 2769, 2770, 2771, 2786, 2787, 
        2788, 2789, 2790, 2791, 2792, 2793, 2794, 2795, 2796, 2815, 
        2819, 2820, 2821, 2822, 2823, 2824, 2825, 2826, 2827, 2828, 
        2829, 2830, 2831, 2832, 2833, 2834, 2835, 2836, 2837, 2847, 
        2854, 2862, 2863, 2864, 2865, 2866, 2867, 2868, 2869, 2870, 
        2871, 2872, 2873, 2874, 2875, 2876, 2877, 2878, 2879, 2880, 
        2881, 2882, 2883, 2884, 2885, 2886, 2887, 2888, 2889, 2890, 
        2891, 2893, 2910, 2912, 2913, 2914, 2915, 2916, 2917, 2918, 
        2919, 2920, 2921, 2922, 2923, 2924, 2925, 2926, 2956, 2957, 
        2960, 2961, 2962, 2963, 2964, 2965, 2966, 2967, 2968, 2969, 
        2970, 2971, 2972, 2973, 2974, 2975, 2976, 2977, 2978, 2979, 
        2980, 2981, 2982, 2983, 2984, 2985, 2986, 2987, 2988, 2989, 
        2990, 2991, 2992
    ) and t.pro_id='"+pro_id+@"'
ORDER BY 
    created_user_id, task_id";

        DataSet ds = cc.joinselect(query1);
        Response.Write(query1);
        return;
        if (ds.Tables[0].Rows.Count > 0)
        {
            // Create an Excel workbook using ClosedXML
            using (XLWorkbook workbook = new XLWorkbook())
            {
                // Add a DataTable to the workbook
                DataTable dt = ds.Tables[0];
                workbook.Worksheets.Add(dt, "Sheet1");

                // Prepare the response
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=scheme_reward_points.xlsx");

                using (System.IO.MemoryStream memoryStream = new System.IO.MemoryStream())
                {
                    // Save the workbook to the MemoryStream
                    workbook.SaveAs(memoryStream);
                    memoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }
        else
        {
            json = "{'status':false,'Message' :'No data found!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }
}
