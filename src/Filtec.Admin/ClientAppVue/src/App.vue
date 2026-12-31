<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref, shallowRef } from 'vue';
import { ConfigProvider, Skeleton, Table, message, type TableColumnsType } from 'ant-design-vue';
import esES from 'ant-design-vue/es/locale/es_ES';
import { getCatalog, getDetail, getTags, type Detail, type Row, type Tag } from '../../ClientShared/api';
import { watchTableHeight } from '../../ClientShared/tableHeight';
import DetailModal from './DetailModal.vue';
import ImageButton from './ImageButton.vue';
import TagFilter from './TagFilter.vue';

// The values the AntBlazor screens actually render with.
const theme = {
  token: { colorPrimary: '#1890ff', borderRadius: 2, borderRadiusLG: 2, borderRadiusSM: 2, fontFamily: "'Segoe UI', sans-serif" },
};

const byText = (key: 'tipo' | 'nombre') => (a: Row, b: Row) => a[key].localeCompare(b[key], 'es');
const byNumber = (key: 'precioCom' | 'precioVenta' | 'descuentos') => (a: Row, b: Row) => a[key] - b[key];

// The header shares in catalog.css are computed from these widths.
const columns: TableColumnsType<Row> = [
  { title: 'Tipo', dataIndex: 'tipo', width: 130, fixed: 'left', sorter: byText('tipo') },
  { title: 'Nombre', dataIndex: 'nombre', width: 200, fixed: 'left', sorter: byText('nombre') },
  { title: 'Precio Com.', dataIndex: 'precioComText', width: 130, sorter: byNumber('precioCom') },
  { title: 'Precio Venta', dataIndex: 'precioVentaText', width: 130, sorter: byNumber('precioVenta') },
  { title: 'Descuentos', dataIndex: 'descuentos', width: 110, sorter: byNumber('descuentos') },
];

const rows = shallowRef<Row[]>([]);
const tags = shallowRef<Tag[]>([]);
const loading = ref(true);
const selected = shallowRef<Row | null>(null);
const modalOpen = ref(false);
const detail = shallowRef<Detail | null>(null);
const container = ref<HTMLDivElement>();
const height = ref(200);
const [messageApi, MessageHolder] = message.useMessage();

let activeTags: string[] = [];
let request = 0;
let stopWatching = () => {};

async function load(tagIds: string[]) {
  activeTags = tagIds;
  const current = ++request;
  loading.value = true;
  let result: Row[] = [];
  try {
    result = await getCatalog(tagIds);
  } catch {
    void messageApi.error('Error al cargar el catálogo.');
  }
  // A newer search may have finished first.
  if (current !== request) return;
  rows.value = result;
  loading.value = false;
}

async function reloadTags() {
  try {
    tags.value = await getTags();
  } catch {
    void messageApi.error('Error al cargar las etiquetas.');
  }
}

async function view(row: Row) {
  detail.value = null;
  modalOpen.value = true;
  try {
    detail.value = await getDetail(row);
  } catch {
    modalOpen.value = false;
    void messageApi.error('Error al cargar el detalle.');
  }
}

const rowClassName = (row: Row) => (row.id === selected.value?.id ? 'row-selected' : '');
const customRow = (row: Row) => ({
  onClick: () => { selected.value = selected.value?.id === row.id ? null : row; },
  onDblclick: () => {
    selected.value = row;
    void view(row);
  },
});

onMounted(() => {
  stopWatching = watchTableHeight(container.value!, 'vc', value => { height.value = value; });
  void load([]);
  void reloadTags();
});
onBeforeUnmount(() => stopWatching());

defineExpose({ closeModal: () => { modalOpen.value = false; }, reloadTags });
</script>

<template>
  <!-- Own class prefix: these styles must not touch the AntBlazor screens (`.ant-*`) or the React one (`.rc-*`). -->
  <ConfigProvider prefix-cls="vc" icon-prefix-cls="vcicon" :locale="esES" :theme="theme">
    <div ref="container" class="base-table-container">
      <MessageHolder />

      <div class="list-toolbar">
        <div class="list-toolbar-filter">
          <TagFilter :tags="tags" @search="load" />
        </div>
        <div class="list-toolbar-row">
          <ImageButton id="CatalogoVue-list-view" class="btn-view" image="img/eye.png" :loading="loading"
                       :disabled="!selected" @click="selected && view(selected)">
            Ver
          </ImageButton>
          <ImageButton id="CatalogoVue-list-refresh" class="btn-refresh" image="img/icons8-refresh-94.png" :loading="loading"
                       @click="load(activeTags)">
            Refrescar
          </ImageButton>
        </div>
      </div>

      <div v-if="loading" class="table-skeleton-wrapper" :style="{ height: `${height}px` }">
        <Skeleton active :title="false" paragraph />
      </div>
      <div v-else class="table">
        <Table
          :columns="columns"
          :data-source="rows"
          row-key="id"
          :pagination="false"
          :show-sorter-tooltip="false"
          :scroll="{ x: 700, y: height }"
          :row-class-name="rowClassName"
          :custom-row="customRow"
        />
      </div>

      <DetailModal :open="modalOpen" :detail="detail" @close="modalOpen = false" />
    </div>
  </ConfigProvider>
</template>
