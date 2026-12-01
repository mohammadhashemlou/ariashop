<script setup lang="ts">
const route = useRoute()

const links = [
  { to: '/admin', label: 'داشبورد', icon: 'chart', exact: true },
  { to: '/admin/products', label: 'محصولات', icon: 'package' },
  { to: '/admin/categories', label: 'دسته‌بندی‌ها', icon: 'tag' },
  { to: '/admin/orders', label: 'سفارش‌ها', icon: 'truck' }
]

const isActive = (link: { to: string; exact?: boolean }) =>
  link.exact ? route.path === link.to : route.path === link.to || route.path.startsWith(`${link.to}/`)
</script>

<template>
  <aside class="hidden w-64 shrink-0 flex-col border-e border-ink-200 bg-white lg:flex">
    <div class="flex h-16 items-center gap-2.5 border-b border-ink-100 px-5">
      <span class="flex h-9 w-9 items-center justify-center rounded-xl bg-linear-to-br from-brand-500 to-brand-700 text-base font-black text-white">
        آ
      </span>
      <div class="leading-tight">
        <p class="text-sm font-black text-ink-900">آریاشاپ</p>
        <p class="text-[10px] text-ink-400">پنل مدیریت</p>
      </div>
    </div>

    <nav class="flex-1 space-y-1 p-3">
      <NuxtLink
        v-for="link in links"
        :key="link.to"
        :to="link.to"
        class="flex items-center gap-3 rounded-xl px-3.5 py-2.5 text-sm font-semibold transition"
        :class="isActive(link) ? 'bg-brand-50 text-brand-700' : 'text-ink-600 hover:bg-ink-50 hover:text-ink-900'"
      >
        <AppIcon :name="link.icon" :size="18" />
        {{ link.label }}
      </NuxtLink>
    </nav>

    <div class="p-3">
      <div class="rounded-2xl bg-linear-to-br from-brand-600 to-brand-800 p-4 text-white">
        <p class="text-xs font-bold">نسخه‌ی نمونه‌کار</p>
        <p class="mt-1 text-[11px] leading-5 text-brand-100">
          Nuxt 4 + ASP.NET Core 8 — پرداخت واقعی در این نسخه فعال نیست.
        </p>
      </div>
    </div>
  </aside>
</template>
