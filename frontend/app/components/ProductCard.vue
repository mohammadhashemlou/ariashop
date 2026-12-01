<script setup lang="ts">
import type { Product } from '~/types'

const props = defineProps<{ product: Product }>()

const cart = useCartStore()
const toast = useToast()
const adding = ref(false)

const outOfStock = computed(() => props.product.stock <= 0)
const lowStock = computed(() => props.product.stock > 0 && props.product.stock <= 5)

const addToCart = async () => {
  if (outOfStock.value) return
  adding.value = true
  try {
    await cart.add(props.product, 1)
    toast.success('به سبد خرید اضافه شد')
  } catch (error) {
    toast.error(getErrorMessage(error))
  } finally {
    adding.value = false
  }
}
</script>

<template>
  <article class="group card flex flex-col overflow-hidden transition duration-300 hover:-translate-y-1 hover:shadow-card">
    <NuxtLink :to="`/products/${product.slug}`" class="relative block aspect-square overflow-hidden bg-ink-100">
      <ProductImage :image-url="product.imageUrl" :name="product.name" :category-slug="product.categorySlug" />

      <span
        v-if="product.discountPercent > 0"
        class="absolute top-3 start-3 rounded-full bg-rose-500 px-2.5 py-1 text-xs font-bold text-white shadow-sm"
      >
        {{ product.discountPercent.toLocaleString('fa-IR') }}٪ تخفیف
      </span>

      <span
        v-if="outOfStock"
        class="absolute inset-0 flex items-center justify-center bg-white/70 text-sm font-bold text-ink-700 backdrop-blur-[2px]"
      >
        ناموجود
      </span>
    </NuxtLink>

    <div class="flex flex-1 flex-col p-4">
      <span class="text-xs font-medium text-brand-600">{{ product.categoryName }}</span>

      <NuxtLink
        :to="`/products/${product.slug}`"
        class="mt-1 line-clamp-2 text-sm font-bold leading-6 text-ink-900 transition hover:text-brand-700"
      >
        {{ product.name }}
      </NuxtLink>

      <p v-if="product.shortDescription" class="mt-1.5 line-clamp-1 text-xs text-ink-500">
        {{ product.shortDescription }}
      </p>

      <div class="mt-auto flex items-end justify-between gap-3 pt-4">
        <PriceTag :price="product.price" :discount-price="product.discountPrice" size="sm" />

        <button
          type="button"
          class="flex h-9 w-9 items-center justify-center rounded-xl bg-brand-50 text-brand-600 transition hover:bg-brand-600 hover:text-white disabled:opacity-40"
          :disabled="outOfStock || adding"
          :aria-label="`افزودن ${product.name} به سبد خرید`"
          @click="addToCart"
        >
          <AppIcon :name="adding ? 'refresh' : 'cart'" :size="17" :class="adding ? 'animate-spin' : ''" />
        </button>
      </div>

      <span v-if="lowStock" class="mt-2 text-[11px] font-medium text-amber-600">
        تنها {{ product.stock.toLocaleString('fa-IR') }} عدد در انبار باقی مانده
      </span>
    </div>
  </article>
</template>
