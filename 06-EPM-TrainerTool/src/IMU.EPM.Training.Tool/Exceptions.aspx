<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Exceptions.aspx.cs" Inherits="IMU.EPM.Training.Tool.Exceptions" %>
<%@ Register Src="~/Controls/Search.ascx" TagPrefix="uc" TagName="Search" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <asp:UpdatePanel ID="upnlActivate" runat="server">
    <ContentTemplate>
      <div class="row">
        <div class="col-md-12">
          <div class="alert alert-info">
            <p>Since the system automatically closes periods/stages of performance management. Here you can allow employee to action
               a plan even when the period is closed. Periods/Stages are: Plan Creation, Midterm Review and Final Review. 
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
      <uc:Search ID="ucSearch" runat="server" Header="Search For Manager" OnEmployeeFound="ucSearch_EmployeeFound" />
      <div class="row">
        <div class="col-md-12">
          <div class="form-group">
            <asp:Button ID="btnAddExceptions" runat="server" Text="Add Exceptions" CssClass="btn btn-success" Visible="false" OnClick="btnAddExceptions_Click" />
          </div>
        </div>
      </div>
    </ContentTemplate>
    <Triggers>
      <asp:AsyncPostBackTrigger ControlID="btnAddExceptions" EventName="Click" />
    </Triggers>
  </asp:UpdatePanel>
</asp:Content>
