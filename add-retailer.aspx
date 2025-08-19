<%@ Page Title="" Language="C#" MasterPageFile="~/subadmin.master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" EnableEventValidation="false" AutoEventWireup="true" CodeFile="add-retailer.aspx.cs" Inherits="manage_dashboard" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <link rel="stylesheet" href="../plugins/jquery-steps/jquery.steps.css" />



    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
<script>
    $(function () {
        if ($("[id*=chk_state] input:checked").length == $("[id*=chk_state] input").length) {
            $("[id*=chkstateAll]").prop('checked', true);
        } else {
            $("[id*=chkstateAll]").prop('checked', false);
        }

        $("[id*=chkstateAll]").bind("click", function () {
            if ($(this).is(":checked")) {
                $("[id*=chk_state] input").prop('checked', true);
            } else {
                $("[id*=chk_state] input").prop('checked', false);
            }
        });
        $("[id*=chk_state] input").bind("click", function () {
            if ($("[id*=chk_state] input:checked").length == $("[id*=chk_state] input").length) {
                $("[id*=chkstateAll]").prop('checked', true);
            } else {
                $("[id*=chkstateAll]").prop('checked', false);
            }
        });

       
        DistrictCheckBox();
       

    });

    function DistrictCheckBox(){
        if ($("[id*=chk_district] input:checked").length == $("[id*=chk_district] input").length) {
            if ($("[id*=chk_district] input:checked").length != 0 && $("[id*=chk_district] input").length != 0) {
                $("[id*=chkdistrictAll]").prop('checked', true);
            }
        } else {
            $("[id*=chkdistrictAll]").prop('checked', false);
        }

        $("[id*=chkdistrictAll]").bind("click", function () {
            if ($(this).is(":checked")) {
                $("[id*=chk_district] input").prop('checked', true);
            } else {
                $("[id*=chk_district] input").prop('checked', false);
            }
        });
        $("[id*=chk_district] input").bind("click", function () {
            if ($("[id*=chk_district] input:checked").length == $("[id*=chk_district] input").length) {
                $("[id*=chkdistrictAll]").prop('checked', true);
            } else {
                $("[id*=chkdistrictAll]").prop('checked', false);
            }
        });
    }
</script>


     <div class="row">
                        <div class="col-sm-12">
                            <div class="page-title-box">
                                <div class="row">
                                    <div class="col">
                                        <h4 class="page-title">Update Retailer</h4>
                                        <ol class="breadcrumb">
                                            <li class="breadcrumb-item"><a href="dashboard.aspx">Dashboard</a></li>
                                            <li class="breadcrumb-item active">Update Retailer</li>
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
                                    <h4 class="card-title">Update Retailer</h4>
                                   
                                </div><!--end card-header-->
                                <div class="card-body">
                                   
                                    <div id="form-horizontal" class="form-horizontal form-wizard-wrapper wizard">
                                         

                                       
                                        <fieldset>
                                            <div class="row">
                                                <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label>
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtLastNameBilling" class="col-lg-3 col-form-label">Retailer Name</label>
                                                        <div class="col-lg-9">
                                                            <input id="txt_name" name="txt_name"  runat="server" type="text" class="form-control">
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" Display="Dynamic" ForeColor="Red" ControlToValidate="txt_name" runat="server" ErrorMessage="This field is required"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtCompanyBilling" class="col-lg-3 col-form-label">Contact Person</label>
                                                        <div class="col-lg-9">
                                                            <input id="txt_cperson" name="txt_cperson" runat="server" type="text" class="form-control">
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                            </div><!--end row-->
                                            <div class="row">
                                               
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFirstNameBilling" class="col-lg-3 col-form-label">Mobile No</label>
                                                        <div class="col-lg-9">
                                                            <asp:TextBox ID="txt_mob" runat="server" onkeypress="return isNumber(event)" class="form-control" TextMode="Number"></asp:TextBox>                                                            
 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" Display="Dynamic" ForeColor="Red" ControlToValidate="txt_mob" runat="server" ErrorMessage="This field is required"></asp:RequiredFieldValidator>
 <small id="emailHelp" class="form-text text-muted">Use this number as username for login to the site.</small>
<small id="emailHelp" class="form-text text-muted">We'll never share your phone no with anyone else.</small>
                                                        
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFirstNameBilling" class="col-lg-3 col-form-label">Landline No</label>
                                                        <div class="col-lg-9">
                                                           <asp:TextBox ID="txt_land" runat="server" onkeypress="return isNumber(event)" class="form-control" TextMode="Number"></asp:TextBox>                                                        
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtEmailAddressBilling" class="col-lg-3 col-form-label">Email ID</label>
                                                        <div class="col-lg-9">
                                                            <asp:TextBox ID="txt_email" runat="server" class="form-control"></asp:TextBox>
 <small id="emailHelp" class="form-text text-muted">We'll never share your email with anyone else.</small>
                                                        
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                            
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
                                                    <div class="form-group row">
                                                        <label for="txtCityBilling" class="col-lg-3 col-form-label">District</label>
                                                        <div class="col-lg-9">
                                                                  <asp:DropDownList ID="ddl_district" class="form-select" Width="100%" runat="server">
