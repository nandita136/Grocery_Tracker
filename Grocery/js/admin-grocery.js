function escapeAdminGroceryHtml(value) {
    return String(value == null ? '' : value)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

function initAdminGrocery() {
    const jsonField = document.getElementById('hfSavedGroceryJson');
    let groceryData = [];

    if (jsonField && jsonField.value) {
        try {
            groceryData = JSON.parse(jsonField.value);
        } catch (err) {
            console.error('Failed to parse saved grocery JSON:', err);
            groceryData = [];
        }
    }

    const render = () => {
        const searchEl = document.querySelector('#admin-grocery-search');
        const query = (searchEl ? searchEl.value : '').toLowerCase().trim();

        let html = '';

        groceryData.forEach(group => {
            const userName = group.userName || 'User';
            const userEmail = group.userEmail || '';
            const items = Array.isArray(group.items) ? group.items : [];

            const matchingItems = items.filter(item => {
                const nameMatch = (item.name || '').toLowerCase().includes(query);
                const catMatch = (item.category || '').toLowerCase().includes(query);
                const userMatch = userName.toLowerCase().includes(query) || userEmail.toLowerCase().includes(query);
                return nameMatch || catMatch || userMatch;
            });

            if (matchingItems.length > 0) {
                const initials = userName
                    .split(' ')
                    .filter(Boolean)
                    .map(n => n[0])
                    .join('')
                    .substring(0, 2)
                    .toUpperCase() || 'U';

                html += `
                <div class="user-grocery-group">
                    <!-- User Header -->
                    <div class="user-header">
                        <div class="user-avatar">${escapeAdminGroceryHtml(initials)}</div>
                        <div class="user-info">
                            <strong>${escapeAdminGroceryHtml(userName)}</strong>
                            <span class="item-count">${escapeAdminGroceryHtml(userEmail)} · ${matchingItems.length} saved item${matchingItems.length === 1 ? '' : 's'}</span>
                        </div>
                    </div>

                    <!-- Items List -->
                    <div class="items-list">
                        ${matchingItems.map((item, index) => `
                            <div class="grocery-item-row">
                                <div class="item-index">${index + 1}</div>
                                <div class="item-icon"><i class="fa-solid fa-leaf"></i></div>
                                <div class="item-details">
                                    <div class="item-name">${escapeAdminGroceryHtml(item.name)}</div>
                                    <div class="item-meta">
                                        <span class="category-badge ${getCategoryClass(item.category)}">${escapeAdminGroceryHtml(item.category)}</span>
                                        <span class="item-date">· Saved on ${escapeAdminGroceryHtml(item.date)}</span>
                                    </div>
                                </div>
                                <div class="item-quantity">${escapeAdminGroceryHtml(item.quantity)} ${escapeAdminGroceryHtml(item.unit)}</div>
                            </div>
                        `).join('')}
                    </div>
                </div>`;
            }
        });

        const container = document.querySelector('#admin-grocery-body');
        if (container) {
            container.innerHTML = html || '<div class="muted" style="padding: 40px; text-align: center; background: #fff; border-radius: 12px;">No saved grocery items found.</div>';
        }
    };

    function getCategoryClass(cat) {
        if (!cat) return '';
        const c = cat.toLowerCase();
        if (c.includes('dairy')) return 'cat-dairy';
        if (c.includes('grain')) return 'cat-grain';
        if (c.includes('veg')) return 'cat-veg';
        if (c.includes('fruit')) return 'cat-fruit';
        return '';
    }

    const searchInput = document.querySelector('#admin-grocery-search');
    if (searchInput) searchInput.oninput = render;
    render();
}