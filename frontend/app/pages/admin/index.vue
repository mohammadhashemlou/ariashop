<script setup lang="ts">
import type { DashboardStats } from '~/types'

definePageMeta({ layout: 'admin', middleware: 'admin' })

const api = useApi()
const { price, number, dateTime, compactPrice } = useFormat()

const { data: stats, pending } = await useAsyncData('admin-stats', () => api<DashboardStats>('/api/admin/stats'))

const sales = computed(() => stats.value?.salesLast7Days ?? [])
const maxAmount = computed(() => Math.max(...sales.value.map(point => point.amount), 1))
const weekTotal = computed(() => sales.value.reduce((sum, point) => sum + point.amount, 0))

const weekday = (iso: string) => new Date(iso).toLocaleDateString('fa-IR', { weekday: 'short' })

const barHeight = (amount: number) => Math.max(4, Math.round((amount / maxAmount.value) * 120))

useHead({ title: 'داشبورد مدیریت | آریاشاپ' })
</script>

<template>
  <div>
    <div class="mb-6 flex flex-wrap items-end justify-between gap-3">
      <div>
        <h1 class="text-xl font-black text-ink-900">داشبورد</h1>
        <p class="mt-1 text-xs text-ink-500">نمای کلی فروش، سفارش‌ها و موجودی انبار</p>
      </div>

      <NuxtLink to="/admin/products/new" class="btn btn-primary btn-sm">
        <AppIcon name="plus" :size="15" />
        محصول جدید
      </NuxtLink>
    </div>

    <div v-if="pending" class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
      <div v-for="i in 4" :key="i" class="card h-28 p-5"><div class="skeleton h-full w-full" /></div>
    </div>

    <template v-else-if="stats">
      <div class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <StatCard label="درآمد کل" :value="price(stats.totalRevenue)" icon="wallet" tone="brand" hint="سفارش‌های پرداخت‌شده" />
        <StatCard
          label="سفارش‌ها"
          :value="`${number(stats.totalOrders)} سفارش`"
          icon="package"
          tone="emerald"
          :hint="`${number(stats.pendingOrders)} سفارش در انتظار`"
        />
        <StatCard label="محصولات" :value="`${number(stats.totalProducts)} کالا`" icon="grid" tone="amber" :hint="`${number(stats.lowStockProducts)} کالا کم‌موجود`" />
        <StatCard label="مشتریان" :value="`${number(stats.totalCustomers)} نفر`" icon="users" tone="rose" :hint="`${number(stats.outOfStockProducts)} کالا ناموجود`" />
      </div>

      <div class="mt-4 grid gap-4 xl:grid-cols-[1.5fr_1fr]">
        <div class="card p-5">
          <div class="flex items-start justify-between">
            <div>
              <h2 class="text-sm font-bold text-ink-900">فروش ۷ روز گذشته</h2>
              <p class="mt-1 text-[11px] text-ink-400">مجموع: {{ price(weekTotal) }}</p>
            </div>
            <span class="badge bg-brand-50 text-brand-700">هفتگی</span>
          </div>

          <div class="mt-6 flex h-52 items-end gap-2 sm:gap-3">
            <div v-for="point in sales" :key="point.date" class="group flex h-full flex-1 flex-col items-center justify-end gap-2">
              <span class="text-[10px] font-semibold text-ink-500">{{ compactPrice(point.amount) }}</span>
              <div
                class="w-full rounded-t-lg bg-linear-to-t from-brand-200 to-brand-600 transition-all duration-500 group-hover:from-brand-300 group-hover:to-brand-700"
                :style="{ height: `${barHeight(point.amount)}px` }"
                :title="`${weekday(point.date)}: ${price(point.amount)}`"
              />
              <span class="text-[10px] text-ink-500">{{ weekday(point.date) }}</span>
            </div>
          </div>
        </div>

        <div class="card p-5">
          <h2 class="text-sm font-bold text-ink-900">پرفروش‌ترین محصولات</h2>

          <ul v-if="stats.topProducts.length" class="mt-4 space-y-3">
            <li v-for="(item, index) in stats.topProducts" :key="item.name" class="flex items-center gap-3">
              <span class="flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-ink-100 text-[11px] font-bold text-ink-600">
                {{ number(index + 1) }}
              </span>
              <div class="min-w-0 flex-1">
                <p class="line-clamp-1 text-xs font-semibold text-ink-800">{{ item.name }}</p>
                <div class="mt-1 h-1.5 w-full overflow-hidden rounded-full bg-ink-100">
                  <div
                    class="h-full rounded-full bg-brand-500"
                    :style="{ width: `${Math.round((item.quantity / stats.topProducts[0].quantity) * 100)}%` }"
                  />
                </div>
              </div>
              <span class="text-[11px] font-bold text-ink-600">{{ number(item.quantity) }} عدد</span>
            </li>
          </ul>

          <p v-else class="mt-6 text-xs text-ink-400">هنوز فروشی ثبت نشده است.</p>
        </div>
      </div>

      <div class="card mt-4 overflow-hidden">
        <div class="flex items-center justify-between border-b border-ink-100 p-5">
          <h2 class="text-sm font-bold text-ink-900">آخرین سفارش‌ها</h2>
          <NuxtLink to="/admin/orders" class="text-xs font-semibold text-brand-600 hover:underline">همه سفارش‌ها</NuxtLink>
        </div>

        <div class="overflow-x-auto">
          <table class="admin-table">
            <thead>
              <tr>
                <th>شماره سفارش</th>
                <th>مشتری</th>
                <th>تاریخ</th>
                <th>مبلغ</th>
                <th>وضعیت</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="order in stats.recentOrders" :key="order.id">
                <td class="font-bold text-ink-900">{{ order.orderNumber }}</td>
                <td>{{ order.customerName ?? order.shippingFullName }}</td>
                <td class="text-xs text-ink-500">{{ dateTime(order.createdAt) }}</td>
                <td class="font-semibold">{{ price(order.totalAmount) }}</td>
                <td><StatusBadge :status="order.status" /></td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </template>
  </div>
</template>
