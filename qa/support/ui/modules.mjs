// The ten modules, as the app itself defines them.
//
// `key`      — MainLayout's menu key and URL segment (MainLayout.razor:82-91)
// `label`    — the visible menu text and the <h2> heading
// `group`    — parent submenu label, or null for the top-level Catálogo entry
// `tableId`  — the BaseTable `Id`, which prefixes every toolbar element id. NOTE: Search Tags
//              uses "Tags", not its module key "etiquetas" (SearchTagsList.razor:6).
// `modalId`  — the BaseModal `Id` for the module's CRUD modal
export const MODULES = {
  catalogo:       { key: 'catalogo',       label: 'Catálogo',       group: null,              tableId: 'Catalogo',       modalId: 'Catalogo' },
  productos:      { key: 'productos',      label: 'Productos',      group: 'Precios',         tableId: 'Productos',      modalId: 'Productos' },
  presentaciones: { key: 'presentaciones', label: 'Presentaciones', group: 'Precios',         tableId: 'Presentaciones', modalId: 'Presentaciones' },
  materiales:     { key: 'materiales',     label: 'Materiales',     group: 'Producción',      tableId: 'Materiales',     modalId: 'Materiales' },
  empaques:       { key: 'empaques',       label: 'Empaques',       group: 'Producción',      tableId: 'Empaques',       modalId: 'Empaques' },
  formulas:       { key: 'formulas',       label: 'Fórmulas',       group: 'Producción',      tableId: 'Formulas',       modalId: 'Formulas' },
  proveedores:    { key: 'proveedores',    label: 'Proveedores',    group: 'Gestión',         tableId: 'Proveedores',    modalId: 'Proveedores' },
  etiquetas:      { key: 'etiquetas',      label: 'Search Tags',    group: 'Gestión',         tableId: 'Tags',           modalId: 'Tags' },
  empleados:      { key: 'empleados',      label: 'Empleados',      group: 'Administración',  tableId: 'Empleados',      modalId: 'Empleados' },
  ausencias:      { key: 'ausencias',      label: 'Ausencias',      group: 'Administración',  tableId: 'Ausencias',      modalId: 'Ausencias' },
};

/** Menu group labels in the order MainLayout renders them. */
export const GROUPS = ['Precios', 'Producción', 'Gestión', 'Administración'];

/**
 * Tab labels used inside modals. Note the drift: the nav menu calls the module "Search Tags"
 * (English) while every modal tab calls the same concept "Etiquetas de Búsqueda"
 * (Helpers/UiStrings.cs:15). Both spellings are live, so both are named here rather than assumed.
 */
export const TAB = {
  searchTags:  'Etiquetas de Búsqueda',
  proveedores: 'Proveedores',
  contactos:   'Contactos',
  materiales:  'Materiales',
  descuentos:  'Descuento por volumen',
};

/**
 * What each AccessLevel may reach, mirroring src/Filtec.Models/AccessPolicy.cs.
 * Duplicated here on purpose: a test that derived expectations from the same helper the app uses
 * would pass even if that helper were wrong.
 */
export const EXPECTED_ACCESS = {
  Admin:    { modules: Object.keys(MODULES), create: true,  edit: true,  delete: true,  export: true },
  Editor:   { modules: Object.keys(MODULES).filter(m => m !== 'empleados' && m !== 'ausencias'), create: true, edit: true, delete: true, export: true },
  Viewer:   { modules: Object.keys(MODULES).filter(m => m !== 'empleados' && m !== 'ausencias'), create: false, edit: false, delete: false, export: true },
  Catalogo: { modules: ['catalogo'], create: false, edit: false, delete: false, export: false },
};
