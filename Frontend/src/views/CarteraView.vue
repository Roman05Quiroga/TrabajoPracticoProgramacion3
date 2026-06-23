<script setup>
import { ref, onMounted } from 'vue'
import api from '../services/api'

const cartera = ref([])

onMounted(async () => {

  const usuario = JSON.parse(
    localStorage.getItem('usuario')
  )

  const respuesta = await api.get(
    `/Transaccion/Cartera/${usuario.id}`
  )

  cartera.value = respuesta.data.filter(
    c => c.cantidad > 0
  )
})
</script>

<template>

<div class="cartera-container">

    <h1>Mi Cartera</h1>

    <div class="cartera-grid">

        <div
            class="cripto-card"
            v-for="item in cartera"
            :key="item.simbolo"
        >

            <div class="cripto-header">

                <h2>
                    {{ item.simbolo }}
                </h2>

            </div>

            <div class="cripto-info">

                <span>Cantidad</span>

                <strong>
                    {{ item.cantidad }}
                </strong>

            </div>

        </div>

    </div>

</div>

</template>

<style src="../assets/css/cartera.css"></style>