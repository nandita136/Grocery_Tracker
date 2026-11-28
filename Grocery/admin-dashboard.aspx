<%@ Page Title="Admin Dashboard | Grocery Tracker" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="admin-dashboard.aspx.cs" Inherits="Grocery.admin_dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="app-shell admin-shell">
        <main class="main-area">
            <header class="topbar">
                <h1>Admin Dashboard</h1>
                <div class="profile-chip">
                    Administrator
                    <span class="avatar"><i class="fa-solid fa-shield-halved"></i></span>
                </div>
            </header>

            <section class="content">
                <!-- Modern KPI Cards (Live from SQL Server) -->
                <div class="admin-kpi">
                    <div class="kpi-card">
                        <div class="kpi-icon bg-blue-light">
                            <i class="fa-regular fa-user text-blue"></i>
                        </div>
                        <div class="kpi-info">
                            <strong id="total-users">
                                <asp:Literal ID="litTotalUsers" runat="server" Text="0" /></strong>
                            <span>Total Users</span>
                        </div>
                    </div>

                    <div class="kpi-card">
                        <div class="kpi-icon bg-green-light">
                            <i class="fa-solid fa-utensils text-green"></i>
                        </div>
                        <div class="kpi-info">
                            <strong id="total-meals">
                                <asp:Literal ID="litTotalMeals" runat="server" Text="0" /></strong>
                            <span>Total Meals</span>
                        </div>
                    </div>

                    <div class="kpi-card">
                        <div class="kpi-icon bg-orange-light">
                            <i class="fa-solid fa-cart-shopping text-orange"></i>
                        </div>
                        <div class="kpi-info">
                            <strong id="total-grocery">
                                <asp:Literal ID="litTotalGrocery" runat="server" Text="0" /></strong>
                            <span>Grocery Items</span>
                        </div>
                    </div>

                    <div class="kpi-card">
                        <div class="kpi-icon bg-purple-light">
                            <i class="fa-regular fa-clipboard text-purple"></i>
                        </div>
                        <div class="kpi-info">
                            <strong id="pending-requests">
                                <asp:Literal ID="litPendingRequests" runat="server" Text="0" /></strong>
                            <span>Pending Requests</span>
                        </div>
                    </div>
                </div>

                <!-- Recent Requests and Users Tables (Live from SQL Server) -->
                <div class="split-grid">
                    <div class="card">
                        <h2>Recent requests</h2>
                        <div class="table-wrap">
                            <table class="data-table">
                                <thead>
                                    <tr>
                                        <th>User</th>
                                        <th>Occasion</th>
                                        <th>Status</th>
                                    </tr>
                                </thead>
                                <tbody id="recent-requests">
                                    <asp:Repeater ID="rptRecentRequests" runat="server">
                                        <itemtemplate>
                                            <tr>
                                                <td><strong><%#: Eval("UserName") %></strong></td>
                                                <td><%#: Eval("Occasion") %></td>
                                                <td>
                                                    <span class='badge <%#: Convert.ToString(Eval("Status")).ToLower() %>'>
                                                        <%#: Eval("Status") %>
                                                    </span>
                                                </td>
                                            </tr>
                                        </itemtemplate>
                                    </asp:Repeater>
                                    <asp:PlaceHolder ID="phNoRecentRequests" runat="server" Visible="false">
                                        <tr>
                                            <td colspan="3" class="muted">No requests found.</td>
                                        </tr>
                                    </asp:PlaceHolder>
                                </tbody>
                            </table>
                        </div>
                    </div>

                    <div class="card">
                        <h2>Recent users</h2>
                        <div class="table-wrap">
                            <table class="data-table">
                                <thead>
                                    <tr>
                                        <th>Name</th>
                                        <th>Email</th>
                                        <th>Joined</th>
                                    </tr>
                                </thead>
                                <tbody id="recent-users">
                                    <asp:Repeater ID="rptRecentUsers" runat="server">
                                        <itemtemplate>
                                            <tr>
                                                <td><strong><%#: Eval("FullName") %></strong></td>
                                                <td><%#: Eval("Email") %></td>
                                                <td><%#: Eval("JoinedDate") %></td>
                                            </tr>
                                        </itemtemplate>
                                    </asp:Repeater>
                                    <asp:PlaceHolder ID="phNoRecentUsers" runat="server" Visible="false">
                                        <tr>
                                            <td colspan="3" class="muted">No users found.</td>
                                        </tr>
                                    </asp:PlaceHolder>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </section>
        </main>
    </div>

    <script>
protectAdminPage();
        setupAppShell(true, 'Admin Dashboard');
    </script>
</asp:Content>
