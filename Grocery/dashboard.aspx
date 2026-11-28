<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="Grocery.dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="css/style.css">
    <link rel="stylesheet" href="css/dashboard.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="app-shell">
        <main class="main-area">
            <header class="topbar">
                <h1>Dashboard</h1>
                <div class="profile-chip">
                    <span>
                        <asp:Literal ID="litTopUserName" runat="server" Text="User" /></span>
                    <span class="avatar"><i class="fa-solid fa-user"></i></span>
                </div>
            </header>

            <section class="content">
                <div class="welcome">
                    <div class="welcome-greeting">Welcome back,</div>
                    <h2>
                        <asp:Literal ID="litWelcomeName" runat="server" Text="User" /></h2>
                </div>

                <div class="stats-container">
                    <!-- Card 1: Meals This Week -->
                    <div class="stat-card-modern">
                        <div class="stat-icon-wrapper bg-green-light">
                            <i class="fa-regular fa-calendar text-green"></i>
                        </div>
                        <div class="stat-info">
                            <strong id="planned-count">
                                <asp:Literal ID="litMealsThisWeek" runat="server" Text="0" /></strong>
                            <span>Meals This Week</span>
                        </div>
                    </div>

                    <!-- Card 2: Grocery Items -->
                    <div class="stat-card-modern">
                        <div class="stat-icon-wrapper bg-blue-light">
                            <i class="fa-solid fa-cart-shopping text-blue"></i>
                        </div>
                        <div class="stat-info">
                            <strong id="grocery-count">
                                <asp:Literal ID="litGroceryItemsCount" runat="server" Text="0" /></strong>
                            <span>Grocery Items</span>
                        </div>
                    </div>
                </div>

                <!-- Quick Actions Section -->
                <h2 style="margin-top: 30px; font-family: Quicksand, sans-serif; color: var(--dark);">Quick actions</h2>
                <div class="quick-grid">
                    <a class="quick-card-modern" href="meal-planner.aspx">
                        <div class="quick-card-icon" style="background: #f0fdf4;">
                            <i class="fa-solid fa-calendar-days" style="color: #16a34a;"></i>
                        </div>
                        <h3 style="font-family: Quicksand, sans-serif; font-size: 1rem; font-weight: 800; color: var(--dark); margin: 12px 0 4px 0;">Meal Planner</h3>
                        <p class="muted small" style="margin: 0; font-size: 0.85rem;">Plan your week</p>
                    </a>

                    <a class="quick-card-modern" href="grocery-suggestions.aspx">
                        <div class="quick-card-icon" style="background: #f0fdf4;">
                            <i class="fa-solid fa-wand-magic-sparkles" style="color: #16a34a;"></i>
                        </div>
                        <h3 style="font-family: Quicksand, sans-serif; font-size: 1rem; font-weight: 800; color: var(--dark); margin: 12px 0 4px 0;">Suggestions</h3>
                        <p class="muted small" style="margin: 0; font-size: 0.85rem;">Generate ingredients</p>
                    </a>

                    <a class="quick-card-modern" href="grocery-list.aspx">
                        <div class="quick-card-icon" style="background: #f0fdf4;">
                            <i class="fa-solid fa-basket-shopping" style="color: #16a34a;"></i>
                        </div>
                        <h3 style="font-family: Quicksand, sans-serif; font-size: 1rem; font-weight: 800; color: var(--dark); margin: 12px 0 4px 0;">Grocery List</h3>
                        <p class="muted small" style="margin: 0; font-size: 0.85rem;">Manage your shopping</p>
                    </a>

                    <a class="quick-card-modern" href="special-meals.aspx">
                        <div class="quick-card-icon" style="background: #f0fdf4;">
                            <i class="fa-solid fa-cake-candles" style="color: #16a34a;"></i>
                        </div>
                        <h3 style="font-family: Quicksand, sans-serif; font-size: 1rem; font-weight: 800; color: var(--dark); margin: 12px 0 4px 0;">Special Meals</h3>
                        <p class="muted small" style="margin: 0; font-size: 0.85rem;">Plan an occasion</p>
                    </a>
                </div>
            </section>
        </main>
    </div>

    <div class="toast-wrap"></div>
    <script src="js/storage.js"></script>
    <script src="js/common.js"></script>
    <script src="js/auth.js"></script>
    <script>
        protectUserPage();
        setupAppShell(false, 'Dashboard');
    </script>
</asp:Content>
