<script setup lang="ts">
import type { Category } from '~/types'

const { user, isAuthenticated, isAdmin, logout: clearSession } = useAuth()
const { isDark, toggle: toggleTheme } = useTheme()
const cart = useCartStore()
const router = useRouter()
const route = useRoute()

const { data: categories } = useCategories()

const search = ref('')
const mobileOpen = ref(false)
const userMenu = ref(false)

const navCategories = computed<Category[]>(() => (categories.value ?? []).slice(0, 6))

const submitSearch = () => {
  mobileOpen.value = false
  router.push({ path: '/products', query: search.value.trim() ? { search: search.value.trim() } : {} })
}

const logout = async () => {
  userMenu.value = false
  clearSession()
  cart.reset()
  await router.push('/')
}

watch(() => route.fullPath, () => {
  mobileOpen.value = false
  userMenu.value = false
})
</script>

<template>
  <header class="sticky top-0 z-40 border-b border-line/70 bg-surface/85 backdrop-blur-lg">
    <div class="hidden bg-inverse py-2 text-center text-[11px] font-medium text-white/70 md:block">
      ارسال رایگان برای سفارش‌های بالای ۵ میلیون تومان · ضمانت اصالت کالا · ۷ روز مهلت بازگشت
    </div>

    <div class="container-page">
      <div class="flex h-16 items-center gap-3">
        <NuxtLink to="/" class="flex items-center gap-2.5">
          <span class="flex h-10 w-10 items-center justify-center rounded-2xl bg-linear-to-br from-brand-500 to-brand-700 text-lg font-black text-white shadow-sm">
            آ
          </span>
          <span class="flex flex-col leading-tight whitespace-nowrap">
            <span class="text-lg font-black text-content">آریاشاپ</span>
            <span class="hidden text-[10px] font-medium text-subtle sm:block">کالای دیجیتال اصل</span>
          </span>
        </NuxtLink>

        <form class="mx-2 hidden flex-1 items-center md:flex" @submit.prevent="submitSearch">
          <div class="relative w-full">
            <span class="pointer-events-none absolute inset-y-0 start-3 flex items-center text-subtle">
              <AppIcon name="search" :size="18" />
            </span>
            <input
              v-model="search"
              type="search"
              placeholder="جستجوی محصول، برند یا دسته‌بندی..."
              class="input h-11 border-transparent bg-muted/80 ps-10 focus:bg-surface"
            />
          </div>
        </form>

        <div class="ms-auto flex items-center gap-1.5 md:ms-0">
          <button
            type="button"
            class="relative flex h-10 w-10 items-center justify-center rounded-xl text-dim transition hover:bg-muted"
            aria-label="جستجو"
            @click="mobileOpen = true"
          >
            <AppIcon name="search" :size="20" class="md:hidden" />
          </button>

          <button
            type="button"
            class="flex h-10 w-10 items-center justify-center rounded-xl text-dim transition hover:bg-muted hover:text-content"
            :aria-label="isDark ? 'حالت روشن' : 'حالت تاریک'"
            @click="toggleTheme"
          >
            <AppIcon :name="isDark ? 'sun' : 'moon'" :size="20" />
          </button>

          <div class="relative">
            <button
              type="button"
              class="flex h-10 items-center gap-2 rounded-xl px-2.5 text-dim transition hover:bg-muted"
              @click="userMenu = !userMenu"
            >
              <AppIcon name="user" :size="20" />
              <span v-if="user" class="hidden max-w-24 truncate text-xs font-semibold text-content lg:block">
                {{ user.fullName }}
              </span>
              <AppIcon v-if="user" name="chevron-down" :size="14" class="hidden lg:block" />
            </button>

            <Teleport to="body">
              <div v-if="userMenu" class="fixed inset-0 z-30" @click="userMenu = false" />
            </Teleport>

            <Transition
              enter-active-class="transition duration-150"
              enter-from-class="opacity-0 -translate-y-1"
              leave-active-class="transition duration-100"
              leave-to-class="opacity-0"
            >
              <div
                v-if="userMenu"
                class="absolute end-0 z-50 mt-2 w-56 overflow-hidden rounded-2xl border border-line bg-surface p-1.5 shadow-card"
              >
                <template v-if="isAuthenticated">
                  <div class="px-3 py-2">
                    <p class="truncate text-sm font-bold text-content">{{ user?.fullName }}</p>
                    <p class="truncate text-xs text-subtle">{{ user?.email }}</p>
                  </div>
                  <div class="my-1 h-px bg-muted" />
                  <NuxtLink to="/account/orders" class="flex items-center gap-2 rounded-xl px-3 py-2 text-sm text-soft hover:bg-muted">
                    <AppIcon name="package" :size="17" /> سفارش‌های من
                  </NuxtLink>
                  <NuxtLink
                    v-if="isAdmin"
                    to="/admin"
                    class="flex items-center gap-2 rounded-xl px-3 py-2 text-sm text-soft hover:bg-muted"
                  >
                    <AppIcon name="grid" :size="17" /> پنل مدیریت
                  </NuxtLink>
                  <button
                    type="button"
                    class="flex w-full items-center gap-2 rounded-xl px-3 py-2 text-sm text-rose-600 hover:bg-rose-500/10"
                    @click="logout"
                  >
                    <AppIcon name="logout" :size="17" /> خروج از حساب
                  </button>
                </template>

                <template v-else>
                  <NuxtLink to="/login" class="flex items-center gap-2 rounded-xl px-3 py-2 text-sm text-soft hover:bg-muted">
                    <AppIcon name="lock" :size="17" /> ورود به حساب
                  </NuxtLink>
                  <NuxtLink to="/register" class="flex items-center gap-2 rounded-xl px-3 py-2 text-sm text-soft hover:bg-muted">
                    <AppIcon name="user" :size="17" /> ثبت‌نام
                  </NuxtLink>
                </template>
              </div>
            </Transition>
          </div>

          <NuxtLink
            to="/cart"
            class="relative flex h-10 items-center gap-2 rounded-xl bg-brand-500/10 px-3 text-brand-700 transition hover:bg-brand-500/20"
          >
            <AppIcon name="cart" :size="19" />
            <span v-if="cart.count > 0" class="text-xs font-bold">{{ cart.count.toLocaleString('fa-IR') }}</span>
            <span
              v-if="cart.count > 0"
              class="absolute -top-1 -start-1 flex h-5 min-w-5 items-center justify-center rounded-full bg-rose-500 px-1 text-[10px] font-bold text-white"
            >
              {{ cart.count.toLocaleString('fa-IR') }}
            </span>
          </NuxtLink>

          <button
            type="button"
            class="flex h-10 w-10 items-center justify-center rounded-xl text-dim transition hover:bg-muted md:hidden"
            aria-label="منو"
            @click="mobileOpen = true"
          >
            <AppIcon name="menu" :size="20" />
          </button>
        </div>
      </div>

      <nav class="hidden items-center gap-1 overflow-x-auto pb-2 md:flex">
        <NuxtLink
          to="/products"
          class="rounded-lg px-3 py-1.5 text-xs font-semibold text-dim transition hover:bg-muted hover:text-content"
        >
          همه محصولات
        </NuxtLink>
        <NuxtLink
          v-for="category in navCategories"
          :key="category.id"
          :to="`/products?category=${category.slug}`"
          class="rounded-lg px-3 py-1.5 text-xs font-medium text-dim transition hover:bg-muted hover:text-content"
        >
          {{ category.name }}
        </NuxtLink>
      </nav>
    </div>

    <Teleport to="body">
      <Transition
        enter-active-class="transition duration-200"
        enter-from-class="opacity-0"
        leave-active-class="transition duration-150"
        leave-to-class="opacity-0"
      >
        <div v-if="mobileOpen" class="fixed inset-0 z-50 md:hidden">
          <div class="absolute inset-0 bg-black/50 backdrop-blur-sm" @click="mobileOpen = false" />

          <div class="absolute inset-y-0 end-0 flex w-[85%] max-w-sm flex-col bg-surface shadow-2xl">
            <div class="flex items-center justify-between border-b border-line-soft p-4">
              <span class="text-sm font-black text-content">آریاشاپ</span>
              <button type="button" class="rounded-lg p-2 text-dim hover:bg-muted" @click="mobileOpen = false">
                <AppIcon name="close" :size="20" />
              </button>
            </div>

            <form class="p-4" @submit.prevent="submitSearch">
              <input v-model="search" type="search" placeholder="جستجوی محصول..." class="input" />
            </form>

            <div class="flex-1 overflow-y-auto px-2 pb-6">
              <p class="px-3 py-2 text-xs font-bold text-subtle">دسته‌بندی‌ها</p>
              <NuxtLink
                v-for="category in categories ?? []"
                :key="category.id"
                :to="`/products?category=${category.slug}`"
                class="flex items-center justify-between rounded-xl px-3 py-2.5 text-sm text-soft hover:bg-muted"
              >
                <span>{{ category.name }}</span>
                <AppIcon name="chevron-left" :size="16" class="text-subtle" />
              </NuxtLink>

              <div class="my-3 h-px bg-muted" />

              <NuxtLink to="/cart" class="flex items-center gap-2 rounded-xl px-3 py-2.5 text-sm text-soft hover:bg-muted">
                <AppIcon name="cart" :size="17" /> سبد خرید ({{ cart.count.toLocaleString('fa-IR') }})
              </NuxtLink>
              <NuxtLink
                v-if="isAuthenticated"
                to="/account/orders"
                class="flex items-center gap-2 rounded-xl px-3 py-2.5 text-sm text-soft hover:bg-muted"
              >
                <AppIcon name="package" :size="17" /> سفارش‌های من
              </NuxtLink>
              <NuxtLink
                v-if="isAdmin"
                to="/admin"
                class="flex items-center gap-2 rounded-xl px-3 py-2.5 text-sm text-soft hover:bg-muted"
              >
                <AppIcon name="grid" :size="17" /> پنل مدیریت
              </NuxtLink>
              <NuxtLink
                v-if="!isAuthenticated"
                to="/login"
                class="flex items-center gap-2 rounded-xl px-3 py-2.5 text-sm text-brand-700 hover:bg-brand-500/10"
              >
                <AppIcon name="lock" :size="17" /> ورود / ثبت‌نام
              </NuxtLink>
            </div>
          </div>
        </div>
      </Transition>
    </Teleport>
  </header>
</template>
