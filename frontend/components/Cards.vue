<template>
    <div class="bg-white rounded-lg w-[30%] p-4 flex flex-col md:flex-row items-center gap-4 cards-container shadow-lg">
        <nuxt-link :to="link" class="flex items gap-4 w-full">
            <NuxtImg
                :src="item.logo"
                :alt="item.nome"
                width="64"
                height="64"
                class="w-16 h-16 object-cover"
            />
            <div class="flex-1">
                <h2 class="text-2xl font-bold mb-1">{{ item.nome }}</h2>
                <p class="text-gray-400">{{ item.descricao }}</p>
            </div>

        </nuxt-link>
    </div>
</template>

<script setup lang="ts">
const props = defineProps({
    item: {
        id: String,
        entity: String,
        logo: String,
        nome: String,
        descricao: String
    },required: true
});

const item = props.item;

let link;

if(! item.entity){
    link = `/consultas/${item.id}`;
} else {
    link = `/filtros/${item.entity}/${item.id}`;
}
</script>

<style scoped> 
.cards-container {
    font-family: 'Oxianium', sans-serif;
}
</style>