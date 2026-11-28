/* ==========================================
   USER SPECIAL MEALS (UI HELPERS)
   ========================================== */

function selectSpecialPeople(value, pillElement) {
    document.querySelectorAll('#specialPeoplePills .people-pill').forEach(p => p.classList.remove('active'));
    if (pillElement) {
        pillElement.classList.add('active');
    }

    const hf = document.getElementById('hfSpecialPeople');
    const customInput = document.getElementById('custom_people');
    const textEl = document.getElementById('specialPeopleText');

    if (!hf || !customInput || !textEl) return;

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
    if (!hf || !textEl) return;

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
    if (ddl.value === 'custom') {
        customInput.focus();
    }
}

function initSpecialMeals() {
    toggleRequestCustomPeople();
}