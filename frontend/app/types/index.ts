export interface User {
  id: number
  fullName: string
  email: string
  role: 'Admin' | 'Customer'
  phoneNumber?: string
}

export interface AuthResponse {
  token: string
  expiresAt: string
  user: User
}

export interface Category {
  id: number
  name: string
  slug: string
  description?: string
  imageUrl?: string
  isActive: boolean
  displayOrder: number
  productCount: number
}

export interface Product {
  id: number
  name: string
  slug: string
  shortDescription?: string
  description?: string
  price: number
  discountPrice?: number | null
  finalPrice: number
  discountPercent: number
  stock: number
  imageUrl?: string | null
  isActive: boolean
  isFeatured: boolean
  categoryId: number
  categoryName: string
  categorySlug: string
  createdAt: string
  related?: Product[]
}

export interface Paged<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface CartLine {
  id?: number
  productId: number
  name: string
  slug: string
  imageUrl?: string | null
  unitPrice: number
  originalPrice: number
  quantity: number
  stock: number
}

export interface Cart {
  items: CartLine[]
  itemCount: number
  subtotal: number
  originalTotal: number
  discount: number
  total: number
}

export type OrderStatus = 'Pending' | 'Paid' | 'Shipped' | 'Delivered' | 'Canceled'

export interface OrderItem {
  id: number
  productId?: number | null
  productName: string
  productSlug?: string | null
  imageUrl?: string | null
  unitPrice: number
  quantity: number
  lineTotal: number
}

export interface Order {
  id: number
  orderNumber: string
  status: OrderStatus
  totalAmount: number
  discountAmount: number
  createdAt: string
  shippingFullName: string
  shippingPhone: string
  shippingCity: string
  shippingAddress: string
  shippingPostalCode?: string | null
  note?: string | null
  itemCount: number
  items: OrderItem[]
  customerName?: string | null
  customerEmail?: string | null
}

export interface SalesPoint {
  date: string
  amount: number
  orders: number
}

export interface TopProduct {
  name: string
  quantity: number
  revenue: number
}

export interface DashboardStats {
  totalRevenue: number
  totalOrders: number
  pendingOrders: number
  totalProducts: number
  totalCustomers: number
  lowStockProducts: number
  outOfStockProducts: number
  salesLast7Days: SalesPoint[]
  topProducts: TopProduct[]
  recentOrders: Order[]
}

export interface ProductForm {
  name: string
  slug: string
  shortDescription: string
  description: string
  price: number
  discountPrice: number | null
  stock: number
  imageUrl: string
  isActive: boolean
  isFeatured: boolean
  categoryId: number | null
}

export interface CategoryForm {
  name: string
  slug: string
  description: string
  isActive: boolean
  displayOrder: number
}
