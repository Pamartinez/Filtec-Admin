(function () {
    const ALLOWED_KEYS = [
        'Backspace', 'Delete', 'Tab', 'Escape', 'Enter',
        'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown',
        'Home', 'End'
    ];

    document.addEventListener('keydown', function (e) {
        if (e.target.tagName !== 'INPUT') return;
        const wrapper = e.target.closest('[data-numeric-input]');
        if (!wrapper) return;

        const isDigit      = e.key >= '0' && e.key <= '9';
        const isCtrl       = e.ctrlKey || e.metaKey;
        const decimalSep   = wrapper.dataset.decimalSep;           // set by C# CultureInfo; absent for integer inputs
        const isDecimalSep = !!decimalSep && e.key === decimalSep;

        if (!isDigit && !isCtrl && !isDecimalSep && !ALLOWED_KEYS.includes(e.key)) {
            e.preventDefault();
            return;
        }

        const val = e.target.value;

        // Block decimal separator if already present
        if (isDecimalSep && val.includes(decimalSep)) {
            e.preventDefault();
            return;
        }

        // Block digit when cursor is after separator and max decimal places already reached
        if (isDigit && decimalSep) {
            const maxPlaces = parseInt(wrapper.dataset.decimalPlaces, 10);
            const sepIdx    = val.indexOf(decimalSep);
            if (sepIdx !== -1) {
                const selStart = e.target.selectionStart;
                const selEnd   = e.target.selectionEnd;
                // Allow when text is selected (replacing chars keeps within limit)
                if (selStart === selEnd && selStart > sepIdx && val.slice(sepIdx + 1).length >= maxPlaces) {
                    e.preventDefault();
                }
            }
        }
    }, true); // capture phase — fires before other handlers

    // Cédula inputs: digits only (the dashes are inserted by C#, never typed).
    document.addEventListener('keydown', function (e) {
        if (e.target.tagName !== 'INPUT') return;
        if (!e.target.closest('[data-cedula-input]')) return;

        const isDigit = e.key >= '0' && e.key <= '9';
        const isCtrl  = e.ctrlKey || e.metaKey;

        if (!isDigit && !isCtrl && !ALLOWED_KEYS.includes(e.key)) {
            e.preventDefault();
        }
    }, true);
}());
