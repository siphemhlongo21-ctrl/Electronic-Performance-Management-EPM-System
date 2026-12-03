<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Search.ascx.cs" Inherits="IMU.EPM.Training.Tool.Controls.Search" %>

<div class="row">
  <div class="col-md-12">
    <asp:UpdatePanel ID="upnlSearch" runat="server">
      <ContentTemplate>
        <div class="row">
        <div class="col-md-12">
          <div class="alert alert-info">
            <p><asp:Label ID="lblHeader" runat="server"></asp:Label></p>
          </div>
        </div>
      </div>
        <div class="row">
          <div class="col-md-12">
            <asp:Label ID="lblAlert" runat="server" CssClass="text-danger"></asp:Label>
          </div>
        </div>
        <div class="row">
          <div class="col-md-4">
            <div class="form-group">
              <label class="control-label">Search By:</label>
              <asp:RadioButtonList ID="rdSearchBy" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rdSearchBy_SelectedIndexChanged" AutoPostBack="true">
                <asp:ListItem Selected="True" Text="Service Number" Value="rdiServiceNumber"></asp:ListItem>
                <asp:ListItem Text="Full Name" Value="rdiFullName"></asp:ListItem>
              </asp:RadioButtonList>
            </div>
          </div>
        </div>
        <div class="row" id="dvServiceNumber" runat="server" visible="true">
          <div class="col-md-4">
            <div class="form-group">
              <label for="<%: txtServiceNumber.ClientID %>">Service Number:</label>
              <asp:TextBox ID="txtServiceNumber" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
          </div>
        </div>
        <div class="row" id="dvFullName" runat="server" visible="false">
          <div class="col-md-4">
            <div class="form-group">
              <label for="<%: txtFirstName.ClientID %>">First Name:</label>
              <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
          </div>
          <div class="col-md-4">
            <div class="form-group">
              <label for="<%: txtSurname.ClientID %>">Surname:</label>
              <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
          </div>
        </div>
        <div class="row">
          <div class="col-md-4">
            <div class="btn-group">
              <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-success" OnClick="btnSearch_Click" />
            </div>
          </div>
        </div>
        <br />
        <div class="row">
          <div class="col-md-12">
            <asp:GridView ID="gdFoundEmployees" runat="server"  OnRowCommand="gdFoundEmployees_RowCommand" CssClass="table row-bordered table-striped" AutoGenerateColumns="false" Visible="false">
              <Columns>
                <asp:BoundField DataField="ServiceNumber" HeaderText="Service Number" />
                <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                <asp:BoundField DataField="Surname" HeaderText="Surname" />
                <asp:BoundField DataField="Department" HeaderText="Department" />
                <asp:BoundField DataField="TaskGrade" HeaderText="Task Grade" />
                <asp:TemplateField>
                  <ItemTemplate>
                    <asp:Button ID="btnSelect" runat="server" CommandArgument='<%# Newtonsoft.Json.JsonConvert.SerializeObject((IMU.EPM.Training.Tool.Employee)Container.DataItem) %>' CommandName="SelectedEmployee" CssClass="btn btn-primary" Text="Select" />
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
            </asp:GridView>
          </div>
        </div>
        <div class="row">
          <div class="col-md-12">
            <asp:GridView ID="gdSelectedEmployee" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false" Visible="false">
              <Columns>
                <asp:BoundField DataField="ServiceNumber" HeaderText="Service Number" />
                <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                <asp:BoundField DataField="Surname" HeaderText="Surname" />
                <asp:BoundField DataField="Department" HeaderText="Department" />
                <asp:BoundField DataField="TaskGrade" HeaderText="Task Grade" />
              </Columns>
            </asp:GridView>
          </div>
        </div>
      </ContentTemplate>
      <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        <asp:AsyncPostBackTrigger ControlID="gdFoundEmployees" EventName="RowCommand" />
        <asp:AsyncPostBackTrigger ControlID="rdSearchBy" EventName="SelectedIndexChanged" />
      </Triggers>
    </asp:UpdatePanel>
  </div>
</div>



