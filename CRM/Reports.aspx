<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="CRM.Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Reports Dashboard</h2>
    
    <!-- Statistics Cards -->
    <div class="row mb-4">
        <div class="col-md-3">
            <div class="card text-white bg-primary">
                <div class="card-body">
                    <h5 class="card-title">Total Tickets</h5>
                    <h2><asp:Label ID="lblTotalTickets" runat="server" Text="0"></asp:Label></h2>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-warning">
                <div class="card-body">
                    <h5 class="card-title">Open Tickets</h5>
                    <h2><asp:Label ID="lblOpenTickets" runat="server" Text="0"></asp:Label></h2>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-success">
                <div class="card-body">
                    <h5 class="card-title">Resolved Tickets</h5>
                    <h2><asp:Label ID="lblResolvedTickets" runat="server" Text="0"></asp:Label></h2>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-info">
                <div class="card-body">
                    <h5 class="card-title">Total Customers</h5>
                    <h2><asp:Label ID="lblTotalCustomers" runat="server" Text="0"></asp:Label></h2>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Charts -->
    <div class="row">
        <div class="col-md-6">
            <div class="card">
                <div class="card-header">
                    <h5>Tickets by Status</h5>
                </div>
                <div class="card-body">
                    <canvas id="statusChart"></canvas>
                </div>
            </div>
        </div>
        <div class="col-md-6">
            <div class="card">
                <div class="card-header">
                    <h5>Tickets by Priority</h5>
                </div>
                <div class="card-body">
                    <canvas id="priorityChart"></canvas>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Agent Performance -->
    <div class="row mt-4">
        <div class="col-12">
            <div class="card">
                <div class="card-header">
                    <h5>Agent Performance</h5>
                </div>
                <div class="card-body">
                    <asp:GridView ID="gvAgentPerformance" runat="server" CssClass="table table-striped" 
                        AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="AgentName" HeaderText="Agent Name" />
                            <asp:BoundField DataField="TotalAssigned" HeaderText="Total Assigned" />
                            <asp:BoundField DataField="OpenTickets" HeaderText="Open" />
                            <asp:BoundField DataField="InProgressTickets" HeaderText="In Progress" />
                            <asp:BoundField DataField="ResolvedTickets" HeaderText="Resolved" />
                            <asp:BoundField DataField="ClosedTickets" HeaderText="Closed" />
                            <asp:BoundField DataField="AvgResolutionTime" HeaderText="Avg Resolution (Days)" DataFormatString="{0:N1}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <script>
        // Status Chart
        var statusCtx = document.getElementById('statusChart').getContext('2d');
        var statusChart = new Chart(statusCtx, {
            type: 'pie',
            data: {
                labels: <%= StatusLabels %>,
                datasets: [{
                    data: <%= StatusData %>,
                    backgroundColor: ['#0d6efd', '#ffc107', '#198754', '#6c757d']
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        position: 'bottom',
                    }
                }
            }
        });

        // Priority Chart
        var priorityCtx = document.getElementById('priorityChart').getContext('2d');
        var priorityChart = new Chart(priorityCtx, {
            type: 'bar',
            data: {
                labels: <%= PriorityLabels %>,
                datasets: [{
                    label: 'Number of Tickets',
                    data: <%= PriorityData %>,
                    backgroundColor: ['#0dcaf0', '#0d6efd', '#ffc107', '#dc3545']
                }]
            },
            options: {
                responsive: true,
                scales: {
                    y: {
                        beginAtZero: true
                    }
                }
            }
        });
    </script>
</asp:Content>