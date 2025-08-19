<%@ Page Title="" Language="C#" MasterPageFile="~/manage/manage.master" AutoEventWireup="true" CodeFile="view_claim_count.aspx.cs" EnableViewStateMac="false" EnableEventValidation="false" Inherits="manage_dashboard1" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style>
#ContentPlaceHolder1_GridView1 li {
display: block;
padding: 8px 24px 8px 12px;
font-size: 11px;
border-bottom: 1px solid #ddd;
border-top: 1px solid #fdfdfd;
position: relative;
background: #fafafa;
background: -moz-linear-gradient(top, #fafafa 0%, #eeeeee 100%);
background: -webkit-gradient(linear, left top, left bottom, color-stop(0%,#fafafa), color-stop(100%,#eeeeee));
background: -webkit-linear-gradient(top, #fafafa 0%,#eeeeee 100%);
background: -o-linear-gradient(top, #fafafa 0%,#eeeeee 100%);
background: -ms-linear-gradient(top, #fafafa 0%,#eeeeee 100%);
background: linear-gradient(top, #fafafa 0%,#eeeeee 100%);
filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#fafafa', endColorstr='#eeeeee',GradientType=0 );
}
</style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  
  <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods = "true">
</asp:ScriptManager>

<fieldset>
        <div class="widget">
            <div class="whead">
                <h6>
                    Search Claims</h6>
            </div>
            <div class="formRow fluid ">
                <div class="grid1">
                    <label>
                        Type: <span class="req"></span></label></div>
                <div class="grid4">
                   <asp:DropDownList ID="drp_type" class="" 
                        style="width:100%;text-transform:uppercase;" runat="server"
                       >
                       <asp:ListItem Value="">Select Type</asp:ListItem>
                       <asp:ListItem Value="dealer">dealer</asp:ListItem>
                       <asp:ListItem Value="subdealer">sub dealer</asp:ListItem>
                       <asp:ListItem Value="retailer">retailer</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="grid1">
                    <label>
                        Scheme: <span class="req"></span></label></div>
                <div class="grid4">
                   <asp:DropDownList required ID="drpe_scheme" class="" 
                        style="width:100%;text-transform:uppercase;" runat="server">
                     
                    </asp:DropDownList>
                </div>

                
               
            </div>

               <div class="formRow fluid ">
                                   <div class="grid1">
                    <label>
                        Prize Type: <span class="req"></span></label></div>
                <div class="grid4">
                                 <asp:DropDownList ID="ddl_prizetype" style="width:100%;" runat="server" >  
            <asp:ListItem Value="">All Prize</asp:ListItem>  
            <asp:ListItem Value="Gift">Gift</asp:ListItem>  
            <asp:ListItem Value="Cash">Cash</asp:ListItem>   
        </asp:DropDownList>  
                </div>

  <asp:Button ID="btn_submit" class="buttonM bBlack pull-left" style="margin-left: 15px;color: white;"  OnClientClick="jQuery('#form1').validationEngine();"
                        runat="server" Text="Search" OnClick="btn_submit_Click" />
               <asp:LinkButton ID="lnkdwnld" runat="server"   
                    class='tablectrl_small bGreen tipS ' style="margin-left: 15px;color: white;" 
                    onclick="lnkdwnld_Click">Download</asp:LinkButton>

</div>
            
        </div>
    </fieldset>


  
    <fieldset>
     <div class="widget">
            <div class="whead"><h6>Claim</h6> </div>
            <div id="dyn2" class="shownpars">
                <a class="tOptions act" title="Options"><img src="../manage/images/icons/color/settings.png" alt="" /></a>
                <asp:Label ID="lbl_employee" runat="server" Text=""></asp:Label>
                
            </div>
           
            </div>
  </fieldset>

           

</asp:Content>

