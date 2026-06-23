<script setup>
import logo from '../assets/img/logo.png'

import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const usuario = ref(null)

onMounted(() => {
    usuario.value = JSON.parse(
        localStorage.getItem('usuario')
    )
})

const cerrarSesion = () => {

    localStorage.removeItem('usuario')

    usuario.value = null

    router.push('/login')
}
</script>

<template>

<nav class="navbar">

    <!-- Logo + Nombre -->

    <router-link
        to="/cripto"
        class="logo-container"
    >

        <img
            :src="logo"
            alt="CriptoBros"
            class="logo-img"
        >

        <h2 class="logo">
            CriptoBros
        </h2>

    </router-link>

    <!-- Menú -->

    <div class="links">

        <router-link to="/cripto">
            Mercado
        </router-link>

        <router-link to="/cartera">
            Cartera
        </router-link>

        <router-link to="/historial">
            Historial
        </router-link>

    </div>

    <!-- Usuario logueado -->

    <div
        v-if="usuario"
        class="usuario-info"
    >

        <router-link
            to="/perfil"
            class="usuario-link"
        >
            Hola {{ usuario.nombre }}
        </router-link>

        <button
            class="btn-salir"
            @click="cerrarSesion"
        >
            Salir
        </button>

    </div>

    <!-- Usuario NO logueado -->

    <div
        v-else
        class="usuario-info"
    >

        <router-link
            to="/login"
            class="btn-login"
        >
            Iniciar Sesión
        </router-link>

    </div>

</nav>

</template>

<style src="../assets/css/navbar.css"></style>