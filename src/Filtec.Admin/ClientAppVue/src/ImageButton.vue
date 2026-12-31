<!-- The Vue side of ActionButton.razor: a large round button with an image icon. -->
<script setup lang="ts">
import { Button } from 'ant-design-vue';

defineProps<{ image: string; loading?: boolean; disabled?: boolean }>();
</script>

<template>
  <Button type="primary" shape="round" size="large" class="btn-button" :loading="loading" :disabled="disabled">
    <img v-if="!loading" :src="image" alt="" class="btn-icon" />
    <slot />
  </Button>
</template>
