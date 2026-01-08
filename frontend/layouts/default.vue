<template>
    <main class="bg-[#F7E7F4] w-full min-h-screen">
        <nuxt-link to="/">
            <NuxtImg
                src="../public/img/logo-minimizada.png"
                alt="Logo"
                width="100"
                height="100"
                class="mx-5 py-5"
                
            />
        </nuxt-link>
        <slot />
    </main>
</template>

<style scoped>
</style>