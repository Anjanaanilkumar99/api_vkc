using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;

public partial class app_validate_login : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry;
    string json, state = "", art_no = "", flag="", subcat_id="", color_id="", itmsize="", pro_cat_flag="";
    int index=0, size=50;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["size"] != null && Request.Form["index"] != null)
        {
            index = int.Parse(Request.Form["index"]);
            size = int.Parse(Request.Form["size"]);
        }
        if (Request.Form["art_no"] != null)           
            art_no = Request.Form["art_no"].ToString();

        if (Request.Form["pro_cat_flag"] != null)
            pro_cat_flag = Request.Form["pro_cat_flag"].ToString();

        if (Request.Form["flag"] != null)
            flag = Request.Form["flag"].ToString();

        if (Request.Form["state"] != null && Request.Form["art_no"] != null)
            state = Request.Form["state"].ToString();


        if (Request.Form["subcat_id"] != null && Request.Form["color_id"] != null && Request.Form["itmsize"] != null)
        {
            subcat_id = Request.Form["subcat_id"].ToString();
            color_id = Request.Form["color_id"].ToString();
            itmsize = Request.Form["itmsize"].ToString(); 
        }

        stock();
    }
    public void stock()
    {
        DataSet ds = new DataSet();
        if (flag == "")
        {
            querry = "SELECT art_no,subcat_sapcode,color_sapcode,size_sapcode,size,state_code,state,sizeCatName,sum(stock) stock,isactive FROM tbl_sap_stock_new where (1=1) ";
            if (art_no != "")
                querry += " and art_no='" + art_no + "' ";


            if (pro_cat_flag.ToLower() == "d2r")
            { 
                //d2r data is from single wharehouse so no need to chk state
                querry += " and isnull(flag,'')='" + pro_cat_flag + "' "; 
            }
            else
            {
                if (state != "")
                    querry += " and state='" + state + "' ";

                querry += " and isnull(flag,'')='' ";
            }

            if (subcat_id != "" && color_id != "" && itmsize != "")
            {
                querry += " and subcat_sapcode in (select sap_code from tbl_catlog_subcategory where id=" + subcat_id + ")";
                querry += " and color_sapcode in (select sap_code from tbl_catlog_color where id=" + color_id + ")";
                querry += " and size='" + itmsize + "'";
            }
            querry += @" group by art_no,subcat_sapcode,color_sapcode,size_sapcode,size,state_code,state,sizeCatName,isactive
                    order by art_no,subcat_sapcode,color_sapcode,size_sapcode,size,state_code ";

            querry += " offset " + index * size + "  rows fetch next " + size + " rows only ";
            ds = cc.joinselect(querry);
            if (ds.Tables[0].Rows.Count > 0)
            {
                json = "{'status':true, 'content':[";
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    json += "{'artNo':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString() + "'" +
                            ",'sizeCatCode':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().ToUpper() + "'" +
                            ",'sizeCatName':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(7).ToString() + "'" +
                            ",'color':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString().ToUpper() + "'" +
                            ",'sizeCode':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString() + "'" +
                            ",'size':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString() + "'" +
                            ",'stateCode':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(5).ToString() + "'" +
                            ",'stateName':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(6).ToString() + "'" +
                            ",'stock':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(8).ToString() + "'" +
                            //",'isactive':'N'" +
                            ",'isactive':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(9).ToString() + "'" +
                            "},";
                }
                json = json.Remove(json.Length - 1);
                json += "]}";
            }
            else
            {
                json += "{'status':false,'Message' :'No data Found'}";
            }
        }
        else if (flag.ToLower() == "event order")
        {
            try
            {
                DataSet dsq = getexceldata("~/menu/event_stock.xlsx");
                if (dsq.Tables[0].Rows.Count > 0)
                {
                    var rows = dsq.Tables[0].AsEnumerable().Where(r => r["art_no"].ToString().Trim().ToLower() == art_no.ToLower()
                       && r["state"].ToString().Trim().ToLower() == state.ToString().Trim().ToLower());
                    if (rows.Any())
                    {
                        // Create a DataTable to store the filtered rows
                        DataTable filteredTable = rows.CopyToDataTable();

                        // Add the filtered DataTable to the new DataSet
                        ds.Tables.Add(filteredTable);

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            json = "{'status':true, 'content':[";
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                json += "{'artNo':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString() + "'" +
                                        ",'sizeCatCode':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString() + "'" +
                                        ",'sizeCatName':''" +
                                        ",'color':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString().ToUpper() + "'" +
                                        ",'sizeCode':''" +
                                        ",'size':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString() + "'" +
                                        ",'stateCode':''" +
                                        ",'stateName':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString() + "'" +
                                        ",'stock':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(5).ToString() + "'" +
                                        "},";
                            }
                            json = json.Remove(json.Length - 1);
                            json += "]}";
                        }
                        else
                        {
                            json += "{'status':false,'Message' :'No data Found'}";
                        }
                    }
                }
                dsq.Dispose();
            }
            catch (Exception ex) { }
        }
        
       
        ds.Dispose();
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

    public void stock_old()
    {

        querry = "SELECT * FROM tbl_sap_stock where (1=1) ";
        if (art_no != "")
            querry += " and art_no='" + art_no + "' ";
        if (state != "")
            querry += " and state='" + state + "' ";

        if (subcat_id != "" && color_id != "" && itmsize != "")
        {
            querry += " and subcat_sapcode in (select sap_code from tbl_catlog_subcategory where id=" + subcat_id + ")";
            querry += " and color_sapcode in (select sap_code from tbl_catlog_color where id=" + color_id + ")";
            querry += " and size='" + itmsize + "'";
        }
        querry += " order by art_no asc ";

        querry += " offset " + index * size + "  rows fetch next " + size + " rows only ";







        DataSet ds = cc.joinselect(querry);
        if (ds.Tables[0].Rows.Count > 0)
        {
            json = "{'status':true, 'content':[";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                json += "{'artNo':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString() + "'" +
                        ",'sizeCatCode':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString().ToUpper() + "'" +
                        ",'sizeCatName':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(10).ToString() + "'" +
                        ",'color':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString().ToUpper() + "'" +
                        ",'sizeCode':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString() + "'" +
                        ",'size':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(5).ToString() + "'" +
                        ",'stateCode':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(6).ToString() + "'" +
                        ",'stateName':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(7).ToString() + "'" +
                        ",'stock':'" + ds.Tables[0].Rows[i].ItemArray.GetValue(8).ToString() + "'" +
                        "},";
            }
            json = json.Remove(json.Length - 1);
            json += "]}";
        }
        else
        {
            json += "{'status':false,'Message' :'No data Found'}";
        }
        ds.Dispose();
        json = json.Replace("'", "\"");

        Response.ContentType = "application/json";

        Response.Write(json);

        Response.End();
    }
}