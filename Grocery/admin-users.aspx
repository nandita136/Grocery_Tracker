<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="admin-users.aspx.cs" Inherits="Grocery.admin_users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!doctype html>
    <html>
    <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width,initial-scale=1">
        <title>Users | Grocery Tracker Admin</title>

        <link rel="preconnect" href="https://fonts.googleapis.com">
        <link href="https://fonts.googleapis.com/css2?family=Nunito:wght@400;600;700;800;900&family=Quicksand:wght@600;700&display=swap" rel="stylesheet">

        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.2/css/all.min.css">
        <link rel="stylesheet" href="css/style.css">
        <link rel="stylesheet" href="css/dashboard.css">
        <link rel="stylesheet" href="css/admin.css">
    </head>

    <body>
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
                                    <ItemTemplate>
                                        <tr>
                                            <td><%#: Eval("FullName") %></td>
                                            <td><%#: Eval("Email") %></td>
                                            <td><%#: Eval("Role") %></td>
                                            <td><%#: Eval("Joined") %></td>
                                        </tr>
                                    </ItemTemplate>

                                    <FooterTemplate>
                                        <% if (rptUsers.Items.Count == 0) { %>
                                        <tr>
                                            <td colspan="4" class="muted">No users found.
                                                </td>
                                        </tr>
                                        <% } %>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>

                </section>
            </main>
        </div>

        <script src="js/storage.js"></script>
        <script src="js/common.js"></script>
        <script src="js/auth.js"></script>
        <script src="js/admin.js"></script>

        <script>
            protectAdminPage();
            setupAppShell(true, 'Users');

            const searchBox = document.getElementById('user_search');
            const usersBody = document.getElementById('users-body');

            if (searchBox && usersBody) {
                searchBox.addEventListener('input', function () {
                    const query = this.value.toLowerCase().trim();
                    const rows = usersBody.querySelectorAll('tr');

                    rows.forEach(function (row) {
                        row.style.display =
                            row.textContent.toLowerCase().includes(query) ? '' : 'none';
                    });
                });
            }
        </script>

    </body>
    </html>

</asp:Content>
