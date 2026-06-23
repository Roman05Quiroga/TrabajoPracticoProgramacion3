<script setup>
import { ref, onMounted } from 'vue'
import api from '../services/api'

const usuarios = ref([])

onMounted(async () => {
  try {
    const response = await api.get('/Usuarios')
    usuarios.value = response.data
  }
  catch(error){
    console.error(error)
  }
})
</script>

<template>
  <div>
    <h1>Usuarios</h1>

    <table border="1">
      <thead>
        <tr>
          <th>ID</th>
          <th>Nombre</th>
          <th>Apellido</th>
          <th>Email</th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="usuario in usuarios" :key="usuario.id">
          <td>{{ usuario.id }}</td>
          <td>{{ usuario.nombre }}</td>
          <td>{{ usuario.apellido }}</td>
          <td>{{ usuario.email }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>