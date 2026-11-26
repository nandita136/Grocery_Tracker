<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="admin-meals.aspx.cs" Inherits="Grocery.admin_meals" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="app-shell admin-shell">

        <main class="main-area">

            <header class="topbar">
                <h1>Manage Meals</h1>

                <div class="profile-chip">
                    Administrator

                   

                    <span class="avatar">
                        <i class="fa-solid fa-shield-halved"></i>
                    </span>
                </div>
            </header>

            <section class="content">

                <div class="inline">

                    <div class="toolbar">
                        <asp:TextBox
                            ID="meal_search"
                            runat="server"
                            placeholder="Search meals"
                            ClientIDMode="Static">
                        </asp:TextBox>
                    </div>

                    <asp:Button
                        ID="btnAddMeal"
                        runat="server"
                        Text="Add Meal"
                        CssClass="btn btn-primary"
                        OnClientClick="openMealModal(); return false;"
                        ClientIDMode="Static" />

                </div>

                <div class="card table-wrap">

                    <table class="data-table">

                        <thead>
                            <tr>
                                <th>Meal</th>
                                <th>Type</th>
                                <th>Category</th>
                                <th>Base Serving</th>
                                <th>Actions</th>
                            </tr>
                        </thead>

                        <tbody id="admin-meals-body">
                        </tbody>

                    </table>

                </div>

            </section>

        </main>

    </div>

    <!-- Meals loaded from SQL database -->
    <asp:HiddenField
        ID="hfMealsJson"
        runat="server"
        ClientIDMode="Static" />

    <!-- Meal data sent to C# -->
    <asp:HiddenField
        ID="hfMealPayload"
        runat="server"
        ClientIDMode="Static" />

    <!-- Meal ID for delete operation -->
    <asp:HiddenField
        ID="hfDeleteMealID"
        runat="server"
        ClientIDMode="Static" />

    <!-- Hidden Save button -->
    <asp:Button
        ID="btnSaveMealDB"
        runat="server"
        Text="Save"
        ClientIDMode="Static"
        OnClick="btnSaveMealDB_Click"
        Style="display: none;" />

    <!-- Hidden Delete button -->
    <asp:Button
        ID="btnDeleteMealDB"
        runat="server"
        Text="Delete"
        ClientIDMode="Static"
        OnClick="btnDeleteMealDB_Click"
        Style="display: none;" />

    <!-- Page-specific JavaScript -->
    <script src="js/admin-meals.js"></script>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            protectAdminPage();
            setupAppShell(true, 'Manage Meals');
            initAdminMeals();
        });
    </script>

</asp:Content>
