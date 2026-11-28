<%@ Page Title="Profile" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="profile.aspx.cs" Inherits="Grocery.profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="css/style.css" />
    <link rel="stylesheet" href="css/dashboard.css" />
    <style>
        #btnSaveProfileChanges,
        #btnUpdatePassword {
            background: var(--green) !important;
            color: #fff !important;
            border: 1px solid var(--green) !important;
            opacity: 1;
        }

            #btnSaveProfileChanges:hover,
            #btnUpdatePassword:hover {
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
                <h1>Profile</h1>
                <div class="profile-chip">
                    <span>
                        <asp:Literal ID="litTopUserName" runat="server" Text="User" /></span>
                    <span class="avatar"><i class="fa-solid fa-user"></i></span>
                </div>
            </header>

            <section class="content">
                <!-- Profile Header Card -->
                <div class="profile-header-card">
                    <div class="profile-avatar-large">
                        <span id="profile-initials">
                            <asp:Literal ID="litInitials" runat="server" Text="U" /></span>
                    </div>
                    <div class="profile-info-header">
                        <h2 id="profile-name">
                            <asp:Literal ID="litHeaderName" runat="server" Text="User" /></h2>
                        <div class="status-badge">Active</div>
                    </div>
                    <button type="button" id="btnEditProfile" class="btn-edit-profile" onclick="toggleProfileEdit(true);">
                        <i class="fa-solid fa-pen"></i>Edit Profile
                    </button>
                </div>

                <!-- Personal Information -->
                <div class="personal-info-card">
                    <h3>Personal Information</h3>

                    <!-- View Mode -->
                    <div id="profile-view">
                        <div class="info-item">
                            <i class="fa-regular fa-user"></i>
                            <div class="info-item-content">
                                <div class="info-item-label">Full Name</div>
                                <div class="info-item-value" id="profile-name-display">
                                    <asp:Literal ID="litDisplayName" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="info-item">
                            <i class="fa-regular fa-envelope"></i>
                            <div class="info-item-content">
                                <div class="info-item-label">Email Address</div>
                                <div class="info-item-value" id="profile-email-display">
                                    <asp:Literal ID="litDisplayEmail" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Edit Mode -->
                    <div id="profile-edit" style="display: none;">
                        <div class="form-group">
                            <label for="txtEditName">Full Name</label>
                            <asp:TextBox ID="txtEditName" runat="server" ClientIDMode="Static" placeholder="Enter your full name"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label for="txtEditEmail">Email Address</label>
                            <asp:TextBox ID="txtEditEmail" runat="server" ClientIDMode="Static" TextMode="Email" placeholder="Enter your email"></asp:TextBox>
                        </div>
                        <div class="actions" style="display: flex; gap: 12px; margin-top: 20px;">
                            <asp:Button ID="btnSaveProfileChanges" runat="server" Text="Save Changes"
                                CssClass="btn btn-primary" ClientIDMode="Static"
                                OnClick="btnSaveProfileChanges_Click" />
                            <button type="button" class="btn btn-secondary" onclick="toggleProfileEdit(false);">
                                Cancel
                            </button>
                        </div>
                    </div>

                    <!-- Stats -->
                    <div class="profile-stats-grid" id="profile-stats">
                        <div class="stat-card-modern">
                            <strong>
                                <asp:Literal ID="litStatMealPlans" runat="server" Text="0" /></strong>
                            <span class="muted">Meal plans</span>
                        </div>
                        <div class="stat-card-modern">
                            <strong>
                                <asp:Literal ID="litStatSavedLists" runat="server" Text="0" /></strong>
                            <span class="muted">Saved lists</span>
                        </div>
                        <div class="stat-card-modern">
                            <strong>
                                <asp:Literal ID="litStatSpecialRequests" runat="server" Text="0" /></strong>
                            <span class="muted">Special requests</span>
                        </div>
                    </div>
                </div>

                <!-- Password Section -->
                <div id="password-form" class="card">
                    <p class="eyebrow">Security</p>
                    <h2>Change password</h2>
                    <div class="form-group">
                        <asp:Label ID="lblCurrentPassword" runat="server" Text="Current Password" AssociatedControlID="txtCurrentPassword"></asp:Label>
                        <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password" ClientIDMode="Static"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="lblNewPassword" runat="server" Text="New Password" AssociatedControlID="txtNewPassword"></asp:Label>
                        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" ClientIDMode="Static"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm New Password" AssociatedControlID="txtConfirmPassword"></asp:Label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" ClientIDMode="Static"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnUpdatePassword" runat="server" Text="Update Password"
                        CssClass="btn btn-primary" ClientIDMode="Static"
                        OnClick="btnUpdatePassword_Click" />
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
        setupAppShell(false, 'Profile');

        function toggleProfileEdit(showEdit) {
            const viewEl = document.getElementById('profile-view');
            const editEl = document.getElementById('profile-edit');
            const editBtn = document.getElementById('btnEditProfile');

            if (viewEl) viewEl.style.display = showEdit ? 'none' : 'block';
            if (editEl) editEl.style.display = showEdit ? 'block' : 'none';
            if (editBtn) editBtn.style.display = showEdit ? 'none' : '';
        }
    </script>
</asp:Content>
