<script setup lang="ts">
const { data: categories } = useCategories()
const year = new Date().getFullYear()
</script>

<template>
  <footer class="mt-16 border-t border-ink-200 bg-white">
    <div class="container-page py-12">
      <div class="grid gap-10 md:grid-cols-2 lg:grid-cols-4">
        <div>
          <div class="flex items-center gap-2.5">
            <span class="flex h-10 w-10 items-center justify-center rounded-2xl bg-linear-to-br from-brand-500 to-brand-700 text-lg font-black text-white">
              آ
            </span>
            <span class="text-lg font-black text-ink-900">آریاشاپ</span>
          </div>
          <p class="mt-4 text-sm leading-6 text-ink-500">
            فروشگاه آنلاین کالای دیجیتال با تمرکز بر اصالت کالا، قیمت شفاف و تجربه‌ی خرید ساده.
            این پروژه یک نمونه‌کار آموزشی است و پرداخت‌ها در آن واقعی نیستند.
          </p>
        </div>

        <div>
          <h3 class="text-sm font-bold text-ink-900">دسته‌بندی‌ها</h3>
          <ul class="mt-4 space-y-2.5">
            <li v-for="category in (categories ?? []).slice(0, 5)" :key="category.id">
              <NuxtLink
                :to="`/products?category=${category.slug}`"
                class="text-sm text-ink-500 transition hover:text-brand-700"
              >
                {{ category.name }}
              </NuxtLink>
            </li>
          </ul>
        </div>

        <div>
          <h3 class="text-sm font-bold text-ink-900">دسترسی سریع</h3>
          <ul class="mt-4 space-y-2.5 text-sm text-ink-500">
            <li><NuxtLink to="/products" class="transition hover:text-brand-700">همه محصولات</NuxtLink></li>
            <li><NuxtLink to="/cart" class="transition hover:text-brand-700">سبد خرید</NuxtLink></li>
            <li><NuxtLink to="/account/orders" class="transition hover:text-brand-700">پیگیری سفارش</NuxtLink></li>
            <li><NuxtLink to="/login" class="transition hover:text-brand-700">ورود به حساب</NuxtLink></li>
          </ul>
        </div>

        <div>
          <h3 class="text-sm font-bold text-ink-900">پشتیبانی</h3>
          <ul class="mt-4 space-y-3 text-sm text-ink-500">
            <li class="flex items-center gap-2"><AppIcon name="phone" :size="16" /> ۰۲۱-۹۱۰۰۰۰۰۰</li>
            <li class="flex items-center gap-2"><AppIcon name="mail" :size="16" /> support@ariashop.ir</li>
            <li class="flex items-center gap-2"><AppIcon name="clock" :size="16" /> شنبه تا پنجشنبه، ۹ تا ۱۸</li>
          </ul>
        </div>
      </div>

      <div class="mt-10 grid gap-3 border-t border-ink-100 pt-8 sm:grid-cols-3">
        <div class="flex items-center gap-3 rounded-2xl bg-ink-50 p-4">
          <AppIcon name="truck" :size="22" class="text-brand-600" />
          <div>
            <p class="text-xs font-bold text-ink-900">ارسال سریع</p>
            <p class="text-[11px] text-ink-500">تحویل ۲۴ تا ۴۸ ساعته</p>
          </div>
        </div>
        <div class="flex items-center gap-3 rounded-2xl bg-ink-50 p-4">
          <AppIcon name="shield" :size="22" class="text-brand-600" />
          <div>
            <p class="text-xs font-bold text-ink-900">ضمانت اصالت</p>
            <p class="text-[11px] text-ink-500">کالای اورجینال با گارانتی</p>
          </div>
        </div>
        <div class="flex items-center gap-3 rounded-2xl bg-ink-50 p-4">
          <AppIcon name="headset" :size="22" class="text-brand-600" />
          <div>
            <p class="text-xs font-bold text-ink-900">پشتیبانی واقعی</p>
            <p class="text-[11px] text-ink-500">پاسخ‌گویی تلفنی و آنلاین</p>
          </div>
        </div>
      </div>
    </div>

    <div class="border-t border-ink-100 py-5">
      <p class="container-page text-center text-xs text-ink-400">
        © {{ year.toLocaleString('fa-IR', { useGrouping: false }) }} آریاشاپ — ساخته‌شده با Nuxt 4 و ASP.NET Core 8
      </p>
    </div>
  </footer>
</template>
