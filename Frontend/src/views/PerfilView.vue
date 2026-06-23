<script setup>
import { ref, onMounted } from 'vue'
import api from '../services/api'
import { useRouter } from 'vue-router'

const router = useRouter()

const usuario = ref({
    id: 0,
    nombre: '',
    apellido: '',
    email: '',
    dni: ''
})

onMounted(() => {

    const usuarioStorage =
        JSON.parse(
            localStorage.getItem('usuario')
        )

    usuario.value = usuarioStorage
})

const guardarCambios = async () => {

    try {

        await api.put(
            `/Usuarios/${usuario.value.id}`,
            usuario.value
        )

        localStorage.setItem(
            'usuario',
            JSON.stringify(usuario.value)
        )

        alert('Perfil actualizado')
window.location.reload()
    }
    catch(error){

        console.error(error)

        alert('Error al actualizar')
    }
}

const eliminarCuenta = async () => {

    const confirmar = confirm(
        '¿Seguro que desea eliminar su cuenta?'
    )

    if(!confirmar) return

    try{

        await api.delete(
            `/Usuarios/${usuario.value.id}`
        )

        localStorage.removeItem('usuario')

        alert('Cuenta eliminada')

        router.push('/login')
        window.location.reload()

    }
    catch(error){

        console.error(error)

        alert('Error al eliminar')
    }
}
</script>

<template>

<div class="perfil-container">

    <div class="perfil-card">

        <h1>Mi Perfil</h1>

        <label>Nombre</label>

        <input
            v-model="usuario.nombre"
        >

        <label>Apellido</label>

        <input
            v-model="usuario.apellido"
        >

        <label>Email</label>

        <input
            v-model="usuario.email"
        >

        <label>DNI</label>

        <input
            v-model="usuario.dni"
        >

        <div class="botones">

            <button
                class="btn-guardar"
                @click="guardarCambios"
            >
                Guardar Cambios
            </button>

            <button
                class="btn-eliminar"
                @click="eliminarCuenta"
            >
                Eliminar Cuenta
            </button>

        </div>

    </div>

</div>

</template>

<style src="../assets/css/perfil.css"></style>