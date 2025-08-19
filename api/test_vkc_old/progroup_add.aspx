<%@ Page Title="" Language="C#" EnableViewStateMac="true" ValidateRequest="false" EnableEventValidation="false" AutoEventWireup="true" CodeFile="progroup_add.aspx.cs" Inherits="manage_dashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <meta charset="utf-8" />
        <title>VKC</title>
        <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
        <meta content="Premium Multipurpose Admin & Dashboard Template" name="description" />
        <meta content="" name="author" />
        <meta http-equiv="X-UA-Compatible" content="IE=edge" />

        <!-- App favicon -->
        <link rel="shortcut icon" href="new-design/assets/images/favicon.ico">

        <!-- App css -->
        <link href="new-design/assets/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
        <link href="new-design/assets/css/icons.min.css" rel="stylesheet" type="text/css" />
        <link href="new-design/assets/css/app.min.css" rel="stylesheet" type="text/css" />
</head>
<body class="account-body accountbg">
    <form id="form1" runat="server" style="width: 100%;">
     <div class="row">
                        <div class="col-sm-12">
                            <div class="page-title-box">
                                <div class="row">
                                    <div class="col">
                                        <h4 class="page-title">
                                            <asp:Label ID="Label2" runat="server" Text=""></asp:Label></h4>
                                        <ol class="breadcrumb">
                                            <li class="breadcrumb-item"><a href="dashboard.aspx">Dashboard</a></li>
                                            <li class="breadcrumb-item active"><asp:Label ID="Label3" runat="server" Text=""></asp:Label></li>
                                        </ol>
                                    </div><!--end col-->
                                    <div class="col-auto align-self-center">
                                        <%--<a href="guide.aspx" class="btn btn-sm btn-outline-primary">
                                            <i data-feather="plus" class="align-self-center icon-xs ms-1"></i> Add Guide
                                        </a>--%>
                                    </div><!--end col-->  
                                </div><!--end row-->                                                              
                            </div><!--end page-title-box-->
                        </div><!--end col-->
                    </div>
                  

    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
                   <div class="row">
                        <div class="col-sm-12">
                            <div class="card">
                                <div class="card-header">

                                    <div class="row align-items-center">
                                        <div class="col">                      
                                            <h4 class="card-title">Add Product Group <asp:Label ID="Label4" ForeColor="Red" Font-Bold="true" runat="server" Text=""></asp:Label></h4>                      
                                        </div><!--end col--> 
                                         <div class="col-auto">
<span id="ctl00_ContentPlaceHolder1_Label1">Download: <div class="btn btn-success btn-sm"><a href="uploads/pro_group.xlsx">Sample Excel</a></div></span>
                                            
                                            
                                        </div>                                       
                                    </div>
                                </div><!--end card-header-->
                                <div class="card-body">
                                    <form class="">
                                        <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label>
                                       

                                        <div class="row">
                                            <div class="col-md-2">
    <div class="mb-3">
        <label class="form-label" for="message">Select Type</label>                                                   
    </div>
</div>
 <div class="col-md-3">
    <div class="mb-3">
        
        <asp:DropDownList ID="drp_type" runat="server">
            <asp:ListItem>discount_product</asp:ListItem>
            <asp:ListItem>new_arrival</asp:ListItem>
            <asp:ListItem>festivalcollection2024</asp:ListItem>
            <asp:ListItem>event</asp:ListItem>
            <asp:ListItem>Trending_product</asp:ListItem>
            <asp:ListItem>Premium_product</asp:ListItem>
            <asp:ListItem>top_selling_product</asp:ListItem>
            <asp:ListItem>Giant_products</asp:ListItem>
            <asp:ListItem>retailer_view_products</asp:ListItem>
            <asp:ListItem>vkc_store_products</asp:ListItem>   
             <asp:ListItem>kerala_depo_products</asp:ListItem>            

        </asp:DropDownList>
    </div>
</div>
                                           
                                            <div class="col-md-2">
                                                <div class="mb-3">
                                                    <label class="form-label" for="message">Select File</label>                                                   
                                                </div>
                                            </div>
                                             <div class="col-md-3">
                                                <div class="mb-3">
                                                    
                                                    <asp:FileUpload ID="fileuploadExcel" CssClass="form-control" runat="server" />
                                                    <div>All products will be deleted and added only this excel products in the list </div>
                                                </div>
                                            </div>
                                           
                                           
                                           
                                            <div class="col-sm-3 text-end">
                                                <asp:LinkButton ID="Button1" runat="server" class="btn btn-primary px-4 mt-0" OnClick="LinkButton1_Click">Add</asp:LinkButton>
                                            </div>
                                        </div>
                                       
                                     

                                        
                                    </form>
                                </div><!--end card-body-->

                               


                            </div><!--end card-->
                        </div><!--end col-->
                    </div>
             <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
                  
</form>
    </body>
    </html>

