<script setup lang="ts">
const cart = useCartStore()
const toast = useToast()
const { price } = useFormat()

const updatingId = ref<number | null>(null)

const changeQuantity = async (line: Parameters<typeof cart.setQuantity>[0], quantity: number) => {
  updatingId.value = line.productId
  try {
    await cart.setQuantity(line, quantity)
  } catch (error) {
    toast.error(getErrorMessage(error))
  } finally {
    updatingId.value = null
  }
}

const removeLine = async (line: Parameters<typeof cart.remove>[0]) => {
  try {
    await cart.remove(line)
    toast.info('محصول از سبد خرید حذف شد')
  } catch (error) {
    toast.error(getErrorMessage(error))
  }
}

useHead({ title: 'سبد خرید | آریاشاپ' })
</script>

<template>
  <div class="container-page py-8">
    <h1 class="text-2xl font-black text-content">سبد خرید</h1>
    <p class="mt-1 text-sm text-dim">محصولات انتخابی خود را بررسی و سپس ثبت سفارش کنید.</p>

    <ClientOnly>
      <div v-if="!cart.ready" class="mt-8 grid gap-4 lg:grid-cols-[1fr_340px]">
        <div class="space-y-3">
          <div v-for="i in 2" :key="i" class="card flex gap-4 p-4">
            <div class="skeleton h-24 w-24" />
            <div class="flex-1 space-y-3 py-2">
              <div class="skeleton h-4 w-1/2" />
              <div class="skeleton h-3 w-1/3" />
            </div>
          </div>
        </div>
        <div class="card h-64 p-5"><div class="skeleton h-full w-full" /></div>
      </div>

      <template v-else>
        <div v-if="cart.isEmpty" class="mt-8">
          <EmptyState
            icon="cart"
            title="سبد خرید شما خالی است"
            description="هنوز محصولی به سبد اضافه نکرده‌اید. از فروشگاه شروع کنید."
          >
            <NuxtLink to="/products" class="btn btn-primary">
              رفتن به فروشگاه
              <AppIcon name="arrow-left" :size="17" />
            </NuxtLink>
          </EmptyState>
        </div>

        <div v-else class="mt-8 grid items-start gap-6 lg:grid-cols-[1fr_340px]">
          <div class="space-y-3">
            <div v-for="line in cart.items" :key="line.productId" class="card flex gap-4 p-4">
              <NuxtLink :to="`/products/${line.slug}`" class="h-24 w-24 shrink-0 overflow-hidden rounded-xl">
                <ProductImage :image-url="line.imageUrl" :name="line.name" />
              </NuxtLink>

              <div class="flex min-w-0 flex-1 flex-col">
                <div class="flex items-start justify-between gap-3">
                  <NuxtLink
                    :to="`/products/${line.slug}`"
                    class="line-clamp-2 text-sm font-bold leading-6 text-content transition hover:text-brand-700"
                  >
                    {{ line.name }}
                  </NuxtLink>

                  <button
                    type="button"
                    class="shrink-0 rounded-lg p-1.5 text-subtle transition hover:bg-rose-500/10 hover:text-rose-600"
                    aria-label="حذف از سبد"
                    @click="removeLine(line)"
                  >
                    <AppIcon name="trash" :size="17" />
                  </button>
                </div>

                <div class="mt-2 flex items-center gap-2">
                  <span class="text-sm font-bold text-content">{{ price(line.unitPrice) }}</span>
                  <span v-if="line.originalPrice > line.unitPrice" class="text-xs text-subtle line-through">
                    {{ price(line.originalPrice) }}
                  </span>
                </div>

                <div class="mt-auto flex items-center justify-between gap-3 pt-3">
                  <QtyStepper
                    :model-value="line.quantity"
                    :max="line.stock || 99"
                    :disabled="updatingId === line.productId"
                    @update:model-value="(value) => changeQuantity(line, value)"
                  />
                  <span class="text-xs font-semibold text-dim">
                    جمع: {{ price(line.unitPrice * line.quantity) }}
                  </span>
                </div>
              </div>
            </div>

            <div class="flex items-center justify-between rounded-2xl bg-muted/70 px-4 py-3">
              <NuxtLink to="/products" class="inline-flex items-center gap-1.5 text-xs font-semibold text-dim hover:text-brand-700">
                <AppIcon name="arrow-right" :size="15" />
                ادامه خرید
              </NuxtLink>
              <button type="button" class="text-xs font-semibold text-rose-600 hover:underline" @click="cart.clear()">
                خالی کردن سبد
              </button>
            </div>
          </div>

          <div class="card sticky top-32 p-5">
            <h2 class="text-sm font-bold text-content">خلاصه سفارش</h2>

            <dl class="mt-4 space-y-3 text-sm">
              <div class="flex items-center justify-between">
                <dt class="text-dim">تعداد اقلام</dt>
                <dd class="font-semibold text-content">{{ cart.count.toLocaleString('fa-IR') }} عدد</dd>
              </div>
              <div class="flex items-center justify-between">
                <dt class="text-dim">مبلغ کالاها</dt>
                <dd class="font-semibold text-content">{{ price(cart.originalTotal) }}</dd>
              </div>
              <div v-if="cart.discount > 0" class="flex items-center justify-between">
                <dt class="text-dim">تخفیف</dt>
                <dd class="font-semibold text-emerald-600">{{ price(cart.discount) }}</dd>
              </div>
              <div class="flex items-center justify-between">
                <dt class="text-dim">هزینه ارسال</dt>
                <dd class="font-semibold text-emerald-600">رایگان</dd>
              </div>
              <div class="flex items-center justify-between border-t border-line-soft pt-3">
                <dt class="text-sm font-bold text-content">مبلغ قابل پرداخت</dt>
                <dd class="text-base font-black text-content">{{ price(cart.subtotal) }}</dd>
              </div>
            </dl>

            <NuxtLink to="/checkout" class="btn btn-primary mt-5 w-full py-3">
              ثبت سفارش
              <AppIcon name="arrow-left" :size="17" />
            </NuxtLink>

            <p class="mt-3 flex items-center justify-center gap-1.5 text-[11px] text-subtle">
              <AppIcon name="lock" :size="13" />
              پرداخت امن و اطلاعات محرمانه
            </p>
          </div>
        </div>
      </template>
    </ClientOnly>
  </div>
</template>
