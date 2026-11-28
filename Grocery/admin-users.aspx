<%@ Page Title="Users | Grocery Tracker Admin" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="admin-users.aspx.cs" Inherits="Grocery.admin_users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="app-shell admin-shell">
        <main class="main-area">

            <header class="topbar">
                <h1>Users</h1>
                <div class="profile-chip">
                    Administrator
                    <span class="avatar">
                        <i class="fa-solid fa-shield-halved"></i>
                    </span>
                </div>
            </header>

            <section class="content">

                <div class="page-header">
                    <h1>All registered users</h1>
                </div>

                <div class="toolbar">
                    <asp:TextBox
                        ID="user_search"
                        runat="server"
                        placeholder="Search name or email"
                        ClientIDMode="Static">
                    </asp:TextBox>
                </div>

                <div class="card table-wrap">
                    <table class="data-table">
                        <thead>
                            <tr>
                                <th>Name</th>
                                <th>Email</th>
                                <th>Role</th>
                                <th>Joined</th>
                            </tr>
                        </thead>

                        <tbody id="users-body">
                            <asp:Repeater ID="rptUsers" runat="server">
                                <itemtemplate>
                                    <tr class="user-data-row">
                                        <td><strong><%#: Eval("FullName") %></strong></td>
                                        <td><%#: Eval("Email") %></td>
                                        <td><%#: Eval("Role") %></td>
                                        <td><%#: Eval("Joined") %></td>
                                    </tr>
                                </itemtemplate>

                                <footertemplate>
                                    <% if (rptUsers.Items.Count == 0)
                                    { %>
                                    <tr>
                                        <td colspan="4" class="muted">No users found.</td>
                                    </tr>
                                    <% } %>
                                </footertemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>

            </section>
        </main>
    </div>

    <script>
        protectAdminPage();
        setupAppShell(true, 'Users');

        const searchBox = document.getElementById('user_search');
        const usersBody = document.getElementById('users-body');

        if (searchBox && usersBody) {
            searchBox.addEventListener('input', function () {
                const query = this.value.toLowerCase().trim();
                const rows = usersBody.querySelectorAll('tr.user-data-row');

                rows.forEach(function (row) {
                    row.style.display =
                        row.textContent.toLowerCase().includes(query) ? '' : 'none';
                });
            });
        }
    </script>
</asp:Content>
