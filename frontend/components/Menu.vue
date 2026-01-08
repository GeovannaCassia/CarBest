<template>
    <div class="bg-white py-auto mx-auto rounded-full w-[250px] h-[50px] text-xl flex items-center justify-center gap-4">
        <button class="pr-4 border-e-2" @click="ConsultasToggle">Consultar</button>
        <button class="pl-1" @click="FiltrosToggle">Filtrar</button>
    </div>
</template>

<script setup lang="ts">
const bus = useGlobalBus()

function FiltrosToggle() {
    bus.emit('FiltrosToggle')
}

function ConsultasToggle() {
    bus.emit('ConsultasToggle')
}
</script>