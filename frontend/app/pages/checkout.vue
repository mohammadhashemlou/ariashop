<script setup lang="ts">
import type { Order } from '~/types'

definePageMeta({ middleware: 'auth' })

const cart = useCartStore()
const auth = useAuth()
const api = useApi()
const toast = useToast()
const { price } = useFormat()

const form = reactive({
  fullName: auth.user.value?.fullName ?? '',
  phone: auth.user.value?.phoneNumber ?? '',
  city: '',
  address: '',
  postalCode: '',
  note: ''
})

const submitting = ref(false)
const errorMessage = ref('')

const errors = computed(() => ({
  fullName: form.fullName.trim().length < 3 ? 'نام و نام خانوادگی را کامل وارد کنید.' : '',
  phone: /^0\d{10}$/.test(form.phone.trim()) ? '' : 'شماره موبایل باید ۱۱ رقم و با صفر شروع شود.',
  city: form.city.trim().length < 2 ? 'شهر را وارد کنید.' : '',
  address: form.address.trim().length < 10 ? 'نشانی را کامل وارد کنید (حداقل ۱۰ کاراکتر).' : ''
}))

const isValid = computed(() => Object.values(errors.value).every(value => !value))

const submit = async () => {
  errorMessage.value = ''

  if (cart.isEmpty) {
    errorMessage.value = 'سبد خرید شما خالی است.'
    return
  }

  if (!isValid.value) {
    errorMessage.value = 'لطفاً فیلدهای مشخص‌شده را اصلاح کنید.'
    return
  }

  submitting.value = true

  try {
    const order = await api<Order>('/api/orders', {
      method: 'POST',
      body: {
        fullName: form.fullName.trim(),
        phone: form.phone.trim(),
        city: form.city.trim(),
        address: form.address.trim(),
        postalCode: form.postalCode.trim() || undefined,
        note: form.note.trim() || undefined
      }
    })

    cart.reset()
    toast.success('سفارش شما با موفقیت ثبت شد')
    await navigateTo(`/order/${order.id}`)
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    submitting.value = false
  }
}

useHead({ title: 'ثبت سفارش | آریاشاپ' })
</script>

