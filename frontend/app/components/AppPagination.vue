<script setup lang="ts">
const props = defineProps<{ page: number; totalPages: number }>()
const emit = defineEmits<{ 'update:page': [value: number] }>()

const pages = computed(() => {
  const total = props.totalPages
  const current = props.page
  const result: (number | string)[] = []

  if (total <= 7) {
    for (let i = 1; i <= total; i++) result.push(i)
    return result
  }

  result.push(1)
  if (current > 3) result.push('...')
  for (let i = Math.max(2, current - 1); i <= Math.min(total - 1, current + 1); i++) result.push(i)
  if (current < total - 2) result.push('...')
  result.push(total)

  return result
})

const go = (value: number) => {
  if (value < 1 || value > props.totalPages || value === props.page) return
  emit('update:page', value)
}
</script>

<template>
  <nav v-if="totalPages > 1" class="flex items-center justify-center gap-1.5">
    <button type="button" class="btn btn-outline btn-sm h-9 w-9 p-0" :disabled="page <= 1" @click="go(page - 1)">
      <AppIcon name="chevron-right" :size="16" />
    </button>

    <template v-for="(item, index) in pages" :key="`${item}-${index}`">
      <span v-if="item === '...'" class="px-1 text-sm text-ink-400">…</span>
      <button
        v-else
        type="button"
        class="h-9 min-w-9 rounded-xl px-2 text-sm font-semibold transition"
        :class="item === page ? 'bg-brand-600 text-white' : 'border border-ink-200 bg-white text-ink-600 hover:bg-ink-50'"
        @click="go(Number(item))"
      >
        {{ Number(item).toLocaleString('fa-IR') }}
      </button>
    </template>

    <button type="button" class="btn btn-outline btn-sm h-9 w-9 p-0" :disabled="page >= totalPages" @click="go(page + 1)">
      <AppIcon name="chevron-left" :size="16" />
    </button>
  </nav>
</template>
