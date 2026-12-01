<script setup lang="ts">
import type { Product } from '~/types'

const config = useRuntimeConfig()
const { price } = useFormat()

const { data: featured } = await useFetch<Product[]>('/api/products/featured', {
  baseURL: config.public.apiBase,
  key: 'home-featured',
  query: { take: 8 },
  default: () => []
})

const { data: latest } = await useFetch<Product[]>('/api/products/latest', {
  baseURL: config.public.apiBase,
  key: 'home-latest',
  query: { take: 4 },
  default: () => []
})

const { data: categories } = await useCategories()

const { data: catalog } = await useFetch<{ totalCount: number }>('/api/products', {
  baseURL: config.public.apiBase,
  key: 'home-count',
  query: { pageSize: 1 },
  default: () => null
})

const showcase = computed(() => (featured.value ?? []).slice(0, 3))

const categoryIcons: Record<string, string> = {
  audio: 'headphones',
  wearables: 'watch',
  'mobile-accessories': 'smartphone',
  bags: 'bag',
  'smart-home': 'lamp',
  gaming: 'gamepad'
}

useHead({ title: 'آریاشاپ | فروشگاه آنلاین کالای دیجیتال' })
</script>

<template>
  <div class="container-page pt-6">
    <!-- هیرو -->
    <section class="relative overflow-hidden rounded-[2rem] bg-ink-900 px-6 py-12 text-white md:px-12 md:py-16">
      <div class="absolute -top-28 -start-20 h-72 w-72 rounded-full bg-brand-600/40 blur-3xl" />
      <div class="absolute -bottom-32 end-0 h-80 w-80 rounded-full bg-brand-400/20 blur-3xl" />

      <div class="relative grid items-center gap-10 lg:grid-cols-[1.1fr_0.9fr]">
        <div>
          <span class="inline-flex items-center gap-2 rounded-full bg-white/10 px-3 py-1.5 text-xs font-semibold text-brand-100 ring-1 ring-white/15">
            <AppIcon name="sparkles" :size="14" />
            ارسال رایگان برای سفارش‌های بالای ۵ میلیون تومان
          </span>

          <h1 class="mt-5 text-3xl font-black leading-[1.35] md:text-5xl md:leading-[1.25]">
            کالای دیجیتال اصل،
            <span class="bg-linear-to-l from-brand-300 to-brand-500 bg-clip-text text-transparent">با تجربه‌ی خریدی ساده</span>
          </h1>

          <p class="mt-4 max-w-lg text-sm leading-7 text-ink-300 md:text-base">
            از هدفون و ساعت هوشمند تا لوازم جانبی موبایل؛ همه با ضمانت اصالت، قیمت شفاف و ارسال سریع.
            سبد خرید هوشمند، پیگیری سفارش و پشتیبانی واقعی.
          </p>

          <div class="mt-8 flex flex-wrap items-center gap-3">
            <NuxtLink to="/products" class="btn btn-primary btn-lg">
              شروع خرید
              <AppIcon name="arrow-left" :size="18" />
            </NuxtLink>
            <NuxtLink
              to="/products?sort=price-asc"
              class="btn btn-lg border border-white/20 bg-white/5 text-white transition hover:bg-white/10"
            >
              ارزان‌ترین‌ها
            </NuxtLink>
          </div>

          <dl class="mt-10 grid max-w-md grid-cols-3 gap-4 border-t border-white/10 pt-6">
            <div>
              <dt class="text-[11px] text-ink-400">تنوع محصول</dt>
              <dd class="mt-1 text-lg font-black">{{ (catalog?.totalCount ?? 0).toLocaleString('fa-IR') }} کالا</dd>
            </div>
            <div>
              <dt class="text-[11px] text-ink-400">زمان ارسال</dt>
              <dd class="mt-1 text-lg font-black">۲۴ ساعت</dd>
            </div>
            <div>
              <dt class="text-[11px] text-ink-400">مهلت بازگشت</dt>
              <dd class="mt-1 text-lg font-black">۷ روز</dd>
            </div>
          </dl>
        </div>

        <div class="hidden lg:block">
          <div class="rounded-3xl border border-white/10 bg-white/[0.06] p-4 backdrop-blur">
            <p class="px-2 pb-3 text-[11px] font-bold text-ink-300">پرفروش‌های این هفته</p>

            <div class="space-y-2">
              <NuxtLink
                v-for="product in showcase"
                :key="product.id"
                :to="`/products/${product.slug}`"
                class="flex items-center gap-3 rounded-2xl bg-white/5 p-3 ring-1 ring-white/10 transition hover:bg-white/10"
              >
                <span class="flex h-11 w-11 shrink-0 items-center justify-center rounded-xl bg-white/10 text-brand-200">
                  <AppIcon :name="categoryIcons[product.categorySlug] ?? 'package'" :size="22" />
                </span>
                <div class="min-w-0 flex-1">
                  <p class="truncate text-xs font-bold text-white">{{ product.name }}</p>
                  <p class="mt-0.5 text-[11px] text-brand-200">{{ price(product.finalPrice) }}</p>
                </div>
                <AppIcon name="chevron-left" :size="15" class="text-white/30" />
              </NuxtLink>
            </div>

            <div class="mt-3 flex items-center gap-2.5 rounded-2xl bg-white px-4 py-3 text-ink-900">
              <span class="flex h-8 w-8 items-center justify-center rounded-full bg-emerald-50 text-emerald-600">
                <AppIcon name="check" :size="16" />
              </span>
              <div>
                <p class="text-[11px] font-bold">ضمانت اصالت کالا</p>
                <p class="text-[10px] text-ink-400">گارانتی معتبر شرکتی</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- مزیت‌ها -->
    <section class="mt-6 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
      <div
        v-for="item in [
          { icon: 'truck', title: 'ارسال سریع', text: 'تهران و کرج: همان روز' },
          { icon: 'shield', title: 'اصالت تضمینی', text: 'کالای اورجینال با گارانتی' },
          { icon: 'wallet', title: 'پرداخت امن', text: 'درگاه بانکی معتبر' },
          { icon: 'headset', title: 'پشتیبانی ۷ روز هفته', text: 'پاسخ‌گویی سریع' }
        ]"
        :key="item.title"
        class="card flex items-center gap-3 p-4"
      >
        <span class="flex h-11 w-11 items-center justify-center rounded-xl bg-brand-50 text-brand-600">
          <AppIcon :name="item.icon" :size="20" />
        </span>
        <div>
          <p class="text-sm font-bold text-ink-900">{{ item.title }}</p>
          <p class="mt-0.5 text-[11px] text-ink-500">{{ item.text }}</p>
        </div>
      </div>
    </section>

    <!-- دسته‌بندی‌ها -->
    <section class="mt-14">
      <SectionHeading title="خرید بر اساس دسته‌بندی" subtitle="سریع‌تر به آنچه می‌خواهید برسید" link="/products" />

      <div class="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-6">
        <NuxtLink
          v-for="category in categories ?? []"
          :key="category.id"
          :to="`/products?category=${category.slug}`"
          class="card group flex flex-col items-center gap-3 p-5 text-center transition hover:-translate-y-1 hover:border-brand-200 hover:shadow-card"
        >
          <span class="flex h-12 w-12 items-center justify-center rounded-2xl bg-ink-100 text-ink-600 transition group-hover:bg-brand-600 group-hover:text-white">
            <AppIcon :name="categoryIcons[category.slug] ?? 'package'" :size="22" />
          </span>
          <div>
            <p class="text-sm font-bold text-ink-900">{{ category.name }}</p>
            <p class="mt-0.5 text-[11px] text-ink-400">{{ category.productCount.toLocaleString('fa-IR') }} محصول</p>
          </div>
        </NuxtLink>
      </div>
    </section>

    <!-- محصولات ویژه -->
    <section class="mt-14">
      <SectionHeading
        title="پیشنهادهای ویژه"
        subtitle="منتخب تیم آریاشاپ با بهترین قیمت"
        link="/products"
      />

      <div class="grid grid-cols-2 gap-4 lg:grid-cols-4">
        <ProductCard v-for="product in featured ?? []" :key="product.id" :product="product" />
      </div>
    </section>

    <!-- بنر تخفیف -->
    <section class="mt-14 overflow-hidden rounded-[2rem] bg-linear-to-l from-brand-600 to-brand-800 p-8 text-white md:p-12">
      <div class="flex flex-wrap items-center justify-between gap-6">
        <div>
          <p class="text-xs font-semibold text-brand-200">فرصت محدود</p>
          <h2 class="mt-2 text-2xl font-black md:text-3xl">تا ۲۰٪ تخفیف روی لوازم جانبی منتخب</h2>
          <p class="mt-2 max-w-lg text-sm text-brand-100">
            با کد تخفیف <span class="rounded-md bg-white/15 px-2 py-1 font-bold">ARIA20</span> روی خریدهای بالای سه میلیون تومان.
          </p>
        </div>
        <NuxtLink to="/products" class="btn btn-lg bg-white text-brand-700 hover:bg-brand-50">
          مشاهده تخفیف‌ها
          <AppIcon name="arrow-left" :size="18" />
        </NuxtLink>
      </div>
    </section>

    <!-- جدیدترین‌ها -->
    <section class="mt-14">
      <SectionHeading title="جدیدترین محصولات" subtitle="تازه رسیده‌های این هفته" link="/products" />

      <div class="grid grid-cols-2 gap-4 lg:grid-cols-4">
        <ProductCard v-for="product in latest ?? []" :key="product.id" :product="product" />
      </div>
    </section>
  </div>
</template>
