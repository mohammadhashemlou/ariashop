<script setup lang="ts">
import type { NuxtError } from '#app'

const props = defineProps<{ error: NuxtError }>()

const isNotFound = computed(() => props.error.statusCode === 404)

useHead({ title: computed(() => (isNotFound.value ? 'صفحه پیدا نشد | آریاشاپ' : 'خطا | آریاشاپ')) })
</script>

<template>
  <div class="flex min-h-screen items-center justify-center bg-muted px-4">
    <div class="w-full max-w-md text-center">
      <span class="mx-auto flex h-16 w-16 items-center justify-center rounded-2xl bg-surface text-subtle shadow-soft">
        <AppIcon :name="isNotFound ? 'search' : 'alert'" :size="30" :stroke-width="1.4" />
      </span>

      <p class="mt-6 text-5xl font-black text-content">{{ error.statusCode }}</p>
      <h1 class="mt-3 text-lg font-bold text-content">
        {{ isNotFound ? 'صفحه‌ای که دنبالش بودید پیدا نشد' : 'خطایی رخ داد' }}
      </h1>
      <p class="mt-2 text-sm leading-6 text-dim">
        {{ isNotFound ? 'ممکن است آدرس تغییر کرده باشد یا محصول حذف شده باشد.' : error.message }}
      </p>

      <div class="mt-6 flex justify-center gap-2">
        <button type="button" class="btn btn-outline" @click="clearError({ redirect: '/' })">صفحه‌ی اصلی</button>
        <button type="button" class="btn btn-primary" @click="clearError({ redirect: '/products' })">فروشگاه</button>
      </div>
    </div>
  </div>
</template>
