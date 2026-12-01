import type { AuthResponse, User } from '~/types'

export const useAuth = () => {
  const config = useRuntimeConfig()

  const token = useCookie<string | null>('aria_token', {
    maxAge: 60 * 60 * 24 * 7,
    sameSite: 'lax',
    path: '/'
  })

  const userCookie = useCookie<User | null>('aria_user', {
    maxAge: 60 * 60 * 24 * 7,
    sameSite: 'lax',
    path: '/'
  })

  const user = useState<User | null>('auth:user', () => userCookie.value ?? null)

  const isAuthenticated = computed(() => Boolean(token.value))
  const isAdmin = computed(() => user.value?.role === 'Admin')

  const setSession = (payload: AuthResponse) => {
    token.value = payload.token
    user.value = payload.user
    userCookie.value = payload.user
  }

  const login = async (email: string, password: string) => {
    const result = await $fetch<AuthResponse>('/api/auth/login', {
      baseURL: config.public.apiBase,
      method: 'POST',
      body: { email, password }
    })
    setSession(result)
    return result
  }

  const register = async (payload: { fullName: string; email: string; password: string; phoneNumber?: string }) => {
    const result = await $fetch<AuthResponse>('/api/auth/register', {
      baseURL: config.public.apiBase,
      method: 'POST',
      body: payload
    })
    setSession(result)
    return result
  }

  const logout = () => {
    token.value = null
    user.value = null
    userCookie.value = null
  }

  const refresh = async () => {
    if (!token.value) return null
    try {
      const me = await $fetch<User>('/api/auth/me', {
        baseURL: config.public.apiBase,
        headers: { Authorization: `Bearer ${token.value}` }
      })
      user.value = me
      userCookie.value = me
      return me
    } catch {
      logout()
      return null
    }
  }

  return { token, user, isAuthenticated, isAdmin, login, register, logout, refresh, setSession }
}
