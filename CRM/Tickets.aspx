<%@ Page Title="Tickets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Tickets.aspx.cs" Inherits="CRM.Tickets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row mb-4">
        <div class="col">
            <h2>Support Tickets</h2>
        </div>
        <div class="col text-end">
            <asp:Button ID="btnAddTicket" runat="server" Text="Create New Ticket" CssClass="btn btn-primary" 
                OnClick="btnAddTicket_Click" />
        </div>
    </div>

    <asp:Panel ID="MessagePanel" runat="server" Visible="false">
        <div class="alert alert-success alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    </asp:Panel>

    <!-- Filters -->
    <div class="card mb-4">
        <div class="card-body">
            <div class="row">
                <div class="col-md-3">
                    <label class="form-label">Status</label>
                    <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select" AutoPostBack="true" 
                        OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                        <asp:ListItem Value="">All Status</asp:ListItem>
                        <asp:ListItem>Open</asp:ListItem>
                        <asp:ListItem>In Progress</asp:ListItem>
                        <asp:ListItem>Resolved</asp:ListItem>
                        <asp:ListItem>Closed</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label class="form-label">Priority</label>
                    <asp:DropDownList ID="ddlPriorityFilter" runat="server" CssClass="form-select" AutoPostBack="true" 
                        OnSelectedIndexChanged="ddlPriorityFilter_SelectedIndexChanged">
                        <asp:ListItem Value="">All Priority</asp:ListItem>
                        <asp:ListItem>Low</asp:ListItem>
                        <asp:ListItem>Medium</asp:ListItem>
                        <asp:ListItem>High</asp:ListItem>
                        <asp:ListItem>Urgent</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-body">
            <asp:GridView ID="gvTickets" runat="server" CssClass="table table-striped" 
                AutoGenerateColumns="False" DataKeyNames="TicketID"
                OnRowCommand="gvTickets_RowCommand">
                <Columns>
                    <asp:BoundField DataField="TicketID" HeaderText="ID" ReadOnly="True" />
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class='badge bg-<%# GetStatusColor(Eval("Status").ToString()) %>'>
                                <%# Eval("Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Priority">
                        <ItemTemplate>
                            <span class='badge bg-<%# GetPriorityColor(Eval("Priority").ToString()) %>'>
                                <%# Eval("Priority") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="AssignedTo" HeaderText="Assigned To" />
                    <asp:BoundField DataField="CreatedDate" HeaderText="Created" DataFormatString="{0:MM/dd/yyyy}" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnView" runat="server" CommandName="ViewTicket" 
                                CommandArgument='<%# Eval("TicketID") %>' CssClass="btn btn-sm btn-info">
                                <i class="fas fa-eye"></i> View
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditTicket" 
                                CommandArgument='<%# Eval("TicketID") %>' CssClass="btn btn-sm btn-warning">
                                <i class="fas fa-edit"></i> Edit
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="text-center py-4">
                        <p>No tickets found.</p>
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>