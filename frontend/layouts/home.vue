<template>
    <main class="flex flex-col w-full bg-[#F7E7F4] min-h-screen">
        <div class="flex items-center justify-center px-5 py-5 gap-4">
            <NuxtImg
                src="../public/img/logo-minimizada.png"
                alt="Logo"
                width="100"
                height="100"
                class="absolute left-5"
            />
            <Menu/>
        </div>
        <slot/>
    </main>
</template>

<script setup lang="ts">
import Menu from '@/components/Menu.vue'

</script>

<style scoped>
</style>