</asp:DropDownList> 
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtStateProvinceBilling" class="col-lg-3 col-form-label">Location</label>
                                                        <div class="col-lg-9">
                                                            <asp:TextBox ID="txt_loc" class="form-control"  runat="server"></asp:TextBox>
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                           
                                                <div class="col-md-6" style="display:none;">
                                                    <div class="form-group row">
                                                        <label for="txtTelephoneBilling" class="col-lg-3 col-form-label">Pincode</label>
                                                        <div class="col-lg-9">
                                                            <asp:TextBox ID="txt_pin" MaxLength="6" class="validate[custom[onlyNumberSp],maxSize[6],minSize[6]]" runat="server"></asp:TextBox>
<ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txt_pin"> </ajaxToolkit:FilteredTextBoxExtender>
               
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Address</label>
                                                        <div class="col-lg-9">
                                                             <asp:TextBox ID="txt_address" class="form-control"  runat="server"></asp:TextBox> </div>
                                                    </div><!--end form-group-->
                                                </div>
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Shop Type</label>
                                                        <div class="col-lg-9">
                                                            <asp:DropDownList ID="drp_type" class="form-select" runat="server"></asp:DropDownList>
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Location Type</label>
                                                        <div class="col-lg-9">
                                                            <asp:DropDownList ID="drp_loctype" class="form-select" runat="server"></asp:DropDownList>
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Shop Category</label>
                                                        <div class="col-lg-9">
                                                           <asp:DropDownList ID="drp_shopcat" AutoPostBack="true"  class="form-select" runat="server"></asp:DropDownList>
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Verify Status</label>
                                                        <div class="col-lg-9">
                                                            <asp:DropDownList ID="drp_veriftstatus" class="form-select" runat="server">
                                                                <asp:ListItem Value="0">Pending</asp:ListItem>
                                                                <asp:ListItem Value="1">Verified</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Block Status</label>
                                                        <div class="col-lg-9">
                                                                             <asp:DropDownList ID="drp_block" class="form-select" Width="100%" runat="server">
                     <asp:ListItem Value="0">Active</asp:ListItem>
                     <asp:ListItem Value="1">Block</asp:ListItem>
</asp:DropDownList> 
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                      <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Billing</label>
                                                        <div class="col-lg-9">
                                                                             <asp:DropDownList ID="drp_billing" class="form-select" Width="100%" runat="server">
                     <asp:ListItem Value="">Normal</asp:ListItem>
                     <asp:ListItem Value="d2r">D2R</asp:ListItem>
                     <asp:ListItem Value="ebo">EBO</asp:ListItem>
</asp:DropDownList> 
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->

                                               <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Payment Type</label>
                                                        <div class="col-lg-9">
                                                                             <asp:DropDownList ID="drp_pay_type" class="form-select" Width="100%" runat="server">
                     <asp:ListItem>Direct</asp:ListItem>
                     <asp:ListItem>Credit</asp:ListItem>
</asp:DropDownList> 
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->
                                                   <div class="col-md-6">
                                                    <div class="form-group row">
                                                        <label for="txtFaxBilling" class="col-lg-3 col-form-label">Credit Limit</label>
                                                        <div class="col-lg-9">
                                                                    <asp:TextBox ID="txt_creditlimit" class="form-control"  runat="server"></asp:TextBox>         
                                                        </div>
                                                    </div><!--end form-group-->
                                                </div><!--end col-->



                                                
                                               
                                              <div class="col-sm-12 text-end">
                                                <asp:LinkButton ID="Button1" runat="server" class="btn btn-primary px-4 mt-10" OnClick="LinkButton1_Click">Submit</asp:LinkButton>
                                            </div>
                                            </div><!--end row-->
                                        </fieldset><!--end fieldset-->

                                       
                                    </div><!--end form-->
                                </div><!--end card-body-->
                            </div><!--end card-->
                        </div><!--end col-->
                    </div><!--end row-->

                  
     <script src="assets/pages/jquery.forms-advanced.js"></script>


        <script src="../plugins/jquery-steps/jquery.steps.min.js"></script>
        <script src="assets/pages/jquery.form-wizard.init.js"></script>
        <script src="../plugins/select2/select2.min.js"></script>
</asp:Content>

