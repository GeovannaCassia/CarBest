<template>
   <div v-if="items" class="bg-white rounded-lg m-3 w-[90%] mx-2 flex shadow-lg">
        <div>
            <NuxtImg
                :src="items.icon"
                alt="Filtros Icon"
                width="100"
                height="100"
                class="my-5 mx-2"
            />
        </div>

        <div class="mx-5 my-3 flex-1">
            <p class="text-[#BC4EA7]">{{ items.nome }}</p>
            <h2 class="text-3xl">{{ items.titulo }}</h2>
            <p class="text-xl">{{ items.Info1 }}</p>
            <p class="text-xl">{{ items.Info2 }}</p>
        </div>

        <div v-if="items.Custo" class="mx-5 my-5 flex flex-col items-end justify-center gap-2">
            <p>Custo total</p>
            <p class="text-3xl">{{ items.Custo }}</p>
        </div>
    </div>

    <h1 v-else class="text-2xl">Nada consta</h1>

</template>

<script setup lang="ts">
const props = defineProps({
    items: {
        icon: String,
        nome: String,
        titulo: String,
        Info1: String,
        Info2: String,
        Info3: String,
        Custo: String
    }           
});

const items = props.items;
</script>