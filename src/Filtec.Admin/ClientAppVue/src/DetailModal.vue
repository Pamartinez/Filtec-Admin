<script setup lang="ts">
import { Modal, Skeleton } from 'ant-design-vue';
import type { Detail } from '../../ClientShared/api';
import ImageButton from './ImageButton.vue';

/** `detail` is null while it loads. */
defineProps<{ open: boolean; detail: Detail | null }>();
const emit = defineEmits<{ close: [] }>();
</script>

<template>
  <Modal
    title="Detalle del catálogo"
    :open="open"
    :width="600"
    centered
    destroy-on-close
    :mask-closable="false"
    @cancel="emit('close')"
  >
    <template #closeIcon><img src="img/icons8-cancel-94.png" alt="close" class="modal-close-icon" /></template>
    <template #footer>
      <ImageButton id="CatalogoVue-modal-close" class="btn-close" image="img/icons8-exit-64.png" @click="emit('close')">
        Cerrar
      </ImageButton>
    </template>

    <Skeleton v-if="!detail" active :title="false" paragraph />
    <div v-else class="cd">
      <div>
        <div class="cd-hero-top">
          <h3 class="cd-name">{{ detail.nombre }}</h3>
          <span class="cd-tag" :class="detail.esProducto ? 'cd-tag-prod' : 'cd-tag-pres'">{{ detail.tipo }}</span>
        </div>
        <p v-if="detail.descripcion?.trim()" class="cd-desc">{{ detail.descripcion }}</p>
      </div>

      <div class="cd-stats">
        <div v-for="(stat, index) in detail.stats" :key="stat.label" class="price-stat" :class="{ 'is-info': index === 0 }">
          <span class="price-stat-label">{{ stat.label }}</span>
          <span class="price-stat-value">{{ stat.value }}</span>
        </div>
      </div>

      <div class="cd-info">
        <div v-for="row in detail.rows" :key="row.label" class="cd-row">
          <span class="cd-row-label">{{ row.label }}</span>
          <span class="cd-row-value">{{ row.value }}</span>
        </div>
      </div>

      <div v-if="detail.descuentos.length > 0">
        <p class="cd-section-title">Descuentos<span class="cd-count">{{ detail.descuentos.length }}</span></p>
        <div class="cd-disc">
          <div class="cd-disc-head">
            <span>Cantidad</span>
            <span class="cd-ta-c">Descuento</span>
            <span class="cd-ta-r">Precio</span>
          </div>
          <div v-for="tier in detail.descuentos" :key="tier.cantidad" class="cd-disc-row">
            <span class="cd-disc-qty">{{ tier.cantidad }}</span>
            <span class="cd-ta-c"><span class="cd-pill">{{ tier.descuento }}</span></span>
            <span class="cd-ta-r">{{ tier.precio }}</span>
          </div>
        </div>
      </div>
    </div>
  </Modal>
</template>
