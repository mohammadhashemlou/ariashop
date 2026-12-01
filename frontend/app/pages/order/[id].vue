<script setup lang="ts">
import type { Order } from '~/types'

definePageMeta({ middleware: 'auth' })

const route = useRoute()
const api = useApi()
const { price, dateTime } = useFormat()

const { data: order, error } = await useAsyncData(`order-${route.params.id}`, () =>
  api<Order>(`/api/orders/${route.params.id}`)
)

useHead({ title: computed(() => (order.value ? `سفارش ${order.value.orderNumber} | آریاشاپ` : 'سفارش | آریاشاپ')) })
</script>

<template>
  <div class="container-page py-8">
    <template v-if="error || !order">
      <EmptyState icon="alert" title="سفارش پیدا نشد" description="این سفارش وجود ندارد یا به حساب شما تعلق ندارد.">
        <NuxtLink to="/account/orders" class="btn btn-primary">سفارش‌های من</NuxtLink>
      </EmptyState>
    </template>

    <template v-else>
      <div class="card overflow-hidden">
        <div class="flex flex-wrap items-center gap-4 border-b border-line-soft bg-emerald-500/10 p-6">
          <span class="flex h-14 w-14 items-center justify-center rounded-2xl bg-emerald-600 text-white">
            <AppIcon name="check" :size="26" :stroke-width="2.2" />
          </span>
          <div class="flex-1">
            <h1 class="text-lg font-black text-content">سفارش شما ثبت شد</h1>
            <p class="mt-1 text-xs text-dim">
              شماره سفارش: <span class="font-bold text-content">{{ order.orderNumber }}</span> ·
              {{ dateTime(order.createdAt) }}
            </p>
          </div>
          <StatusBadge :status="order.status" />
        </div>

        <div class="grid gap-6 p-6 md:grid-cols-[1fr_320px]">
          <div>
            <h2 class="text-sm font-bold text-content">اقلام سفارش</h2>
            <ul class="mt-4 divide-y divide-line-soft">
              <li v-for="item in order.items" :key="item.id" class="flex items-center gap-3 py-3">
                <div class="h-14 w-14 shrink-0 overflow-hidden rounded-xl">
                  <ProductImage :image-url="item.imageUrl" :name="item.productName" />
                </div>
                <div class="min-w-0 flex-1">
                  <NuxtLink
                    v-if="item.productSlug"
                    :to="`/products/${item.productSlug}`"
                    class="line-clamp-1 text-sm font-semibold text-content hover:text-brand-700"
                  >
                    {{ item.productName }}
                  </NuxtLink>
                  <p v-else class="line-clamp-1 text-sm font-semibold text-content">{{ item.productName }}</p>
                  <p class="mt-1 text-[11px] text-subtle">
                    {{ item.quantity.toLocaleString('fa-IR') }} × {{ price(item.unitPrice) }}
                  </p>
                </div>
                <span class="text-xs font-bold text-content">{{ price(item.lineTotal) }}</span>
              </li>
            </ul>

            <div class="mt-6 rounded-2xl bg-muted p-4">
              <h3 class="text-xs font-bold text-content">اطلاعات ارسال</h3>
              <div class="mt-3 space-y-1.5 text-xs leading-6 text-dim">
                <p class="flex items-center gap-2"><AppIcon name="user" :size="14" /> {{ order.shippingFullName }}</p>
                <p class="flex items-center gap-2"><AppIcon name="phone" :size="14" /> {{ order.shippingPhone }}</p>
                <p class="flex items-start gap-2">
                  <AppIcon name="map-pin" :size="14" class="mt-1" />
                  {{ order.shippingCity }}، {{ order.shippingAddress }}
                </p>
                <p v-if="order.shippingPostalCode" class="flex items-center gap-2">
                  <AppIcon name="mail" :size="14" /> کد پستی: {{ order.shippingPostalCode }}
                </p>
                <p v-if="order.note" class="flex items-start gap-2">
                  <AppIcon name="info" :size="14" class="mt-1" /> {{ order.note }}
                </p>
              </div>
            </div>
          </div>

          <div class="rounded-2xl border border-line p-5">
            <h2 class="text-sm font-bold text-content">صورت‌حساب</h2>
            <dl class="mt-4 space-y-2.5 text-sm">
              <div class="flex items-center justify-between">
                <dt class="text-dim">مبلغ کالاها</dt>
                <dd class="font-semibold text-content">{{ price(order.totalAmount + order.discountAmount) }}</dd>
              </div>
              <div v-if="order.discountAmount > 0" class="flex items-center justify-between">
                <dt class="text-dim">تخفیف</dt>
                <dd class="font-semibold text-emerald-600">{{ price(order.discountAmount) }}</dd>
              </div>
              <div class="flex items-center justify-between">
                <dt class="text-dim">ارسال</dt>
                <dd class="font-semibold text-emerald-600">رایگان</dd>
              </div>
              <div class="flex items-center justify-between border-t border-line-soft pt-3">
                <dt class="font-bold text-content">مبلغ نهایی</dt>
                <dd class="text-base font-black text-content">{{ price(order.totalAmount) }}</dd>
              </div>
            </dl>

            <div class="mt-5 space-y-2">
              <NuxtLink to="/account/orders" class="btn btn-outline w-full">سفارش‌های من</NuxtLink>
              <NuxtLink to="/products" class="btn btn-primary w-full">ادامه خرید</NuxtLink>
            </div>
          </div>
        </div>
      </div>
    </template>
  </div>
</template>
