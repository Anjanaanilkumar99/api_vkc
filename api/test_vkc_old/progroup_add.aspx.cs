using DocumentFormat.OpenXml.Drawing.Charts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class manage_dashboard : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    static string querry, condition;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Label2.Text = "Add Product Group";
            
            Label3.Text = Label2.Text;

            
        } 
    }    

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        if (fileuploadExcel.HasFile == true)
        {
            
            string conString = "";
            string strFileType = Path.GetExtension(fileuploadExcel.FileName).ToLower();
            string excelPath = Server.MapPath("~/test/" + fileuploadExcel.PostedFile.FileName);
            fileuploadExcel.SaveAs(excelPath);

            if (strFileType.Trim() == ".xls" || strFileType.Trim() == ".xlsx")
            {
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
                DataSet ds = new DataSet();
                da.Fill(ds);





                System.Data.DataColumn newColumn = new System.Data.DataColumn("flag", typeof(System.String));
                newColumn.DefaultValue = ""+drp_type.SelectedValue;
                //newColumn.DefaultValue = "event";
                ds.Tables[0].Columns.Add(newColumn);

                System.Data.DataColumn newColumn1 = new System.Data.DataColumn("groupname", typeof(System.String));
                newColumn1.DefaultValue = "";
                ds.Tables[0].Columns.Add(newColumn1);


                ds.Tables[0].Columns["groupname"].SetOrdinal(0);
                ds.Tables[0].Columns["flag"].SetOrdinal(1);
                ds.Tables[0].Columns["Attribute_id"].SetOrdinal(2);
                ds.Tables[0].Columns["order_no"].SetOrdinal(3);
                ds.Tables[0].Columns["rack_no"].SetOrdinal(4);
                ds.Tables[0].Columns["supply_date"].SetOrdinal(5);
                ds.Tables[0].Columns["Stock"].SetOrdinal(6);
                ds.Tables[0].Columns["New_product"].SetOrdinal(7);
                ds.Tables[0].Columns["State"].SetOrdinal(8);
                ds.Tables[0].Columns["Discount"].SetOrdinal(8);

                //ds.Tables[0].Columns["Attribute_id"].ColumnName = "SubjectMarks";


                string aa = "delete from tbl_pro_group where flag='" + drp_type.SelectedValue+"' ";
                //string aa = "delete from tbl_pro_group where flag='event' ";
                
//                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
//                {
//                                        //if (ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString() != "")
//                                        {
//                    aa += @" insert into  tbl_pro_group values ('','new_scheme',
//                            '" + ds.Tables[0].Rows[i].ItemArray.GetValue(0).ToString() + @"',
//                            '" + ds.Tables[0].Rows[i].ItemArray.GetValue(2).ToString() + @"', 
//'" + ds.Tables[0].Rows[i].ItemArray.GetValue(3).ToString() + @"', 
//'" + ds.Tables[0].Rows[i].ItemArray.GetValue(4).ToString() + @"', 
//'" + ds.Tables[0].Rows[i].ItemArray.GetValue(1).ToString() + @"', 
//'" + ds.Tables[0].Rows[i].ItemArray.GetValue(5).ToString() + @"'
//                             ) <br/>";
//                                        }
//                }
//                //foreach (DataColumn column in ds.Tables[0].Columns)
//                //{
//                //    Response.Write(column+"<br/>");
//                //}
                    
                //Response.Write(aa);
                //return;

                int q = cc.Insert(aa);

                string sqlconn = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
                SqlConnection con = new SqlConnection(sqlconn);


                //creating object of SqlBulkCopy    
                SqlBulkCopy objbulk = new SqlBulkCopy(con);
                //assigning Destination table name    
                objbulk.DestinationTableName = "tbl_pro_group";
                ////Mapping Table column    
                objbulk.ColumnMappings.Add("groupname", "groupname");
                objbulk.ColumnMappings.Add("flag", "flag");
                objbulk.ColumnMappings.Add("Attribute_id", "att_ids");
                objbulk.ColumnMappings.Add("order_no", "order_no");
                objbulk.ColumnMappings.Add("rack_no", "other1");
                objbulk.ColumnMappings.Add("supply_date", "other2");
                objbulk.ColumnMappings.Add("Stock", "other3");
                objbulk.ColumnMappings.Add("New_product", "other4");
                objbulk.ColumnMappings.Add("State", "state");
                objbulk.ColumnMappings.Add("Discount", "discount");

                ////inserting Datatable Records to DataBase    
                con.Open();
                objbulk.WriteToServer(ds.Tables[0]);
                con.Close();

                Response.Redirect("pro_group_list.aspx");


                //conString = string.Format(conString, excelPath);
                //using (OleDbConnection excel_con = new OleDbConnection(conString))
                //{
                //    excel_con.Open();
                //}
            }
        }
    }
    
}