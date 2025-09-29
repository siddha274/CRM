<%@ Page Title="Agent Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AgentDashboard.aspx.cs" Inherits="CRM.AgentDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Agent Dashboard</h2>
    <p>Welcome, Agent! You can manage Customers and Tickets.</p>
    <div class="list-group">
        <a href="Customers.aspx" class="list-group-item list-group-item-action">View Customers</a>
        <a href="Tickets.aspx" class="list-group-item list-group-item-action">Manage Tickets</a>
    </div>
</asp:Content>
