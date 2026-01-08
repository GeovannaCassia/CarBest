<template>
    <section class="flex justify-center gap-10 mt-[50px] mx-10">

    <!-- Coluna 1 -->
    <section class="w-1/2 flex flex-col gap-4">
        <div v-if="modo == 'Editar'">
            <label>ID do Aluguel</label>
            <div class="input-falso">{{ id }}</div>
        </div>

        <div>
            <label>ID do Cliente</label>
            <input type="text" v-model="idCliente">
        </div>

        <div>
            <label>ID do veículo</label>
            <input type="text" v-model="idVeiculo">
        </div>

        <div>
            <label>ID do Funcionário</label>
            <input type="text" v-model="idFuncionario">
        </div>

        <div>
            <label>Data de Retirada</label>
            <input type="text" v-model="dataRetirada">
        </div>
    </section>


    <!-- Coluna 2 -->
    <section class="w-1/2 flex flex-col gap-4">
        <div>
            <label>Data de Devolução</label>
            <input type="text" v-model="dataDevolucao">
        </div>

        <div>
            <label>KM Inicial</label>
            <input type="text" v-model="kmInicial">
        </div>

        <div>
            <label>KM Final</label>
            <input type="text" v-model="kmFinal">
        </div>

        <div>
            <label>Custo Diário</label>
            <input type="text" v-model="custoDiario">
        </div>

        <div>
            <label>Custo Total</label>
            <input type="text" v-model="custoTotal">
        </div>
    </section>

</section>

<div class="mt-5 flex justify-center">
    <button class="w-[150px] h-[50px] bg-[#BC4EA7] rounded-full text-white text-2xl" @click="salvar">Salvar</button>
</div>
</template>

<script setup lang="ts">
import useAPI from '@/composables/useAPI';
import { useRouter } from 'vue-router';

const router = useRouter();
const { create, update } = useAPI('Aluguel');

const props = defineProps({
    id: {
        type: String,
        required: false
    },
    modo: {
        type: String,
        required: true
    } 
});

const id = props.id;
const modo = props.modo;

let idVeiculo = '';
let idCliente = '';
let idFuncionario = '';
let dataRetirada = '';
let dataDevolucao = '';
let kmInicial = '';
let kmFinal = '';
let custoDiario = '';
let custoTotal = '';

function salvar() {
    if (modo === 'Adicionar') {
        const body = {
            idCliente: Number(idCliente),
            idVeiculo: Number(idVeiculo),
            idFuncionario: Number(idFuncionario),
            dataDeRetirada: dataRetirada,
            dataDeDevolucao: dataDevolucao ,
            kmInicial: Number(kmInicial),
            kmFinal: Number(kmFinal),
            custoDiario: Number(custoDiario),
            custoTotal: Number(custoTotal),
        }
        
        console.log(body);
        
        create(body);

        alert('Aluguel adicionado com sucesso!');
        // router.push('/consultas/Aluguel');
    }
    else if (modo === 'Editar') {
        const body = {
            id: id,
            idCliente: idCliente,
            idVeiculo: idVeiculo,
            idFuncionario: idFuncionario,
            dataDeRetirada: dataRetirada,
            dataDeDevolucao: dataDevolucao,
            kmInicial: kmInicial,
            kmFinal: kmFinal,
            custoDiario: custoDiario,
            custoTotal: custoTotal,
        }

        update(id, body);
        alert('Aluguel atualizado com sucesso!');
        router.push('/consultas/Aluguel');
    }
}
</script>

<style scoped>
.input-falso, input {
    display: block;
    background-color: white;
    margin-bottom: 15px;
    border: 1px solid #ccc;
    border-radius: 20px;
    padding: 12px;
    width: 700px; ;
    box-sizing: border-box;
}

label {
    margin-bottom: 5px;
    display: block;
    color: #BC4EA7;
}
</style>