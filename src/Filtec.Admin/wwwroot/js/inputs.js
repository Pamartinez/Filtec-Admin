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

    // Modals: Tab moves between form fields only, never to buttons or tab headers.
    const FIELDS = 'input:not([type=hidden]):not([type=file]):not([type=button]), textarea';
    // The time picker's overlay is its own dialog, so its OK/Cancel stay reachable.
    const CLOCK_STOPS = 'input, [tabindex="0"]';

    function stops(scope, selector) {
        return Array.from(scope.querySelectorAll(selector)).filter(el =>
            !el.disabled && el.tabIndex !== -1 && el.getClientRects().length > 0);
    }

    function topModal() {
        const zIndex = el => parseInt(getComputedStyle(el).zIndex, 10) || 0;
        return Array.from(document.querySelectorAll('.ant-modal-wrap'))
            .filter(el => el.getClientRects().length > 0)
            .reduce((top, el) => !top || zIndex(el) >= zIndex(top) ? el : top, null);
    }

    function isVisible(selector) {
        return Array.from(document.querySelectorAll(selector)).some(el =>
            el.getClientRects().length > 0 && getComputedStyle(el).visibility !== 'hidden');
    }

    // Open lists and calendars close on an outside click.
    function closePopups(modal) {
        const outside = modal.querySelector('.ant-modal-header');
        ['mousedown', 'mouseup', 'click'].forEach(type => outside?.dispatchEvent(new MouseEvent(type, { bubbles: true })));
    }

    // Several fields only commit their value on blur, so leave the field before clicking.
    function commitAndClick(modal, button) {
        const field = document.activeElement;
        const refocus = modal.contains(field) && field.matches(FIELDS);
        if (refocus) field.blur();
        button.click();
        if (refocus) field.focus();
    }

    document.addEventListener('keydown', function (e) {
        if (e.key !== 'Tab' || e.ctrlKey || e.metaKey || e.altKey) return;
        const modal = topModal();
        if (!modal) return;

        const clock = modal.querySelector('.tp-ui-modal');
        const list  = clock ? stops(clock, CLOCK_STOPS) : stops(modal, FIELDS);
        // A popup with no fields (confirmations) keeps normal Tab so its buttons stay reachable.
        if (list.length === 0) return;

        e.preventDefault();
        const current = document.activeElement;
        let index = list.indexOf(current);
        if (index === -1) {
            const after = list.findIndex(el => current.compareDocumentPosition(el) & Node.DOCUMENT_POSITION_FOLLOWING);
            index = (after === -1 ? list.length : after) - (e.shiftKey ? 0 : 1);
        }
        list[(index + (e.shiftKey ? -1 : 1) + list.length) % list.length].focus();

        // The date picker closes itself on Tab but not on Shift+Tab.
        if (e.shiftKey && current.closest('.ant-picker')) closePopups(modal);
    }, true);

    // Modals: Enter runs the main action (Ctrl+Enter from a multi-line box).
    const PRIMARY = '[id$="-modal-save"], [id$="-modal-si"], #Planilla-modal-generar';

    document.addEventListener('keydown', function (e) {
        if (e.key !== 'Enter' || e.repeat || e.isComposing || e.shiftKey || e.altKey) return;
        const modal = topModal();
        const button = modal?.querySelector(PRIMARY);
        if (!button || button.disabled || button.classList.contains('ant-btn-loading')) return;

        const field = e.target;
        // These already use Enter themselves: buttons, an open list or calendar, the clock, a tag being typed.
        if (field.closest('button, [role="button"], .tp-ui, .ant-tabs-tab')
            || (field.tagName === 'TEXTAREA' && !e.ctrlKey && !e.metaKey)
            || (field.closest('.tag-input-wrap') && field.value?.trim())
            || isVisible('.ant-select-dropdown, .ant-picker-dropdown, .tp-ui-modal')) return;

        e.preventDefault();
        commitAndClick(modal, button);
        if (button.id.endsWith('-modal-si')) setTimeout(() => stops(modal, FIELDS)[0]?.focus(), 300);
    }, true);

    // Modals: Esc closes the innermost thing. On window so AntDesign never sees it: its own Esc skips
    // the unsaved-changes check for a value still being typed.
    window.addEventListener('keydown', function (e) {
        if (e.key !== 'Escape') return;
        const modal = topModal();
        if (!modal) return;
        e.preventDefault();
        e.stopPropagation();
        if (e.repeat) return;

        if (isVisible('.tp-ui-modal')) modal.querySelector('.tp-ui-cancel-btn')?.click();
        else if (isVisible('.ant-select-dropdown, .ant-picker-dropdown')) {
            // A calendar stays open while its input has focus, so step out of it first.
            const field = document.activeElement;
            field.blur();
            closePopups(modal);
            field.focus();
        }
        else {
            const button = modal.querySelector('[id$="-modal-no"]') ?? modal.querySelector('.ant-modal-close');
            if (button) commitAndClick(modal, button);
        }
    }, true);

    // A re-render (a field gaining its error icon, a popup closing) can drop focus to <body>.
    const lastField = new WeakMap();
    document.addEventListener('focusin', function (e) {
        const modal = e.target.closest('.ant-modal-wrap');
        if (modal && e.target.matches(FIELDS)) lastField.set(modal, stops(modal, FIELDS).indexOf(e.target));
    });
    function restoreFocus() {
        if (document.activeElement !== document.body) return;
        const modal = topModal();
        if (modal && lastField.has(modal)) stops(modal, FIELDS)[lastField.get(modal)]?.focus();
    }
    new MutationObserver(restoreFocus)
        .observe(document.documentElement, { childList: true, subtree: true, attributes: true, attributeFilter: ['style', 'class'] });
    // A closing popup drops focus only after it is hidden, when no more DOM changes follow.
    document.addEventListener('focusout', function (e) {
        if (e.target.getClientRects().length === 0) setTimeout(restoreFocus, 0);
    });

    // AntDesign focuses a hidden sentinel when a modal opens; hand that focus to the first field.
    document.addEventListener('focusin', function (e) {
        if (!e.target.matches('.ant-modal-wrap div[aria-hidden="true"][tabindex="0"]')) return;
        const modal = e.target.closest('.ant-modal-wrap');
        setTimeout(() => stops(modal, FIELDS)[0]?.focus(), 0);
    });
}());
