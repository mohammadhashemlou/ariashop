<script setup lang="ts">
const { toasts, dismiss } = useToast()

const styles = {
  success: 'border-emerald-500/30 bg-surface text-emerald-600',
  error: 'border-rose-500/30 bg-surface text-rose-600',
  info: 'border-brand-500/40 bg-surface text-brand-700'
}

const iconName = {
  success: 'check',
  error: 'alert',
  info: 'info'
}
</script>

<template>
  <div class="pointer-events-none fixed inset-x-0 bottom-5 z-[60] flex flex-col items-center gap-2 px-4">
    <TransitionGroup
      enter-active-class="transition duration-200"
      enter-from-class="translate-y-3 opacity-0"
      leave-active-class="transition duration-150"
      leave-to-class="opacity-0"
    >
      <div
        v-for="toast in toasts"
        :key="toast.id"
        class="pointer-events-auto flex w-full max-w-sm items-center gap-3 rounded-2xl border px-4 py-3 shadow-card"
        :class="styles[toast.type]"
      >
        <AppIcon :name="iconName[toast.type]" :size="18" />
        <p class="flex-1 text-sm font-medium">{{ toast.message }}</p>
        <button type="button" class="text-subtle transition hover:text-soft" @click="dismiss(toast.id)">
          <AppIcon name="close" :size="15" />
        </button>
      </div>
    </TransitionGroup>
  </div>
</template>
