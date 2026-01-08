<template>
    <section class="flex flex-col items-center mt-[50px]">
        <div v-if="modo == 'Editar'">
            <label for="">ID do Cliente</label>
            <div class="input-falso">{{ id }}</div>
        </div>

        <div>
            <label for="">CPF</label>
            <input type="text" v-model="cpf">
        </div>

        <div>
            <label for="">Nome Completo</label>
            <input type="text" v-model="nome">
        </div>

        <div>
            <label for="">Email</label>
            <input type="text" v-model="email">
        </div>

        <div>
            <label for="">Telefone</label>
            <input type="text" v-model="telefone">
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
const { create, update } = useAPI('Cliente');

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

let cpf = '';
let nome = '';
let telefone = '';
let email = '';

function salvar() {
    if (modo === 'Adicionar') {
        const body = {
            cpf: cpf,
            nomeCompleto: nome,
            email: email,
            telefone: telefone,
        }
        
        create(body);

        alert('Cliente adicionado com sucesso!');
        router.push('/consultas/Cliente');
    }
    else if (modo === 'Editar') {
        const body = {
            id: id,
            cpf: cpf,
            nomeCompleto: nome,
            email: email,
            telefone: telefone,
        }

        update(id, body);
        alert('Cliente atualizado com sucesso!');
        router.push('/consultas/Cliente');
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