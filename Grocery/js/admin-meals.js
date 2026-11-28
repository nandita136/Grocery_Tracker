
/* ==========================================
   ADMIN MANAGE MEALS
   ========================================== */

// Keep meals data in one shared variable
window.mealsForModal = window.mealsForModal || [];


// Escape HTML
function escapeMealHTML(value) {
    return String(value == null ? "" : value)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#39;");
}


// Create Ingredient Row
function ingredientRow(item = {}) {

    return `
        <div class="ingredient-row">

            <input type="text"
                class="ingredient-name"
                placeholder="Ingredient name"
                value="${escapeMealHTML(item.name || "")}">

            <input type="number"
                class="ingredient-qty"
                placeholder="Quantity"
                step="0.01"
                min="0"
                value="${item.baseQty !== undefined ? item.baseQty : (item.quantity || "")}">

            <input type="text"
                class="ingredient-unit"
                placeholder="Unit"
                value="${escapeMealHTML(item.unit || "")}">

            <select class="ingredient-category">
                <option value="">Category</option>
                <option value="Vegetables" ${item.category === "Vegetables" ? "selected" : ""}>Vegetables</option>
                <option value="Fruits" ${item.category === "Fruits" ? "selected" : ""}>Fruits</option>
                <option value="Dairy" ${item.category === "Dairy" ? "selected" : ""}>Dairy</option>
                <option value="Grains" ${item.category === "Grains" ? "selected" : ""}>Grains</option>
                <option value="Protein" ${item.category === "Protein" ? "selected" : ""}>Protein</option>
                <option value="Spices" ${item.category === "Spices" ? "selected" : ""}>Spices</option>
                <option value="Meat" ${item.category === "Meat" ? "selected" : ""}>Meat</option>
                <option value="Other" ${item.category === "Other" ? "selected" : ""}>Other</option>
            </select>

            <button type="button"
                class="remove-ingredient-btn"
                onclick="this.closest('.ingredient-row').remove()">
                ✕
            </button>

        </div>
    `;
}


// Initialize Manage Meals Page
function initAdminMeals() {

    const mealsField = document.getElementById("hfMealsJson");
    const tableBody = document.getElementById("admin-meals-body");
    const searchBox = document.getElementById("meal_search");

    if (!mealsField || !tableBody) {
        console.error("Manage Meals page elements were not found.");
        return;
    }

    try {
        window.mealsForModal = JSON.parse(mealsField.value || "[]");
    }
    catch (error) {
        window.mealsForModal = [];
        console.error("Meal loading error:", error);
    }


    // Render meals in table
    function renderMeals(searchText = "") {

        const search = searchText.toLowerCase();

        const filteredMeals = window.mealsForModal.filter(meal => {

            return (meal.name || "").toLowerCase().includes(search) ||
                (meal.type || "").toLowerCase().includes(search) ||
                (meal.category || "").toLowerCase().includes(search);
        });


        if (filteredMeals.length === 0) {

            tableBody.innerHTML = `
                <tr>
                    <td colspan="5" style="text-align:center;padding:25px;">
                        No meals found.
                    </td>
                </tr>
            `;

            return;
        }


        tableBody.innerHTML = filteredMeals.map(meal => {

            return `
                <tr>

                    <td>${escapeMealHTML(meal.name)}</td>

                    <td>${escapeMealHTML(meal.type)}</td>

                    <td>${escapeMealHTML(meal.category)}</td>

                    <td>${escapeMealHTML(meal.baseServings)} people</td>

                    <td>

                        <button type="button"
                            class="btn-edit"
                            onclick="openMealModal(${meal.id})">
                            Edit
                        </button>

                        <button type="button"
                            class="btn-delete"
                            onclick="removeMeal(${meal.id})">
                            Delete
                        </button>

                    </td>

                </tr>
            `;
        }).join("");
    }


    // Search meals
    if (searchBox) {

        searchBox.oninput = function () {
            renderMeals(this.value);
        };
    }


    // Display all meals
    renderMeals();
}


