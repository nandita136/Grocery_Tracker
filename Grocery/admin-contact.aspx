<%@ Page Title="Contact Messages | Grocery Tracker Admin" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeFile="admin-contact.aspx.cs" Inherits="Grocery.admin_contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .contact-msg-card {
            background: #fff;
            border: 1px solid var(--border);
            border-radius: 16px;
            padding: 20px;
            box-shadow: var(--shadow);
            display: flex;
            flex-direction: column;
            gap: 12px;
        }

        .contact-msg-header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            gap: 12px;
            border-bottom: 1px solid var(--border);
            padding-bottom: 10px;
        }

        .contact-msg-subject {
            font-weight: 800;
            color: var(--dark);
            font-size: 1.05rem;
        }

        .contact-msg-body {
            background: #f8fafc;
            border: 1px solid var(--border);
            border-radius: 10px;
            padding: 12px 14px;
            color: var(--dark);
            font-size: 0.95rem;
            line-height: 1.5;
            white-space: pre-wrap;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="app-shell admin-shell">
        <main class="main-area">
            <header class="topbar">
                <h1>Contact Messages</h1>
                <div class="profile-chip">
                    Administrator
                    <span class="avatar"><i class="fa-solid fa-shield-halved"></i></span>
                </div>
            </header>

            <section class="content">
                <div class="admin-requests-grid">
                    <asp:Repeater ID="rptContactMessages" runat="server" OnItemCommand="rptContactMessages_ItemCommand">
                        <itemtemplate>
                            <div class="contact-msg-card">
                                <div class="contact-msg-header">
                                    <div>
                                        <h3 style="margin: 0;"><%#: Eval("FullName") %></h3>
                                        <small class="muted">
                                            <i class="fa-regular fa-envelope"></i><%#: Eval("Email") %>
                                            &nbsp;·&nbsp;
                                            <i class="fa-regular fa-clock"></i><%#: Eval("FormattedDate") %>
                                        </small>
                                    </div>
                                    <asp:LinkButton ID="btnDeleteMsg" runat="server"
                                        CommandName="DeleteMessage"
                                        CommandArgument='<%# Eval("MessageID") %>'
                                        CssClass="btn btn-danger"
                                        Style="padding: 6px 12px; font-size: 0.85rem;"
                                        OnClientClick="return confirm('Delete this contact message?');">
                                        <i class="fa-solid fa-trash"></i>Delete
                                    </asp:LinkButton>
                                </div>

                                <div class="contact-msg-subject">
                                    <i class="fa-regular fa-bookmark" style="color: var(--green);"></i>
                                    Subject: <%#: Eval("Subject") %>
                                </div>

                                <div class="contact-msg-body"><%#: Eval("MessageText") %></div>
                            </div>
                        </itemtemplate>
                    </asp:Repeater>

                    <asp:PlaceHolder ID="phNoMessages" runat="server" Visible="false">
                        <div class="muted" style="grid-column: 1 / -1; text-align: center; padding: 40px; background: #fff; border-radius: 12px; border: 1px solid var(--border);">
                            No contact messages found.
                        </div>
                    </asp:PlaceHolder>
                </div>
            </section>
        </main>
    </div>

    <script>
        protectAdminPage();
        setupAppShell(true, 'Contact Messages');
    </script>
</asp:Content>
