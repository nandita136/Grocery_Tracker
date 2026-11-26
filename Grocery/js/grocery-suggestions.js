
function initSuggestions() {

    const results = window.databaseSuggestions || [];

    const countEl = document.querySelector('#suggestion-count');

    const searchInput = document.querySelector(
        '#suggestion-search, #suggestion_search'
    );

    const categorySelect = document.querySelector(
        '#suggestion-category, #suggestion_category'
    );

    const manageButton = document.querySelector(
        '#btnManageIngredients'
    );

    // Display suggestion count
    if (countEl) {
        countEl.textContent =
            results.length + ' ingredients in your grocery suggestions';
    }

    // Render suggestions
    function render() {

        const search = (searchInput?.value || '').toLowerCase().trim();
        const category = categorySelect?.value || '';

        const visibleItems = results.filter(function (item) {

            const ingredientName =
                String(item.IngredientName || '').toLowerCase();

            const itemCategory =
                item.Category || '';

            return (!search || ingredientName.includes(search))
                && (!category || itemCategory === category);
        });

        const body = document.querySelector('#suggestion-body');

        if (!body) return;

        body.innerHTML = visibleItems.map(function (item) {

            return `
                <tr>
                    <td>
                        <strong>${item.IngredientName || ''}</strong>
                        <div class="small muted">
                            ${item.MealNames || ''}
                        </div>
                    </td>
                    <td>
                        ${Number(item.Quantity || 0).toFixed(2)}
                        ${item.Unit || ''}
                    </td>
                    <td>${item.Category || 'Other'}</td>
                </tr>
            `;

        }).join('') || `
            <tr>
                <td colspan="3" class="muted">
                    No ingredients found. Generate a meal plan first.
                </td>
            </tr>
        `;
    }

    // Search
    if (searchInput) {
        searchInput.addEventListener('input', render);
    }

    // Category filter
    if (categorySelect) {
        categorySelect.addEventListener('change', render);
    }

    // Add ingredients to Grocery List
    if (manageButton) {

        manageButton.type = 'button';

        manageButton.addEventListener('click', function (event) {

            event.preventDefault();
            event.stopPropagation();

            if (!results.length) {
                alert('No grocery suggestions available. Generate a meal plan first.');
                return;
            }

            const items = results.map(function (item) {

                return {
                    itemName: item.IngredientName || '',
                    quantity: Number(item.Quantity) || 0,
                    unit: item.Unit || '',
                    category: item.Category || 'Other',
                    mealNames: item.MealNames || ''
                };

            }).filter(function (item) {
                return item.itemName.trim() !== '' && item.quantity > 0;
            });

            if (!items.length) {
                alert('No valid ingredients found.');
                return;
            }

            try {

                sessionStorage.setItem(
                    'databaseGrocerySuggestions',
                    JSON.stringify(items)
                );

                const savedData = sessionStorage.getItem(
                    'databaseGrocerySuggestions'
                );

                if (!savedData) {
                    alert('Unable to save grocery suggestions.');
                    return;
                }

                window.location.href = 'grocery-list.aspx';

            }
            catch (error) {

                console.error(
                    'Grocery suggestion transfer error:',
                    error
                );

                alert('Unable to transfer suggestions: ' + error.message);
            }

        });
    }
    else {
        console.error('Add / Remove Ingredients button not found.');
    }

    render();
}

// Initialize once page is ready
if (document.readyState === 'loading') {

    document.addEventListener('DOMContentLoaded', initSuggestions);

}
else {

    initSuggestions();

}
