<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ActivateUser.aspx.cs" Inherits="IMU.EPM.Training.Tool.ActivateUser" %>
<%@ Register Src="~/Controls/Search.ascx" TagPrefix="uc" TagName="Search" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <asp:UpdatePanel ID="upnlActivate" runat="server">
    <ContentTemplate>
      <div class="row">
        <div class="col-md-12">
          <div class="alert alert-info">
            <p>This page is for user's from electricity. After they have registered on EPM they will be required to activate their EPM account.
               Which is where this functionality come in. Instead of them going into their emails to click the activation email, you as a trainer can do that on their behalf.
            </p>
          </div>
        </div>
      </div>
      <div class="row">
        <div class="col-md-12">
          <asp:Label ID="lblAlert" runat="server" CssClass="text-danger"></asp:Label>
          <asp:Label ID="lblMsg" runat="server" CssClass="text-success"></asp:Label>
        </div> 
      </div>
      <uc:Search ID="ucSearch" runat="server" Header="Search For Employee" OnEmployeeFound="ucSearch_EmployeeFound" />
    </ContentTemplate>    
  </asp:UpdatePanel>
</asp:Content>
