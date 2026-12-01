<script setup lang="ts">
const props = defineProps<{
  imageUrl?: string | null
  name: string
  categorySlug?: string
}>()

const config = useRuntimeConfig()

const src = computed(() => {
  if (!props.imageUrl) return null
  return props.imageUrl.startsWith('http') ? props.imageUrl : `${config.public.apiBase}${props.imageUrl}`
})

const visuals: Record<string, { icon: string; class: string }> = {
  audio: { icon: 'headphones', class: 'from-indigo-100 via-indigo-50 to-violet-200 text-indigo-400' },
  wearables: { icon: 'watch', class: 'from-sky-100 via-sky-50 to-cyan-200 text-sky-500' },
  'mobile-accessories': { icon: 'smartphone', class: 'from-emerald-100 via-emerald-50 to-teal-200 text-emerald-500' },
  bags: { icon: 'bag', class: 'from-amber-100 via-amber-50 to-orange-200 text-amber-500' },
  'smart-home': { icon: 'lamp', class: 'from-rose-100 via-rose-50 to-pink-200 text-rose-400' },
  gaming: { icon: 'gamepad', class: 'from-slate-200 via-slate-100 to-slate-300 text-slate-500' }
}

const visual = computed(() => visuals[props.categorySlug ?? ''] ?? { icon: 'package', class: 'from-ink-100 to-ink-200 text-ink-400' })
</script>

<template>
  <div class="relative flex h-full w-full items-center justify-center overflow-hidden bg-linear-to-br" :class="visual.class">
    <img
      v-if="src"
      :src="src"
      :alt="name"
      class="h-full w-full object-cover transition duration-500 hover:scale-[1.04]"
      loading="lazy"
    />
    <AppIcon v-else :name="visual.icon" :size="56" :stroke-width="1.1" class="opacity-70" />
  </div>
</template>
