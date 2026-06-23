<script setup>
import { ref, onMounted, computed } from 'vue'
import api from '../services/api'

const criptos = ref([])

const accion = ref('compra')
const criptoSeleccionada = ref('')
const cantidad = ref(1)

const fechaSeleccionada = ref(
  new Date().toISOString().split('T')[0]
)

onMounted(async () => {
  try {

    const respuesta = await api.get('/Cripto/Precios')

    criptos.value = respuesta.data

    if (criptos.value.length > 0) {
      criptoSeleccionada.value =
        criptos.value[0].simbolo
    }

  }
  catch(error){
    console.error(error)
  }
})

const obtenerCriptoSeleccionada = () => {
  return criptos.value.find(
    c => c.simbolo === criptoSeleccionada.value
  )
}

const totalOperacion = computed(() => {

  const cripto = obtenerCriptoSeleccionada()

  if (!cripto) return 0

  return cripto.precio * cantidad.value
})

const realizarOperacion = async () => {
  try {

    const usuario = JSON.parse(
      localStorage.getItem('usuario')
    )

    await api.post('/Transaccion', {
      usuarioID: usuario.id,
      simbolo: criptoSeleccionada.value,
      accion: accion.value,
      cantidad: cantidad.value,
      precio: obtenerCriptoSeleccionada().precio,
      fechatransaccion: fechaSeleccionada.value
    })

    alert('Operación realizada correctamente')

  }
  catch(error){
    console.error(error)
    alert('Error al realizar operación')
  }
}
</script>

<template>

<div class="cripto-container">

  <div class="operacion-card">

    <h2>Nueva Operación</h2>

    <label>Acción</label>

    <select v-model="accion">
      <option value="compra">
        Comprar
      </option>

      <option value="venta">
        Vender
      </option>
    </select>

    <label>Criptomoneda</label>

    <select v-model="criptoSeleccionada">

      <option
        v-for="cripto in criptos"
        :key="cripto.simbolo"
        :value="cripto.simbolo"
      >
        {{ cripto.nombre }}
      </option>

    </select>

    <label>Cotización actual</label>

    <input
      :value="'$' + (obtenerCriptoSeleccionada()?.precio || 0)"
      readonly
    >

    <label>Cantidad</label>

    <input
      type="number"
      min="1"
      v-model="cantidad"
    >

    <label>Fecha de la transacción</label>

    <input
      type="date"
      v-model="fechaSeleccionada"
    >

    <label>Total</label>

    <input
      :value="'$' + totalOperacion.toFixed(2)"
      readonly
    >

    <button @click="realizarOperacion">
      Confirmar Operación
    </button>

  </div>

  <div class="tabla-card">

    <h1>Mercado Cripto</h1>

    <table>

      <thead>
        <tr>
          <th>Nombre</th>
          <th>Símbolo</th>
          <th>Precio USD</th>
        </tr>
      </thead>

      <tbody>

        <tr
          v-for="cripto in criptos"
          :key="cripto.simbolo"
        >
          <td>{{ cripto.nombre }}</td>
          <td>{{ cripto.simbolo }}</td>
          <td>${{ cripto.precio }}</td>
        </tr>

      </tbody>

    </table>

  </div>

</div>

</template>

<style src="../assets/css/criptos.css"></style>