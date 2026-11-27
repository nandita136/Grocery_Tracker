<%@ Page Title="Grocery List" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="grocery-list.aspx.cs" Inherits="Grocery.grocery_list" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" href="css/dashboard.css" />

    <style>
        .grocery-actions {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
        }

        .grocery-modal-overlay {
            position: fixed;
            inset: 0;
            background: rgba(0,0,0,.45);
            display: flex;
            justify-content: center;
            align-items: center;
            z-index: 9999;
            padding: 20px;
        }

            .grocery-modal-overlay[hidden] {
                display: none !important;
            }

        .grocery-modal {
            background: white;
            width: 100%;
            max-width: 450px;
            border-radius: 16px;
            padding: 25px;
            box-shadow: 0 10px 35px rgba(0,0,0,.2);
        }

            .grocery-modal h2 {
                margin-top: 0;
                margin-bottom: 20px;
            }

            .grocery-modal .form-group {
                margin-bottom: 15px;
            }

            .grocery-modal label {
                display: block;
                margin-bottom: 6px;
                font-weight: 700;
            }

            .grocery-modal input,
            .grocery-modal select {
                width: 100%;
                padding: 10px;
                border: 1px solid #ddd;
                border-radius: 8px;
                box-sizing: border-box;
            }

        .grocery-modal-actions {
            display: flex;
            gap: 10px;
            justify-content: flex-end;
            margin-top: 20px;
        }

        .grocery-error {
            display: block;
            color: #dc2626;
            margin-bottom: 12px;
        }

        .grocery-empty {
            text-align: center;
            padding: 25px;
            color: #777;
        }

        .grocery-row-actions {
            display: flex;
            gap: 8px;
            flex-wrap: wrap;
        }

        #btnAddItem,
        #btnSaveGroceryList {
            background: var(--light) !important;
            color: var(--dark) !important;
            border: 1px solid var(--border) !important;
            opacity: 1;
        }

            #btnAddItem:hover,
            #btnSaveGroceryList:hover {
                background: #d8eee0 !important;
                color: var(--dark) !important;
            }

        #btnOrderOnline {
            background: var(--green) !important;
            color: white !important;
            border: 1px solid var(--green) !important;
            opacity: 1;
        }

            #btnOrderOnline:hover {
                background: var(--dark) !important;
                color: white !important;
            }

        #grocery-body .btn-secondary {
            background: var(--light) !important;
            color: var(--dark) !important;
            border: 1px solid var(--border) !important;
            opacity: 1;
        }

        #grocery-body .btn-danger {
            background: #fee2e2 !important;
            color: var(--red) !important;
            border: 1px solid #fecaca !important;
            opacity: 1;
        }
    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="app-shell">

        <main class="main-area">

            <header class="topbar">

                <h1>Grocery List</h1>

                <div class="profile-chip">
                    <span data-user-name>User</span>

                    <span class="avatar">
                        <i class="fa-solid fa-user"></i>
                    </span>
                </div>

            </header>


            <section class="content">

                <div class="inline">

                    <div>
                        <p class="eyebrow">Your shopping companion</p>
                        <h2>Keep the list moving</h2>
                    </div>

                    <div class="grocery-actions">

                        <asp:Button
                            ID="btnAddItem"
                            runat="server"
                            Text="Add Item"
                            CssClass="btn btn-secondary"
                            OnClick="btnAddItem_Click" />

                        <asp:Button
                            ID="btnSaveGroceryList"
                            runat="server"
                            Text="Save"
                            CssClass="btn btn-secondary"
                            OnClick="btnSaveGroceryList_Click" />

                        <asp:Button
                            ID="btnViewSavedLists"
                            runat="server"
                            Text="View Saved Lists"
                            CssClass="btn btn-secondary"
                            OnClick="btnViewSavedLists_Click" />

                        <a href="https://blinkit.com/"
                            target="_blank"
                            rel="noopener noreferrer"
                            class="btn btn-primary"
                            id="btnOrderOnline">Blinkit</a>

                    </div>

                </div>


                <div class="toolbar">

                    <asp:TextBox
                        ID="grocery_search"
                        runat="server"
                        ClientIDMode="Static"
                        placeholder="Search grocery items"
                        oninput="filterGroceryRows()">
                    </asp:TextBox>

                    <asp:DropDownList
                        ID="grocery_category"
                        runat="server"
                        ClientIDMode="Static"
                        onchange="filterGroceryRows()">

                        <asp:ListItem Text="All categories" Value="" />
                        <asp:ListItem Text="Vegetables" Value="Vegetables" />
                        <asp:ListItem Text="Fruits" Value="Fruits" />
                        <asp:ListItem Text="Dairy" Value="Dairy" />
                        <asp:ListItem Text="Grains" Value="Grains" />
                        <asp:ListItem Text="Protein" Value="Protein" />
                        <asp:ListItem Text="Spices" Value="Spices" />
                        <asp:ListItem Text="Other" Value="Other" />

                    </asp:DropDownList>

                </div>


                <div class="card table-wrap">

                    <table class="data-table">

                        <thead>
                            <tr>
                                <th>Grocery Item</th>
                                <th>Quantity</th>
                                <th>Category</th>
                                <th>Actions</th>
                            </tr>
                        </thead>

                        <tbody id="grocery-body">

                            <asp:Repeater
                                ID="rptGroceryItems"
                                runat="server"
                                OnItemCommand="rptGroceryItems_ItemCommand">

                                <ItemTemplate>

                                    <tr class="grocery-data-row"
                                        data-item='<%# Eval("ItemName") %>'
                                        data-category='<%# Eval("Category") %>'>

                                        <td>
                                            <strong><%# Eval("ItemName") %></strong>
                                        </td>

                                        <td>
                                            <%# Eval("Quantity") %>
                                            <%# Eval("Unit") %>
                                        </td>

                                        <td>
                                            <%# Eval("Category") %>
                                        </td>

                                        <td>

                                            <div class="grocery-row-actions">

                                                <asp:Button
                                                    ID="btnEdit"
                                                    runat="server"
                                                    Text="Edit"
                                                    CssClass="btn btn-secondary small"
                                                    CommandName="EditItem"
                                                    CommandArgument='<%# Eval("GroceryItemID") %>' />

                                                <asp:Button
                                                    ID="btnDelete"
                                                    runat="server"
                                                    Text="Delete"
                                                    CssClass="btn btn-danger small"
                                                    CommandName="DeleteItem"
                                                    CommandArgument='<%# Eval("GroceryItemID") %>'
                                                    OnClientClick="return confirm('Are you sure you want to delete this item?');" />

                                            </div>

                                        </td>

                                    </tr>

                                </ItemTemplate>

                            </asp:Repeater>

                        </tbody>

                    </table>


                    <asp:Panel
                        ID="pnlEmpty"
                        runat="server"
                        CssClass="grocery-empty">
                        Your grocery list is empty.
                   
                    </asp:Panel>


                    <div id="grocery-filter-empty"
                        class="grocery-empty"
                        style="display: none;">
                        No matching grocery items found.
                   
                    </div>

                </div>

            </section>

        </main>

    </div>


    <!-- ADD / EDIT MODAL -->

    <div id="groceryModal"
        class="grocery-modal-overlay"
        hidden>

        <div class="grocery-modal">

            <h2>
                <asp:Label
                    ID="lblModalTitle"
                    runat="server"
                    Text="Add grocery item">
                </asp:Label>
            </h2>

            <asp:Label
                ID="lblError"
                runat="server"
                CssClass="grocery-error">
            </asp:Label>

            <asp:HiddenField
                ID="hfGroceryItemID"
                runat="server" />


            <div class="form-group">

                <label>Item Name</label>

                <asp:TextBox
                    ID="txtItemName"
                    runat="server"
                    MaxLength="150">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>Quantity</label>

                <asp:TextBox
                    ID="txtQuantity"
                    runat="server"
                    TextMode="Number">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>Unit</label>

                <asp:TextBox
                    ID="txtUnit"
                    runat="server"
                    MaxLength="30">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>Category</label>

                <asp:DropDownList
                    ID="ddlCategory"
                    runat="server">

                    <asp:ListItem Text="Vegetables" Value="Vegetables" />
                    <asp:ListItem Text="Fruits" Value="Fruits" />
                    <asp:ListItem Text="Dairy" Value="Dairy" />
                    <asp:ListItem Text="Grains" Value="Grains" />
                    <asp:ListItem Text="Protein" Value="Protein" />
                    <asp:ListItem Text="Spices" Value="Spices" />
                    <asp:ListItem Text="Other" Value="Other" />

                </asp:DropDownList>

            </div>


            <div class="grocery-modal-actions">

                <asp:Button
                    ID="btnCancel"
                    runat="server"
                    Text="Cancel"
                    CssClass="btn btn-secondary"
                    CausesValidation="false"
                    OnClientClick="closeGroceryModal(); return false;" />

                <asp:Button
                    ID="btnModalSave"
                    runat="server"
                    Text="Save"
                    CssClass="btn btn-primary"
                    OnClick="btnModalSave_Click" />

            </div>

        </div>

    </div>


    <!-- SAVED LISTS MODAL -->

    <div id="savedListsModal"
        class="grocery-modal-overlay"
        hidden>

        <div class="grocery-modal" style="max-width: 650px; max-height: 85vh; overflow-y: auto;">

            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px;">
                <h2 style="margin: 0;">Saved Grocery Lists</h2>
                <button type="button" class="btn btn-secondary small" onclick="closeSavedListsModal();" style="font-size: 1.1rem; line-height: 1; padding: 4px 10px;">&times;</button>
            </div>

            <asp:Panel ID="pnlNoSavedLists" runat="server" CssClass="grocery-empty" Visible="false">
                No saved grocery lists found.
            </asp:Panel>

            <asp:Repeater ID="rptSavedLists" runat="server" OnItemCommand="rptSavedLists_ItemCommand">
                <ItemTemplate>
                    <div style="border: 1px solid var(--border); border-radius: 12px; padding: 16px; margin-bottom: 16px; background: #fafafa;">
                        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px;">
                            <div>
                                <strong style="color: var(--dark); font-size: 1rem;">Saved on <%# Eval("SavedAtFormatted") %></strong>
                                <div class="small muted"><%# Eval("ItemCount") %> items</div>
                            </div>
                            <asp:Button ID="btnDeleteSavedList" runat="server" Text="Delete" CssClass="btn btn-danger small"
                                CommandName="DeleteSavedList" CommandArgument='<%# Eval("SavedListID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this saved list?');" />
                        </div>
                        <table class="data-table" style="font-size: 0.9rem;">
                            <thead>
                                <tr>
                                    <th>Item</th>
                                    <th>Quantity</th>
                                    <th>Category</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptSavedListItems" runat="server" DataSource='<%# Eval("Items") %>'>
                                    <ItemTemplate>
                                        <tr>
                                            <td><strong><%# Eval("ItemName") %></strong></td>
                                            <td><%# Eval("Quantity") %> <%# Eval("Unit") %></td>
                                            <td><%# Eval("Category") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <div class="grocery-modal-actions" style="margin-top: 15px;">
                <button type="button" class="btn btn-secondary" onclick="closeSavedListsModal();">Close</button>
            </div>

        </div>

    </div>

    <!-- SUGGESTION TRANSFER -->

    <asp:HiddenField
        ID="hfSuggestions"
        runat="server" />

    <asp:Button
        ID="btnTransferSuggestions"
        runat="server"
        Style="display: none"
        CausesValidation="false"
        OnClick="btnTransferSuggestions_Click" />


    <!-- JAVASCRIPT -->

    <script>

        function openSavedListsModal() {
            document.getElementById('savedListsModal').hidden = false;
        }

        function closeSavedListsModal() {
            document.getElementById('savedListsModal').hidden = true;
        }

        function openGroceryModal() {
            document.getElementById('groceryModal').hidden = false;
        }

        function closeGroceryModal() {
            document.getElementById('groceryModal').hidden = true;
        }


        function filterGroceryRows() {

            const searchBox = document.getElementById('grocery_search');
            const categoryBox = document.getElementById('grocery_category');

            const search = searchBox.value.toLowerCase().trim();
            const category = categoryBox.value;

            const rows = document.querySelectorAll('.grocery-data-row');

            let visibleCount = 0;

            rows.forEach(function (row) {

                const item =
                    (row.getAttribute('data-item') || '').toLowerCase();

                const rowCategory =
                    row.getAttribute('data-category') || '';

                const matchSearch = item.includes(search);
                const matchCategory = !category || rowCategory === category;

                const visible = matchSearch && matchCategory;

                row.style.display = visible ? '' : 'none';

                if (visible) {
                    visibleCount++;
                }
            });

            const emptyList =
                document.getElementById('<%= pnlEmpty.ClientID %>');

            const filterEmpty =
                document.getElementById('grocery-filter-empty');

            if (emptyList) {
                emptyList.style.display =
                    rows.length === 0 ? '' : 'none';
            }

            if (filterEmpty) {
                filterEmpty.style.display =
                    rows.length > 0 && visibleCount === 0 ? '' : 'none';
            }

        }


        // UPDATED SUGGESTION TRANSFER CODE

        window.addEventListener('load', function () {

            const suggestions =
                sessionStorage.getItem('databaseGrocerySuggestions');

            if (suggestions) {

                const hiddenField = document.getElementById(
                    '<%= hfSuggestions.ClientID %>'
                );

                const transferButton = document.getElementById(
                    '<%= btnTransferSuggestions.ClientID %>'
                );

                if (hiddenField && transferButton) {

                    hiddenField.value = suggestions;

                    sessionStorage.removeItem(
                        'databaseGrocerySuggestions'
                    );

                    transferButton.click();

                    return;
                }
            }

            setupAppShell(false, 'Grocery List');
            protectUserPage();
            filterGroceryRows();

        });

    </script>

</asp:Content>
