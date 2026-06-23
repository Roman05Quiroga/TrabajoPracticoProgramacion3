

import { createRouter, createWebHistory } from 'vue-router'

import IniciarSesionView from '../views/IniciarSesion.vue'
import RegistrarseView from '../views/RegistrarseView.vue'
import CriptoView from '../views/CriptoView.vue'
import HomeView from '../views/HomeView.vue'
import CarteraView from '../views/CarteraView.vue'
import HistorialView from '../views/HistorialView.vue'
import PerfilView from '../views/PerfilView.vue'


const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/register',
      component: RegistrarseView
    },
    {
      path: '/login',
      name: 'Login',
      component: IniciarSesionView
    },
    {
      path: "/perfil",
      name:'Perfil',
      component: PerfilView
    },
    {
      path: '/Home',
      name: 'Home',
      component: HomeView
    },
    {
      path: '/cripto',
      name:'cripto',
      component: CriptoView
    },
    {
    path: '/cartera',
    name: 'cartera',
    component: CarteraView
    },
    {
    path: '/historial',
    name: 'Historial',
    component: HistorialView
    }
  ],
})

export default router
