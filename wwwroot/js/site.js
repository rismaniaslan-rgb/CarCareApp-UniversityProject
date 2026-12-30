/* ============================================================
   CarCare — site.js
   UI-2: shared page behaviors. Auto-initializes on load.
   ============================================================ */

document.addEventListener('DOMContentLoaded', function () {

    /* ------------------------------------------------------------
       UNIT TOGGLE (KM ↔ MI)
       Works with existing markup: finds the .unit-toggle label,
       reads the sibling hidden input and the two .unit-label spans.
       Syncs checkbox state from the hidden input on load (handles
       postback after a validation error).
       ------------------------------------------------------------ */
    document.querySelectorAll('.unit-toggle').forEach(function (toggleLabel) {
        var checkbox = toggleLabel.querySelector('input[type="checkbox"]');
        if (!checkbox) return;

        var container = toggleLabel.parentElement;
        if (!container) return;

        var hidden = container.querySelector('input[type="hidden"]');
        var labels = container.querySelectorAll('.unit-label');
        if (!hidden || labels.length < 2) return;

        var lblKM = labels[0];
        var lblMI = labels[1];

        function updateUI() {
            if (checkbox.checked) {
                hidden.value = 'MI';
                lblKM.style.fontWeight = 'normal';
                lblMI.style.fontWeight = 'bold';
            } else {
                hidden.value = 'KM';
                lblKM.style.fontWeight = 'bold';
                lblMI.style.fontWeight = 'normal';
            }
        }

        // Restore state from the model on load (postback-safe)
        checkbox.checked = (hidden.value === 'MI');
        updateUI();

        checkbox.addEventListener('change', updateUI);
    });

    /* ------------------------------------------------------------
       BOOTSTRAP TOOLTIPS
       Any element with data-bs-toggle="tooltip" gets initialized.
       ------------------------------------------------------------ */
    if (window.bootstrap && bootstrap.Tooltip) {
        document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) {
            new bootstrap.Tooltip(el);
        });
    }

});