<template>
  <div class="container-page py-8">
    <h1 class="text-2xl font-black text-ink-900">تکمیل سفارش</h1>
    <p class="mt-1 text-sm text-ink-500">اطلاعات ارسال را وارد کنید تا سفارش شما ثبت شود.</p>

    <ClientOnly>
      <div v-if="cart.ready && cart.isEmpty" class="mt-8">
        <EmptyState icon="cart" title="سبد خرید خالی است" description="برای ثبت سفارش ابتدا محصولی به سبد اضافه کنید.">
          <NuxtLink to="/products" class="btn btn-primary">مشاهده محصولات</NuxtLink>
        </EmptyState>
      </div>

      <form v-else class="mt-8 grid items-start gap-6 lg:grid-cols-[1fr_360px]" @submit.prevent="submit">
        <div class="space-y-4">
          <div class="card p-6">
            <h2 class="flex items-center gap-2 text-sm font-bold text-ink-900">
              <AppIcon name="map-pin" :size="17" class="text-brand-600" />
              اطلاعات گیرنده
            </h2>

            <div class="mt-5 grid gap-4 sm:grid-cols-2">
              <div>
                <label class="label" for="fullName">نام و نام خانوادگی</label>
                <input id="fullName" v-model="form.fullName" class="input" placeholder="مثلاً سارا محمدی" />
                <p v-if="form.fullName && errors.fullName" class="mt-1 text-[11px] text-rose-600">{{ errors.fullName }}</p>
              </div>

              <div>
                <label class="label" for="phone">شماره موبایل</label>
                <input id="phone" v-model="form.phone" class="input" inputmode="numeric" placeholder="09121234567" />
                <p v-if="form.phone && errors.phone" class="mt-1 text-[11px] text-rose-600">{{ errors.phone }}</p>
              </div>

              <div>
                <label class="label" for="city">شهر</label>
                <input id="city" v-model="form.city" class="input" placeholder="تهران" />
                <p v-if="form.city && errors.city" class="mt-1 text-[11px] text-rose-600">{{ errors.city }}</p>
              </div>

              <div>
                <label class="label" for="postalCode">کد پستی <span class="text-ink-400">(اختیاری)</span></label>
                <input id="postalCode" v-model="form.postalCode" class="input" inputmode="numeric" placeholder="1968712345" />
              </div>

              <div class="sm:col-span-2">
                <label class="label" for="address">نشانی کامل</label>
                <textarea id="address" v-model="form.address" rows="3" class="input resize-none" placeholder="خیابان، کوچه، پلاک، واحد" />
                <p v-if="form.address && errors.address" class="mt-1 text-[11px] text-rose-600">{{ errors.address }}</p>
              </div>

              <div class="sm:col-span-2">
                <label class="label" for="note">توضیحات سفارش <span class="text-ink-400">(اختیاری)</span></label>
                <textarea id="note" v-model="form.note" rows="2" class="input resize-none" placeholder="مثلاً بعد از ساعت ۱۷ تماس بگیرید" />
              </div>
            </div>
          </div>

          <div class="card p-6">
            <h2 class="flex items-center gap-2 text-sm font-bold text-ink-900">
              <AppIcon name="credit-card" :size="17" class="text-brand-600" />
              روش پرداخت
            </h2>

            <div class="mt-4 rounded-xl border-2 border-brand-500 bg-brand-50/60 p-4">
              <div class="flex items-center justify-between">
                <span class="text-sm font-bold text-brand-800">پرداخت آزمایشی (نمونه‌کار)</span>
                <span class="badge bg-brand-600 text-white">انتخاب‌شده</span>
              </div>
              <p class="mt-2 text-[11px] leading-5 text-brand-700/80">
                در این نسخه درگاه پرداخت واقعی متصل نیست؛ سفارش با وضعیت «در انتظار پرداخت» ثبت می‌شود و
                مدیر می‌تواند وضعیت آن را تغییر دهد.
              </p>
            </div>
          </div>

          <p v-if="errorMessage" class="rounded-xl bg-rose-50 px-4 py-3 text-xs font-medium text-rose-700">
            {{ errorMessage }}
          </p>
        </div>

        <div class="card sticky top-32 p-5">
          <h2 class="text-sm font-bold text-ink-900">سفارش شما</h2>

          <ul class="mt-4 max-h-64 space-y-3 overflow-y-auto pe-1">
            <li v-for="line in cart.items" :key="line.productId" class="flex items-center gap-3">
              <div class="h-12 w-12 shrink-0 overflow-hidden rounded-lg">
                <ProductImage :image-url="line.imageUrl" :name="line.name" />
              </div>
              <div class="min-w-0 flex-1">
                <p class="line-clamp-1 text-xs font-semibold text-ink-800">{{ line.name }}</p>
                <p class="text-[11px] text-ink-400">{{ line.quantity.toLocaleString('fa-IR') }} عدد</p>
              </div>
              <span class="text-[11px] font-bold text-ink-700">{{ price(line.unitPrice * line.quantity) }}</span>
            </li>
          </ul>

          <dl class="mt-4 space-y-2.5 border-t border-ink-100 pt-4 text-sm">
            <div class="flex items-center justify-between">
              <dt class="text-ink-500">مبلغ کالاها</dt>
              <dd class="font-semibold text-ink-800">{{ price(cart.originalTotal) }}</dd>
            </div>
            <div v-if="cart.discount > 0" class="flex items-center justify-between">
              <dt class="text-ink-500">تخفیف</dt>
              <dd class="font-semibold text-emerald-600">{{ price(cart.discount) }}</dd>
            </div>
            <div class="flex items-center justify-between">
              <dt class="text-ink-500">ارسال</dt>
              <dd class="font-semibold text-emerald-600">رایگان</dd>
            </div>
            <div class="flex items-center justify-between border-t border-ink-100 pt-3">
              <dt class="text-sm font-bold text-ink-900">قابل پرداخت</dt>
              <dd class="text-base font-black text-ink-900">{{ price(cart.subtotal) }}</dd>
            </div>
          </dl>

          <button type="submit" class="btn btn-primary mt-5 w-full py-3" :disabled="submitting">
            <AppIcon v-if="submitting" name="refresh" :size="17" class="animate-spin" />
            {{ submitting ? 'در حال ثبت...' : 'ثبت نهایی سفارش' }}
          </button>
        </div>
      </form>
    </ClientOnly>
  </div>
</template>
