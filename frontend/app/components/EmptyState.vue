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
  <div class="flex flex-col items-center justify-center rounded-2xl border border-dashed border-line bg-surface/60 px-6 py-14 text-center">
    <span class="flex h-16 w-16 items-center justify-center rounded-2xl bg-muted text-subtle">
      <AppIcon :name="icon" :size="30" :stroke-width="1.4" />
    </span>
    <h3 class="mt-4 text-base font-bold text-content">{{ title }}</h3>
    <p v-if="description" class="mt-1.5 max-w-sm text-sm leading-6 text-dim">{{ description }}</p>
    <div class="mt-5">
      <slot />
    </div>
  </div>
</template>
