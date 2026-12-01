<script setup lang="ts">
const props = withDefaults(defineProps<{ open: boolean; title?: string; size?: 'sm' | 'md' | 'lg' }>(), {
  size: 'md'
})

const emit = defineEmits<{ close: [] }>()

const widthClass = computed(() => ({ sm: 'max-w-md', md: 'max-w-lg', lg: 'max-w-3xl' })[props.size])

watch(
  () => props.open,
  (value) => {
    if (!import.meta.client) return
    document.body.style.overflow = value ? 'hidden' : ''
  }
)

onBeforeUnmount(() => {
  if (import.meta.client) document.body.style.overflow = ''
})
</script>

<template>
  <Teleport to="body">
    <Transition
      enter-active-class="transition duration-150"
      enter-from-class="opacity-0"
      leave-active-class="transition duration-100"
      leave-to-class="opacity-0"
    >
      <div v-if="open" class="fixed inset-0 z-[70] flex items-end justify-center p-0 sm:items-center sm:p-4">
        <div class="absolute inset-0 bg-ink-900/40 backdrop-blur-sm" @click="emit('close')" />

        <div
          class="relative z-10 w-full rounded-t-3xl bg-white p-6 shadow-card sm:rounded-2xl"
          :class="widthClass"
        >
          <div class="mb-5 flex items-start justify-between gap-4">
            <div>
              <h3 v-if="title" class="text-base font-bold text-ink-900">{{ title }}</h3>
              <slot name="subtitle" />
            </div>
            <button type="button" class="rounded-lg p-1.5 text-ink-400 transition hover:bg-ink-100 hover:text-ink-700" @click="emit('close')">
              <AppIcon name="close" :size="18" />
            </button>
          </div>

          <slot />

          <div v-if="$slots.footer" class="mt-6 flex justify-end gap-2">
            <slot name="footer" />
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>
