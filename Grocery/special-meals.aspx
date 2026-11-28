<%@ Page Title="Special Meals" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="special-meals.aspx.cs" Inherits="Grocery.special_meals" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="css/style.css" />
    <link rel="stylesheet" href="css/dashboard.css" />
    <style>
        #btnRequestMeal,
        #generate_special,
        #btnAddGeneratedToGrocery {
            background: var(--green) !important;
            color: #fff !important;
            border: 1px solid var(--green) !important;
            opacity: 1;
        }

            #btnRequestMeal:hover,
            #generate_special:hover,
            #btnAddGeneratedToGrocery:hover {
                background: var(--dark) !important;
                color: #fff !important;
                border-color: var(--dark) !important;
            }

        .meal-option-card {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 12px 14px;
            border: 1px solid var(--border);
            border-radius: 12px;
            background: #fff;
            cursor: pointer;
            transition: all 0.2s ease;
        }

            .meal-option-card:hover {
                border-color: var(--green);
                background: #f0fdf4;
            }

            .meal-option-card input[type="checkbox"] {
                width: 16px;
                height: 16px;
                accent-color: var(--green);
            }

        .people-selector-modern {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            margin-top: 8px;
        }

        .people-pill {
            padding: 8px 14px;
            border: 1px solid var(--border);
            border-radius: 10px;
            background: #fff;
            font-weight: 700;
            cursor: pointer;
            user-select: none;
        }

            .people-pill.active {
                background: var(--green);
                color: #fff;
                border-color: var(--green);
            }

        .people-selected-text {
            margin-top: 8px;
            font-size: 0.9rem;
            color: var(--muted);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="app-shell">
        <main class="main-area">
            <header class="topbar">
                <h1>Special Meals</h1>
                <div class="profile-chip">
                    <span data-user-name>User</span>
                    <span class="avatar"><i class="fa-solid fa-user"></i></span>
                </div>
            </header>

            <section class="content">
                <div class="welcome">
                    <p class="eyebrow">A little extra occasion</p>
                    <h2>Plan a meal worth gathering for</h2>
                    <p class="muted">Choose an occasion and meal. Quantities scale automatically.</p>
                </div>

                <!-- PLAN SPECIAL MEAL CARD -->
                <div class="card">
                    <div class="toolbar">
                        <div class="form-group" style="flex: 1">
                            <asp:Label ID="lblOccasion" runat="server" Text="Occasion Type" AssociatedControlID="occasion"></asp:Label>
                            <asp:DropDownList ID="occasion" runat="server" ClientIDMode="Static">
                                <asp:ListItem>Birthday Party</asp:ListItem>
                                <asp:ListItem>Family Gathering</asp:ListItem>
                                <asp:ListItem>Festival Celebration</asp:ListItem>
                                <asp:ListItem>Office Lunch</asp:ListItem>
                                <asp:ListItem>Wedding Function</asp:ListItem>
                                <asp:ListItem>Other</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <h3>Select Meal</h3>
                    <div id="meal-options" class="feature-grid" style="grid-template-columns: repeat(3, 1fr);">
                        <asp:Repeater ID="rptMeals" runat="server">
                            <itemtemplate>
                                <div class="meal-option-wrapper">
                                    <label class="meal-option-card">
                                        <input type="checkbox" name="selectedMealIds" value='<%# Eval("MealID") %>' />
                                        <i class="fa-solid fa-utensils" style="color: var(--green);"></i>
                                        <span class="meal-option-text"><%# Eval("MealName") %></span>
                                    </label>
                                </div>
                            </itemtemplate>
                        </asp:Repeater>
                    </div>

                    <div class="form-group" style="margin-top: 20px;">
                        <asp:Label ID="lblPeople" runat="server" Text="People" AssociatedControlID="hfSpecialPeople"></asp:Label>
                        <asp:HiddenField ID="hfSpecialPeople" runat="server" ClientIDMode="Static" Value="2" />

                        <div class="people-selector-modern" id="specialPeoplePills">
                            <div class="people-pill active" data-val="2" onclick="selectSpecialPeople(2, this)">2</div>
                            <div class="people-pill" data-val="4" onclick="selectSpecialPeople(4, this)">4</div>
                            <div class="people-pill" data-val="6" onclick="selectSpecialPeople(6, this)">6</div>
                            <div class="people-pill" data-val="8" onclick="selectSpecialPeople(8, this)">8</div>
                            <div class="people-pill" data-val="10" onclick="selectSpecialPeople(10, this)">10</div>
                            <div class="people-pill" data-val="15" onclick="selectSpecialPeople(15, this)">15</div>
                            <div class="people-pill" data-val="20" onclick="selectSpecialPeople(20, this)">20</div>
                            <div class="people-pill custom" data-val="custom" onclick="selectSpecialPeople('custom', this)">Custom</div>
                        </div>

                        <div class="people-selected-text" id="specialPeopleText">
                            Selected: <strong>2 people</strong>
                        </div>

                        <asp:TextBox ID="custom_people" runat="server" TextMode="Number" placeholder="Enter number of people"
                            ClientIDMode="Static" oninput="updateCustomSpecialPeople(this.value)"
                            Style="display: none; margin-top: 8px; width: 220px; padding: 9px; border: 1px solid #cfe1d5; border-radius: 8px;">
                        </asp:TextBox>
                    </div>

                    <asp:Button ID="generate_special" runat="server" Text="Generate Grocery List"
                        CssClass="btn btn-primary" Style="margin-top: 20px" ClientIDMode="Static"
                        OnClick="generate_special_Click" />
                </div>

                <!-- GENERATED INGREDIENTS RESULT -->
                <asp:Panel ID="pnlSpecialResult" runat="server" Visible="false" Style="margin-top: 20px;">
                    <div class="card">
                        <h2>
                            <asp:Literal ID="litResultOccasion" runat="server" /></h2>
                        <p class="muted">
                            <asp:Literal ID="litResultSummary" runat="server" /></p>

                        <div class="table-wrap" style="margin-top: 12px;">
                            <table class="data-table">
                                <thead>
                                    <tr>
                                        <th>Ingredient</th>
                                        <th>Quantity</th>
                                        <th>Category</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptGeneratedIngredients" runat="server">
                                        <itemtemplate>
                                            <tr>
                                                <td><strong><%# Eval("IngredientName") %></strong></td>
                                                <td><%# Eval("Quantity") %> <%# Eval("Unit") %></td>
                                                <td><%# Eval("Category") %></td>
                                            </tr>
                                        </itemtemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </div>

                        <div class="actions" style="margin-top: 16px;">
                            <asp:Button ID="btnAddGeneratedToGrocery" runat="server" Text="Add to Grocery List"
                                CssClass="btn btn-primary" ClientIDMode="Static"
                                OnClick="btnAddGeneratedToGrocery_Click" />
                        </div>
                    </div>
                </asp:Panel>

                <!-- REQUEST A MEAL CARD -->
                <div class="card" style="margin-top: 20px">
                    <h2>Can't Find Your Meal? Request a Meal</h2>
                    <div class="toolbar" style="align-items: flex-end; flex-wrap: wrap; gap: 12px;">
                        <div class="form-group" style="flex: 1; min-width: 160px;">
                            <asp:Label ID="lblRequestOccasion" runat="server" Text="Occasion Type" AssociatedControlID="request_occasion"></asp:Label>
                            <asp:DropDownList ID="request_occasion" runat="server" ClientIDMode="Static">
                                <asp:ListItem>Birthday Party</asp:ListItem>
                                <asp:ListItem>Family Gathering</asp:ListItem>
                                <asp:ListItem>Festival Celebration</asp:ListItem>
                                <asp:ListItem>Office Lunch</asp:ListItem>
                                <asp:ListItem>Wedding Function</asp:ListItem>
                                <asp:ListItem>Other</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="form-group" style="flex: 1; min-width: 160px;">
                            <asp:Label ID="lblRequestPeople" runat="server" Text="Number of People" AssociatedControlID="request_people"></asp:Label>
                            <asp:DropDownList ID="request_people" runat="server" ClientIDMode="Static" onchange="toggleRequestCustomPeople()">
                                <asp:ListItem>2</asp:ListItem>
                                <asp:ListItem>4</asp:ListItem>
                                <asp:ListItem>6</asp:ListItem>
                                <asp:ListItem>8</asp:ListItem>
                                <asp:ListItem>10</asp:ListItem>
                                <asp:ListItem>15</asp:ListItem>
                                <asp:ListItem>20</asp:ListItem>
                                <asp:ListItem Value="custom">Custom</asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="request_custom_people" runat="server" TextMode="Number"
                                placeholder="Enter number of people" ClientIDMode="Static"
                                Style="display: none; margin-top: 8px; width: 100%; padding: 9px; border: 1px solid #cfe1d5; border-radius: 8px;">
                            </asp:TextBox>
                        </div>

                        <div class="form-group" style="flex: 1.5; min-width: 200px;">
                            <asp:Label ID="lblMealRequest" runat="server" Text="Meal / Dish Name" AssociatedControlID="meal_request"></asp:Label>
                            <asp:TextBox ID="meal_request" runat="server" placeholder="Enter meal or dish name" ClientIDMode="Static"></asp:TextBox>
                        </div>

                        <div class="form-group" style="flex: 1.5; min-width: 200px;">
                            <asp:Label ID="lblRequirements" runat="server" Text="Requirements (Optional)" AssociatedControlID="txtRequirements"></asp:Label>
                            <asp:TextBox ID="txtRequirements" runat="server" placeholder="Any notes or dietary details" ClientIDMode="Static"></asp:TextBox>
                        </div>

                        <asp:Button ID="btnRequestMeal" runat="server" Text="Request"
                            CssClass="btn btn-primary" ClientIDMode="Static"
                            OnClick="btnRequestMeal_Click" />
                    </div>
                </div>

                <!-- YOUR REQUEST STATUS -->
                <h2 style="margin-top: 30px">Your Request Status</h2>
                <div class="card table-wrap">
                    <table class="data-table">
                        <thead>
                            <tr>
                                <th>Occasion</th>
                                <th>People</th>
                                <th>Meals</th>
                                <th>Requirements</th>
                                <th>Status</th>
                            </tr>
                        </thead>
                        <tbody id="request-body">
                            <asp:Repeater ID="rptRequests" runat="server">
                                <itemtemplate>
                                    <tr>
                                        <td><%# Eval("Occasion") %></td>
                                        <td><%# Eval("NumberOfMembers") %></td>
                                        <td><strong><%# Eval("RequestedMealName") %></strong></td>
                                        <td><%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("Requirements"))) ? "-" : Eval("Requirements") %></td>
                                        <td>
                                            <span class='badge <%# Convert.ToString(Eval("Status")).ToLower() %>'>
                                                <%# Eval("Status") %>
                                            </span>
                                        </td>
                                    </tr>
                                </itemtemplate>
                            </asp:Repeater>
                            <asp:PlaceHolder ID="phNoRequests" runat="server" Visible="false">
                                <tr>
                                    <td colspan="5" class="muted">No requests yet.</td>
                                </tr>
                            </asp:PlaceHolder>
                        </tbody>
                    </table>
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
        setupAppShell(false, 'Special Meals');

        function selectSpecialPeople(value, pillElement) {
            document.querySelectorAll('#specialPeoplePills .people-pill').forEach(p => p.classList.remove('active'));
            pillElement.classList.add('active');

            const hf = document.getElementById('hfSpecialPeople');
            const customInput = document.getElementById('custom_people');
            const textEl = document.getElementById('specialPeopleText');

            if (value === 'custom') {
                customInput.style.display = 'block';
                customInput.focus();
                textEl.innerHTML = 'Selected: <strong>' + (customInput.value || 'custom') + ' people</strong>';
                if (customInput.value && Number(customInput.value) > 0) {
                    hf.value = customInput.value;
                }
            } else {
                customInput.style.display = 'none';
                hf.value = value;
                textEl.innerHTML = 'Selected: <strong>' + value + ' people</strong>';
            }
        }

        function updateCustomSpecialPeople(val) {
            const hf = document.getElementById('hfSpecialPeople');
            const textEl = document.getElementById('specialPeopleText');
            const num = parseInt(val, 10);
            if (num > 0) {
                hf.value = num;
                textEl.innerHTML = 'Selected: <strong>' + num + ' people</strong>';
            } else {
                textEl.innerHTML = 'Selected: <strong>custom</strong>';
            }
        }

        function toggleRequestCustomPeople() {
            const ddl = document.getElementById('request_people');
            const customInput = document.getElementById('request_custom_people');
            if (!ddl || !customInput) return;
            customInput.style.display = ddl.value === 'custom' ? 'block' : 'none';
        }
    </script>
</asp:Content>
