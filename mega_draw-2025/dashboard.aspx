<%@ Page Title="" Language="C#" MasterPageFile="~/mega_draw/manage.master" AutoEventWireup="true" CodeFile="dashboard.aspx.cs" Inherits="customer_scheme_dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <div class="container-fluid">
                    <!-- Page-Title -->
                    <div class="row">
                        <div class="col-sm-12">
                            <div class="page-title-box">
                                <div class="row">
                                    <div class="col">
                                      
                                        <ol class="breadcrumb">
                                           
                                            <li class="breadcrumb-item active">Dashboard</li>
                                        </ol>
                                    </div><!--end col-->

                                       <div class="col-lg-7 col-nd-7 col-sm-12 align-self-center">

                            <div class="row">
                                <!-- <div class="col-sm-2">
                                             <i class="fa fa-filter"></i>   Filter
                                            </div> -->
                                
                                                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:DropDownList ID="drp_scheme" class="select2 form-control mb-3 custom-select" Style="width: 100%; height: 36px;" runat="server">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="input-group">
                                        <input type="text" placeholder="From Date" id="txtfrm" runat="server" autocomplete="off" class="form-control datepicker2" />
                                        <span class="input-group-text"><i class="ti ti-calendar font-16"></i></span>
                                    </div>
                                </div>
                                 <div class="col-sm-3">
                                     <div class="input-group">
                                        <input type="text" placeholder="To Date" id="txtto" runat="server" autocomplete="off" class="form-control datepicker2" />
                                        <span class="input-group-text"><i class="ti ti-calendar font-16"></i></span>
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <asp:Button Style="width: 100%;" ID="btn_submit" class="btn btn-primary "
                                            runat="server" Text="Apply" OnClick="btn_submit_Click" />
                                    </div>
                                </div>

                            </div>

                        </div>
                        <!--end col-->

                                </div><!--end row-->                                                              
                            </div><!--end page-title-box-->
                        </div><!--end col-->
                    </div><!--end row-->
                    <!-- end page title end breadcrumb -->
					 
					
					
                    <div class="row">
                     

                        <asp:Literal ID="ltlContent" runat="server" />
                    </div><!--end row-->
					 
					
					
             
                </div><!-- container -->
</asp:Content>

