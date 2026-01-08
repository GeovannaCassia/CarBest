<template>
    <div class="bg-white rounded-lg w-[20%] mx-5 p-2 my-4 shadow-lg">
        <NuxtImg
            :src= item.logo 
            alt="Logo"
            width="150"
            height="150"
            class="mx-auto my-2"
        />
        <div class="mx-2 my-5">
            <p class="text-[#BC4 EA7]">{{ item.info }}</p>
            <h1 class="text-2xl font-bold">{{ item.nome }}</h1>
            <p class="text-xl mb-6" v-if="item.adicional">{{ item.adicional }}</p>
        </div>
        <div class="px-2 flex items-center gap-3">
            <button class="w-[40px] h-[30px] bg-[#DD97D0] rounded-lg flex items-center justify-center">
                <nuxt-link :to="`/editar/${namePage}/${item.id}`">
                    <NuxtImg
                        src="img/editar-icon.png"
                        alt="Editar"
                        width="20"
                        height="20"
                    />
                </nuxt-link>
            </button>
            <button class="w-[40px] h-[30px] bg-[#DD97D0] rounded-lg flex items-center justify-center" @click="excluirItem(item.id)">
                <NuxtImg
                    src="img/excluir-icon.png"
                    alt="Deletar"
                    width="20"
                    height="20"
                />
            </button>
            <nuxt-link :to="`/consultas/${namePage}/detalhes/${item.id}`" class="mx-auto">
                <button class="bg-[#BC4EA7] rounded-full p-2 text-white w-[180px]">Mais detalhes</button>
            </nuxt-link>
        </div>
    </div>
</template>

<script setup lang="ts">
const bus = useGlobalBus()

const props = defineProps({
    item: {
        id: String,
        logo: String,
        nome: String,
        info: String,
        adicional: String
    },required: true,

    namePage: String
});

const item = props.item;
const namePage = props.namePage;

function excluirItem(id) {
    alert(`Item com ID ${id} será excluído. Tem certeza?`);

    bus.emit(id)
}
</script>
