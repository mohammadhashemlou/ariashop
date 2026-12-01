<script setup lang="ts">
import type { Category, Paged, Product } from '~/types'

definePageMeta({ layout: 'admin', middleware: 'admin' })

const api = useApi()
const toast = useToast()
const config = useRuntimeConfig()
const { price, number } = useFormat()

const searchInput = ref('')
const search = ref('')
const status = ref('')
const categoryId = ref<number | null>(null)
const page = ref(1)

let timer: ReturnType<typeof setTimeout> | null = null
watch(searchInput, (value) => {
  if (timer) clearTimeout(timer)
  timer = setTimeout(() => {
    search.value = value.trim()
    page.value = 1
  }, 350)
})

const { data, pending, refresh } = await useAsyncData(
  'admin-products',
  () => api<Paged<Product>>('/api/admin/products', {
    query: {
      page: page.value,
      pageSize: 10,
      search: search.value || undefined,
      status: status.value || undefined,
      categoryId: categoryId.value || undefined
    }
  }),
  { watch: [page, search, status, categoryId] }
)

const { data: categories } = await useFetch<Category[]>('/api/admin/categories', {
  baseURL: config.public.apiBase,
  key: 'admin-categories',
  default: () => []
})

const products = computed(() => data.value?.items ?? [])

const deleteTarget = ref<Product | null>(null)
const deleting = ref(false)

const confirmDelete = async () => {
  if (!deleteTarget.value) return
  deleting.value = true

  try {
    await api(`/api/admin/products/${deleteTarget.value.id}`, { method: 'DELETE' })
    toast.success('محصول حذف شد')
    deleteTarget.value = null
    await refresh()
  } catch (error) {
    toast.error(getErrorMessage(error))
  } finally {
    deleting.value = false
  }
}

useHead({ title: 'مدیریت محصولات | آریاشاپ' })
</script>

<template>
  <div>
    <div class="mb-6 flex flex-wrap items-end justify-between gap-3">
      <div>
        <h1 class="text-xl font-black text-ink-900">محصولات</h1>
        <p class="mt-1 text-xs text-ink-500">{{ number(data?.totalCount ?? 0) }} محصول ثبت شده است</p>
      </div>

      <NuxtLink to="/admin/products/new" class="btn btn-primary btn-sm">
        <AppIcon name="plus" :size="15" />
        محصول جدید
      </NuxtLink>
    </div>

    <div class="card mb-4 flex flex-wrap items-center gap-2 p-3">
      <div class="relative min-w-56 flex-1">
        <span class="pointer-events-none absolute inset-y-0 start-3 flex items-center text-ink-400">
          <AppIcon name="search" :size="16" />
        </span>
        <input v-model="searchInput" class="input h-10 ps-9 text-xs" placeholder="جستجوی نام محصول..." />
      </div>

      <select v-model.number="categoryId" class="input h-10 w-auto text-xs">
        <option :value="null">همه دسته‌ها</option>
        <option v-for="category in categories ?? []" :key="category.id" :value="category.id">{{ category.name }}</option>
      </select>

      <select v-model="status" class="input h-10 w-auto text-xs">
        <option value="">همه وضعیت‌ها</option>
        <option value="active">فعال</option>
        <option value="inactive">غیرفعال</option>
        <option value="out-of-stock">ناموجود</option>
      </select>

      <button type="button" class="btn btn-outline btn-sm h-10" :disabled="pending" @click="refresh()">
        <AppIcon name="refresh" :size="15" :class="pending ? 'animate-spin' : ''" />
      </button>
    </div>

    <div class="card overflow-hidden">
      <div v-if="pending" class="space-y-3 p-5">
        <div v-for="i in 5" :key="i" class="skeleton h-12 w-full" />
      </div>

      <div v-else-if="products.length" class="overflow-x-auto">
        <table class="admin-table">
          <thead>
            <tr>
              <th>محصول</th>
              <th>دسته‌بندی</th>
              <th>قیمت</th>
              <th>موجودی</th>
              <th>وضعیت</th>
              <th class="text-end">عملیات</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="product in products" :key="product.id">
              <td>
                <div class="flex items-center gap-3">
                  <div class="h-11 w-11 shrink-0 overflow-hidden rounded-xl">
                    <ProductImage :image-url="product.imageUrl" :name="product.name" :category-slug="product.categorySlug" />
                  </div>
                  <div class="min-w-0">
                    <p class="line-clamp-1 text-xs font-bold text-ink-900">{{ product.name }}</p>
                    <p class="text-[10px] text-ink-400">{{ product.slug }}</p>
                  </div>
                </div>
              </td>
              <td class="text-xs">{{ product.categoryName }}</td>
              <td class="whitespace-nowrap text-xs font-semibold">{{ price(product.finalPrice) }}</td>
              <td class="text-xs">
                <span :class="product.stock === 0 ? 'font-bold text-rose-600' : product.stock <= 5 ? 'font-bold text-amber-600' : ''">
                  {{ number(product.stock) }}
                </span>
              </td>
              <td>
                <span
                  class="badge"
                  :class="product.isActive ? 'bg-emerald-50 text-emerald-700' : 'bg-ink-100 text-ink-500'"
                >
                  {{ product.isActive ? 'فعال' : 'غیرفعال' }}
                </span>
              </td>
              <td>
                <div class="flex items-center justify-end gap-1">
                  <NuxtLink
                    :to="`/admin/products/${product.id}/edit`"
                    class="rounded-lg p-2 text-ink-500 transition hover:bg-brand-50 hover:text-brand-700"
                    aria-label="ویرایش"
                  >
                    <AppIcon name="edit" :size="16" />
                  </NuxtLink>
                  <button
                    type="button"
                    class="rounded-lg p-2 text-ink-500 transition hover:bg-rose-50 hover:text-rose-600"
                    aria-label="حذف"
                    @click="deleteTarget = product"
                  >
                    <AppIcon name="trash" :size="16" />
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div v-else class="p-6">
        <EmptyState icon="package" title="محصولی یافت نشد" description="فیلترها را تغییر دهید یا محصول جدیدی اضافه کنید.">
          <NuxtLink to="/admin/products/new" class="btn btn-primary">افزودن محصول</NuxtLink>
        </EmptyState>
      </div>

      <div class="border-t border-ink-100 p-4">
        <AppPagination :page="data?.page ?? 1" :total-pages="data?.totalPages ?? 1" @update:page="(value) => (page = value)" />
      </div>
    </div>

    <BaseModal :open="Boolean(deleteTarget)" title="حذف محصول" size="sm" @close="deleteTarget = null">
      <p class="text-sm leading-6 text-ink-600">
        آیا از حذف «{{ deleteTarget?.name }}» مطمئن هستید؟ این عمل قابل بازگشت نیست.
      </p>

      <template #footer>
        <button type="button" class="btn btn-outline" @click="deleteTarget = null">انصراف</button>
        <button type="button" class="btn btn-danger" :disabled="deleting" @click="confirmDelete">
          <AppIcon v-if="deleting" name="refresh" :size="15" class="animate-spin" />
          حذف محصول
        </button>
      </template>
    </BaseModal>
  </div>
</template>
