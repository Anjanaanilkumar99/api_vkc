<%@ Page Title="" Language="C#" MasterPageFile="~/blank.master" ValidateRequest="false" EnableEventValidation="false" AutoEventWireup="true" CodeFile="test-new-page.aspx.cs" Inherits="manage_dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div class="row">
                        <div class="col-sm-12">
                            <div class="page-title-box">
                                <div class="row">
                                    <div class="col">
                                        <h4 class="page-title">Register EBO</h4>
                                        <ol class="breadcrumb">
                                            <li class="breadcrumb-item"><a href="dashboard.aspx">Dashboard</a></li>
                                            <li class="breadcrumb-item active">Register EBO</li>
                                        </ol>
                                    </div><!--end col-->
                                    <div class="col-auto align-self-center">
                                        
                                    </div><!--end col-->  
                                </div><!--end row-->                                                              
                            </div><!--end page-title-box-->
                        </div><!--end col-->
                    </div>
                  
                   <div class="row">
                        <div class="col-sm-12">
                            <div class="card">
                                <div class="card-header">
                                    <h4 class="card-title">Manage EBO</h4>

                                </div><!--end card-header-->
                                <div class="card-body">
                                    <form class="">
                                        <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label>
                                       

                                        <div class="row">
                                            <div class="col-md-6">
                                                <div class="mb-3">
                                                    <label class="form-label" for="message">Name</label>
                                                    <input runat="server" type="text" class="form-control" id="txt_name" required="">
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" Display="Dynamic" ForeColor="Red" ControlToValidate="txt_name" runat="server" ErrorMessage="This field is required"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                             <div class="col-md-6">
     <div class="mb-3">
         <label class="form-label" for="message">Mobile</label>
         <input runat="server" type="text" class="form-control" id="txt_mobile" required="">
         <asp:RequiredFieldValidator ID="RequiredFieldValidator2" Display="Dynamic" ForeColor="Red" ControlToValidate="txt_mobile" runat="server" ErrorMessage="This field is required"></asp:RequiredFieldValidator>
     </div>
 </div>

                                             <div class="col-md-6">
    <div class="mb-3">
        <label class="form-label" for="message">Email</label>
        <input runat="server" type="text" class="form-control" id="txt_email" required="">
        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" Display="Dynamic" ForeColor="Red" ControlToValidate="txt_email" runat="server" ErrorMessage="This field is required"></asp:RequiredFieldValidator>
    </div>
</div>
                                             <div class="col-md-6">
    <div class="mb-3">
        <label class="form-label" for="message">Address</label>
        <input runat="server" type="text" class="form-control" id="txt_address" required="">
        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" Display="Dynamic" ForeColor="Red" ControlToValidate="txt_address" runat="server" ErrorMessage="This field is required"></asp:RequiredFieldValidator>
    </div>
</div>

                                                                                         <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtAddress1Billing" class="col-lg-3 col-form-label">Country</label>
                                                        <div class="col-lg-9">
                                                                   <asp:DropDownList OnSelectedIndexChanged="Country_SelectedIndexChanged" class="form-select" AutoPostBack="true" ID="ddl_country" Width="100%" runat="server">
</asp:DropDownList> 
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->

                                                 <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtAddress2Billing" class="col-lg-3 col-form-label">State</label>
                                                        <div class="col-lg-9">
                                                          
                                                                        <asp:DropDownList OnSelectedIndexChanged="State_SelectedIndexChanged" class="form-select" AutoPostBack="true" ID="ddl_state" Width="100%" runat="server">
</asp:DropDownList> 
                                                             
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                                                         <div class="col-md-6">
                                                 <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtCityBilling" class="col-lg-3 col-form-label">District</label>
                                                        <div class="col-lg-9">
                                                                  <asp:DropDownList ID="ddl_district" class="form-select" Width="100%" runat="server">
</asp:DropDownList> 
                                                        </div>
                                                    </div>
                                                </div>

                                            <div class="col-sm-1 text-end">
                                                <asp:LinkButton ID="Button1" runat="server" class="btn btn-primary px-4 mt-10" OnClick="LinkButton1_Click">Add</asp:LinkButton>
                                            </div>
                                        </div>
                                       
                                     

                                        
                                    </form>
                                </div><!--end card-body-->

                                <div class="card-body">
                                    <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                                </div>


                            </div><!--end card-->
                        </div><!--end col-->
                    </div>

                  
</asp:Content>

