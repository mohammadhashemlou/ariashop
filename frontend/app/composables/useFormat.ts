import type { OrderStatus } from '~/types'

const statusMeta: Record<OrderStatus, { label: string; class: string; dot: string }> = {
  Pending: { label: 'در انتظار پرداخت', class: 'bg-amber-500/10 text-amber-600 ring-1 ring-amber-500/20', dot: 'bg-amber-500' },
  Paid: { label: 'پرداخت شده', class: 'bg-brand-500/10 text-brand-700 ring-1 ring-brand-500/20', dot: 'bg-brand-500' },
  Shipped: { label: 'ارسال شده', class: 'bg-sky-500/10 text-sky-600 ring-1 ring-sky-500/20', dot: 'bg-sky-500' },
  Delivered: { label: 'تحویل شده', class: 'bg-emerald-500/10 text-emerald-600 ring-1 ring-emerald-500/20', dot: 'bg-emerald-500' },
  Canceled: { label: 'لغو شده', class: 'bg-rose-500/10 text-rose-600 ring-1 ring-rose-500/20', dot: 'bg-rose-500' }
}

export const useFormat = () => {
  const number = (value?: number | null) => (value ?? 0).toLocaleString('fa-IR')

  const price = (value?: number | null) => `${(value ?? 0).toLocaleString('fa-IR')} تومان`

  const compactPrice = (value?: number | null) => {
    const amount = value ?? 0
    if (amount >= 1_000_000) return `${(amount / 1_000_000).toLocaleString('fa-IR', { maximumFractionDigits: 1 })} میلیون`
    if (amount >= 1_000) return `${(amount / 1_000).toLocaleString('fa-IR', { maximumFractionDigits: 0 })} هزار`
    return amount.toLocaleString('fa-IR')
  }

  const date = (iso?: string | null) => {
    if (!iso) return '-'
    return new Date(iso).toLocaleDateString('fa-IR', { year: 'numeric', month: 'long', day: 'numeric' })
  }

  const dateTime = (iso?: string | null) => {
    if (!iso) return '-'
    return new Date(iso).toLocaleString('fa-IR', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    })
  }

  const status = (value: OrderStatus) => statusMeta[value] ?? statusMeta.Pending

  return { number, price, compactPrice, date, dateTime, status }
}
