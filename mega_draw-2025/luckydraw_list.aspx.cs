using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Text.RegularExpressions;
using System.Drawing.Drawing2D;
using System.Net;
using System.Web.Services;
using System.Data.OleDb;

public partial class customer_scheme_luckydraw_list : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                display();
            }
        }
        catch (Exception t)
        {
            Response.Write(t);
        }
    }
    
   

    public void display()
    {
       
        lbl_employee.Text = "";
        //string querry = "SELECT id,name,draw from tbl_customer_scheme where id in(3,4,5,8) order by display_order asc";
        string querry = "SELECT id,name from tbl_scheme where id in(134) ";
        DataSet ds = cc.joinselect(querry);

        //Response.Write(condition);
        if (ds.Tables[0].Rows.Count > 0)
        {

            lbl_employee.Text += "<table id='datatable-buttons' class='table table-bordered mb-0'>";
            lbl_employee.Text += "<thead>";
            lbl_employee.Text += "<tr>";
            lbl_employee.Text += "<th>SL. No.<span class='sorting' style='display: block;'></span></th>";
            lbl_employee.Text += " <th>Name</th>";
            lbl_employee.Text += " <th>Action</th>";
            lbl_employee.Text += "</tr>";
            lbl_employee.Text += "</thead>";
            lbl_employee.Text += "<tbody>";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                lbl_employee.Text += "<tr>";
                lbl_employee.Text += "<td>" + (i+1) + "</td>";
                lbl_employee.Text += "<td>" + ds.Tables[0].Rows[i]["name"].ToString() + "</td>";

                lbl_employee.Text += "<td class='center'>";
                //lbl_employee.Text += "<a href='luckydraw/home.aspx?scheme=" + EncodeDecode.base64Encode(ds.Tables[0].Rows[i]["id"].ToString()) + "' class='btn btn-primary px-4 mt-10'>Mega Draw "+ ds.Tables[0].Rows[i]["draw"].ToString() + "</a>";
                lbl_employee.Text += "<a href='luckydraw/find_winner.aspx?scheme=" + EncodeDecode.base64Encode(ds.Tables[0].Rows[i]["id"].ToString()) + "' class='btn btn-primary px-4 mt-10'>Lucky Draw</a>";
                lbl_employee.Text += "</td>";


                lbl_employee.Text += "</tr>";
            }

            lbl_employee.Text += "</tbody>";
            lbl_employee.Text += "</table>";
        }
        else
        {
            lbl_employee.Text = "<div style='padding-left:15px;'> No Record Found </div>";
        }
        ds.Dispose();

    }
    
}