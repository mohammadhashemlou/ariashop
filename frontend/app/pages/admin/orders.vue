<script setup lang="ts">
import type { Order, OrderStatus, Paged } from '~/types'

definePageMeta({ layout: 'admin', middleware: 'admin' })

const api = useApi()
const toast = useToast()
const { price, dateTime, number } = useFormat()

const statuses: { value: OrderStatus; label: string }[] = [
  { value: 'Pending', label: 'در انتظار پرداخت' },
  { value: 'Paid', label: 'پرداخت شده' },
  { value: 'Shipped', label: 'ارسال شده' },
  { value: 'Delivered', label: 'تحویل شده' },
  { value: 'Canceled', label: 'لغو شده' }
]

const searchInput = ref('')
const search = ref('')
const status = ref('')
const page = ref(1)
const updatingId = ref<number | null>(null)

let timer: ReturnType<typeof setTimeout> | null = null
watch(searchInput, (value) => {
  if (timer) clearTimeout(timer)
  timer = setTimeout(() => {
    search.value = value.trim()
    page.value = 1
  }, 350)
})

const { data, pending, refresh } = await useAsyncData(
  'admin-orders',
  () => api<Paged<Order>>('/api/admin/orders', {
    query: { page: page.value, pageSize: 10, status: status.value || undefined, search: search.value || undefined }
  }),
  { watch: [page, search, status] }
)

const orders = computed(() => data.value?.items ?? [])

const detail = ref<Order | null>(null)

const changeStatus = async (order: Order, value: OrderStatus) => {
  updatingId.value = order.id

  try {
    const updated = await api<Order>(`/api/admin/orders/${order.id}/status`, {
      method: 'PUT',
      body: { status: value }
    })
    order.status = updated.status
    toast.success('وضعیت سفارش به‌روزرسانی شد')
    await refresh()
  } catch (error) {
    toast.error(getErrorMessage(error))
  } finally {
    updatingId.value = null
  }
}

useHead({ title: 'سفارش‌ها | پنل مدیریت' })
</script>

<template>
  <div>
    <div class="mb-6 flex flex-wrap items-end justify-between gap-3">
      <div>
        <h1 class="text-xl font-black text-content">سفارش‌ها</h1>
        <p class="mt-1 text-xs text-dim">{{ number(data?.totalCount ?? 0) }} سفارش ثبت شده است</p>
      </div>

      <button type="button" class="btn btn-outline btn-sm" :disabled="pending" @click="refresh()">
        <AppIcon name="refresh" :size="15" :class="pending ? 'animate-spin' : ''" />
        به‌روزرسانی
      </button>
    </div>

    <div class="card mb-4 flex flex-wrap items-center gap-2 p-3">
      <div class="relative min-w-56 flex-1">
        <span class="pointer-events-none absolute inset-y-0 start-3 flex items-center text-subtle">
          <AppIcon name="search" :size="16" />
        </span>
        <input v-model="searchInput" class="input h-10 ps-9 text-xs" placeholder="شماره سفارش، نام یا تلفن..." />
      </div>

      <select v-model="status" class="input h-10 w-auto text-xs">
        <option value="">همه وضعیت‌ها</option>
        <option v-for="item in statuses" :key="item.value" :value="item.value">{{ item.label }}</option>
      </select>
    </div>

    <div class="card overflow-hidden">
      <div v-if="pending" class="space-y-3 p-5">
        <div v-for="i in 5" :key="i" class="skeleton h-12 w-full" />
      </div>

      <div v-else-if="orders.length" class="overflow-x-auto">
        <table class="admin-table">
          <thead>
            <tr>
              <th>شماره سفارش</th>
              <th>مشتری</th>
              <th>تاریخ</th>
              <th>اقلام</th>
              <th>مبلغ</th>
              <th>وضعیت</th>
              <th class="text-end">جزئیات</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="order in orders" :key="order.id">
              <td class="whitespace-nowrap font-bold text-content">{{ order.orderNumber }}</td>
              <td>
                <p class="text-xs font-semibold text-content">{{ order.customerName ?? order.shippingFullName }}</p>
                <p class="text-[10px] text-subtle">{{ order.shippingPhone }}</p>
              </td>
              <td class="whitespace-nowrap text-[11px] text-dim">{{ dateTime(order.createdAt) }}</td>
              <td class="text-xs">{{ number(order.itemCount) }}</td>
              <td class="whitespace-nowrap text-xs font-semibold">{{ price(order.totalAmount) }}</td>
              <td>
                <select
                  class="rounded-lg border border-line bg-surface px-2 py-1.5 text-[11px] font-semibold text-soft"
                  :value="order.status"
                  :disabled="updatingId === order.id"
                  @change="changeStatus(order, ($event.target as HTMLSelectElement).value as OrderStatus)"
                >
                  <option v-for="item in statuses" :key="item.value" :value="item.value">{{ item.label }}</option>
                </select>
              </td>
              <td class="text-end">
                <button
                  type="button"
                  class="rounded-lg p-2 text-dim transition hover:bg-brand-500/10 hover:text-brand-700"
                  aria-label="جزئیات"
                  @click="detail = order"
                >
                  <AppIcon name="eye" :size="16" />
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div v-else class="p-6">
        <EmptyState icon="truck" title="سفارشی یافت نشد" description="با تغییر فیلترها دوباره تلاش کنید." />
      </div>

      <div class="border-t border-line-soft p-4">
        <AppPagination :page="data?.page ?? 1" :total-pages="data?.totalPages ?? 1" @update:page="(value) => (page = value)" />
      </div>
    </div>

    <BaseModal :open="Boolean(detail)" :title="`سفارش ${detail?.orderNumber ?? ''}`" size="lg" @close="detail = null">
      <div v-if="detail" class="space-y-5">
        <div class="flex flex-wrap items-center gap-3">
          <StatusBadge :status="detail.status" />
          <span class="text-xs text-dim">{{ dateTime(detail.createdAt) }}</span>
          <span class="ms-auto text-sm font-black text-content">{{ price(detail.totalAmount) }}</span>
        </div>

        <div class="rounded-xl bg-muted p-4">
          <p class="text-xs font-bold text-content">اطلاعات ارسال</p>
          <div class="mt-2 space-y-1 text-[11px] leading-5 text-dim">
            <p>{{ detail.shippingFullName }} — {{ detail.shippingPhone }}</p>
            <p>{{ detail.shippingCity }}، {{ detail.shippingAddress }}</p>
            <p v-if="detail.shippingPostalCode">کد پستی: {{ detail.shippingPostalCode }}</p>
            <p v-if="detail.note">یادداشت: {{ detail.note }}</p>
          </div>
        </div>

        <ul class="divide-y divide-line-soft">
          <li v-for="item in detail.items" :key="item.id" class="flex items-center gap-3 py-2.5">
            <div class="h-10 w-10 shrink-0 overflow-hidden rounded-lg">
              <ProductImage :image-url="item.imageUrl" :name="item.productName" />
            </div>
            <p class="min-w-0 flex-1 line-clamp-1 text-xs font-semibold text-content">{{ item.productName }}</p>
            <span class="text-[11px] text-dim">{{ number(item.quantity) }} × {{ price(item.unitPrice) }}</span>
          </li>
        </ul>
      </div>
    </BaseModal>
  </div>
</template>
