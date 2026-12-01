<script setup lang="ts">
const props = withDefaults(
  defineProps<{
    modelValue: number
    max?: number
    min?: number
    disabled?: boolean
  }>(),
  { max: 99, min: 1 }
)

const emit = defineEmits<{ 'update:modelValue': [value: number] }>()

const decrease = () => {
  if (props.disabled) return
  emit('update:modelValue', Math.max(props.min, props.modelValue - 1))
}

const increase = () => {
  if (props.disabled) return
  emit('update:modelValue', Math.min(props.max, props.modelValue + 1))
}
</script>

<template>
  <div class="inline-flex items-center rounded-xl border border-ink-200 bg-white">
    <button
      type="button"
      class="flex h-9 w-9 items-center justify-center rounded-s-xl text-ink-600 transition hover:bg-ink-50 disabled:opacity-40"
      :disabled="disabled || modelValue <= min"
      aria-label="کاهش تعداد"
      @click="decrease"
    >
      <AppIcon name="minus" :size="16" />
    </button>
    <span class="w-10 text-center text-sm font-semibold text-ink-900">{{ modelValue.toLocaleString('fa-IR') }}</span>
    <button
      type="button"
      class="flex h-9 w-9 items-center justify-center rounded-e-xl text-ink-600 transition hover:bg-ink-50 disabled:opacity-40"
      :disabled="disabled || modelValue >= max"
      aria-label="افزایش تعداد"
      @click="increase"
    >
      <AppIcon name="plus" :size="16" />
    </button>
  </div>
</template>
