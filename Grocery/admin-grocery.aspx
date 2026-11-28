<%@ Page Title="Grocery Items | Grocery Tracker Admin" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="admin-grocery.aspx.cs" Inherits="Grocery.admin_grocery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="app-shell admin-shell">
        <main class="main-area">
            <header class="topbar">
                <h1>Grocery Items</h1>
                <div class="profile-chip">
                    Administrator
                    <span class="avatar"><i class="fa-solid fa-shield-halved"></i></span>
                </div>
            </header>

            <section class="content">
                <!-- Search Bar -->
                <div class="toolbar" style="margin-bottom: 24px;">
                    <input id="admin-grocery-search" placeholder="Search by item, user, or category..."
                        style="width: 100%; max-width: 400px; padding: 12px 16px; border: 1px solid var(--border); border-radius: 12px; font-size: 0.95rem; outline: none;" />
                </div>

                <!-- Hidden Field containing Saved Grocery Data from SQL Server -->
                <asp:HiddenField ID="hfSavedGroceryJson" runat="server" ClientIDMode="Static" />

                <!-- Main Container for Grouped Lists -->
                <div id="admin-grocery-body" style="display: flex; flex-direction: column; gap: 24px;">
                </div>
            </section>
        </main>
    </div>

    <script src="js/admin-grocery.js"></script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            protectAdminPage();
            setupAppShell(true, 'Grocery Items');
            initAdminGrocery();
        });
    </script>
</asp:Content>
