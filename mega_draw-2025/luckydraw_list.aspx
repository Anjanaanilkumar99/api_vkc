<%@ Page Title="" Language="C#" MasterPageFile="~/mega_draw-2025/manage.master" AutoEventWireup="true" CodeFile="luckydraw_list.aspx.cs" Inherits="customer_scheme_luckydraw_list" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="row">
                        <div class="col">
                            <!-- <h4 class="page-title">Form Elements</h4>-->
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a>Dashboard</a></li>
                                <li class="breadcrumb-item active">Lucky Draw</li>
                            </ol>
                        </div>
                        <!--end col-->
                        <div class="col-auto align-self-center">
                        </div>
                        <!--end col-->
                    </div>
                    <!--end row-->
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>
        <!--end row-->
        <!-- end page title end breadcrumb -->



        <div class="row">
            <asp:Label ID="lbl_AlertMsg" runat="server" Text=""></asp:Label>
            <div class="col-lg-12">

            




                <asp:Panel ID="Panel1" runat="server">

                    <div class="widget">
                        <div class="whead">
                            <%--<h6>Search Result</h6>--%>
                           <%-- <asp:LinkButton ID="lnkdwnld" runat="server"
                                class='tablectrl_small bGreen tipS ' Style="margin-top: 5px; color: white;"
                                OnClick="lnkdwnld_Click">Download</asp:LinkButton>--%>
                        </div>
                        <div id="dyn2" class="shownpars">
                            <a class="tOptions act" title="Options">
                                <img src="images/icons/color/settings.png" alt="" /></a>
                            <asp:Label ID="lbl_employee" runat="server" Text=""></asp:Label>

                        </div>
                    </div>

                </asp:Panel>



            </div>
            <!--end col-->
        </div>
        <!--end row-->




    </div>
</asp:Content>




