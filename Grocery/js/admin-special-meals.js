function escapeAdminRequestText(value) {
    return String(value ?? '').replace(/[&<>"']/g, character => ({
        '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
    }[character]));
}

function specialMealIngredientRow(item = {}) {
    return `
        <div class="ingredient-row" style="display: grid; grid-template-columns: 2fr 1fr 1fr 1.4fr auto; gap: 8px; margin-bottom: 8px; align-items: center;">
            <input type="text"
                class="ingredient-name"
                placeholder="Ingredient name"
                value="${escapeAdminRequestText(item.name || '')}">

            <input type="number"
                class="ingredient-qty"
                placeholder="Qty"
                step="0.01"
                min="0"
                value="${item.baseQty !== undefined ? item.baseQty : ''}">

            <input type="text"
                class="ingredient-unit"
                placeholder="Unit (g/kg)"
                value="${escapeAdminRequestText(item.unit || '')}">

            <select class="ingredient-category">
                <option value="">Category</option>
                <option value="Vegetables">Vegetables</option>
                <option value="Fruits">Fruits</option>
                <option value="Dairy">Dairy</option>
                <option value="Grains">Grains</option>
                <option value="Protein">Protein</option>
                <option value="Spices">Spices</option>
                <option value="Meat">Meat</option>
                <option value="Other">Other</option>
            </select>

            <button type="button"
                class="remove-ingredient-btn"
                onclick="this.closest('.ingredient-row').remove()">
                ✕
            </button>
        </div>
    `;
}

