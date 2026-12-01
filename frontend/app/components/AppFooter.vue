<script setup lang="ts">
const { data: categories } = useCategories()
const year = new Date().toLocaleDateString('fa-IR', { year: 'numeric' })
</script>

<template>
  <footer class="mt-16 border-t border-line bg-surface">
    <div class="container-page py-12">
      <div class="grid gap-10 md:grid-cols-2 lg:grid-cols-4">
        <div>
          <div class="flex items-center gap-2.5">
            <span class="flex h-10 w-10 items-center justify-center rounded-2xl bg-linear-to-br from-brand-500 to-brand-700 text-lg font-black text-white">
              آ
            </span>
            <span class="text-lg font-black text-content">آریاشاپ</span>
          </div>
          <p class="mt-4 text-sm leading-6 text-dim">
            آریاشاپ فروشگاه آنلاین کالای دیجیتال است؛ با تمرکز روی اصالت کالا، قیمت شفاف و ارسال سریع.
            سفارش‌های تهران و کرج همان روز ارسال می‌شوند.
          </p>
        </div>

        <div>
          <h3 class="text-sm font-bold text-content">دسته‌بندی‌ها</h3>
          <ul class="mt-4 space-y-2.5">
            <li v-for="category in (categories ?? []).slice(0, 5)" :key="category.id">
              <NuxtLink
                :to="`/products?category=${category.slug}`"
                class="text-sm text-dim transition hover:text-brand-600"
              >
                {{ category.name }}
              </NuxtLink>
            </li>
          </ul>
        </div>

        <div>
          <h3 class="text-sm font-bold text-content">دسترسی سریع</h3>
          <ul class="mt-4 space-y-2.5 text-sm text-dim">
            <li><NuxtLink to="/products" class="transition hover:text-brand-600">همه محصولات</NuxtLink></li>
            <li><NuxtLink to="/cart" class="transition hover:text-brand-600">سبد خرید</NuxtLink></li>
            <li><NuxtLink to="/account/orders" class="transition hover:text-brand-600">پیگیری سفارش</NuxtLink></li>
            <li><NuxtLink to="/login" class="transition hover:text-brand-600">ورود به حساب</NuxtLink></li>
          </ul>
        </div>

        <div>
          <h3 class="text-sm font-bold text-content">پشتیبانی</h3>
          <ul class="mt-4 space-y-3 text-sm text-dim">
            <li class="flex items-center gap-2"><AppIcon name="phone" :size="16" /> ۰۲۱-۹۱۰۰۰۰۰۰</li>
            <li class="flex items-center gap-2"><AppIcon name="mail" :size="16" /> support@ariashop.ir</li>
            <li class="flex items-center gap-2"><AppIcon name="clock" :size="16" /> شنبه تا پنجشنبه، ۹ تا ۱۸</li>
          </ul>
        </div>
      </div>

      <div class="mt-10 grid gap-3 border-t border-line-soft pt-8 sm:grid-cols-3">
        <div class="flex items-center gap-3 rounded-2xl bg-muted p-4">
          <AppIcon name="truck" :size="22" class="text-brand-600" />
          <div>
            <p class="text-xs font-bold text-content">ارسال سریع</p>
            <p class="text-[11px] text-dim">تحویل ۲۴ تا ۴۸ ساعته</p>
          </div>
        </div>
        <div class="flex items-center gap-3 rounded-2xl bg-muted p-4">
          <AppIcon name="shield" :size="22" class="text-brand-600" />
          <div>
            <p class="text-xs font-bold text-content">ضمانت اصالت</p>
            <p class="text-[11px] text-dim">کالای اورجینال با گارانتی</p>
          </div>
        </div>
        <div class="flex items-center gap-3 rounded-2xl bg-muted p-4">
          <AppIcon name="headset" :size="22" class="text-brand-600" />
          <div>
            <p class="text-xs font-bold text-content">پشتیبانی واقعی</p>
            <p class="text-[11px] text-dim">پاسخ‌گویی تلفنی و آنلاین</p>
          </div>
        </div>
      </div>
    </div>

    <div class="border-t border-line-soft py-5">
      <div class="container-page flex flex-col items-center justify-between gap-2 text-center sm:flex-row sm:text-start">
        <p class="text-xs text-subtle">© {{ year }} آریاشاپ. تمامی حقوق محفوظ است.</p>
        <p class="text-xs text-subtle">
          توسعه داده شده توسط
          <a
            href="mailto:m.g.hashemlou@gmail.com"
            dir="ltr"
            class="font-semibold text-dim transition hover:text-brand-600"
          >
            m.g.hashemlou@gmail.com
          </a>
        </p>
      </div>
    </div>
  </footer>
</template>
