import type { Cart, CartLine, Product } from '~/types'

const STORAGE_KEY = 'aria-cart'

export const useCartStore = defineStore('cart', () => {
  const api = useApi()
  const auth = useAuth()

  const items = ref<CartLine[]>([])
  const loading = ref(false)
  const ready = ref(false)

  const count = computed(() => items.value.reduce((sum, item) => sum + item.quantity, 0))
  const subtotal = computed(() => items.value.reduce((sum, item) => sum + item.unitPrice * item.quantity, 0))
  const originalTotal = computed(() => items.value.reduce((sum, item) => sum + item.originalPrice * item.quantity, 0))
  const discount = computed(() => Math.max(originalTotal.value - subtotal.value, 0))
  const isEmpty = computed(() => items.value.length === 0)

  const readGuestCart = (): CartLine[] => {
    if (!import.meta.client) return []
    try {
      const raw = localStorage.getItem(STORAGE_KEY)
      return raw ? (JSON.parse(raw) as CartLine[]) : []
    } catch {
      return []
    }
  }

  const writeGuestCart = () => {
    if (!import.meta.client) return
    localStorage.setItem(STORAGE_KEY, JSON.stringify(items.value))
  }

  const applyServerCart = (cart: Cart) => {
    items.value = cart.items.map(item => ({
      id: item.id,
      productId: item.productId,
      name: item.name,
      slug: item.slug,
      imageUrl: item.imageUrl,
      unitPrice: item.unitPrice,
      originalPrice: item.originalPrice,
      quantity: item.quantity,
      stock: item.stock
    }))
  }

  const init = async () => {
    if (ready.value || loading.value) return
    loading.value = true

    try {
      if (auth.isAuthenticated.value) {
        const guestItems = readGuestCart()

        if (guestItems.length > 0) {
          const cart = await api<Cart>('/api/cart/merge', {
            method: 'POST',
            body: { items: guestItems.map(i => ({ productId: i.productId, quantity: i.quantity })) }
          })
          applyServerCart(cart)
          if (import.meta.client) localStorage.removeItem(STORAGE_KEY)
        } else {
          const cart = await api<Cart>('/api/cart')
          applyServerCart(cart)
        }
      } else {
        items.value = readGuestCart()
      }
    } catch {
      items.value = readGuestCart()
    } finally {
      loading.value = false
      ready.value = true
    }
  }

  const add = async (product: Product, quantity = 1) => {
    if (auth.isAuthenticated.value) {
      const cart = await api<Cart>('/api/cart', {
        method: 'POST',
        body: { productId: product.id, quantity }
      })
      applyServerCart(cart)
      return
    }

    const existing = items.value.find(i => i.productId === product.id)
    if (existing) {
      existing.quantity = Math.min(existing.quantity + quantity, product.stock || 99)
    } else {
      items.value.push({
        productId: product.id,
        name: product.name,
        slug: product.slug,
        imageUrl: product.imageUrl,
        unitPrice: product.finalPrice,
        originalPrice: product.price,
        quantity: Math.min(quantity, product.stock || 99),
        stock: product.stock
      })
    }
    writeGuestCart()
  }

  const setQuantity = async (line: CartLine, quantity: number) => {
    if (auth.isAuthenticated.value && line.id) {
      const cart = await api<Cart>(`/api/cart/${line.id}`, {
        method: 'PUT',
        body: { quantity }
      })
      applyServerCart(cart)
      return
    }

    if (quantity <= 0) {
      items.value = items.value.filter(i => i.productId !== line.productId)
    } else {
      const target = items.value.find(i => i.productId === line.productId)
      if (target) target.quantity = Math.min(quantity, target.stock || 99)
    }
    writeGuestCart()
  }

  const remove = async (line: CartLine) => {
    if (auth.isAuthenticated.value && line.id) {
      const cart = await api<Cart>(`/api/cart/${line.id}`, { method: 'DELETE' })
      applyServerCart(cart)
      return
    }

    items.value = items.value.filter(i => i.productId !== line.productId)
    writeGuestCart()
  }

  const clear = async () => {
    if (auth.isAuthenticated.value) {
      await api<Cart>('/api/cart', { method: 'DELETE' })
    }
    items.value = []
    if (import.meta.client) localStorage.removeItem(STORAGE_KEY)
  }

  /** پس از ورود کاربر، سبد مهمان به سرور منتقل می‌شود */
  const syncAfterLogin = async () => {
    ready.value = false
    items.value = []
    await init()
  }

  const reset = () => {
    items.value = []
    ready.value = false
    if (import.meta.client) localStorage.removeItem(STORAGE_KEY)
  }

  return {
    items,
    loading,
    ready,
    count,
    subtotal,
    originalTotal,
    discount,
    isEmpty,
    init,
    add,
    setQuantity,
    remove,
    clear,
    syncAfterLogin,
    reset
  }
})
