<script setup lang="ts">
import type { Paged, Product } from '~/types'

const config = useRuntimeConfig()
const route = useRoute()
const router = useRouter()

const { data: categories } = await useCategories()

const sortOptions = [
  { value: 'newest', label: 'جدیدترین' },
  { value: 'price-asc', label: 'ارزان‌ترین' },
  { value: 'price-desc', label: 'گران‌ترین' },
  { value: 'name', label: 'الفبایی' }
]

const filtersOpen = ref(false)
const minPriceInput = ref<string>((route.query.minPrice as string) ?? '')
const maxPriceInput = ref<string>((route.query.maxPrice as string) ?? '')

const query = computed(() => ({
  page: Number(route.query.page ?? 1),
  pageSize: 12,
  search: (route.query.search as string) || undefined,
  category: (route.query.category as string) || undefined,
  sort: (route.query.sort as string) || 'newest',
  minPrice: route.query.minPrice ? Number(route.query.minPrice) : undefined,
  maxPrice: route.query.maxPrice ? Number(route.query.maxPrice) : undefined,
  inStock: route.query.inStock === 'true' ? true : undefined
}))

const { data, pending } = await useFetch<Paged<Product>>('/api/products', {
  baseURL: config.public.apiBase,
  key: 'products-list',
  query,
  default: () => ({ items: [], page: 1, pageSize: 12, totalCount: 0, totalPages: 0 })
})

const products = computed(() => data.value?.items ?? [])
const activeCategory = computed(() => (categories.value ?? []).find(c => c.slug === query.value.category))

const updateQuery = (patch: Record<string, unknown>) => {
  const next: Record<string, unknown> = { ...route.query, ...patch }
  Object.keys(next).forEach((key) => {
    if (next[key] === undefined || next[key] === null || next[key] === '' || next[key] === 'all') delete next[key]
  })
  router.push({ path: '/products', query: next as Record<string, string> })
  filtersOpen.value = false
}

const setSort = (value: string) => updateQuery({ sort: value, page: undefined })

const applyPrice = () => updateQuery({
  minPrice: minPriceInput.value || undefined,
  maxPrice: maxPriceInput.value || undefined,
  page: undefined
})

const clearFilters = () => {
  minPriceInput.value = ''
  maxPriceInput.value = ''
  router.push({ path: '/products' })
}

const hasFilters = computed(() =>
  Boolean(query.value.search || query.value.category || query.value.minPrice || query.value.maxPrice || query.value.inStock)
)

const title = computed(() => {
  if (query.value.search) return `نتایج جستجو برای «${query.value.search}»`
  if (activeCategory.value) return activeCategory.value.name
  return 'همه محصولات'
})

watch(() => route.query, () => {
  minPriceInput.value = (route.query.minPrice as string) ?? ''
  maxPriceInput.value = (route.query.maxPrice as string) ?? ''
})

useHead({ title: computed(() => `${title.value} | آریاشاپ`) })
</script>