// Add / Edit Meal Modal
function openMealModal(id = null) {

    let meal = null;

    if (id !== null) {
        meal = window.mealsForModal.find(m => m.id == id) || null;
    }


    let ingredients = meal && meal.ingredients
        ? meal.ingredients
        : [];


    if (ingredients.length === 0) {
        ingredients = [{}];
    }


    const title = meal ? "Edit Meal" : "Add New Meal";


    const content = `

        <div id="meal-form">

            <div class="form-group">

                <label>Meal Name</label>

                <input type="text"
                    id="meal-name"
                    class="form-control"
                    placeholder="Enter meal name"
                    value="${escapeMealHTML(meal ? meal.name : "")}">

            </div>


            <div class="form-group">

                <label>Meal Type</label>

                <select id="meal-type" class="form-control">

                    <option value="">Select Meal Type</option>

                    <option value="Breakfast" ${meal && meal.type === "Breakfast" ? "selected" : ""}>
                        Breakfast
                    </option>

                    <option value="Lunch" ${meal && meal.type === "Lunch" ? "selected" : ""}>
                        Lunch
                    </option>

                    <option value="Dinner" ${meal && meal.type === "Dinner" ? "selected" : ""}>
                        Dinner
                    </option>

                </select>

            </div>


            <div class="form-group">

                <label>Category</label>

                <select id="meal-category" class="form-control">

                    <option value="">Select Category</option>

                    <option value="Vegetarian" ${meal && meal.category === "Vegetarian" ? "selected" : ""}>
                        Vegetarian
                    </option>

                    <option value="Non-Vegetarian" ${meal && meal.category === "Non-Vegetarian" ? "selected" : ""}>
                        Non-Vegetarian
                    </option>

                </select>

            </div>


            <div class="form-group">

                <label>Base Servings</label>

                <input type="number"
                    id="meal-servings"
                    class="form-control"
                    min="1"
                    value="${meal ? meal.baseServings : 2}">

            </div>


            <div class="form-group">

                <label>Ingredients</label>

                <div id="ingredients-container">
                    ${ingredients.map(item => ingredientRow(item)).join("")}
                </div>

                <button type="button"
                    id="add-ingredient-btn"
                    class="btn-secondary">
                    + Add Ingredient
                </button>

            </div>


            <div class="modal-footer">

                <button type="button"
                    class="btn-secondary"
                    onclick="closeModal()">
                    Cancel
                </button>

                <button type="button"
                    id="save-meal-btn"
                    class="btn-primary">
                    Save Meal
                </button>

            </div>

        </div>
    `;


    // Open modal using common.js function
    if (typeof showModal !== "function") {
        alert("Modal function is unavailable. Please check common.js.");
        console.error("showModal() is not available.");
        return;
    }

    showModal(title, content);


    // Add Ingredient button
    const addIngredientBtn = document.getElementById("add-ingredient-btn");

    if (addIngredientBtn) {

        addIngredientBtn.onclick = function () {

            const container = document.getElementById("ingredients-container");

            if (container) {
                container.insertAdjacentHTML("beforeend", ingredientRow());
            }
        };
    }


    // Save Meal button
    const saveMealBtn = document.getElementById("save-meal-btn");

    if (saveMealBtn) {

        saveMealBtn.onclick = function () {

            const name = document.getElementById("meal-name").value.trim();

            const type = document.getElementById("meal-type").value;

            const category = document.getElementById("meal-category").value;

            const baseServings = parseInt(
                document.getElementById("meal-servings").value,
                10
            );


            if (!name) {
                alert("Please enter meal name.");
                return;
            }

            if (!type) {
                alert("Please select meal type.");
                return;
            }

            if (!category) {
                alert("Please select meal category.");
                return;
            }

            if (!baseServings || baseServings <= 0) {
                alert("Please enter valid base servings.");
                return;
            }


            // Collect ingredients
            const savedIngredients = [];

            document.querySelectorAll("#ingredients-container .ingredient-row")
                .forEach(row => {

                    const ingredientName =
                        row.querySelector(".ingredient-name").value.trim();

                    const quantity =
                        row.querySelector(".ingredient-qty").value;

                    const unit =
                        row.querySelector(".ingredient-unit").value.trim();

                    const ingredientCategory =
                        row.querySelector(".ingredient-category").value;


                    if (ingredientName !== "") {

                        savedIngredients.push({

                            name: ingredientName,

                            baseQty: parseFloat(quantity) || 0,

                            unit: unit,

                            category: ingredientCategory

                        });
                    }
                });


            // Prepare data for C# code-behind
            const mealData = {

                id: meal ? meal.id : 0,

                name: name,

                type: type,

                category: category,

                baseServings: baseServings,

                ingredients: savedIngredients

            };


            const payloadField = document.getElementById("hfMealPayload");
            const saveButton = document.getElementById("btnSaveMealDB");


            if (!payloadField || !saveButton) {
                alert("Database save controls were not found.");
                console.error("hfMealPayload or btnSaveMealDB is missing.");
                return;
            }


            payloadField.value = JSON.stringify(mealData);

            saveButton.click();

        };
    }

}


// Delete Meal
function removeMeal(id) {

    if (!confirm("Are you sure you want to delete this meal?")) {
        return;
    }


    const deleteField = document.getElementById("hfDeleteMealID");
    const deleteButton = document.getElementById("btnDeleteMealDB");


    if (!deleteField || !deleteButton) {
        alert("Database delete controls were not found.");
        console.error("Delete controls are missing.");
        return;
    }


    deleteField.value = id;

    deleteButton.click();

}
