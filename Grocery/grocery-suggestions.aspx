<%@ Page Title="Grocery Suggestions" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="grocery-suggestions.aspx.cs" Inherits="Grocery.grocery_suggestions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="css/dashboard.css" />
    <style>
        #btnManageIngredients {
            background: var(--green) !important;
            color: #fff !important;
            border: 1px solid var(--green) !important;
            opacity: 1;
        }
        #btnManageIngredients:hover {
            background: var(--dark) !important;
            color: #fff !important;
            border-color: var(--dark) !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="app-shell">
        <main class="main-area">
            <header class="topbar">
                <h1>Grocery Suggestions</h1>
                <div class="profile-chip">
                    <span data-user-name>User</span>
                    <span class="avatar"><i class="fa-solid fa-user"></i></span>
                </div>
            </header>
            <section class="content">
                <div class="welcome">
                    <h2>Ingredients from your plan</h2>
                    <p id="suggestion-count" class="muted">Generate a plan first.</p>
                </div>
                <div class="toolbar">
                    <asp:TextBox ID="suggestion_search" runat="server" placeholder="Search ingredients" ClientIDMode="Static"></asp:TextBox>
                    <asp:DropDownList ID="suggestion_category" runat="server" ClientIDMode="Static">
                        <asp:ListItem Text="All categories" Value=""></asp:ListItem>
                        <asp:ListItem Value="Vegetables">Vegetables</asp:ListItem>
                        <asp:ListItem Value="Fruits">Fruits</asp:ListItem>
                        <asp:ListItem Value="Dairy">Dairy</asp:ListItem>
                        <asp:ListItem Value="Grains">Grains</asp:ListItem>
                        <asp:ListItem Value="Protein">Protein</asp:ListItem>
                        <asp:ListItem Value="Spices">Spices</asp:ListItem>
                        <asp:ListItem Value="Other">Other</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnManageIngredients" runat="server" Text="Add / Remove Ingredients" CssClass="btn btn-primary" ClientIDMode="Static" OnClick="btnManageIngredients_Click" />
                </div>
                <div class="card table-wrap">
                    <table class="data-table">
                        <thead>
                            <tr>
                                <th>Ingredient / related meals</th>
                                <th>Quantity</th>
                                <th>Category</th>
                            </tr>
                        </thead>
                        <tbody id="suggestion-body"></tbody>
                    </table>
                </div>
            </section>
        </main>
    </div>

    <script src="js/grocery-suggestions.js"></script>
    <script>
        window.addEventListener('load', function () {
            protectUserPage();
            setupAppShell(false, 'Grocery Suggestions');
            initSuggestions();
        });
    </script>
</asp:Content>