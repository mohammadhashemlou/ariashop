import type { Category } from '~/types'

export const useCategories = () => {
  const config = useRuntimeConfig()

  return useFetch<Category[]>('/api/categories', {
    baseURL: config.public.apiBase,
    key: 'categories',
    default: () => []
  })
}
