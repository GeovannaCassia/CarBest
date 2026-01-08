<template>
    <section>
            <div class="w-[40%] h-[70px] rounded-full flex items-center justify-center bg-[#DD97D0] p-5 mx-auto">
                <h1 class="text-3xl font-bold text-white">{{ namePage }} #{{ id }}</h1>
            </div>

            <section class="flex items-center">
                <div class="bg-white h-[400px] w-[400px] rounded-xl ml-[100px] mr-[50px] mt-10 flex flex-col items-center justify-center shadow-lg">
                    <NuxtImg
                        :src="namePage === 'Aluguel' ? '/img/coloridos/alugueis.png' : `/img/coloridos/${namePage.toLowerCase()}s.png`"
                        :alt="`${namePage} Logo`"
                        width="300"
                        height="300"
                        class=""
                    />
                </div>

                <div class="mx-3 w-[900px] h-[400px] mt-10 flex flex-col justify-center shadow-lg p-10 rounded-lg bg-[#FFEFFF]">
                    <p v-if="itemInfo.Info1" class="text-[#BC4EA7]">{{ itemInfo.Info1 }}</p>
                    <h1 class="text-5xl my-[20px]">{{ itemInfo.Titulo }}</h1>
                    <p class="text-2xl text-[#DD97D0]">{{ itemInfo.Info2 }}</p>
                    <p class="my-[20px]" v-html="itemInfo.Adicional "></p>
                    <div class="flex items-center justify-between">
                        <p class="text-xl bg-white rounded-lg p-3 w-[40%] text-center">{{ itemInfo.Info3 }}</p>
                        <p v-if="itemInfo.Info4" class="text-xl bg-[#BC4EA7] rounded-lg p-3 w-[40%] text-center text-white">{{ itemInfo.Info4 }}</p>
                    </div>
                </div>
            </section>
    </section>
</template>

<script setup lang="ts">
import useAPI from '@/composables/useAPI';

const namePage = useRoute().params.entity as string;
const id = useRoute().params.id as string;
const { getById } = useAPI(namePage);

const data = await getById(id);

console.log(data);

let itemInfo = {
    Info1: '',
    Titulo: '',
    Info2: '',
    Info3: '',
    Info4: '',
    Adicional: ''
};

if(namePage === 'Veiculo'){
    itemInfo.Info1 = `ID do fabricante: ${data.id}`;
    itemInfo.Titulo = data.modelo;
    itemInfo.Info2 = `Ano de Fabricação: ${data.anoDeFabricacao}`;
    itemInfo.Info3 = `${data.quilometragem} km de quilometragem`;
}

else if(namePage === 'Cliente'){
    itemInfo.Info1 = `CPF: ${data.cpf}`;
    itemInfo.Titulo = data.nomeCompleto;
    itemInfo.Info2 = data.email;
    itemInfo.Info3 = `Telefone: ${data.telefone}`;
} 

else if(namePage === 'Fabricante'){
    itemInfo.Titulo = data.nome;
    itemInfo.Info2 = data.origem;
    itemInfo.Info3 = `Ano de Fundação: ${data.anoDeFundação}`;
} 

else if(namePage === 'Funcionario'){
    itemInfo.Info1 = `CPF: ${data.cpf}`;
    itemInfo.Titulo = data.nome;
    itemInfo.Info2 = data.emailCorporativo;
    itemInfo.Info3 = `Cargo: ${data.cargo}`;
}

else if(namePage === 'Aluguel'){
    itemInfo.Info1 = `ID do Cliente: ${data.idCliente} - ID do Veículo: ${data.idVeiculo} - ID do Funcionário: ${data.idFuncionario}`;
    itemInfo.Titulo = `Aluguel #${data.id}`;
    itemInfo.Info2 = `KM Inicial: ${data.kmInicial} - KM Final: ${data.kmFinal}`;
    itemInfo.Adicional = `Data de Retirada: ${data.dataDeRetirada}<br>Data de Devolução: ${data.dataDeDevolucao}`;
    itemInfo.Info3 = `Custo diário: R$${data.custoDiario}`;
    itemInfo.Info4 = `Custo: R$${data.custoTotal}`;
}

</script>