<script setup lang="ts">
import type { Order, Paged } from '~/types'

definePageMeta({ middleware: 'auth' })

const api = useApi()
const auth = useAuth()
const { price, date } = useFormat()

const page = ref(1)

const { data, pending, refresh } = await useAsyncData(
  'my-orders',
  () => api<Paged<Order>>('/api/orders', { query: { page: page.value, pageSize: 8 } }),
  { watch: [page] }
)

const orders = computed(() => data.value?.items ?? [])

useHead({ title: 'سفارش‌های من | آریاشاپ' })
</script>

<template>
  <div class="container-page py-8">
    <div class="flex flex-wrap items-end justify-between gap-3">
      <div>
        <h1 class="text-2xl font-black text-ink-900">سفارش‌های من</h1>
        <p class="mt-1 text-sm text-ink-500">
          {{ auth.user.value?.fullName }} — پیگیری وضعیت سفارش‌ها و مشاهده‌ی جزئیات
        </p>
      </div>

      <button type="button" class="btn btn-outline btn-sm" :disabled="pending" @click="refresh()">
        <AppIcon name="refresh" :size="15" :class="pending ? 'animate-spin' : ''" />
        به‌روزرسانی
      </button>
    </div>

    <div v-if="pending" class="mt-8 space-y-3">
      <div v-for="i in 3" :key="i" class="card h-24 p-5"><div class="skeleton h-full w-full" /></div>
    </div>

    <template v-else>
      <div v-if="orders.length" class="mt-8 space-y-3">
        <NuxtLink
          v-for="order in orders"
          :key="order.id"
          :to="`/order/${order.id}`"
          class="card block p-5 transition hover:border-brand-200 hover:shadow-card"
        >
          <div class="flex flex-wrap items-center justify-between gap-4">
            <div class="flex items-center gap-4">
              <span class="flex h-11 w-11 items-center justify-center rounded-xl bg-ink-100 text-ink-500">
                <AppIcon name="package" :size="20" />
              </span>
              <div>
                <p class="text-sm font-bold text-ink-900">سفارش {{ order.orderNumber }}</p>
                <p class="mt-1 text-[11px] text-ink-400">
                  {{ date(order.createdAt) }} · {{ order.itemCount.toLocaleString('fa-IR') }} قلم کالا
                </p>
              </div>
            </div>

            <div class="flex items-center gap-4">
              <StatusBadge :status="order.status" />
              <span class="text-sm font-black text-ink-900">{{ price(order.totalAmount) }}</span>
              <AppIcon name="chevron-left" :size="16" class="text-ink-300" />
            </div>
          </div>
        </NuxtLink>

        <div class="pt-2">
          <AppPagination :page="data?.page ?? 1" :total-pages="data?.totalPages ?? 1" @update:page="(value) => (page = value)" />
        </div>
      </div>

      <div v-else class="mt-8">
        <EmptyState icon="package" title="هنوز سفارشی ثبت نکرده‌اید" description="پس از ثبت سفارش، وضعیت آن در این صفحه نمایش داده می‌شود.">
          <NuxtLink to="/products" class="btn btn-primary">شروع خرید</NuxtLink>
        </EmptyState>
      </div>
    </template>
  </div>
</template>
