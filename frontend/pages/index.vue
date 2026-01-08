<template>
    <main>
        <NuxtImg
            src="../public/img/logo.png"
            alt="Logo"
            width="400"
            height="400"
            class="mx-auto my-10"
        /> 
        
        <section class="mx-5 flex flex-wrap gap-6 mb-10">
            <Cards 
                v-for="item in items"  
                :key="item.id" 
                :item="item" />
        </section>
    </main>
</template>

<script setup lang="ts">
import Cards from '@/components/Cards.vue'

const consultas = [
    {   
        id: 'Veiculo',
        logo: 'img/carro-icon.png',
        nome: 'Veículos',
        descricao: 'Gerencie os veículos cadastrados no sistema, incluindo informações como modelo, placa e proprietário.'
    },
    {
        id: 'Cliente',
        logo: 'img/cliente-icon.png',
        nome: 'Clientes',
        descricao: 'Gerencie os clientes do estacionamento, armazenando dados pessoais e histórico de uso.'
    },
    {
        id: 'Fabricante',
        logo: 'img/fabricante-icon.png',
        nome: 'Fabricante',
        descricao: 'Gerencie os fabricantes dos veículos disponíveis para locação.'
    },
    {
        id: 'Funcionario',
        logo: 'img/funcionario-icon.png',
        nome: 'Funcionários',
        descricao: 'Gerencie os funcionários que trabalha na locadora, incluindo suas funções e locações realizadas.'
    },
    {
        id: 'Aluguel',
        logo: 'img/aluguel-icon.png',
        nome: 'Aluguéis',
        descricao: 'Gerencie os aluguéis realizados, incluindo datas, veículos alugados e clientes.'
    }
];

const Filtros = [
    {
        id:'detalhes',
        entity: 'Aluguel',
        logo: 'img/aluguel-icon.png',
        nome: 'Alugueis com Veiculos e clientes',
        descricao: 'Filtre os alugueis com base nos veiculos e clientes relacionados.'
    },
    {
        id:'fabricantes-veiculos-alugados',
        entity: 'Fabricante',
        logo: 'img/fabricante-icon.png',
        nome: 'Fabricantes com veiculos alugados',
        descricao: 'Filtre os fabricantes com base nos seus veiculos alugados.'
    },
    {
        id:'clientes-e-alugueis',
        entity: 'Cliente',
        logo: 'img/cliente-icon.png',
        nome: 'Clientes e seus alugueis',
        descricao: 'Filtre os clientes com base nos seus alugueis realizados.'
    },
    {
        id:'com-alugueis',
        entity: 'Funcionario',
        logo: 'img/funcionario-icon.png',
        nome: 'Funcionarios com os seus alugueis vendidos',
        descricao: 'Filtre os funcionarios com base nos alugueis que eles venderam.'
    },
    {
        id:'com-fabricante',
        entity: 'Veiculo',
        logo: 'img/carro-icon.png',
        nome: 'Veiculos por fabricante',
        descricao: 'Filtre os veiculos com base no fabricante.'
    }
];

let items =  ref(consultas);
const bus = useGlobalBus();

bus.on((event) => {
    if (event === 'FiltrosToggle') {
        items.value = Filtros
    }
    else if (event === 'ConsultasToggle') {
        items.value = consultas
    }
});

definePageMeta({
    layout: 'home'
});

</script>

<style scoped>
</style>