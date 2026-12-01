<script setup lang="ts">
const auth = useAuth()
const router = useRouter()
const toast = useToast()

const form = reactive({ fullName: '', email: '', phoneNumber: '', password: '' })
const loading = ref(false)
const errorMessage = ref('')

const submit = async () => {
  errorMessage.value = ''
  loading.value = true

  try {
    await auth.register({
      fullName: form.fullName.trim(),
      email: form.email.trim(),
      password: form.password,
      phoneNumber: form.phoneNumber.trim() || undefined
    })
    toast.success('حساب شما ساخته شد. خوش آمدید!')
    await router.push('/')
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    loading.value = false
  }
}

useHead({ title: 'ثبت‌نام | آریاشاپ' })
</script>

<template>
  <div class="container-page flex min-h-[70vh] items-center justify-center py-10">
    <div class="w-full max-w-md">
      <div class="card p-7">
        <div class="text-center">
          <span class="mx-auto flex h-12 w-12 items-center justify-center rounded-2xl bg-brand-50 text-brand-600">
            <AppIcon name="user" :size="22" />
          </span>
          <h1 class="mt-4 text-xl font-black text-ink-900">ساخت حساب کاربری</h1>
          <p class="mt-1.5 text-xs text-ink-500">در چند ثانیه ثبت‌نام کنید و خرید را شروع کنید.</p>
        </div>

        <form class="mt-6 space-y-4" @submit.prevent="submit">
          <div>
            <label class="label" for="fullName">نام و نام خانوادگی</label>
            <input id="fullName" v-model="form.fullName" class="input" placeholder="سارا محمدی" required />
          </div>

          <div>
            <label class="label" for="email">ایمیل</label>
            <input id="email" v-model="form.email" type="email" class="input" placeholder="you@example.com" required />
          </div>

          <div>
            <label class="label" for="phone">شماره موبایل <span class="text-ink-400">(اختیاری)</span></label>
            <input id="phone" v-model="form.phoneNumber" class="input" inputmode="numeric" placeholder="09121234567" />
          </div>

          <div>
            <label class="label" for="password">رمز عبور</label>
            <input
              id="password"
              v-model="form.password"
              type="password"
              class="input"
              placeholder="حداقل ۶ کاراکتر"
              minlength="6"
              required
            />
          </div>

          <p v-if="errorMessage" class="rounded-xl bg-rose-50 px-3 py-2 text-xs font-medium text-rose-700">
            {{ errorMessage }}
          </p>

          <button type="submit" class="btn btn-primary w-full py-3" :disabled="loading">
            <AppIcon v-if="loading" name="refresh" :size="17" class="animate-spin" />
            {{ loading ? 'در حال ثبت‌نام...' : 'ثبت‌نام' }}
          </button>
        </form>

        <p class="mt-5 text-center text-xs text-ink-500">
          قبلاً ثبت‌نام کرده‌اید؟
          <NuxtLink to="/login" class="font-bold text-brand-600 hover:underline">وارد شوید</NuxtLink>
        </p>
      </div>
    </div>
  </div>
</template>
