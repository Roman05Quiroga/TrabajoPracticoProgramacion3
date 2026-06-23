<script setup>
import { ref, onMounted } from 'vue'
import api from '../services/api'

const historial = ref([])
const criptos = ref([])

const transaccionEditando = ref(null)

const cargarHistorial = async () => {

  const usuario = JSON.parse(
    localStorage.getItem('usuario')
  )

  const respuesta = await api.get(
    `/Transaccion/Historial/${usuario.id}`
  )

  historial.value = respuesta.data

  const respuestaCriptos =
    await api.get('/Cripto')

  criptos.value =
    respuestaCriptos.data
}

onMounted(() => {
  cargarHistorial()
})

const editar = (item) => {

  transaccionEditando.value = {
    ...item,

    fechatransaccion:
      item.fechatransaccion
        ?.split('T')[0]
  }
}

const guardarEdicion = async () => {

  await api.put(
    `/Transaccion/${transaccionEditando.value.id}`,
    transaccionEditando.value
  )

  transaccionEditando.value = null

  cargarHistorial()
}

const cancelarEdicion = () => {

  transaccionEditando.value = null
}

const eliminar = async (id) => {

  const confirmar = confirm(
    '¿Desea eliminar esta transacción?'
  )

  if (!confirmar) return

  await api.delete(
    `/Transaccion/${id}`
  )

  cargarHistorial()
}
</script>

<template>

<div class="historial-container">

  <div class="historial-card">

    <h1>Historial de Transacciones</h1>

    <div
      v-if="transaccionEditando"
      class="editar-box"
    >

      <h3>Editar Transacción</h3>

      <label>Criptomoneda</label>

      <select
        v-model="transaccionEditando.criptoID"
      >
        <option
          v-for="cripto in criptos"
          :key="cripto.id"
          :value="cripto.id"
        >
          {{ cripto.nombre }}
        </option>
      </select>

      <label>Tipo de Operación</label>

      <select
        v-model="transaccionEditando.tipo"
      >
        <option value="compra">
          Compra
        </option>

        <option value="venta">
          Venta
        </option>
      </select>

      <label>Cantidad</label>

      <input
        type="number"
        min="1"
        v-model="transaccionEditando.cantidad"
      >

      <label>Fecha</label>

      <input
        type="date"
        v-model="transaccionEditando.fechatransaccion"
      >

      <div class="editar-botones">

        <button
          class="btn-guardar"
          @click="guardarEdicion"
        >
          Guardar
        </button>

        <button
          class="btn-cancelar"
          @click="cancelarEdicion"
        >
          Cancelar
        </button>

      </div>

    </div>

    <table>

      <thead>

        <tr>
          <th>Cripto</th>
          <th>Tipo</th>
          <th>Cantidad</th>
          <th>Precio</th>
          <th>Fecha</th>
          <th>Acciones</th>
        </tr>

      </thead>

      <tbody>

        <tr
          v-for="item in historial"
          :key="item.id"
        >

          <td>{{ item.simbolo }}</td>

          <td>

            <span
              :class="
                item.tipo === 'compra'
                ? 'badge-compra'
                : 'badge-venta'
              "
            >
              {{ item.tipo }}
            </span>

          </td>

          <td>{{ item.cantidad }}</td>

          <td>
            ${{ item.precio }}
          </td>

          <td>
            {{
              new Date(
                item.fechatransaccion
              ).toLocaleDateString()
            }}
          </td>

          <td>

            <button
              class="btn-editar"
              @click="editar(item)"
            >
              Editar
            </button>

            <button
              class="btn-eliminar"
              @click="eliminar(item.id)"
            >
              Eliminar
            </button>

          </td>

        </tr>

      </tbody>

    </table>

  </div>

</div>

</template>

<style src="../assets/css/historial.css"></style>