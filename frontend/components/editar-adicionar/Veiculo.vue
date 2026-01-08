<template>
    <section class="flex flex-col items-center mt-[50px]">
        <div v-if="modo == 'Editar'">
            <label for="">ID do veiculo</label>
            <div class="input-falso">{{ id }}</div>
        </div>

        <div>
            <label for="">ID do Fabricante</label>
            <input type="text" v-model="idFabricante">
        </div>

        <div>
            <label for="">Modelo</label>
            <input type="text" v-model="modelo">
        </div>

        <div>
            <label for="">Ano de fabricação</label>
            <input type="text" v-model="ano">
        </div>

        <div>
            <label for="">Quilometragem</label>
            <input type="text" v-model="quilometragem">
        </div>

        <div class="mt-5">
            <button class="w-[150px] h-[50px] bg-[#BC4EA7] rounded-full text-white text-2xl" @click="salvar">Salvar</button>
        </div>
    </section>
</template>

<script setup lang="ts">
import useAPI from '@/composables/useAPI';
import { useRouter } from 'vue-router';

const router = useRouter();
const { create, update } = useAPI('Veiculo');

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

let modelo = '';
let ano = '';
let idFabricante = '';
let quilometragem = '';

function salvar() {
    if (modo === 'Adicionar') {
        const body = {
            modelo: modelo,
            anoDeFabricacao: ano,
            idDFabricante: idFabricante,
            quilometragem: quilometragem,
        }

        create(body);

        alert('Veículo adicionado com sucesso!');
        router.push('/consultas/Veiculo');
    }
    else if (modo === 'Editar') {
        const body = {
            id: id,
            modelo: modelo,
            anoDeFabricacao: ano,
            idDFabricante: idFabricante,
            quilometragem: quilometragem,
        }

        update(id, body);
        alert('Veículo atualizado com sucesso!');
        router.push('/consultas/Veiculo');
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