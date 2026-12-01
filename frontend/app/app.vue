<script setup lang="ts">
const cart = useCartStore()
const { token } = useAuth()
const { isDark } = useTheme()

useHead(() => ({
  htmlAttrs: {
    class: isDark.value ? 'dark' : undefined
  }
}))

onMounted(() => {
  document.documentElement.classList.toggle('dark', isDark.value)
  cart.init()
})

watch(token, async () => {
  await cart.syncAfterLogin()
})
</script>

<template>
  <div>
    <NuxtLayout>
      <NuxtPage />
    </NuxtLayout>
    <ToastHost />
  </div>
</template>
