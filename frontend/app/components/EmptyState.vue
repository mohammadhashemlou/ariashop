<script setup lang="ts">
withDefaults(
  defineProps<{
    icon?: string
    title: string
    description?: string
  }>(),
  { icon: 'package' }
)
</script>

<template>
  <div class="flex flex-col items-center justify-center rounded-2xl border border-dashed border-ink-200 bg-white/60 px-6 py-14 text-center">
    <span class="flex h-16 w-16 items-center justify-center rounded-2xl bg-ink-100 text-ink-400">
      <AppIcon :name="icon" :size="30" :stroke-width="1.4" />
    </span>
    <h3 class="mt-4 text-base font-bold text-ink-900">{{ title }}</h3>
    <p v-if="description" class="mt-1.5 max-w-sm text-sm leading-6 text-ink-500">{{ description }}</p>
    <div class="mt-5">
      <slot />
    </div>
  </div>
</template>
