<script setup lang="ts">
withDefaults(
  defineProps<{
    title: string
    subtitle?: string
    link?: string
    linkText?: string
  }>(),
  { linkText: 'مشاهده همه' }
)
</script>

<template>
  <div class="mb-6 flex flex-wrap items-end justify-between gap-3">
    <div>
      <h2 class="text-xl font-black text-ink-900 md:text-2xl">{{ title }}</h2>
      <p v-if="subtitle" class="mt-1 text-sm text-ink-500">{{ subtitle }}</p>
    </div>

    <NuxtLink
      v-if="link"
      :to="link"
      class="inline-flex items-center gap-1 text-sm font-semibold text-brand-600 transition hover:text-brand-800"
    >
      {{ linkText }}
      <AppIcon name="arrow-left" :size="16" />
    </NuxtLink>
  </div>
</template>
