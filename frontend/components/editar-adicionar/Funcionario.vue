<template>
     <section class="flex flex-col items-center mt-[50px]">
        <div v-if="modo == 'Editar'">
            <label for="">ID do Funcionario</label>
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
            <label for="">Cargo</label>
            <input type="text" v-model="cargo">
        </div>

        <div>
            <label for="">Email Corporativo</label>
            <input type="text" v-model="emailCorporativo">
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
const { create, update } = useAPI('Funcionario');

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
let cargo = '';
let emailCorporativo = '';

function salvar() {
    if (modo === 'Adicionar') {
        const body = {
            cpf: cpf,
            nome: nome,
            cargo: cargo,
            emailCorporativo: emailCorporativo
        }
        
        create(body);

        alert('Funcionário adicionado com sucesso!');
        router.push('/consultas/Funcionario');
    }
    else if (modo === 'Editar') {
        const body = {
            id: id,
            cpf: cpf,
            nome: nome,
            cargo: cargo,
            emailCorporativo: emailCorporativo
        }

        update(id, body);
        alert('Funcionario atualizado com sucesso!');
        router.push('/consultas/Funcionario');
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