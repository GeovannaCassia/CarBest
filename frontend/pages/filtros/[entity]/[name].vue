<template>
    <div class="w-[60%] h-[70px] rounded-full flex items-center justify-center bg-[#DD97D0] text-white p-5 mx-auto">
        <h1 class="text-3xl font-bold">{{ title }}</h1>
    </div>

    <section class="mt-10 mx-5">
        <ListarCardsFiltros
            v-if="modo == 'lista'"
            v-for="item in items"
            :key="item.Titulo"
            :items="item"
        />
    </section>

    <section class="m-5 grid grid-cols-1 sm:grid-cols-2">
        <cards
            v-if="modo == 'cards'"
            v-for="item in items"
            :key="item.nome"
            :items="item"
        />
    </section>
</template>

<script setup lang="ts">
import ListarCardsFiltros from '~/components/ListarCardsFiltros.vue';
import cards from '~/components/CardsFiltros.vue';
import useAPI from '~/composables/useAPI';

const namePage = useRoute().params.name as string;
const entityPage = useRoute().params.entity as string;

const { getAll } = useAPI(`${entityPage}/${namePage}`);

let titleMap: Record<string, string> = {
    'detalhes': 'Alugueis com veiculos e clientes',
    'fabricantes-veiculos-alugados': 'Fabricantes com veículos alugados',
    'clientes-e-alugueis': 'Clientes e seus Aluguéis',
    'com-alugueis': 'Funcionários com os seus Aluguéis Vendidos',
    'com-fabricante': 'Veículos com Fabricante'
};

const title = titleMap[namePage] || 'Filtros';

const data = await getAll();

let items: Array<any> = [];
let modo=ref('lista');
console.log(data);
console.log('items', items);


if(entityPage === 'Funcionario') {
    items = data.map(item => ({
        Info: item.cargo,
        Titulo: item.funcionarioNome,
        cards: item.alugueis.map(a => ({
            icon: 'img/funcionario-icon.png',
            nome: `Aluguel #${a.id}`,
            Info1: `Retirada: ${a.dataDeRetirada}`,
            Info2: `Devolução: ${a.dataDeDevolucao}`,
            Info3: `ID Funcionário: ${item.funcionarioId}`,
            Custo: `R$ ${a.custoTotal},00`
        }))
    }));
}

else if(entityPage === 'Cliente') {
    items = data.map(item => ({
        Info: item.cpf,
        Titulo: item.nomeCompleto,
        cards: item.alugueis?.map(a => ({
            icon: 'img/cliente-icon.png',
            nome: `Aluguel #${a.id}`,
            Info1: `Retirada: ${a.dataDeRetirada}`,
            Info2: `Devolução: ${a.dataDeDevolucao}`,
            Info3: `ID Funcionário: ${item.funcionarioId}`,
            Custo: `R$ ${a.custoTotal},00`
        }))
    }));
}

else if(entityPage === 'Aluguel') {
    modo.value = 'cards';
    items = data.map(a => ({
            icon: 'img/aluguel-icon.png',
            nome: `${a.cliente}`,
            titulo: `${a.veiculo}`,
            Info1: `Retirada: ${a.dataInicio}`,
            Info2: `Devolução: ${a.dataFim}`,
            Info3: '',
            Custo: `R$ ${a.valorTotal},00`
    }))
}

else if(entityPage === 'Fabricante') {
    modo.value = 'cards';
    items = data.map(a => ({
            icon: 'img/fabricante-icon.png',
            nome: `ID do cliente:${a.clienteId}`,
            titulo: `${a.fabricante}`,
            Info1: `${a.veiculo}`,
            Info2: `Retirada: ${a.dataAluguel}`,
            Info3: '',
            Custo: ''
    }))
}

else if(entityPage === 'Veiculo') {
    modo.value = 'cards';
    items = data.map(a => ({
            icon: 'img/carro-icon.png',
            nome: `${a.fabricante}`,
            titulo: `${a.modelo}`,
            Info1: `${a.anoDeFabricacao}`,
            Info2: '',
            Info3: '',
            Custo: ''
    }))
}

</script>

