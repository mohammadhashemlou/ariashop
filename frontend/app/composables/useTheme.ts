export type ThemeMode = 'light' | 'dark'

export const useTheme = () => {
  const cookie = useCookie<ThemeMode | null>('aria_theme', {
    maxAge: 60 * 60 * 24 * 365,
    sameSite: 'lax',
    path: '/'
  })

  const theme = useState<ThemeMode>('app:theme', () => (cookie.value === 'dark' ? 'dark' : 'light'))

  const apply = (mode: ThemeMode) => {
    theme.value = mode
    cookie.value = mode

    if (import.meta.client) {
      document.documentElement.classList.toggle('dark', mode === 'dark')
    }
  }

  const toggle = () => apply(theme.value === 'dark' ? 'light' : 'dark')

  return {
    theme,
    isDark: computed(() => theme.value === 'dark'),
    toggle,
    apply
  }
}
