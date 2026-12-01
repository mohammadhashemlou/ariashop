<script setup lang="ts">
import type { Category, ProductForm } from '~/types'

const props = withDefaults(
  defineProps<{
    initial?: Partial<ProductForm>
    loading?: boolean
    submitLabel?: string
  }>(),
  { submitLabel: 'ذخیره محصول', loading: false }
)

const emit = defineEmits<{ submit: [payload: ProductForm] }>()

const api = useApi()
const toast = useToast()
const config = useRuntimeConfig()

const { data: categories } = await useFetch<Category[]>('/api/admin/categories', {
  baseURL: config.public.apiBase,
  key: 'admin-categories',
  default: () => []
})

const form = reactive<ProductForm>({
  name: props.initial?.name ?? '',
  slug: props.initial?.slug ?? '',
  shortDescription: props.initial?.shortDescription ?? '',
  description: props.initial?.description ?? '',
  price: props.initial?.price ?? 0,
  discountPrice: props.initial?.discountPrice ?? null,
  stock: props.initial?.stock ?? 0,
  imageUrl: props.initial?.imageUrl ?? '',
  isActive: props.initial?.isActive ?? true,
  isFeatured: props.initial?.isFeatured ?? false,
  categoryId: props.initial?.categoryId ?? null
})

const uploading = ref(false)
const fileInput = ref<HTMLInputElement | null>(null)

const selectedCategorySlug = computed(
  () => (categories.value ?? []).find(c => c.id === form.categoryId)?.slug ?? ''
)

const triggerUpload = () => fileInput.value?.click()

const onFileChange = async (event: Event) => {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return

  uploading.value = true

  try {
    const body = new FormData()
    body.append('file', file)
    const result = await api<{ url: string }>('/api/admin/upload', { method: 'POST', body })
    form.imageUrl = result.url
    toast.success('تصویر با موفقیت آپلود شد')
  } catch (error) {
    toast.error(getErrorMessage(error))
  } finally {
    uploading.value = false
    input.value = ''
  }
}

const submit = () => {
  if (!form.name.trim()) {
    toast.error('نام محصول را وارد کنید')
    return
  }
  if (!form.categoryId) {
    toast.error('دسته‌بندی محصول را انتخاب کنید')
    return
  }
  if (form.price <= 0) {
    toast.error('قیمت محصول باید بیشتر از صفر باشد')
    return
  }
  if (form.discountPrice && form.discountPrice >= form.price) {
    toast.error('قیمت با تخفیف باید کمتر از قیمت اصلی باشد')
    return
  }

  emit('submit', { ...form })
}
</script>

<template>
  <form class="grid gap-4 lg:grid-cols-[1fr_340px]" @submit.prevent="submit">
    <div class="space-y-4">
      <div class="card p-5">
        <h2 class="text-sm font-bold text-ink-900">اطلاعات اصلی</h2>

        <div class="mt-4 space-y-4">
          <div>
            <label class="label" for="name">نام محصول</label>
            <input id="name" v-model="form.name" class="input" placeholder="مثلاً هدفون بی‌سیم سونی" />
          </div>

          <div>
            <label class="label" for="slug">اسلاگ (آدرس صفحه)</label>
            <input id="slug" v-model="form.slug" class="input" dir="ltr" placeholder="sony-wh1000xm5" />
            <p class="mt-1 text-[11px] text-ink-400">
              خالی بگذارید تا به‌صورت خودکار ساخته شود. برای آدرس تمیزتر، معادل انگلیسی وارد کنید.
            </p>
          </div>

          <div>
            <label class="label" for="shortDescription">توضیح کوتاه</label>
            <input id="shortDescription" v-model="form.shortDescription" class="input" placeholder="یک جمله جذاب درباره محصول" />
          </div>

          <div>
            <label class="label" for="description">توضیحات کامل</label>
            <textarea id="description" v-model="form.description" rows="6" class="input resize-none" placeholder="مشخصات، ویژگی‌ها و مزایای محصول..." />
          </div>
        </div>
      </div>

      <div class="card p-5">
        <h2 class="text-sm font-bold text-ink-900">قیمت و موجودی</h2>

        <div class="mt-4 grid gap-4 sm:grid-cols-3">
          <div>
            <label class="label" for="price">قیمت (تومان)</label>
            <input id="price" v-model.number="form.price" type="number" min="0" class="input" />
          </div>

          <div>
            <label class="label" for="discountPrice">قیمت با تخفیف</label>
            <input id="discountPrice" v-model.number="form.discountPrice" type="number" min="0" class="input" placeholder="اختیاری" />
          </div>

          <div>
            <label class="label" for="stock">موجودی انبار</label>
            <input id="stock" v-model.number="form.stock" type="number" min="0" class="input" />
          </div>
        </div>
      </div>
    </div>

    <div class="space-y-4">
      <div class="card p-5">
        <h2 class="text-sm font-bold text-ink-900">تصویر محصول</h2>

        <div class="mt-4 overflow-hidden rounded-xl border border-ink-200">
          <div class="aspect-square">
            <ProductImage :image-url="form.imageUrl" :name="form.name || 'تصویر محصول'" :category-slug="selectedCategorySlug" />
          </div>
        </div>

        <input ref="fileInput" type="file" accept="image/*" class="hidden" @change="onFileChange" />

        <div class="mt-3 flex gap-2">
          <button type="button" class="btn btn-outline btn-sm flex-1" :disabled="uploading" @click="triggerUpload">
            <AppIcon :name="uploading ? 'refresh' : 'upload'" :size="15" :class="uploading ? 'animate-spin' : ''" />
            {{ uploading ? 'در حال آپلود...' : 'آپلود تصویر' }}
          </button>
          <button v-if="form.imageUrl" type="button" class="btn btn-ghost btn-sm text-rose-600" @click="form.imageUrl = ''">
            حذف
          </button>
        </div>

        <input v-model="form.imageUrl" class="input mt-2 text-[11px]" dir="ltr" placeholder="/uploads/file.jpg" />
      </div>

      <div class="card p-5">
        <h2 class="text-sm font-bold text-ink-900">دسته‌بندی و وضعیت</h2>

        <div class="mt-4 space-y-4">
          <div>
            <label class="label" for="category">دسته‌بندی</label>
            <select id="category" v-model.number="form.categoryId" class="input">
              <option :value="null" disabled>انتخاب کنید</option>
              <option v-for="category in categories ?? []" :key="category.id" :value="category.id">
                {{ category.name }}
              </option>
            </select>
          </div>

          <label class="flex cursor-pointer items-center justify-between rounded-xl bg-ink-50 px-3 py-2.5">
            <span class="text-xs font-semibold text-ink-700">نمایش در فروشگاه</span>
            <input v-model="form.isActive" type="checkbox" class="h-4 w-4 accent-brand-600" />
          </label>

          <label class="flex cursor-pointer items-center justify-between rounded-xl bg-ink-50 px-3 py-2.5">
            <span class="text-xs font-semibold text-ink-700">محصول ویژه</span>
            <input v-model="form.isFeatured" type="checkbox" class="h-4 w-4 accent-brand-600" />
          </label>
        </div>
      </div>

      <button type="submit" class="btn btn-primary w-full py-3" :disabled="loading">
        <AppIcon v-if="loading" name="refresh" :size="17" class="animate-spin" />
        {{ loading ? 'در حال ذخیره...' : submitLabel }}
      </button>
    </div>
  </form>
</template>
