<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DeletePlan.aspx.cs" Inherits="IMU.EPM.Training.Tool.DeletePlan" %>
<%@ Register Src="~/Controls/Search.ascx" TagPrefix="uc" TagName="Search" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <asp:UpdatePanel ID="pnlDeleteplan" runat="server">
    <ContentTemplate>
      <div class="row">
        <div class="col-md-12">
          <div class="alert alert-info">
            <p>This page is for deleting plans. You can either delete one person's plan or delete plans for everyone.</p>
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
          <div class="form-group">
            <asp:RadioButtonList ID="rdDeleteCriteria" runat="server" AutoPostBack="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="rdDeleteCriteria_SelectedIndexChanged">
              <asp:ListItem Text="Delete For One Person" Value="One" Selected="True"></asp:ListItem>
              <asp:ListItem Text="Delete All Plans" Value="All"></asp:ListItem>
            </asp:RadioButtonList>
          </div>
        </div>
      </div>
      <uc:Search ID="ucSearchEmployee" runat="server" Header="Search For Employee" OnEmployeeFound="ucSearchEmployee_EmployeeFound" />
      <div class="row">
        <div class="col-md-12">
          <div class="btn-group">
            <asp:Button ID="btnDelete" runat="server" Text="Delete" Visible="false" CssClass="btn btn-success" OnClick="btnDelete_Click" />
          </div>
        </div>
      </div>
    </ContentTemplate>
    <Triggers>
      <asp:AsyncPostBackTrigger ControlID="btnDelete" EventName="Click" />
      <asp:AsyncPostBackTrigger ControlID="rdDeleteCriteria" EventName="SelectedIndexChanged" />
    </Triggers>
  </asp:UpdatePanel>
</asp:Content>
