type ApiOptions = {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE' | 'PATCH'
  body?: unknown
  query?: Record<string, unknown>
  headers?: Record<string, string>
}

export const useApi = () => {
  const config = useRuntimeConfig()
  const auth = useAuth()

  return async <T>(path: string, options: ApiOptions = {}): Promise<T> => {
    const headers: Record<string, string> = { ...(options.headers ?? {}) }
    if (auth.token.value) headers.Authorization = `Bearer ${auth.token.value}`

    return await $fetch<T>(path, {
      baseURL: config.public.apiBase,
      method: options.method ?? 'GET',
      body: options.body as Record<string, unknown> | undefined,
      query: options.query,
      headers
    })
  }
}

export const getErrorMessage = (error: unknown): string => {
  const data = (error as { data?: { message?: string } })?.data
  if (data?.message) return data.message
  return 'خطایی رخ داد. لطفاً دوباره تلاش کنید.'
}
