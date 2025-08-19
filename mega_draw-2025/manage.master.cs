using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class customer_scheme_manage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Request.Cookies["cs_id"].Value.ToString() == "")
            { Response.Redirect("default.aspx"); }
        }
        catch (Exception w) { Response.Redirect("default.aspx"); }

        BindSideMenu();
    }

    


    public void BindSideMenu()
    {
       string role = Request.Cookies["cs_role"].Value;

        StringBuilder sb = new StringBuilder();
        if (role=="1")
        {
            sb.Append(@"       

<li>
    <a href='luckydraw_list.aspx'><i data-feather='home' class='align-self-center menu-icon'></i><span>Lucky Draw</span></a>
</li>

");
        }
        else if(role=="2")
        {
            sb.Append(@"       
<li>
<a href='dashboard.aspx'><i data-feather='home' class='align-self-center menu-icon'></i><span>Dashboard</span></a>
</li>

<li>
    <a href='javascript: void(0);'><i data-feather='box' class='align-self-center menu-icon'></i><span>Reports</span><span class='menu-arrow'><i class='mdi mdi-chevron-right'></i></span></a>
    <ul class='nav-second-level' aria-expanded='false'>
        <li class='nav-item'><a class='nav-link' href='scheme_summary_report.aspx'><i data-feather='eye' class='ti-control-record w20'></i>Summary Report</a></li>
    </ul>
</li>

");

        }


        ltlSideMenu.Text = sb.ToString();
    }


    //public void CheckAllowedPages()
    //{

    //    string role = Request.Cookies["cs_role"].Value;
    //    string url = Request.Url.Segments[Request.Url.Segments.Length - 1];

    //    if (role == "1")
    //    {
    //        //admin
    //        if (url.Contains("view_fmcgproducts.aspx") || url.Contains("add_fmcgproducts.aspx") || url.Contains("view_offer.aspx") || url.Contains("add_offer.aspx") || url.Contains("view_salesexecutive.aspx") || url.Contains("add_salesexecutive.aspx") || url.Contains("salereport_brandpromoter.aspx") || url.Contains("salereport_retailerwise.aspx") || url.Contains("salereport_abpwise.aspx") || url.Contains("salereport_articlewise.aspx") || url.Contains("view_director.aspx") || url.Contains("add_director.aspx") || url.Contains("view_brandpromoter.aspx") || url.Contains("add_brandpromoter.aspx") || url.Contains("abp_stocksubnew.aspx") || url.Contains("abp_stocknew.aspx") || url.Contains("view_subadmin.aspx") || url.Contains("add_subadmin.aspx") || url.Contains("ReportAbp_RetailerAll.aspx") || url.Contains("SaleAbp_RetailerDetailedView.aspx") || url.Contains("DetailedCompanySales.aspx") || url.Contains("Report_CompanyAbpSale.aspx") || url.Contains("View_sales_company.aspx") || url.Contains("Details_company.aspx") || url.Contains("add_sales_company.aspx") || url.Contains("ViewCartMaster.aspx") || url.Contains("AdminViewGoodReturn.aspx") || url.Contains("RetailerStockDetails.aspx") || url.Contains("RetailerStock.aspx") || url.Contains("AbpStockDetail.aspx") || url.Contains("AbpStock.aspx") || url.Contains("DetailedReturnProductsView.aspx") || url.Contains("add_factory.aspx") || url.Contains("View_Factory.aspx") || url.Contains("add_abp.aspx") || url.Contains("View_Abp.aspx") || url.Contains("ReturnProductReport.aspx")
    //                    || url.Contains("add_retailer.aspx") || url.Contains("View_Retailer.aspx") || url.Contains("dashboard.aspx") ||
    //         url.Contains("ReportFactory_AbpSale.aspx") || url.Contains("ReportAbp_Retailer.aspx") || url.Contains("ReportRetailer_Sale.aspx")
    //            || url.Contains("ReportRetailer_Payment.aspx") || url.Contains("ReportRetailer_PaymentSummary.aspx") || url.Contains("ReportAbp_Payment.aspx") || url.Contains("Details_Factory.aspx")
    //            || url.Contains("Details_Abp.aspx") || url.Contains("Details_Retailer.aspx") || url.Contains("view_states.aspx")
    //            || url.Contains("add_states.aspx") || url.Contains("view_districts.aspx") || url.Contains("add_district.aspx")
    //            || url.Contains("view_taluk.aspx") || url.Contains("add_taluk.aspx") || url.Contains("view_village.aspx") || url.Contains("add_village.aspx")
    //            || url.Contains("ViewPriceMaster.aspx") || url.Contains("AddPriceMaster.aspx") || url.Contains("ChangePassword.aspx")
    //            || url.Contains("InvoiceFactory_Abp.aspx") || url.Contains("InvoiceAbp_Retailer.aspx") || url.Contains("AddMasterCart.aspx") || url.Contains("ViewDetailedCartMaster.aspx") || url.Contains("PrintBarcode.aspx") || url.Contains("factory_view_subitems.aspx")
    //            || url.Contains("add_bulkmastercart.aspx") || url.Contains("success_page.aspx")
    //            || url.Contains("fmcg_factorysalereport.aspx") || url.Contains("fmcg_DetailedCompanySales.aspx")
    //            || url.Contains("fmcg_companysalereport.aspx") || url.Contains("fmcg_abpsalereport.aspx")
    //            || url.Contains("fmcg_retailersalereport.aspx") || url.Contains("fmcg_salesitems.aspx")
    //            || url.Contains("fmcg_addtax.aspx") || url.Contains("fmcg_viewtax.aspx") || url.Contains("fmcg_report_retailerpayment.aspx")
    //            || url.Contains("fmcg_reportabp_payment.aspx") || url.Contains("fmcg_companyabpstock.aspx")
    //            || url.Contains("fmcg_retailerstock.aspx") || url.Contains("fmcg_itemwise_report.aspx")
    //            || url.Contains("fmcg_abpwise_report.aspx") || url.Contains("add_ward.aspx") || url.Contains("view_ward.aspx")
    //            || url.Contains("fmcg_stock_reversing.aspx") || url.Contains("fmcg_report_partpayment.aspx") || url.Contains("fmcg_challan_transactionReport.aspx") || url.Contains("fmcg_add_financialyear.aspx"))
    //        {

    //        }
    //        else
    //        {
    //            Response.Redirect("default.aspx");
    //        }
    //    }
    //    else if (role == "2")
    //    {
    //        //manager  
    //        if (url.Contains("DetailedCompanySales.aspx") || url.Contains("ViewInvoiceAll.aspx") || url.Contains("scanbar.aspx") || url.Contains("View_sales_company.aspx") || url.Contains("Details_company.aspx") || url.Contains("FactoryApprovedReturnProduct.aspx") || url.Contains("FactoryPendingGoodReturn.aspx") || url.Contains("DetailedReturnProductsView.aspx") || url.Contains("Factory_ReturnSale.aspx") || url.Contains("dashboard.aspx")
    //           || url.Contains("view_factory_sale.aspx") || url.Contains("ChangePassword.aspx") || url.Contains("factory_view_subitems.aspx")
    //            || url.Contains("add_bulkmastercart.aspx") || url.Contains("success_page.aspx") || url.Contains("ViewCartMaster.aspx") || url.Contains("AddMasterCart.aspx")
    //            || url.Contains("ViewDetailedCartMaster.aspx") || url.Contains("PrintBarcode.aspx")
    //            || url.Contains("fmcg_factorysale.aspx") || url.Contains("fmcg_view_factorysale.aspx") || url.Contains("fmcg_salesitems.aspx"))
    //        {

    //        }
    //        else
    //        {
    //            Response.Redirect("default.aspx");
    //        }

    //    }

    //}
}
