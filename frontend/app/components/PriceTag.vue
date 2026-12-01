<script setup lang="ts">
const props = withDefaults(
  defineProps<{
    price: number
    discountPrice?: number | null
    size?: 'sm' | 'md' | 'lg'
    align?: 'start' | 'center' | 'end'
  }>(),
  { size: 'md', align: 'start' }
)

const { price: formatPrice } = useFormat()

const hasDiscount = computed(() => !!props.discountPrice && props.discountPrice < props.price)

const sizeClass = computed(() => ({
  sm: 'text-sm',
  md: 'text-base',
  lg: 'text-2xl'
})[props.size])
</script>

<template>
  <div :class="['flex flex-col gap-1', align === 'end' ? 'items-end' : align === 'center' ? 'items-center' : 'items-start']">
    <div class="flex items-center gap-2">
      <span v-if="hasDiscount" class="rounded-md bg-rose-500/10 px-1.5 py-0.5 text-xs font-bold text-rose-600">
        {{ Math.round(((price - (discountPrice ?? price)) / price) * 100).toLocaleString('fa-IR') }}٪
      </span>
      <span class="font-extrabold text-content" :class="sizeClass">
        {{ formatPrice(discountPrice ?? price) }}
      </span>
    </div>
    <span v-if="hasDiscount" class="text-xs text-subtle line-through">{{ formatPrice(price) }}</span>
  </div>
</template>
