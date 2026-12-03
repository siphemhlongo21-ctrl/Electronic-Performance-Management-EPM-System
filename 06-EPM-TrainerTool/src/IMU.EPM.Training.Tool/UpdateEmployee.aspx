<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UpdateEmployee.aspx.cs" Inherits="IMU.EPM.Training.Tool.UpdateEmployee" %>

<%@ Register Src="~/Controls/Search.ascx" TagPrefix="uc" TagName="Search" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <asp:UpdatePanel ID="upnlUpdate" runat="server">
    <ContentTemplate>
      <div class="row">
        <div class="col-md-12">
          <div class="alert alert-info">
            <p>As a trainer you can use this plan to delete email of an employee and also set / remove manager status of employee.</p>
          </div>
        </div>
      </div>
      <div class="row">
        <div class="col-md-12">
          <asp:Label ID="lblAlert" runat="server" CssClass="text-danger"></asp:Label>
          <asp:Label ID="lblMessage" runat="server" CssClass="text-success"></asp:Label>
        </div>
      </div>
      <uc:Search ID="ctrlSearch" runat="server" Header="Search For Employee" OnEmployeeFound="ctrlSearch_EmployeeFound" />      
      <div class="row" id="dvUpdate" runat="server" visible="false">
        <div class="col-md-4">
          <div class="form-group">
            <label for="<%:txtEmail.ClientID %>" class="control-label">Email:</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
          </div>          
          <div class="form-group">
            <label for="<%:chkManager.ClientID %>" class="control-label">
              <asp:CheckBox ID="chkManager" runat="server" />
              Is Manager
            </label>
          </div>
          <div class="form-group">
            <label for="<%:txtManagerServiceNumber.ClientID %>" class="control-label">Manager Service Number:</label>
            <asp:TextBox ID="txtManagerServiceNumber" runat="server" CssClass="form-control"></asp:TextBox>
          </div>
          <div class="form-group">
            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-success" Visible="false" OnClick="btnUpdate_Click" />
          </div>
        </div>
      </div>
    </ContentTemplate>
    <Triggers>
     <%-- <asp:AsyncPostBackTrigger ControlID="btnUpdate" EventName="Click" />--%>
    </Triggers>
  </asp:UpdatePanel>
</asp:Content>
