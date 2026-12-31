window.tableHeight = (function () {
    var _handles = {};
    var _nextId  = 0;

    function create(container, dotNetRef) {
        var inModal = !!container.closest('.ant-modal-body');

        function calculate() {
            var rect      = container.getBoundingClientRect();
            var available;

            var modalBody = container.closest('.ant-modal-body');
            if (modalBody) {
                var modalRect = modalBody.getBoundingClientRect();
                available = modalRect.height - (rect.top - modalRect.top) - 8;
            } else {
                // On a short screen the page scrolls, so the table gets the whole screen rather than what is left below the toolbar.
                var toolbar = container.querySelector('.list-toolbar');
                available = window.matchMedia('(max-height: 500px)').matches
                    ? window.innerHeight - 8 + (toolbar ? toolbar.getBoundingClientRect().height : 0)
                    : window.innerHeight - rect.top - 32;
            }

            var toolbarEl     = container.querySelector('.list-toolbar');
            var toolbarHeight = toolbarEl ? toolbarEl.getBoundingClientRect().height : 0;
            var headerEl      = container.querySelector('.ant-table-thead');
            var headerHeight  = headerEl ? headerEl.getBoundingClientRect().height : 0;
            var footerEl      = container.querySelector('.ant-table-summary');
            var footerHeight  = footerEl ? footerEl.getBoundingClientRect().height : 0;
            var actionsEl     = modalBody ? modalBody.querySelector('.modal-actions') : null;
            var actionsHeight = actionsEl ? actionsEl.getBoundingClientRect().height + 8 : 0;
            var bodyHeight    = available - toolbarHeight - headerHeight - footerHeight - actionsHeight;
            var minHeight     = modalBody ? 80 : 200;
            dotNetRef.invokeMethodAsync('UpdateScrollHeight', Math.max(minHeight, bodyHeight) + 'px');
        }

        // For modal tables: skip ResizeObserver triggers — they cause a shrink feedback loop.
        // Height is driven only by explicit recalculate() calls and window resize.
        var observer = new ResizeObserver(function () {
            if (!inModal) calculate();
        });
        observer.observe(container);
        window.addEventListener('resize', calculate);

        // For full-page tables: run immediately. For modal tables: wait for recalculate().
        if (!inModal) calculate();

        return { calculate: calculate, observer: observer };
    }

    return {
        setup: function (container, dotNetRef) {
            var id = _nextId++;
            _handles[id] = create(container, dotNetRef);
            return id;
        },
        recalculate: function (id) {
            var h = _handles[id];
            if (h) h.calculate();
        },
        dispose: function (id) {
            var h = _handles[id];
            if (h) {
                h.observer.disconnect();
                window.removeEventListener('resize', h.calculate);
                delete _handles[id];
            }
        }
    };
})();
