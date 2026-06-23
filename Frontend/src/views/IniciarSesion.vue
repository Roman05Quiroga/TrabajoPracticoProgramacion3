
<script setup>
import { ref } from 'vue'
    import {useRouter} from 'vue-router'
  const router = useRouter()
  import api from '../services/api'

const usuariologin = ref({
  email: '',
  contrasenia: ''
})

const login = async () => {
  try {
    const respuesta = await api.post('/Usuarios/Login', usuariologin.value)


    localStorage.setItem(
        'usuario',
        JSON.stringify(respuesta.data)
    )

    window.location.href = '/cripto'

    router.push('/cripto')
  }
  catch(error){
    console.error(error)
    alert('Nombre o Email Incorrectos!')
  }
}
</script>

<template>

<div class="login-container">

    <div class="login-card">

        <div class="lado-izquierdo">

            <h1>Bienvenido a CriptoBros</h1>

            <p>
                Inicia sesión y continúa gestionando
                tu cartera de criptomonedas.
            </p>

        </div>

        <div class="lado-derecho">

            <h2>Iniciar Sesión</h2>

            <input
                v-model="usuariologin.email"
                type="email"
                placeholder="Email"
            >

            <input
                v-model="usuariologin.contrasenia"
                type="password"
                placeholder="Contraseña"
            >

            <button @click="login">
                Iniciar Sesión
            </button>

            <router-link
                class="login-link"
                to="/register"
            >
                ¿No tenes cuenta? Registrarse
            </router-link>

        </div>

    </div>

</div>

</template>

<style src="../assets/css/login.css"></style>