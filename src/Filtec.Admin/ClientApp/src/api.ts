// Mirrors the records in Controllers/CatalogController.cs.
export interface Row {
  id: string;
  tipo: string;
  nombre: string;
  precioCom: number;
  precioComText: string;
  precioVenta: number;
  precioVentaText: string;
  descuentos: number;
}

export interface Field {
  label: string;
  value: string;
}

export interface Detail {
  tipo: string;
  nombre: string;
  descripcion: string | null;
  esProducto: boolean;
  stats: Field[];
  rows: Field[];
  descuentos: { cantidad: string; descuento: string; precio: string }[];
}

export interface Tag {
  id: string;
  name: string;
}

async function get<T>(url: string): Promise<T> {
  const response = await fetch(url, { headers: { Accept: 'application/json' } });
  if (!response.ok) throw new Error(`${response.status} ${url}`);
  return response.json() as Promise<T>;
}

export const getCatalog = (tagIds: string[]) =>
  get<Row[]>(`api/catalog?${new URLSearchParams(tagIds.map(id => ['tagIds', id]))}`);

export const getDetail = (row: Row) =>
  get<Detail>(`api/catalog/${encodeURIComponent(row.tipo)}/${row.id}`);

export const getTags = () => get<Tag[]>('api/catalog/tags');
