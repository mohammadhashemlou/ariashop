<script setup lang="ts">
import type { Category, CategoryForm } from '~/types'

definePageMeta({ layout: 'admin', middleware: 'admin' })

const api = useApi()
const toast = useToast()
const { number } = useFormat()

const { data: categories, pending, refresh } = await useAsyncData('admin-categories-list', () =>
  api<Category[]>('/api/admin/categories')
)

const list = computed(() => categories.value ?? [])

const modalOpen = ref(false)
const editingId = ref<number | null>(null)
const saving = ref(false)

const form = reactive<CategoryForm>({
  name: '',
  slug: '',
  description: '',
  isActive: true,
  displayOrder: 0
})

const openCreate = () => {
  editingId.value = null
  Object.assign(form, { name: '', slug: '', description: '', isActive: true, displayOrder: list.value.length + 1 })
  modalOpen.value = true
}

const openEdit = (category: Category) => {
  editingId.value = category.id
  Object.assign(form, {
    name: category.name,
    slug: category.slug,
    description: category.description ?? '',
    isActive: category.isActive,
    displayOrder: category.displayOrder
  })
  modalOpen.value = true
}

const save = async () => {
  if (!form.name.trim()) {
    toast.error('نام دسته‌بندی را وارد کنید')
    return
  }

  saving.value = true

  try {
    if (editingId.value) {
      await api(`/api/admin/categories/${editingId.value}`, { method: 'PUT', body: { ...form } })
      toast.success('دسته‌بندی ویرایش شد')
    } else {
      await api('/api/admin/categories', { method: 'POST', body: { ...form } })
      toast.success('دسته‌بندی ایجاد شد')
    }

    modalOpen.value = false
    await refresh()
  } catch (error) {
    toast.error(getErrorMessage(error))
  } finally {
    saving.value = false
  }
}

const deleteTarget = ref<Category | null>(null)
const deleting = ref(false)

const confirmDelete = async () => {
  if (!deleteTarget.value) return
  deleting.value = true

  try {
    await api(`/api/admin/categories/${deleteTarget.value.id}`, { method: 'DELETE' })
    toast.success('دسته‌بندی حذف شد')
    deleteTarget.value = null
    await refresh()
  } catch (error) {
    toast.error(getErrorMessage(error))
    deleteTarget.value = null
  } finally {
    deleting.value = false
  }
}

useHead({ title: 'دسته‌بندی‌ها | پنل مدیریت' })
</script>

<template>
  <div>
    <div class="mb-6 flex flex-wrap items-end justify-between gap-3">
      <div>
        <h1 class="text-xl font-black text-ink-900">دسته‌بندی‌ها</h1>
        <p class="mt-1 text-xs text-ink-500">{{ number(list.length) }} دسته‌بندی</p>
      </div>

      <button type="button" class="btn btn-primary btn-sm" @click="openCreate">
        <AppIcon name="plus" :size="15" />
        دسته‌بندی جدید
      </button>
    </div>

    <div class="card overflow-hidden">
      <div v-if="pending" class="space-y-3 p-5">
        <div v-for="i in 4" :key="i" class="skeleton h-12 w-full" />
      </div>

      <div v-else class="overflow-x-auto">
        <table class="admin-table">
          <thead>
            <tr>
              <th>نام</th>
              <th>اسلاگ</th>
              <th>تعداد محصول</th>
              <th>ترتیب</th>
              <th>وضعیت</th>
              <th class="text-end">عملیات</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="category in list" :key="category.id">
              <td class="font-bold text-ink-900">{{ category.name }}</td>
              <td class="text-xs text-ink-400" dir="ltr">{{ category.slug }}</td>
              <td class="text-xs">{{ number(category.productCount) }}</td>
              <td class="text-xs">{{ number(category.displayOrder) }}</td>
              <td>
                <span class="badge" :class="category.isActive ? 'bg-emerald-50 text-emerald-700' : 'bg-ink-100 text-ink-500'">
                  {{ category.isActive ? 'فعال' : 'غیرفعال' }}
                </span>
              </td>
              <td>
                <div class="flex items-center justify-end gap-1">
                  <button
                    type="button"
                    class="rounded-lg p-2 text-ink-500 transition hover:bg-brand-50 hover:text-brand-700"
                    aria-label="ویرایش"
                    @click="openEdit(category)"
                  >
                    <AppIcon name="edit" :size="16" />
                  </button>
                  <button
                    type="button"
                    class="rounded-lg p-2 text-ink-500 transition hover:bg-rose-50 hover:text-rose-600"
                    aria-label="حذف"
                    @click="deleteTarget = category"
                  >
                    <AppIcon name="trash" :size="16" />
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <BaseModal :open="modalOpen" :title="editingId ? 'ویرایش دسته‌بندی' : 'دسته‌بندی جدید'" @close="modalOpen = false">
      <div class="space-y-4">
        <div>
          <label class="label" for="catName">نام</label>
          <input id="catName" v-model="form.name" class="input" placeholder="مثلاً لوازم خانگی" />
        </div>

        <div>
          <label class="label" for="catSlug">اسلاگ</label>
          <input id="catSlug" v-model="form.slug" class="input" dir="ltr" placeholder="home-appliances" />
        </div>

        <div>
          <label class="label" for="catDescription">توضیح</label>
          <input id="catDescription" v-model="form.description" class="input" placeholder="اختیاری" />
        </div>

        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="label" for="catOrder">ترتیب نمایش</label>
            <input id="catOrder" v-model.number="form.displayOrder" type="number" min="0" class="input" />
          </div>

          <label class="flex cursor-pointer items-end justify-between rounded-xl bg-ink-50 px-3 py-2.5">
            <span class="text-xs font-semibold text-ink-700">فعال</span>
            <input v-model="form.isActive" type="checkbox" class="h-4 w-4 accent-brand-600" />
          </label>
        </div>
      </div>

      <template #footer>
        <button type="button" class="btn btn-outline" @click="modalOpen = false">انصراف</button>
        <button type="button" class="btn btn-primary" :disabled="saving" @click="save">
          <AppIcon v-if="saving" name="refresh" :size="15" class="animate-spin" />
          {{ editingId ? 'ذخیره تغییرات' : 'ایجاد' }}
        </button>
      </template>
    </BaseModal>

    <BaseModal :open="Boolean(deleteTarget)" title="حذف دسته‌بندی" size="sm" @close="deleteTarget = null">
      <p class="text-sm leading-6 text-ink-600">
        آیا از حذف «{{ deleteTarget?.name }}» مطمئن هستید؟ دسته‌بندی‌های دارای محصول قابل حذف نیستند.
      </p>

      <template #footer>
        <button type="button" class="btn btn-outline" @click="deleteTarget = null">انصراف</button>
        <button type="button" class="btn btn-danger" :disabled="deleting" @click="confirmDelete">حذف</button>
      </template>
    </BaseModal>
  </div>
</template>
