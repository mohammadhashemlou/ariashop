<script setup lang="ts">
import type { Product, ProductForm } from '~/types'

definePageMeta({ layout: 'admin', middleware: 'admin' })

const route = useRoute()
const api = useApi()
const router = useRouter()
const toast = useToast()

const id = Number(route.params.id)
const saving = ref(false)

const { data: product, error } = await useAsyncData(`admin-product-${id}`, () =>
  api<Product & { categoryName?: string }>(`/api/admin/products/${id}`)
)

const initial = computed<Partial<ProductForm>>(() => ({
  name: product.value?.name ?? '',
  slug: product.value?.slug ?? '',
  shortDescription: product.value?.shortDescription ?? '',
  description: product.value?.description ?? '',
  price: product.value?.price ?? 0,
  discountPrice: product.value?.discountPrice ?? null,
  stock: product.value?.stock ?? 0,
  imageUrl: product.value?.imageUrl ?? '',
  isActive: product.value?.isActive ?? true,
  isFeatured: product.value?.isFeatured ?? false,
  categoryId: product.value?.categoryId ?? null
}))

const save = async (payload: ProductForm) => {
  saving.value = true

  try {
    await api<Product>(`/api/admin/products/${id}`, { method: 'PUT', body: payload })
    toast.success('تغییرات ذخیره شد')
    await router.push('/admin/products')
  } catch (err) {
    toast.error(getErrorMessage(err))
  } finally {
    saving.value = false
  }
}

useHead({ title: 'ویرایش محصول | پنل مدیریت' })
</script>

<template>
  <div>
    <div class="mb-6 flex items-center gap-3">
      <NuxtLink to="/admin/products" class="rounded-lg p-2 text-ink-500 transition hover:bg-white hover:text-ink-900">
        <AppIcon name="arrow-right" :size="18" />
      </NuxtLink>
      <div>
        <h1 class="text-xl font-black text-ink-900">ویرایش محصول</h1>
        <p class="mt-1 text-xs text-ink-500">{{ product?.name ?? 'در حال بارگذاری...' }}</p>
      </div>
    </div>

    <EmptyState v-if="error" icon="alert" title="محصول پیدا نشد" description="ممکن است این محصول حذف شده باشد.">
      <NuxtLink to="/admin/products" class="btn btn-primary">بازگشت به لیست</NuxtLink>
    </EmptyState>

    <AdminProductForm v-else :initial="initial" :loading="saving" submit-label="ذخیره تغییرات" @submit="save" />
  </div>
</template>
