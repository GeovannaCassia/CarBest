<template>
    <div class="w-[50%] h-[70px] rounded-full flex items-center justify-center bg-[#DD97D0] text-white p-5 mx-auto">
        <h1 class="text-3xl font-bold">Atualizar cadastro de {{ namePage }} (ID: {{ id }})</h1>
    </div>

    <section>
        <Veiculo 
            v-if="namePage === 'Veiculo'"
            modo="Editar"            
            :id="id"
        />

        <Cliente 
            v-else-if="namePage === 'Cliente'"
            modo="Editar"            
            :id="id" 
        />

        <Fabricante 
            v-else-if="namePage === 'Fabricante'" 
            modo="Editar"            
            :id="id"
        />

        <Funcionario 
            v-else-if="namePage === 'Funcionario'" 
            modo="Editar"            
            :id="id"
        />

        <Aluguel 
            v-else-if="namePage === 'Aluguel'" 
            modo="Editar"
            :id="id"
        />
    </section>
</template>

<script setup lang="ts">
import Veiculo from '@/components/editar-adicionar/Veiculo.vue';
import Cliente from '@/components/editar-adicionar/Cliente.vue';
import Fabricante from '@/components/editar-adicionar/Fabricante.vue';
import Funcionario from '@/components/editar-adicionar/Funcionario.vue';
import Aluguel from '@/components/editar-adicionar/Aluguel.vue';

const namePage = useRoute().params.name as string;
const id = useRoute().params.id as string;
</script>