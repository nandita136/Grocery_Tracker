function initSuggestions() {
    const results = window.databaseSuggestions || [];

    const countEl = document.querySelector('#suggestion-count');
    const searchInput = document.querySelector('#suggestion-search, #suggestion_search');
    const categorySelect = document.querySelector('#suggestion-category, #suggestion_category');
    const manageButton = document.querySelector('#btnManageIngredients');

    // Display suggestion count
    if (countEl) {
        countEl.textContent = results.length > 0
            ? results.length + ' ingredients in your grocery suggestions'
            : 'No grocery suggestions available. Generate a meal plan first.';
    }

    // Render suggestions
    function render() {
        const search = (searchInput?.value || '').toLowerCase().trim();
        const category = categorySelect?.value || '';

        const visibleItems = results.filter(function (item) {
            const ingredientName = String(item.IngredientName || '').toLowerCase();
            const itemCategory = item.Category || '';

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
        searchInput.oninput = render;
    }

    // Category filter
    if (categorySelect) {
        categorySelect.onchange = render;
    }

    // Validate before allowing server postback (server-side btnManageIngredients_Click handles SQL insert)
    if (manageButton) {
        manageButton.onclick = function (event) {
            const currentResults = window.databaseSuggestions || [];
            if (!currentResults.length) {
                event.preventDefault();
                alert('No grocery suggestions available. Generate a meal plan first.');
                return false;
            }
            // Clear any stale sessionStorage key so grocery-list.aspx doesn't duplicate items
            try {
                sessionStorage.removeItem('databaseGrocerySuggestions');
            } catch (e) { }
            return true;
        };
    }

    render();
}