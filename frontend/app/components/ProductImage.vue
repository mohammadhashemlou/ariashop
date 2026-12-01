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
  audio: {
    icon: 'headphones',
    class: 'from-red-100 via-red-50 to-orange-100 text-red-400 dark:from-red-950 dark:via-red-900/40 dark:to-orange-950 dark:text-red-400/70'
  },
  wearables: {
    icon: 'watch',
    class: 'from-sky-100 via-sky-50 to-cyan-200 text-sky-500 dark:from-sky-950 dark:via-sky-900/50 dark:to-cyan-950 dark:text-sky-400/70'
  },
  'mobile-accessories': {
    icon: 'smartphone',
    class: 'from-emerald-100 via-emerald-50 to-teal-200 text-emerald-500 dark:from-emerald-950 dark:via-emerald-900/50 dark:to-teal-950 dark:text-emerald-400/70'
  },
  bags: {
    icon: 'bag',
    class: 'from-amber-100 via-amber-50 to-orange-200 text-amber-500 dark:from-amber-950 dark:via-amber-900/50 dark:to-orange-950 dark:text-amber-400/70'
  },
  'smart-home': {
    icon: 'lamp',
    class: 'from-rose-100 via-rose-50 to-pink-200 text-rose-400 dark:from-rose-950 dark:via-rose-900/50 dark:to-pink-950 dark:text-rose-400/70'
  },
  gaming: {
    icon: 'gamepad',
    class: 'from-slate-200 via-slate-100 to-slate-300 text-slate-500 dark:from-slate-800 dark:via-slate-900 dark:to-slate-800 dark:text-slate-400'
  }
}

const visual = computed(
  () => visuals[props.categorySlug ?? ''] ?? { icon: 'package', class: 'from-muted to-line text-subtle' }
)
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
