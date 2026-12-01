<script setup lang="ts">
const auth = useAuth()
const route = useRoute()
const router = useRouter()
const toast = useToast()

const email = ref('')
const password = ref('')
const loading = ref(false)
const errorMessage = ref('')

const submit = async () => {
  errorMessage.value = ''
  loading.value = true

  try {
    await auth.login(email.value.trim(), password.value)
    toast.success('خوش آمدید!')
    const redirect = (route.query.redirect as string) || (auth.isAdmin.value ? '/admin' : '/')
    await router.push(redirect)
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    loading.value = false
  }
}

useHead({ title: 'ورود به حساب | آریاشاپ' })
</script>

<template>
  <div class="container-page flex min-h-[70vh] items-center justify-center py-10">
    <div class="w-full max-w-md">
      <div class="card p-7">
        <div class="text-center">
          <span class="mx-auto flex h-12 w-12 items-center justify-center rounded-2xl bg-brand-500/10 text-brand-600">
            <AppIcon name="lock" :size="22" />
          </span>
          <h1 class="mt-4 text-xl font-black text-content">ورود به آریاشاپ</h1>
          <p class="mt-1.5 text-xs text-dim">برای پیگیری سفارش‌ها و تکمیل خرید وارد شوید.</p>
        </div>

        <form class="mt-6 space-y-4" @submit.prevent="submit">
          <div>
            <label class="label" for="email">ایمیل</label>
            <input id="email" v-model="email" type="email" class="input" placeholder="you@example.com" autocomplete="email" required />
          </div>

          <div>
            <label class="label" for="password">رمز عبور</label>
            <input
              id="password"
              v-model="password"
              type="password"
              class="input"
              placeholder="••••••••"
              autocomplete="current-password"
              required
            />
          </div>

          <p v-if="errorMessage" class="rounded-xl bg-rose-500/10 px-3 py-2 text-xs font-medium text-rose-600">
            {{ errorMessage }}
          </p>

          <button type="submit" class="btn btn-primary w-full py-3" :disabled="loading">
            <AppIcon v-if="loading" name="refresh" :size="17" class="animate-spin" />
            {{ loading ? 'در حال ورود...' : 'ورود' }}
          </button>
        </form>

        <p class="mt-5 text-center text-xs text-dim">
          حساب ندارید؟
          <NuxtLink to="/register" class="font-bold text-brand-600 hover:underline">ثبت‌نام کنید</NuxtLink>
        </p>
      </div>
    </div>
  </div>
</template>
