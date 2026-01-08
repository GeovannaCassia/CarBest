export default function useVeiculos (entity){
    const URL = `http://localhost:5216/api/${entity}`;

    const getAll = async () => {
        return await $fetch(`${URL}`);
    }

    const getById = async (id) => {
        return await $fetch(`${URL}/${id}`);
    }

    const create = async (data) => {
        return await $fetch(URL, {
            method: 'POST',
            body: data
        });
    }

    const update = async (id, data) => {
        return await $fetch(`${URL}/${id}`, {
            method: 'PUT',
            body: data
        });
    }

    const remove = async (id) => {
        return await $fetch(`${URL}/${id}`, {
            method: 'DELETE'
        });
    }

    return {
        getAll,
        getById,
        create,
        update,
        remove
    }
}