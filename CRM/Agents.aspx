<%@ Page Title="Agents" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Agents.aspx.cs" Inherits="CRM.Agents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row mb-4">
        <div class="col">
            <h2>Agents Management</h2>
        </div>
        <div class="col text-end">
            <asp:Button ID="btnAddAgent" runat="server" Text="Add New Agent" CssClass="btn btn-primary" 
                OnClick="btnAddAgent_Click" />
        </div>
    </div>

    <asp:Panel ID="MessagePanel" runat="server" Visible="false">
        <div class="alert alert-success alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    </asp:Panel>

    <div class="card">
        <div class="card-body">
            <asp:GridView ID="gvAgents" runat="server" CssClass="table table-striped" 
                AutoGenerateColumns="False" DataKeyNames="UserID"
                OnRowCommand="gvAgents_RowCommand" OnRowDeleting="gvAgents_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="UserID" HeaderText="ID" ReadOnly="True" />
                    <asp:BoundField DataField="Username" HeaderText="Username" />
                    <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge bg-success" : "badge bg-danger" %>'>
                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CreatedDate" HeaderText="Created Date" DataFormatString="{0:MM/dd/yyyy}" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditAgent" 
                                CommandArgument='<%# Eval("UserID") %>' CssClass="btn btn-sm btn-warning">
                                <i class="fas fa-edit"></i> Edit
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnToggle" runat="server" CommandName="ToggleStatus" 
                                CommandArgument='<%# Eval("UserID") %>' 
                                CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-sm btn-secondary" : "btn btn-sm btn-success" %>'>
                                <i class="fas fa-power-off"></i> <%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="text-center py-4">
                        <p>No agents found.</p>
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>