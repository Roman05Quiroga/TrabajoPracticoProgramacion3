<script setup>
import { ref } from 'vue'
import api from '../services/api'
import { useRouter } from 'vue-router'

const router = useRouter()

const usuario = ref({
  nombre: '',
  apellido: '',
  email: '',
  password: '',
  dni: ''
})

const registrar = async () => {
  try {

    const respuesta = await api.post(
      '/Usuarios',
      usuario.value
    )

    localStorage.setItem(
      'usuario',
      JSON.stringify(respuesta.data)
    )

    window.location.href = '/cripto'

  }
  catch(error){
    console.error(error)
    alert('Error al registrar usuario')
  }
}
</script>

<template>

<div class="registro-container">

    <div class="registro-card">

        <div class="lado-izquierdo">

            <h1>Únete a CriptoBros</h1>

            <p>
                Crea tu cuenta y comienza a invertir
                en criptomonedas de forma sencilla.
            </p>

        </div>

        <div class="lado-derecho">

            <h2>Crear cuenta</h2>

            <input
              v-model="usuario.nombre"
              placeholder="Nombre"
            >

            <input
              v-model="usuario.apellido"
              placeholder="Apellido"
            >

            <input
              v-model="usuario.email"
              placeholder="Email"
            >

            <input
              v-model="usuario.password"
              type="password"
              placeholder="Password"
            >

            <input
              v-model="usuario.dni"
              placeholder="DNI"
            >

            <button @click="registrar">
              Registrarse
            </button>

            <router-link
              class="login-link"
              to="/login"
            >
              ¿Ya tienes cuenta? Iniciar Sesión
            </router-link>

        </div>

    </div>

</div>

</template>

<style src="../assets/css/registrarse.css"></style>