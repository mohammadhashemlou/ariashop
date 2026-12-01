<script setup lang="ts">
import type { Product } from '~/types'

const route = useRoute()
const config = useRuntimeConfig()
const cart = useCartStore()
const toast = useToast()
const { price, number } = useFormat()

const quantity = ref(1)
const adding = ref(false)

const { data: product, error } = await useFetch<Product>(() => `/api/products/${route.params.slug}`, {
  baseURL: config.public.apiBase,
  key: 'product-detail'
})

const outOfStock = computed(() => (product.value?.stock ?? 0) <= 0)
const maxQty = computed(() => Math.max(product.value?.stock ?? 1, 1))

const addToCart = async () => {
  if (!product.value || outOfStock.value) return
  adding.value = true
  try {
    await cart.add(product.value, quantity.value)
    toast.success(`${number(quantity.value)} عدد به سبد خرید اضافه شد`)
  } catch (err) {
    toast.error(getErrorMessage(err))
  } finally {
    adding.value = false
  }
}

useHead({
  title: computed(() => (product.value ? `${product.value.name} | آریاشاپ` : 'محصول | آریاشاپ')),
  meta: [
    {
      name: 'description',
      content: computed(() => product.value?.shortDescription ?? 'مشاهده جزئیات محصول در آریاشاپ')
    }
  ]
})
</script>

<template>
  <div class="container-page py-8">
    <template v-if="error || !product">
      <EmptyState icon="alert" title="محصول پیدا نشد" description="این محصول حذف شده یا آدرس آن تغییر کرده است.">
        <NuxtLink to="/products" class="btn btn-primary">بازگشت به فروشگاه</NuxtLink>
      </EmptyState>
    </template>

    <template v-else>
      <nav class="mb-5 flex flex-wrap items-center gap-2 text-xs text-ink-400">
        <NuxtLink to="/" class="transition hover:text-brand-700">خانه</NuxtLink>
        <AppIcon name="chevron-left" :size="13" />
        <NuxtLink to="/products" class="transition hover:text-brand-700">فروشگاه</NuxtLink>
        <AppIcon name="chevron-left" :size="13" />
        <NuxtLink :to="`/products?category=${product.categorySlug}`" class="transition hover:text-brand-700">
          {{ product.categoryName }}
        </NuxtLink>
        <AppIcon name="chevron-left" :size="13" />
        <span class="text-ink-700">{{ product.name }}</span>
      </nav>

      <div class="grid gap-8 lg:grid-cols-2">
        <div class="card overflow-hidden">
          <div class="aspect-square">
            <ProductImage :image-url="product.imageUrl" :name="product.name" :category-slug="product.categorySlug" />
          </div>
        </div>

        <div>
          <div class="flex flex-wrap items-center gap-2">
            <span class="badge bg-brand-50 text-brand-700">{{ product.categoryName }}</span>
            <span v-if="product.discountPercent > 0" class="badge bg-rose-50 text-rose-600">
              {{ product.discountPercent.toLocaleString('fa-IR') }}٪ تخفیف
            </span>
            <span v-if="outOfStock" class="badge bg-ink-100 text-ink-500">ناموجود</span>
          </div>

          <h1 class="mt-3 text-2xl font-black leading-9 text-ink-900 md:text-3xl md:leading-[1.4]">
            {{ product.name }}
          </h1>

          <p v-if="product.shortDescription" class="mt-3 text-sm leading-6 text-ink-500">
            {{ product.shortDescription }}
          </p>

          <div class="mt-6 rounded-2xl border border-ink-200 bg-white p-5">
            <div class="flex flex-wrap items-end justify-between gap-4">
              <PriceTag :price="product.price" :discount-price="product.discountPrice" size="lg" />
              <span class="text-xs text-ink-500">
                <span v-if="outOfStock" class="font-bold text-rose-600">این کالا موجود نیست</span>
                <span v-else>موجودی انبار: {{ number(product.stock) }} عدد</span>
              </span>
            </div>

            <div class="mt-5 flex flex-wrap items-center gap-3">
              <QtyStepper v-model="quantity" :max="maxQty" :disabled="outOfStock" />

              <button
                type="button"
                class="btn btn-primary flex-1 py-3"
                :disabled="outOfStock || adding"
                @click="addToCart"
              >
                <AppIcon :name="adding ? 'refresh' : 'cart'" :size="18" :class="adding ? 'animate-spin' : ''" />
                {{ outOfStock ? 'ناموجود' : 'افزودن به سبد خرید' }}
              </button>

              <NuxtLink to="/cart" class="btn btn-outline py-3">
                سبد خرید
                <AppIcon name="arrow-left" :size="17" />
              </NuxtLink>
            </div>

            <div class="mt-5 grid gap-3 border-t border-ink-100 pt-4 sm:grid-cols-3">
              <div class="flex items-center gap-2 text-xs text-ink-600">
                <AppIcon name="truck" :size="16" class="text-brand-600" /> ارسال ۲۴ ساعته
              </div>
              <div class="flex items-center gap-2 text-xs text-ink-600">
                <AppIcon name="shield" :size="16" class="text-brand-600" /> ضمانت اصالت
              </div>
              <div class="flex items-center gap-2 text-xs text-ink-600">
                <AppIcon name="refresh" :size="16" class="text-brand-600" /> ۷ روز بازگشت
              </div>
            </div>
          </div>

          <div class="mt-5 rounded-2xl bg-ink-100/70 p-4">
            <div class="flex items-start gap-3">
              <AppIcon name="info" :size="18" class="mt-0.5 text-ink-500" />
              <p class="text-xs leading-6 text-ink-600">
                این پروژه یک نمونه‌کار نمایشی است؛ پرداخت در آن انجام نمی‌شود و سفارش‌ها فقط در پنل مدیریت ثبت می‌شوند.
              </p>
            </div>
          </div>
        </div>
      </div>

      <section class="mt-12 grid gap-6 lg:grid-cols-[1fr_320px]">
        <div class="card p-6">
          <h2 class="text-base font-bold text-ink-900">توضیحات محصول</h2>
          <p class="mt-4 text-sm leading-8 text-ink-600">
            {{ product.description || 'توضیحاتی برای این محصول ثبت نشده است.' }}
          </p>
        </div>

        <div class="card h-fit p-6">
          <h2 class="text-base font-bold text-ink-900">مشخصات</h2>
          <dl class="mt-4 space-y-3 text-sm">
            <div class="flex items-center justify-between gap-3 border-b border-ink-100 pb-2">
              <dt class="text-ink-500">دسته‌بندی</dt>
              <dd class="font-semibold text-ink-800">{{ product.categoryName }}</dd>
            </div>
            <div class="flex items-center justify-between gap-3 border-b border-ink-100 pb-2">
              <dt class="text-ink-500">کد محصول</dt>
              <dd class="font-semibold text-ink-800">AR-{{ number(product.id) }}</dd>
            </div>
            <div class="flex items-center justify-between gap-3">
              <dt class="text-ink-500">وضعیت</dt>
              <dd class="font-semibold" :class="outOfStock ? 'text-rose-600' : 'text-emerald-600'">
                {{ outOfStock ? 'ناموجود' : 'موجود در انبار' }}
              </dd>
            </div>
          </dl>
        </div>
      </section>

      <section v-if="product.related?.length" class="mt-14">
        <SectionHeading title="محصولات مشابه" subtitle="از همان دسته‌بندی" />
        <div class="grid grid-cols-2 gap-4 lg:grid-cols-4">
          <ProductCard v-for="item in product.related" :key="item.id" :product="item" />
        </div>
      </section>
    </template>
  </div>
</template>
