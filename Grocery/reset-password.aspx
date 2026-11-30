<%@ Page Title="Reset Password" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="reset-password.aspx.cs" Inherits="Grocery.reset_password" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="css/style.css">
    <link rel="stylesheet" href="css/auth.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-shell" style="min-height: 100vh; display: flex; justify-content: center; align-items: center; background: #fff;">
        <main class="auth-panel" style="width: 100%; display: flex; justify-content: center; align-items: center; padding: 30px;">
            <div class="form-card" style="display: block; width: 470px; max-width: 92%; background: #fff; padding: 34px; border-radius: 20px; border: 1px solid #dcebe1; box-shadow: 0 10px 30px rgba(31,93,58,.1);">
                <h1 style="font-family: Quicksand, sans-serif; color: #1f5d3a; margin: 0 0 10px 0; font-size: 1.8rem;">Set New Password</h1>
                <p class="sub" style="color: #6b7280; margin: 0 0 20px 0; font-size: 0.95rem;">Enter your new password below.</p>

                <div id="form_error" class="form-error" runat="server" visible="false" style="display: block; background: #fee2e2; color: #991b1b; padding: 10px 12px; border-radius: 9px; font-size: .9rem; margin: 12px 0;"></div>
                <div id="form_success" class="form-success" runat="server" visible="false" style="display: block; background: #dcfce7; color: #166534; padding: 10px 12px; border-radius: 9px; font-size: .9rem; margin: 12px 0;"></div>

                <asp:Panel ID="pnlReset" runat="server">
                    <div class="form-group" style="margin-bottom: 15px;">
                        <label style="display: block; margin-bottom: 6px; font-weight: 800; font-size: .9rem;">New Password</label>
                        <asp:TextBox ID="txtNewPass" runat="server" TextMode="Password" Style="width: 100%; padding: 11px 13px; border: 1px solid #cfe1d5; border-radius: 9px; box-sizing: border-box;"></asp:TextBox>
                    </div>

                    <div class="form-group" style="margin-bottom: 15px;">
                        <label style="display: block; margin-bottom: 6px; font-weight: 800; font-size: .9rem;">Confirm Password</label>
                        <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password" Style="width: 100%; padding: 11px 13px; border: 1px solid #cfe1d5; border-radius: 9px; box-sizing: border-box;"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnUpdatePass" runat="server" Text="Update Password" CssClass="btn btn-primary" Style="width: 100%; margin-top: 10px; padding: 12px; background: #1f5d3a; color: white; border: none; border-radius: 9px; font-weight: 800; cursor: pointer;" OnClick="btnUpdatePass_Click" />
                </asp:Panel>

                <p class="small muted" style="text-align: center; margin-top: 20px;">
                    <a href="login.aspx" style="color: var(--green); font-weight: 800; text-decoration: none;">Back to Sign in</a>
                </p>
            </div>
        </main>
    </div>
</asp:Content>
