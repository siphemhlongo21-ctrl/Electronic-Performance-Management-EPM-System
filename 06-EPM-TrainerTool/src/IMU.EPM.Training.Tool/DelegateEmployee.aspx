<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DelegateEmployee.aspx.cs" Inherits="IMU.EPM.Training.Tool.DelegateEmployee" %>
<%@ Register Src="~/Controls/Search.ascx" TagPrefix="uc" TagName="Search" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <asp:UpdatePanel ID="upnlDelegate" runat="server">
    <ContentTemplate>
      <div class="row">
        <div class="col-md-12">
          <div class="alert alert-info">            
            <p>For employees who will be sent to train as delegatee. You can assign the employee as delegatee of the manager that sent them.</p>
          </div>
        </div>
      </div>
      <div class="row">
        <div class="col-md-12">
          <asp:Label ID="lblAlert" runat="server" CssClass="text-danger"></asp:Label>
          <asp:Label ID="lblMsg" runat="server" CssClass="text-success"></asp:Label>
        </div> 
      </div>
      <div class="row">
        <div class="col-md-12">
          
        </div>
      </div>
      <div class="row">
        <div class="col-md-12">
          
        </div>
      </div>
      <uc:Search ID="ucSearchManager" Header="Search For Manager" runat="server" OnEmployeeFound="ucSearchManager_EmployeeFound" />
      <uc:Search ID="ucSearchEmployee" Header="Search For Employee" runat="server" Visible="false" OnEmployeeFound="ucSearchEmployee_EmployeeFound" />
      <div class="row">
        <div class="col-md-12">
          <div class="form-group">
            <asp:CheckBoxList ID="chklActions" runat="server" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="chklActions_SelectedIndexChanged">
              <asp:ListItem Text="Allow delegatee to create plans" Value="1"></asp:ListItem>
              <asp:ListItem Text="Allow delegatee to do MTA" Value="2"></asp:ListItem>
              <asp:ListItem Text="Allow delegatee to do final review" Value="3"></asp:ListItem>              
            </asp:CheckBoxList>
          </div>
        </div>
      </div>
      <div class="row">
        <div class="col-md-12">
          <div class="form-group">
            <asp:Button ID="btnDelegate" runat="server" Text="Delegate" CssClass="btn btn-success" Visible="false" OnClick="btnDelegate_Click"  />
          </div>
        </div>
      </div>
    </ContentTemplate>
    <Triggers>
      <asp:AsyncPostBackTrigger ControlID="chklActions" EventName="SelectedIndexChanged" />
      <asp:AsyncPostBackTrigger ControlID="btnDelegate" EventName="Click" />
    </Triggers>
  </asp:UpdatePanel>
</asp:Content>
