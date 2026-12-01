<script setup lang="ts">
const cart = useCartStore()
const { token } = useAuth()

onMounted(() => {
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
