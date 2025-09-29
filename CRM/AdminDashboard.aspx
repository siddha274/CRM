<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="CRM.AdminDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Admin Dashboard</h2>
    <p>Welcome, Admin! You have full access.</p>
    <div class="list-group">
        <a href="Customers.aspx" class="list-group-item list-group-item-action">Manage Customers</a>
        <a href="Agents.aspx" class="list-group-item list-group-item-action">Manage Agents</a>
        <a href="Tickets.aspx" class="list-group-item list-group-item-action">Manage Tickets</a>
        <a href="Reports.aspx" class="list-group-item list-group-item-action">View Reports</a>
    </div>
</asp:Content>
