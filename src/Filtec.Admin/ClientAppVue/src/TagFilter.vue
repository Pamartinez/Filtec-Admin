<script setup lang="ts">
import { computed, ref } from 'vue';
import { Checkbox, Select } from 'ant-design-vue';
import type { Tag } from '../../ClientShared/api';
import ImageButton from './ImageButton.vue';

const props = defineProps<{ tags: Tag[] }>();
const emit = defineEmits<{ search: [tagIds: string[]] }>();

const selected = ref<string[]>([]);
const auto = ref(false);
const options = computed(() => props.tags.map(t => ({ value: t.id, label: t.name })));

const change = (value: unknown) => {
  selected.value = value as string[];
  if (auto.value) emit('search', selected.value);
};
</script>

<template>
  <div class="tag-filter">
    <label class="tag-filter-label">Etiquetas de Búsqueda</label>
    <div class="tag-filter-input-row">
      <div class="tag-filter-select-wrapper">
        <Select
          mode="multiple"
          class="tag-filter-select"
          placeholder="Filtrar por etiquetas..."
          option-filter-prop="label"
          allow-clear
          :show-arrow="false"
          :options="options"
          :value="selected"
          @change="change"
        >
          <template #clearIcon><img src="img/icons8-cancel-94.png" alt="limpiar" class="tag-filter-clear" /></template>
        </Select>
      </div>
      <div class="tag-filter-controls">
        <ImageButton v-if="!auto" class="btn-search" image="img/icons8-search-96.png" @click="emit('search', selected)">
          Buscar
        </ImageButton>
        <Checkbox v-model:checked="auto">Búsqueda automática</Checkbox>
      </div>
    </div>
  </div>
</template>
