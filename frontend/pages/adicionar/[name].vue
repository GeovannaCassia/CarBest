<template>
    <div class="w-[40%] h-[70px] rounded-full flex items-center justify-center bg-[#DD97D0] text-white p-5 mx-auto">
        <h1 class="text-3xl font-bold">Adicionar {{ namePage }}</h1>
    </div>

    <section>
        <Veiculo 
            v-if="namePage === 'Veiculo'"
            modo="Adicionar"
         />
        <Cliente 
            v-else-if="namePage === 'Cliente'" 
            modo="Adicionar"
        />
        <Fabricante 
            v-else-if="namePage === 'Fabricante'"
            modo="Adicionar"
        />
        <Funcionario 
            v-else-if="namePage === 'Funcionario'" 
            modo="Adicionar"
        />
        <Aluguel 
            v-else-if="namePage === 'Aluguel'" 
            modo="Adicionar"
        />
    </section>
</template>

<script setup lang="ts">
import Veiculo from '~/components/editar-adicionar/Veiculo.vue';
import Cliente from '~/components/editar-adicionar/Cliente.vue';
import Fabricante from '~/components/editar-adicionar/Fabricante.vue';
import Funcionario from '~/components/editar-adicionar/Funcionario.vue';
import Aluguel from '~/components/editar-adicionar/Aluguel.vue';

const namePage = useRoute().params.name as string;
</script>