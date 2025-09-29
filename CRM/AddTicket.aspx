<%@ Page Title="Add Ticket" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddTicket.aspx.cs" Inherits="CRM.AddTicket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-10 mx-auto">
            <h2>Create New Ticket</h2>
            
            <asp:Panel ID="ErrorPanel" runat="server" Visible="false" CssClass="alert alert-danger">
                <asp:Label ID="lblError" runat="server"></asp:Label>
            </asp:Panel>
            
            <div class="card mt-4">
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label">Title <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTitle" runat="server" 
                            ControlToValidate="txtTitle" ErrorMessage="Title is required" 
                            CssClass="text-danger small" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>
                    
                    <div class="mb-3">
                        <label class="form-label">Description <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDescription" runat="server" 
                            ControlToValidate="txtDescription" ErrorMessage="Description is required" 
                            CssClass="text-danger small" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>
                    
                    <div class="row">
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Customer <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvCustomer" runat="server" 
                                ControlToValidate="ddlCustomer" InitialValue="0" 
                                ErrorMessage="Please select a customer" 
                                CssClass="text-danger small" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Priority <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select Priority</asp:ListItem>
                                <asp:ListItem>Low</asp:ListItem>
                                <asp:ListItem Selected="True">Medium</asp:ListItem>
                                <asp:ListItem>High</asp:ListItem>
                                <asp:ListItem>Urgent</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Assign To</label>
                            <asp:DropDownList ID="ddlAssignTo" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                        </div>
                    </div>
                    
                    <div class="mt-4">
                        <asp:Button ID="btnSave" runat="server" Text="Create Ticket" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="False" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>