function initAdminRequests() {
    const jsonField = document.getElementById('hfRequestsJson');
    let allRequests = [];

    if (jsonField && jsonField.value) {
        try {
            allRequests = JSON.parse(jsonField.value);
        } catch (err) {
            console.error('Failed to parse requests JSON:', err);
            allRequests = [];
        }
    }

    const render = () => {
        const filterEl = document.querySelector('#request-filter');
        const filter = filterEl ? filterEl.value : '';
        const container = document.querySelector('#admin-request-cards');

        if (!container) return;

        const filteredRequests = allRequests.filter(item =>
            ['Pending', 'Accepted', 'Rejected'].includes(item.status) &&
            (!filter || item.status === filter)
        );

        if (filteredRequests.length === 0) {
            container.innerHTML = '<div class="muted" style="grid-column: 1 / -1; text-align: center; padding: 40px; background: #fff; border-radius: 12px; border: 1px solid var(--border);">No requests found.</div>';
            return;
        }

        container.innerHTML = filteredRequests.map(item => {
            const statusClass = (item.status || 'Pending').toLowerCase();

            let actionsHtml = '';
            let reasonHtml = '';

            if (item.status === 'Pending') {
                actionsHtml = `
                    <div class="admin-card-actions">
                        <button type="button" class="btn btn-secondary" onclick="openAcceptMealModal(${item.id}, event); return false;">
                            <i class="fa-solid fa-check"></i> Accept &amp; Add Meal
                        </button>
                        <button type="button" class="btn btn-danger" onclick="rejectRequest(${item.id}, event); return false;">
                            <i class="fa-solid fa-xmark"></i> Reject
                        </button>
                    </div>
                `;
            } else if (item.status === 'Rejected' && item.rejectionReason) {
                reasonHtml = `
                    <div class="admin-rejection-reason">
                        <strong>Reason:</strong> ${escapeAdminRequestText(item.rejectionReason)}
                    </div>
                `;
            }

            return `
                <div class="admin-request-card">
                    <div class="admin-card-header">
                        <div>
                            <h3>${escapeAdminRequestText(item.userName || 'Unknown User')}</h3>
                            <small class="muted">${escapeAdminRequestText(item.userEmail || '')} · ${escapeAdminRequestText(item.requestDate || '')}</small>
                        </div>
                        <span class="admin-status-badge ${statusClass}">${escapeAdminRequestText(item.status)}</span>
                    </div>
                    <div class="admin-card-details">
                        <div class="admin-detail-row">
                            <i class="fa-solid fa-calendar-days"></i>
                            <strong>Occasion:</strong>
                            <span>${escapeAdminRequestText(item.occasion)}</span>
                        </div>
                        <div class="admin-detail-row">
                            <i class="fa-solid fa-users"></i>
                            <strong>People:</strong>
                            <span>${escapeAdminRequestText(item.people)}</span>
                        </div>
                        <div class="admin-detail-row">
                            <i class="fa-solid fa-utensils"></i>
                            <strong>Meal:</strong>
                            <span>${escapeAdminRequestText(item.requestedMeal)}</span>
                        </div>
                        ${reasonHtml}
                    </div>
                    ${actionsHtml}
                </div>
            `;
        }).join('');
    };

    // =========================================
    // ACCEPT REQUEST -> OPEN ADD MEAL MODAL
    // =========================================
    window.openAcceptMealModal = (id, event) => {
        if (event) {
            event.preventDefault();
            event.stopPropagation();
        }

        const req = allRequests.find(item => item.id == id && item.status === 'Pending');
        if (!req) {
            showToast('Request is not pending!', 'warning');
            return;
        }

        const modalHtml = `
            <div id="accept-meal-form">
                <div class="form-group">
                    <label>Meal Name</label>
                    <input type="text" id="accept-meal-name" class="form-control"
                        value="${escapeAdminRequestText(req.requestedMeal || '')}"
                        placeholder="Enter meal name">
                </div>

                <div class="form-group">
                    <label>Meal Type</label>
                    <select id="accept-meal-type" class="form-control">
                        <option value="">Select Meal Type</option>
                        <option value="Breakfast">Breakfast</option>
                        <option value="Lunch">Lunch</option>
                        <option value="Dinner" selected>Dinner</option>
                    </select>
                </div>

                <div class="form-group">
                    <label>Category</label>
                    <select id="accept-meal-category" class="form-control">
                        <option value="">Select Category</option>
                        <option value="Vegetarian" selected>Vegetarian</option>
                        <option value="Non-Vegetarian">Non-Vegetarian</option>
                    </select>
                </div>

                <div class="form-group">
                    <label>Base Servings</label>
                    <input type="number" id="accept-meal-servings" class="form-control" min="1"
                        value="${req.people > 0 ? req.people : 2}">
                </div>

                <div class="form-group">
                    <label>Ingredients (for Meal Planner &amp; Special Meals)</label>
                    <div id="accept-ingredients-container">
                        ${specialMealIngredientRow()}
                    </div>
                    <button type="button" id="accept-add-ingredient-btn" class="btn btn-secondary" style="margin-top: 6px;">
                        + Add Ingredient
                    </button>
                </div>

                <div style="display: flex; gap: 12px; margin-top: 18px;">
                    <button type="button" class="btn btn-secondary" onclick="closeModal()" style="flex: 1;">Cancel</button>
                    <button type="button" id="btn-confirm-accept-meal" class="btn btn-primary" style="flex: 1;">
                        Accept &amp; Save Meal
                    </button>
                </div>
            </div>
        `;

        showModal('Accept Request & Add Meal', modalHtml);

        setTimeout(() => {
            const addIngBtn = document.getElementById('accept-add-ingredient-btn');
            if (addIngBtn) {
                addIngBtn.onclick = () => {
                    const container = document.getElementById('accept-ingredients-container');
                    if (container) container.insertAdjacentHTML('beforeend', specialMealIngredientRow());
                };
            }

            const confirmBtn = document.getElementById('btn-confirm-accept-meal');
            if (confirmBtn) {
                confirmBtn.onclick = () => {
                    const name = document.getElementById('accept-meal-name').value.trim();
                    const type = document.getElementById('accept-meal-type').value;
                    const category = document.getElementById('accept-meal-category').value;
                    const baseServings = parseInt(document.getElementById('accept-meal-servings').value, 10);

                    if (!name) {
                        alert('Please enter meal name.');
                        return;
                    }
                    if (!type) {
                        alert('Please select meal type.');
                        return;
                    }
                    if (!category) {
                        alert('Please select meal category.');
                        return;
                    }
                    if (!baseServings || baseServings <= 0) {
                        alert('Please enter valid base servings.');
                        return;
                    }

                    const ingredients = [];
                    document.querySelectorAll('#accept-ingredients-container .ingredient-row').forEach(row => {
                        const ingName = row.querySelector('.ingredient-name').value.trim();
                        const ingQty = parseFloat(row.querySelector('.ingredient-qty').value) || 0;
                        const ingUnit = row.querySelector('.ingredient-unit').value.trim();
                        const ingCat = row.querySelector('.ingredient-category').value;

                        if (ingName !== '') {
                            ingredients.push({
                                name: ingName,
                                baseQty: ingQty,
                                unit: ingUnit,
                                category: ingCat
                            });
                        }
                    });

                    if (ingredients.length === 0) {
                        alert('Please add at least one ingredient for this meal.');
                        return;
                    }

                    const payloadField = document.getElementById('hfAcceptMealPayload');
                    const submitBtn = document.getElementById('btnAcceptAndAddMealDB');

                    if (!payloadField || !submitBtn) {
                        alert('Database submit controls not found.');
                        return;
                    }

                    payloadField.value = JSON.stringify({
                        requestId: req.id,
                        name: name,
                        type: type,
                        category: category,
                        baseServings: baseServings,
                        ingredients: ingredients
                    });

                    submitBtn.click();
                };
            }
        }, 50);
    };

    // =========================================
    // REJECT REQUEST WITH REASON
    // =========================================
    window.rejectRequest = (id, event) => {
        if (event) {
            event.preventDefault();
            event.stopPropagation();
        }

        const pending = allRequests.some(item => item.id == id && item.status === 'Pending');
        if (!pending) {
            showToast('Request is not pending!', 'warning');
            return;
        }

        showModal('Reason for rejection', `
            <div id="reject-modal-box">
                <div class="form-group">
                    <label>Please provide a reason for rejection:</label>
                    <textarea id="txt-reject-reason" placeholder="e.g., The requested menu is unavailable for this date."
                        style="width: 100%; padding: 12px; border: 2px solid var(--border); border-radius: 10px; min-height: 100px; font-family: inherit; font-size: 0.95rem; outline: none;"></textarea>
                </div>
                <div style="display: flex; gap: 12px; margin-top: 16px;">
                    <button type="button" class="btn btn-secondary" onclick="closeModal()" style="flex: 1;">Cancel</button>
                    <button type="button" id="btn-confirm-reject" class="btn btn-danger" style="flex: 1;">Reject Request</button>
                </div>
            </div>
        `);

        setTimeout(() => {
            const confirmRejectBtn = document.getElementById('btn-confirm-reject');
            if (confirmRejectBtn) {
                confirmRejectBtn.onclick = () => {
                    const reasonInput = document.getElementById('txt-reject-reason');
                    const reason = reasonInput ? reasonInput.value.trim() : '';

                    if (!reason) {
                        alert('Please enter a rejection reason.');
                        return;
                    }

                    const idField = document.getElementById('hfRejectRequestID');
                    const reasonField = document.getElementById('hfRejectReason');
                    const submitBtn = document.getElementById('btnRejectRequestDB');

                    if (!idField || !reasonField || !submitBtn) {
                        alert('Reject controls not found.');
                        return;
                    }

                    idField.value = id;
                    reasonField.value = reason;
                    submitBtn.click();
                };
            }
        }, 50);
    };

    const filterSelect = document.querySelector('#request-filter');
    if (filterSelect) filterSelect.onchange = render;
    render();
}