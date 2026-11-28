<%@ Page Title="Meal Planner" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="meal-planner.aspx.cs" Inherits="Grocery.meal_planner" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link href="https://fonts.googleapis.com/css2?family=Nunito:wght@400;600;700;800;900&family=Quicksand:wght@600;700&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.2/css/all.min.css">
    <link rel="stylesheet" href="css/style.css">
    <link rel="stylesheet" href="css/dashboard.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="app-shell">
        <main class="main-area">

            <header class="topbar">
                <h1>Meal Planner</h1>
                <div class="profile-chip">
                    <span data-user-name>User</span>
                    <span class="avatar">
                        <i class="fa-solid fa-user"></i>
                    </span>
                </div>
            </header>

            <section class="content">

                <!-- Header Section -->
                <div class="modern-planner-header">
                    <div>
                        <h1>Weekly Meal Planner</h1>
                        <p id="week-range">Current Week</p>
                    </div>

                    <asp:Button
                        ID="btnGenerateGrocery"
                        runat="server"
                        Text="Generate Grocery List"
                        CssClass="btn-generate"
                        OnClick="Button1_Click" />
                </div>

                <!-- People Selector -->
                <div class="people-selector-card">

                    <div class="people-label">
                        <i class="fa-solid fa-users"></i>
                        <span>Number of People</span>
                    </div>

                    <div class="people-buttons">
                        <button type="button" class="people-btn" onclick="selectPeople(1, this)">1</button>
                        <button type="button" class="people-btn active" onclick="selectPeople(2, this)">2</button>
                        <button type="button" class="people-btn" onclick="selectPeople(3, this)">3</button>
                        <button type="button" class="people-btn" onclick="selectPeople(4, this)">4</button>
                        <button type="button" class="people-btn" onclick="selectPeople(5, this)">5</button>
                        <button type="button" class="people-btn" id="custom-btn" style="width: auto; min-width: 92px; padding: 0 18px;" onclick="selectPeople('custom', this)">Custom</button>

                        <input
                            type="number"
                            id="custom-people-input"
                            class="custom-people-input"
                            placeholder="e.g. 12"
                            min="1"
                            style="display: none;" />
                    </div>

                    <div class="people-info">
                        Ingredients auto-calculated for
                        <strong id="people-count">2 people</strong>
                    </div>

                    <asp:HiddenField
                        ID="hfPeople"
                        runat="server"
                        ClientIDMode="Static"
                        Value="2" />

                </div>

                <!-- Weekly Meal Planner -->
                <div class="modern-meal-grid">

                    <!-- Monday -->
                    <div class="day-card">
                        <div class="day-header">
                            <h3>Monday</h3>
                            <span class="day-date" id="date-Monday"></span>
                        </div>

                        <div class="meal-section">
                            <label>Breakfast</label>
                            <asp:DropDownList ID="ddlMondayBreakfast" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Lunch</label>
                            <asp:DropDownList ID="ddlMondayLunch" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Dinner</label>
                            <asp:DropDownList ID="ddlMondayDinner" runat="server" CssClass="meal-dropdown" />
                        </div>
                    </div>

                    <!-- Tuesday -->
                    <div class="day-card">
                        <div class="day-header">
                            <h3>Tuesday</h3>
                            <span class="day-date" id="date-Tuesday"></span>
                        </div>

                        <div class="meal-section">
                            <label>Breakfast</label>
                            <asp:DropDownList ID="ddlTuesdayBreakfast" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Lunch</label>
                            <asp:DropDownList ID="ddlTuesdayLunch" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Dinner</label>
                            <asp:DropDownList ID="ddlTuesdayDinner" runat="server" CssClass="meal-dropdown" />
                        </div>
                    </div>

                    <!-- Wednesday -->
                    <div class="day-card">
                        <div class="day-header">
                            <h3>Wednesday</h3>
                            <span class="day-date" id="date-Wednesday"></span>
                        </div>

                        <div class="meal-section">
                            <label>Breakfast</label>
                            <asp:DropDownList ID="ddlWednesdayBreakfast" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Lunch</label>
                            <asp:DropDownList ID="ddlWednesdayLunch" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Dinner</label>
                            <asp:DropDownList ID="ddlWednesdayDinner" runat="server" CssClass="meal-dropdown" />
                        </div>
                    </div>

                    <!-- Thursday -->
                    <div class="day-card">
                        <div class="day-header">
                            <h3>Thursday</h3>
                            <span class="day-date" id="date-Thursday"></span>
                        </div>

                        <div class="meal-section">
                            <label>Breakfast</label>
                            <asp:DropDownList ID="ddlThursdayBreakfast" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Lunch</label>
                            <asp:DropDownList ID="ddlThursdayLunch" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Dinner</label>
                            <asp:DropDownList ID="ddlThursdayDinner" runat="server" CssClass="meal-dropdown" />
                        </div>
                    </div>

                    <!-- Friday -->
                    <div class="day-card">
                        <div class="day-header">
                            <h3>Friday</h3>
                            <span class="day-date" id="date-Friday"></span>
                        </div>

                        <div class="meal-section">
                            <label>Breakfast</label>
                            <asp:DropDownList ID="ddlFridayBreakfast" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Lunch</label>
                            <asp:DropDownList ID="ddlFridayLunch" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Dinner</label>
                            <asp:DropDownList ID="ddlFridayDinner" runat="server" CssClass="meal-dropdown" />
                        </div>
                    </div>

                    <!-- Saturday -->
                    <div class="day-card">
                        <div class="day-header">
                            <h3>Saturday</h3>
                            <span class="day-date" id="date-Saturday"></span>
                        </div>

                        <div class="meal-section">
                            <label>Breakfast</label>
                            <asp:DropDownList ID="ddlSaturdayBreakfast" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Lunch</label>
                            <asp:DropDownList ID="ddlSaturdayLunch" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Dinner</label>
                            <asp:DropDownList ID="ddlSaturdayDinner" runat="server" CssClass="meal-dropdown" />
                        </div>
                    </div>

                    <!-- Sunday -->
                    <div class="day-card">
                        <div class="day-header">
                            <h3>Sunday</h3>
                            <span class="day-date" id="date-Sunday"></span>
                        </div>

                        <div class="meal-section">
                            <label>Breakfast</label>
                            <asp:DropDownList ID="ddlSundayBreakfast" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Lunch</label>
                            <asp:DropDownList ID="ddlSundayLunch" runat="server" CssClass="meal-dropdown" />
                        </div>

                        <div class="meal-section">
                            <label>Dinner</label>
                            <asp:DropDownList ID="ddlSundayDinner" runat="server" CssClass="meal-dropdown" />
                        </div>
                    </div>

                </div>
            </section>
        </main>
    </div>

    <div class="toast-wrap"></div>

    <script src="js/storage.js"></script>
    <script src="js/common.js"></script>
    <script src="js/auth.js"></script>
    <script src="js/meal-planner.js"></script>

    <script>
        function updateCurrentWeekDates() {
            const today = new Date();
            const daysFromMonday = (today.getDay() + 6) % 7;
            const monday = new Date(today);
            monday.setDate(today.getDate() - daysFromMonday);

            const monthShort = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
            const monthFull = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
            const dayIds = ['date-Monday', 'date-Tuesday', 'date-Wednesday', 'date-Thursday', 'date-Friday', 'date-Saturday', 'date-Sunday'];

            for (let i = 0; i < 7; i++) {
                const currentDay = new Date(monday);
                currentDay.setDate(monday.getDate() + i);

                const dd = String(currentDay.getDate()).padStart(2, '0');
                const mmm = monthShort[currentDay.getMonth()];

                const el = document.getElementById(dayIds[i]);
                if (el) {
                    el.textContent = dd + ' ' + mmm;
                }
            }

            const weekOfMonth = Math.ceil(monday.getDate() / 7);
            const weekRangeEl = document.getElementById('week-range');

            if (weekRangeEl) {
                weekRangeEl.textContent =
                    monthFull[monday.getMonth()] + ' ' + monday.getFullYear() +
                    ' - Week ' + weekOfMonth;
            }
        }

        protectUserPage();
        setupAppShell(false, 'Meal Planner');
        updateCurrentWeekDates();
        initMealPlanner();

        function selectPeople(count, clickedBtn) {

            document.querySelectorAll('.people-btn').forEach(function (btn) {
                btn.classList.remove('active');
            });

            if (clickedBtn) {
                clickedBtn.classList.add('active');
            }

            const customInput = document.getElementById('custom-people-input');
            const countText = document.getElementById('people-count');
            const hiddenPeople = document.getElementById('hfPeople');

            if (count === 'custom') {

                customInput.style.display = 'block';
                customInput.focus();
                countText.textContent = 'custom';

                customInput.oninput = function () {
                    const value = this.value;

                    if (value && parseInt(value) > 0) {
                        countText.textContent = value + ' people';
                        hiddenPeople.value = value;
                    } else {
                        countText.textContent = 'custom';
                        hiddenPeople.value = 2;
                    }
                };

            } else {

                customInput.style.display = 'none';
                customInput.value = '';

                countText.textContent = count + ' people';
                hiddenPeople.value = count;
            }
        }
    </script>

</asp:Content>
