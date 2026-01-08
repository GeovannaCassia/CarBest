<template>
    <div>
        <section class="flex items-center justify-between px-5">
            <div class="w-[40%] h-[70px] rounded-full flex items-center justify-center 
                        bg-white p-5 mx-auto">
                <h1 class="text-3xl font-bold">{{ namePage }}</h1>
            </div>

            <button class="w-[15%] bg-[#BC4EA7] mx-2 rounded-lg flex items-center gap-2 p-2">
                <NuxtImg
                    src="img/adicionar-icon.png"
                    alt="Adicionar"
                    width="30"
                    height="30"
                />
                <nuxt-link :to="`/adicionar/${namePage}`">
                    <span class="text-white">Adicionar Novo {{ namePage }}</span>
                </nuxt-link>
            </button>
    </section>

        <section class="mx-5 flex flex-wrap gap-6 mb-10">
            <Cards
            :namePage="namePage"
            v-for="item in items"  
            :key="item.id"
            :item="item"
             />
        </section>
    </div>
</template>

<script setup lang="ts">
import Cards from '~/components/CardsConsultas.vue';
import useAPI from '@/composables/useAPI';

const namePage = useRoute().params.name as string;
const { getAll, remove } = useAPI(namePage);
const items = ref([]);

const data = await getAll();

if (namePage === 'Veiculo') {
    items.value = data.map((item: any) => ({
        id: item.id,
        logo: 'img/coloridos/veiculos.png',
        nome: item.modelo,
        info: item.anoDeFabricacao,
        adicional: ''
    }));
}

else if (namePage === 'Cliente') {
    items.value = data.map((item: any) => ({
        id: item.id,
        logo: 'img/coloridos/clientes.png',
        nome: item.nomeCompleto,
        info: item.email,
        adicional: item.telefone
    }));
}

else if (namePage === 'Fabricante') {
    items.value = data.map((item: any) => ({
        id: item.id,
        logo: 'img/coloridos/fabricantes.png',
        nome: item.nome,
        info: item.origem,
        adicional: 'Ano de Fundação: ' + item.anoDeFundação
    }));
}

else if (namePage === 'Funcionario') {
    items.value = data.map((item: any) => ({
        id: item.id,
        logo: 'img/coloridos/funcionarios.png',
        nome: item.nome,
        info: item.emailCorporativo,
        adicional: item.cargo
    }));
}

else if (namePage === 'Aluguel') {
    items.value = data.map((item: any) => ({
        id: item.id,
        logo: 'img/coloridos/alugueis.png',
        nome: `Aluguel #${item.id}`,
        info: `Retirada: ${item.dataDeRetirada}`,
        adicional: `Custo: R$${item.custoTotal}`
    }));
}

const bus = useGlobalBus();

bus.on(async (id) => {
    await remove(id);

    items.value = items.value.filter(item => item.id !== id);  
});

</script>

<style scoped>
</style>