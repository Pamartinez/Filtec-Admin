import { useCallback, useEffect, useImperativeHandle, useRef, useState, type Ref } from 'react';
import { ConfigProvider, Skeleton, Table, message, type TableColumnsType, type ThemeConfig } from 'antd';
import esES from 'antd/locale/es_ES';
import { getCatalog, getDetail, getTags, type Detail, type Row, type Tag } from '../../ClientShared/api';
import { DetailModal } from './DetailModal';
import { ImageButton } from './ImageButton';
import { TagFilter } from './TagFilter';
import { useTableHeight } from './useTableHeight';

export interface CatalogHandle {
  closeModal: () => void;
  reloadTags: () => void;
}

// The values the AntBlazor screens actually render with.
const theme: ThemeConfig = {
  token: { colorPrimary: '#1890ff', borderRadius: 2, borderRadiusLG: 2, borderRadiusSM: 2, fontFamily: "'Segoe UI', sans-serif" },
  components: {
    Table: { headerBg: '#e8e8e8', headerColor: '#262626', rowHoverBg: '#f0edff', headerSortActiveBg: '#dcdcdc', headerSortHoverBg: '#e0e0e0' },
  },
};

const byText = (key: 'tipo' | 'nombre') => (a: Row, b: Row) => a[key].localeCompare(b[key], 'es');
const byNumber = (key: 'precioCom' | 'precioVenta' | 'descuentos') => (a: Row, b: Row) => a[key] - b[key];

const columns: TableColumnsType<Row> = [
  { title: 'Tipo', dataIndex: 'tipo', width: 130, fixed: 'left' as const, sorter: byText('tipo') },
  { title: 'Nombre', dataIndex: 'nombre', width: 200, fixed: 'left' as const, sorter: byText('nombre') },
  { title: 'Precio Com.', dataIndex: 'precioComText', width: 130, sorter: byNumber('precioCom') },
  { title: 'Precio Venta', dataIndex: 'precioVentaText', width: 130, sorter: byNumber('precioVenta') },
  { title: 'Descuentos', dataIndex: 'descuentos', width: 110, sorter: byNumber('descuentos') },
].map(column => ({ ...column, showSorterTooltip: false }));

export function App({ ref }: { ref: Ref<CatalogHandle> }) {
  return (
    // Own class prefix: these styles must not touch the AntBlazor screens, which use `.ant-*`.
    <ConfigProvider prefixCls="rc" iconPrefixCls="rcicon" locale={esES} theme={theme}>
      <Catalog ref={ref} />
    </ConfigProvider>
  );
}

function Catalog({ ref }: { ref: Ref<CatalogHandle> }) {
  const [rows, setRows] = useState<Row[]>([]);
  const [tags, setTags] = useState<Tag[]>([]);
  const [loading, setLoading] = useState(true);
  const [selected, setSelected] = useState<Row | null>(null);
  const [modalOpen, setModalOpen] = useState(false);
  const [detail, setDetail] = useState<Detail | null>(null);
  const [messageApi, messageHolder] = message.useMessage();
  const { container, height } = useTableHeight();
  const activeTags = useRef<string[]>([]);
  const request = useRef(0);

  const load = useCallback(async (tagIds: string[]) => {
    activeTags.current = tagIds;
    const current = ++request.current;
    setLoading(true);
    let result: Row[] = [];
    try {
      result = await getCatalog(tagIds);
    } catch {
      messageApi.error('Error al cargar el catálogo.');
    }
    // A newer search may have finished first.
    if (current !== request.current) return;
    setRows(result);
    setLoading(false);
  }, [messageApi]);

  const reloadTags = useCallback(async () => {
    try {
      setTags(await getTags());
    } catch {
      messageApi.error('Error al cargar las etiquetas.');
    }
  }, [messageApi]);

  useEffect(() => {
    void load([]);
    void reloadTags();
  }, [load, reloadTags]);

  useImperativeHandle(ref, () => ({ closeModal: () => setModalOpen(false), reloadTags }), [reloadTags]);

  const view = async (row: Row) => {
    setDetail(null);
    setModalOpen(true);
    try {
      setDetail(await getDetail(row));
    } catch {
      setModalOpen(false);
      messageApi.error('Error al cargar el detalle.');
    }
  };

  return (
    <div className="base-table-container" ref={container}>
      {messageHolder}

      <div className="list-toolbar">
        <div className="list-toolbar-filter">
          <TagFilter tags={tags} onSearch={load} />
        </div>
        <div className="list-toolbar-row">
          <ImageButton id="CatalogoReact-list-view" className="btn-view" image="img/eye.png" loading={loading}
                       disabled={!selected} onClick={() => selected && view(selected)}>
            Ver
          </ImageButton>
          <ImageButton id="CatalogoReact-list-refresh" className="btn-refresh" image="img/icons8-refresh-94.png" loading={loading}
                       onClick={() => load(activeTags.current)}>
            Refrescar
          </ImageButton>
        </div>
      </div>

      {loading ? (
        <div className="table-skeleton-wrapper" style={{ height }}>
          <Skeleton active title={false} paragraph />
        </div>
      ) : (
        <div className="table">
          <Table<Row>
            columns={columns}
            dataSource={rows}
            rowKey="id"
            pagination={false}
            scroll={{ x: 700, y: height }}
            rowClassName={row => (row.id === selected?.id ? 'row-selected' : '')}
            onRow={row => ({
              onClick: () => setSelected(current => (current?.id === row.id ? null : row)),
              onDoubleClick: () => {
                setSelected(row);
                void view(row);
              },
            })}
          />
        </div>
      )}

      <DetailModal open={modalOpen} detail={detail} onClose={() => setModalOpen(false)} />
    </div>
  );
}
