<script setup lang="ts">
import type { OrderStatus } from '~/types'

const props = defineProps<{ status: OrderStatus }>()
const { status: meta } = useFormat()
const info = computed(() => meta(props.status))
</script>

<template>
  <span class="badge" :class="info.class">
    <span class="h-1.5 w-1.5 rounded-full" :class="info.dot" />
    {{ info.label }}
  </span>
</template>
