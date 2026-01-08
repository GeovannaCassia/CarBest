<template>
    <section class="flex flex-col items-center mt-[50px]">
        <div v-if="modo == 'Editar'">
            <label for="">ID do Fabricante</label>
            <div class="input-falso">{{ id }}</div>
        </div>

        <div>
            <label for="">Nome</label>
            <input type="text" v-model="nome">
        </div>

        <div>
            <label for="">Pais de origem</label>
            <input type="text" v-model="paisOrigem">
        </div>

        <div>
            <label for="">Ano de fundação</label>
            <input type="text" v-model="dataFundacao">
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
const { create, update } = useAPI('Fabricante');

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

let nome = '';
let paisOrigem = '';
let dataFundacao = '';

function salvar() {
    if (modo === 'Adicionar') {
        const body = {
            nome: nome,
            origem: paisOrigem,
            anoDeFundação: dataFundacao,
        }
        
        create(body);

        alert('Fabricante adicionado com sucesso!');
        router.push('/consultas/Fabricante');
    }
    else if (modo === 'Editar') {
        const body = {
            id: id,
            nome: nome,
            origem: paisOrigem,
            anoDeFundação: dataFundacao,
        }

        update(id, body);
        alert('Fabricante atualizado com sucesso!');
        router.push('/consultas/Fabricante');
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