window.fakeNav = {
    push(path) {
        history.pushState(null, '', path);
    },
    listen(dotNetRef) {
        window.addEventListener('popstate', function () {
            dotNetRef.invokeMethodAsync('OnPopState', window.location.pathname);
        });
    },
    // Attribute-based so it survives access-gated (hidden) menu items — no DOM-index reliance.
    selectMenu(moduleKey) {
        const menu = document.querySelector('.app-nav-menu');
        if (!menu) return;

        menu.querySelectorAll('.ant-menu-item-selected').forEach(el =>
            el.classList.remove('ant-menu-item-selected'));
        menu.querySelectorAll('.ant-menu-submenu-selected').forEach(el =>
            el.classList.remove('ant-menu-submenu-selected'));

        // Top-level items (e.g. catalogo) carry data-menu-key in the menu bar.
        const item = menu.querySelector('[data-menu-key="' + moduleKey + '"]');
        if (item) {
            const li = item.closest('.ant-menu-item');
            if (li) li.classList.add('ant-menu-item-selected');
            return;
        }

        // Submenu leaves: map module -> its submenu, then highlight that submenu title.
        // Static membership (not DOM order), so hiding submenus can't break it.
        const submenuKey = {
            productos: 'precios', presentaciones: 'precios',
            materiales: 'produccion', empaques: 'produccion', formulas: 'produccion',
            proveedores: 'gestion', etiquetas: 'gestion',
            empleados: 'administracion', ausencias: 'administracion'
        }[moduleKey];

        if (submenuKey) {
            const marker = menu.querySelector('[data-submenu-key="' + submenuKey + '"]');
            const sub = marker && marker.closest('.ant-menu-submenu');
            if (sub) sub.classList.add('ant-menu-submenu-selected');
        }
    }
};
