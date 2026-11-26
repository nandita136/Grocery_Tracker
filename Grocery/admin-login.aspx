<%@ Page Title="" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="admin-login.aspx.cs" Inherits="Grocery.admin_login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="css/style.css">
    <link rel="stylesheet" href="css/auth.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="auth-shell" style="min-height: 100vh; display: flex; justify-content: center; align-items: center; background: #fff;">

        <main class="auth-panel" style="width: 100%; display: flex; justify-content: center; align-items: center; padding: 30px;">

            <div id="admin-login-form" class="form-card">

                <h1>Admin sign in</h1>

                <p class="sub">
                    Sign in to manage Grocery Tracker.
               
                </p>

                <asp:Label
                    ID="lblError"
                    runat="server"
                    Visible="false"
                    Style="display: block; color: red; margin-bottom: 15px;">
                </asp:Label>

                <div class="form-group">

                    <asp:Label ID="Label1" runat="server" Text="Email"></asp:Label>

                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>

                </div>

                <div class="form-group">

                    <asp:Label ID="Label2" runat="server" Text="Password"></asp:Label>

                    <asp:TextBox
                        ID="TextBox2"
                        runat="server"
                        TextMode="Password">
                    </asp:TextBox>

                </div>

                <asp:Button
                    ID="btnAdminSignIn"
                    runat="server"
                    CssClass="btn btn-primary"
                    Style="width: 100%; margin-top: 20px"
                    Text="Sign In"
                    OnClick="btnAdminSignIn_Click" />

                <p class="small muted"
                    style="text-align: center; margin-top: 20px">
                    User?

                   

                    <a href="login.aspx"
                        style="color: var(--green); font-weight: 800">User Login
                    </a>

                </p>

            </div>

        </main>

    </div>

</asp:Content>
