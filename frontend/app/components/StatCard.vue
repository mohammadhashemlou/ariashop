<script setup lang="ts">
withDefaults(
  defineProps<{
    label: string
    value: string
    icon?: string
    hint?: string
    tone?: 'brand' | 'emerald' | 'amber' | 'rose'
  }>(),
  { icon: 'chart', tone: 'brand' }
)

const tones = {
  brand: 'bg-brand-50 text-brand-600',
  emerald: 'bg-emerald-50 text-emerald-600',
  amber: 'bg-amber-50 text-amber-600',
  rose: 'bg-rose-50 text-rose-600'
}
</script>

<template>
  <div class="card p-5">
    <div class="flex items-start justify-between gap-3">
      <div>
        <p class="text-xs font-medium text-ink-500">{{ label }}</p>
        <p class="mt-2 text-xl font-black text-ink-900">{{ value }}</p>
        <p v-if="hint" class="mt-1 text-[11px] text-ink-400">{{ hint }}</p>
      </div>
      <span class="flex h-10 w-10 items-center justify-center rounded-xl" :class="tones[tone]">
        <AppIcon :name="icon" :size="19" />
      </span>
    </div>
  </div>
</template>
