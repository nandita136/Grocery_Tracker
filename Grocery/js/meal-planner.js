const plannerDays = [
    'Monday',
    'Tuesday',
    'Wednesday',
    'Thursday',
    'Friday',
    'Saturday',
    'Sunday'
];

function initMealPlanner() {

    const user = getCurrentUser();

    if (!user) return;

    const plans = getData('mealPlans') || [];

    const previous = plans.filter(function (plan) {
        return plan.userId === user.id;
    }).pop();

    if (!previous) return;

    // Restore previous serving count
    const hiddenPeople = document.getElementById('hfPeople');
    const customPeopleInput = document.getElementById('custom-people-input');
    const peopleCountText = document.getElementById('people-count');

    if (previous.servings) {

        if (hiddenPeople) {
            hiddenPeople.value = previous.servings;
        }

        if (peopleCountText) {
            peopleCountText.textContent = previous.servings + ' people';
        }

        // Activate corresponding people button
        const peopleButtons = document.querySelectorAll('.people-btn');

        peopleButtons.forEach(function (btn) {
            btn.classList.remove('active');

            if (btn.textContent.trim() === previous.servings.toString()) {
                btn.classList.add('active');
            }
        });

        // Show custom input if serving count is greater than 5
        if (previous.servings > 5 && customPeopleInput) {

            customPeopleInput.style.display = 'block';
            customPeopleInput.value = previous.servings;

            const customButton = document.getElementById('custom-btn');

            if (customButton) {
                customButton.classList.add('active');
            }
        }
    }

    // Restore previous weekly meal selections
    plannerDays.forEach(function (day) {

        ['Breakfast', 'Lunch', 'Dinner'].forEach(function (type) {

            const select = document.getElementById('ddl' + day + type);

            const mealName =
                previous.days?.[day]?.[type.toLowerCase()] ||
                previous.days?.[day]?.[type];

            if (select && mealName) {

                // Dropdown values are now MealIDs.
                // Find the option using its displayed meal name.
                const matchingOption = Array.from(select.options).find(function (option) {
                    return option.text.trim().toLowerCase() === mealName.trim().toLowerCase();
                });

                if (matchingOption) {
                    select.value = matchingOption.value;
                }
            }
        });
    });
}
