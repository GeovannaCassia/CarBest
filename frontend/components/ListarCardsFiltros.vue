<template>
    <Section class="mx- py-[80px]">
        <div class="p-2 border-b-2 border-gray-500">
            <p class="text-[#BC4EA7] text-xl">{{ items.Info }}</p>
            <h1 class="text-4xl">{{ items.Titulo }}</h1>
        </div>

        <div class="grid grid-cols-1 sm:grid-cols-2">
            <Cards
                v-for="card in items.cards"
                :key="card.nome"
                :items="card"
            />
        </div>
    </Section>
</template>

<script setup lang="ts">
import Cards from '~/components/CardsFiltros.vue';

const props = defineProps({
    items: [
        {
            Info: String,
            Titulo: String,
            cards:[]
        },
    ], required: false         
});

const items = props.items;
console.log(items);


</script>