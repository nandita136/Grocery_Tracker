<%@ Page Title="Special Meal Requests | Grocery Tracker Admin" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="admin-special-meals.aspx.cs" Inherits="Grocery.admin_special" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="app-shell admin-shell">
        <main class="main-area">
            <header class="topbar">
                <h1>Special Meal Requests</h1>
                <div class="profile-chip">
                    Administrator
                    <span class="avatar"><i class="fa-solid fa-shield-halved"></i></span>
                </div>
            </header>

            <section class="content">
                <div class="toolbar" style="margin-bottom: 24px;">
                    <select id="request-filter" style="padding: 10px 14px; border: 1px solid var(--border); border-radius: 8px; background: #fff; font-weight: 600; color: var(--dark);">
                        <option value="">All statuses</option>
                        <option value="Pending">Pending</option>
                        <option value="Accepted">Accepted</option>
                        <option value="Rejected">Rejected</option>
                    </select>
                </div>

                <div id="admin-request-cards" class="admin-requests-grid">
                    <!-- Request cards injected by JS from SQL Server JSON -->
                </div>
            </section>
        </main>
    </div>

    <!-- Requests JSON loaded from SQL Server -->
    <asp:HiddenField ID="hfRequestsJson" runat="server" ClientIDMode="Static" />

    <!-- Reject Payload -->
    <asp:HiddenField ID="hfRejectRequestID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfRejectReason" runat="server" ClientIDMode="Static" />
    <asp:Button ID="btnRejectRequestDB" runat="server" Text="Reject" ClientIDMode="Static"
        OnClick="btnRejectRequestDB_Click" Style="display: none;" />

    <!-- Accept + Add Meal Payload -->
    <asp:HiddenField ID="hfAcceptMealPayload" runat="server" ClientIDMode="Static" />
    <asp:Button ID="btnAcceptAndAddMealDB" runat="server" Text="Accept" ClientIDMode="Static"
        OnClick="btnAcceptAndAddMealDB_Click" Style="display: none;" />

    <script src="js/admin-special-meals.js"></script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            protectAdminPage();
            setupAppShell(true, 'Special Meal Requests');
            initAdminRequests();
        });
    </script>
</asp:Content>
