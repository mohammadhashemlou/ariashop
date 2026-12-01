<script setup lang="ts">
const { user, logout } = useAuth()
const { isDark, toggle: toggleTheme } = useTheme()
const router = useRouter()
const route = useRoute()

const links = [
  { to: '/admin', label: 'داشبورد', icon: 'chart', exact: true },
  { to: '/admin/products', label: 'محصولات', icon: 'package' },
  { to: '/admin/categories', label: 'دسته‌بندی‌ها', icon: 'tag' },
  { to: '/admin/orders', label: 'سفارش‌ها', icon: 'truck' }
]

const isActive = (link: { to: string; exact?: boolean }) =>
  link.exact ? route.path === link.to : route.path === link.to || route.path.startsWith(`${link.to}/`)

const signOut = async () => {
  logout()
  await router.push('/login')
}
</script>

<template>
  <div class="min-h-screen bg-muted/60">
    <div class="flex min-h-screen">
      <AdminSidebar />

      <div class="flex min-w-0 flex-1 flex-col">
        <header class="sticky top-0 z-30 flex h-16 items-center justify-between gap-4 border-b border-line bg-surface/90 px-4 backdrop-blur md:px-8">
          <div class="flex items-center gap-3">
            <NuxtLink to="/" class="text-xs font-semibold text-dim transition hover:text-brand-700">
              ← بازگشت به فروشگاه
            </NuxtLink>
          </div>

          <div class="flex items-center gap-3">
            <div class="hidden text-end sm:block">
              <p class="text-xs font-bold text-content">{{ user?.fullName }}</p>
              <p class="text-[11px] text-subtle">مدیر فروشگاه</p>
            </div>

            <button
              type="button"
              class="flex h-9 w-9 items-center justify-center rounded-xl text-dim transition hover:bg-muted hover:text-content"
              :aria-label="isDark ? 'حالت روشن' : 'حالت تاریک'"
              @click="toggleTheme"
            >
              <AppIcon :name="isDark ? 'sun' : 'moon'" :size="18" />
            </button>

            <button type="button" class="btn btn-outline btn-sm" @click="signOut">
              <AppIcon name="logout" :size="15" />
              خروج
            </button>
          </div>
        </header>

        <nav class="flex gap-1 overflow-x-auto border-b border-line bg-surface px-3 py-2 lg:hidden">
          <NuxtLink
            v-for="link in links"
            :key="link.to"
            :to="link.to"
            class="flex shrink-0 items-center gap-1.5 rounded-lg px-3 py-1.5 text-xs font-semibold transition"
            :class="isActive(link) ? 'bg-brand-500/10 text-brand-700' : 'text-dim'"
          >
            <AppIcon :name="link.icon" :size="15" />
            {{ link.label }}
          </NuxtLink>
        </nav>

        <main class="flex-1 p-4 md:p-8">
          <slot />
        </main>
      </div>
    </div>
  </div>
</template>
