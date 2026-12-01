<script setup lang="ts">
import type { Product, ProductForm } from '~/types'

definePageMeta({ layout: 'admin', middleware: 'admin' })

const api = useApi()
const router = useRouter()
const toast = useToast()

const saving = ref(false)

const save = async (payload: ProductForm) => {
  saving.value = true

  try {
    await api<Product>('/api/admin/products', { method: 'POST', body: payload })
    toast.success('محصول با موفقیت ایجاد شد')
    await router.push('/admin/products')
  } catch (error) {
    toast.error(getErrorMessage(error))
  } finally {
    saving.value = false
  }
}

useHead({ title: 'محصول جدید | پنل مدیریت' })
</script>

<template>
  <div>
    <div class="mb-6 flex items-center gap-3">
      <NuxtLink to="/admin/products" class="rounded-lg p-2 text-dim transition hover:bg-surface hover:text-content">
        <AppIcon name="arrow-right" :size="18" />
      </NuxtLink>
      <div>
        <h1 class="text-xl font-black text-content">افزودن محصول</h1>
        <p class="mt-1 text-xs text-dim">اطلاعات محصول جدید را تکمیل کنید</p>
      </div>
    </div>

    <AdminProductForm :loading="saving" submit-label="ایجاد محصول" @submit="save" />
  </div>
</template>