<template>
  <div class="container-page py-8">
    <nav class="mb-5 flex items-center gap-2 text-xs text-ink-400">
      <NuxtLink to="/" class="transition hover:text-brand-700">خانه</NuxtLink>
      <AppIcon name="chevron-left" :size="13" />
      <span class="text-ink-700">فروشگاه</span>
      <template v-if="activeCategory">
        <AppIcon name="chevron-left" :size="13" />
        <span class="text-ink-700">{{ activeCategory.name }}</span>
      </template>
    </nav>

    <div class="mb-6 flex flex-wrap items-end justify-between gap-4">
      <div>
        <h1 class="text-2xl font-black text-ink-900">{{ title }}</h1>
        <p class="mt-1 text-sm text-ink-500">
          {{ (data?.totalCount ?? 0).toLocaleString('fa-IR') }} محصول یافت شد
        </p>
      </div>

      <div class="flex items-center gap-2">
        <button type="button" class="btn btn-outline btn-sm lg:hidden" @click="filtersOpen = true">
          <AppIcon name="filter" :size="15" />
          فیلترها
        </button>

        <div class="relative">
          <select
            :value="query.sort"
            class="input h-10 appearance-none pe-9 ps-3 text-xs font-semibold"
            @change="setSort(($event.target as HTMLSelectElement).value)"
          >
            <option v-for="option in sortOptions" :key="option.value" :value="option.value">
              مرتب‌سازی: {{ option.label }}
            </option>
          </select>
          <AppIcon name="chevron-down" :size="14" class="pointer-events-none absolute end-3 top-1/2 -translate-y-1/2 text-ink-400" />
        </div>
      </div>
    </div>

    <div class="grid gap-6 lg:grid-cols-[260px_1fr]">
      <!-- فیلترها (دسکتاپ) -->
      <aside class="hidden lg:block">
        <div class="card sticky top-32 p-5">
          <div class="flex items-center justify-between">
            <h2 class="text-sm font-bold text-ink-900">فیلترها</h2>
            <button v-if="hasFilters" type="button" class="text-[11px] font-semibold text-rose-600 hover:underline" @click="clearFilters">
              حذف همه
            </button>
          </div>

          <div class="mt-5">
            <p class="mb-2 text-xs font-semibold text-ink-500">دسته‌بندی</p>
            <div class="space-y-1">
              <button
                type="button"
                class="flex w-full items-center justify-between rounded-lg px-2.5 py-2 text-xs transition"
                :class="!query.category ? 'bg-brand-50 font-bold text-brand-700' : 'text-ink-600 hover:bg-ink-50'"
                @click="updateQuery({ category: undefined, page: undefined })"
              >
                همه دسته‌ها
              </button>
              <button
                v-for="category in categories ?? []"
                :key="category.id"
                type="button"
                class="flex w-full items-center justify-between rounded-lg px-2.5 py-2 text-xs transition"
                :class="query.category === category.slug ? 'bg-brand-50 font-bold text-brand-700' : 'text-ink-600 hover:bg-ink-50'"
                @click="updateQuery({ category: category.slug, page: undefined })"
              >
                <span>{{ category.name }}</span>
                <span class="text-[10px] text-ink-400">{{ category.productCount.toLocaleString('fa-IR') }}</span>
              </button>
            </div>
          </div>

          <div class="mt-6">
            <p class="mb-2 text-xs font-semibold text-ink-500">محدوده قیمت (تومان)</p>
            <div class="flex items-center gap-2">
              <input v-model="minPriceInput" type="number" placeholder="از" class="input h-9 px-2 text-xs" />
              <span class="text-ink-300">—</span>
              <input v-model="maxPriceInput" type="number" placeholder="تا" class="input h-9 px-2 text-xs" />
            </div>
            <button type="button" class="btn btn-outline btn-sm mt-2 w-full" @click="applyPrice">اعمال قیمت</button>
          </div>

          <div class="mt-6">
            <label class="flex cursor-pointer items-center justify-between">
              <span class="text-xs font-semibold text-ink-600">فقط کالاهای موجود</span>
              <input
                type="checkbox"
                class="h-4 w-4 accent-brand-600"
                :checked="query.inStock === true"
                @change="updateQuery({ inStock: ($event.target as HTMLInputElement).checked ? 'true' : undefined, page: undefined })"
              />
            </label>
          </div>
        </div>
      </aside>

      <div>
        <div v-if="pending" class="grid grid-cols-2 gap-4 lg:grid-cols-3">
          <div v-for="i in 6" :key="i" class="card overflow-hidden">
            <div class="skeleton aspect-square rounded-none" />
            <div class="space-y-2 p-4">
              <div class="skeleton h-3 w-1/3" />
              <div class="skeleton h-4 w-3/4" />
              <div class="skeleton h-4 w-1/2" />
            </div>
          </div>
        </div>

        <template v-else>
          <div v-if="products.length" class="grid grid-cols-2 gap-4 lg:grid-cols-3">
            <ProductCard v-for="product in products" :key="product.id" :product="product" />
          </div>

          <EmptyState
            v-else
            icon="search"
            title="محصولی پیدا نشد"
            description="فیلترها را تغییر دهید یا عبارت دیگری جستجو کنید."
          >
            <button type="button" class="btn btn-primary" @click="clearFilters">حذف فیلترها</button>
          </EmptyState>

          <div class="mt-8">
            <AppPagination
              :page="data?.page ?? 1"
              :total-pages="data?.totalPages ?? 1"
              @update:page="(value) => updateQuery({ page: value })"
            />
          </div>
        </template>
      </div>
    </div>

    <!-- فیلتر موبایل -->
    <BaseModal :open="filtersOpen" title="فیلترها" @close="filtersOpen = false">
      <div class="space-y-5">
        <div>
          <p class="mb-2 text-xs font-semibold text-ink-500">دسته‌بندی</p>
          <div class="flex flex-wrap gap-2">
            <button
              type="button"
              class="rounded-full border px-3 py-1.5 text-xs transition"
              :class="!query.category ? 'border-brand-600 bg-brand-50 font-bold text-brand-700' : 'border-ink-200 text-ink-600'"
              @click="updateQuery({ category: undefined, page: undefined })"
            >
              همه
            </button>
            <button
              v-for="category in categories ?? []"
              :key="category.id"
              type="button"
              class="rounded-full border px-3 py-1.5 text-xs transition"
              :class="query.category === category.slug ? 'border-brand-600 bg-brand-50 font-bold text-brand-700' : 'border-ink-200 text-ink-600'"
              @click="updateQuery({ category: category.slug, page: undefined })"
            >
              {{ category.name }}
            </button>
          </div>
        </div>

        <div>
          <p class="mb-2 text-xs font-semibold text-ink-500">محدوده قیمت (تومان)</p>
          <div class="flex items-center gap-2">
            <input v-model="minPriceInput" type="number" placeholder="از" class="input" />
            <input v-model="maxPriceInput" type="number" placeholder="تا" class="input" />
          </div>
        </div>

        <label class="flex cursor-pointer items-center justify-between rounded-xl bg-ink-50 p-3">
          <span class="text-sm text-ink-700">فقط کالاهای موجود</span>
          <input
            type="checkbox"
            class="h-4 w-4 accent-brand-600"
            :checked="query.inStock === true"
            @change="updateQuery({ inStock: ($event.target as HTMLInputElement).checked ? 'true' : undefined, page: undefined })"
          />
        </label>
      </div>

      <template #footer>
        <button type="button" class="btn btn-outline" @click="clearFilters">حذف همه</button>
        <button type="button" class="btn btn-primary" @click="applyPrice">اعمال فیلتر</button>
      </template>
    </BaseModal>
  </div>
</template>
