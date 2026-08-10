import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/authStore'

import HomeView from '../views/HomeView.vue'
import LoginView from '../views/LoginView.vue'
import PetsView from '../views/PetsView.vue'
import BookingsView from '../views/BookingsView.vue'
import ProviderSchedulesView from '../views/ProviderSchedulesView.vue'
import ProviderDashboardView from '../views/ProviderDashboardView.vue'
import AdminView from '../views/AdminView.vue'

const routes = [
  { path: '/', name: 'home', component: HomeView },
  { path: '/login', name: 'login', component: LoginView },
  { path: '/dashboard', name: 'dashboard', component: ProviderDashboardView, meta: { requiresAuth: true } },
  { path: '/pets', name: 'pets', component: PetsView, meta: { requiresAuth: true } },
  { path: '/bookings', name: 'bookings', component: BookingsView, meta: { requiresAuth: true } },
  { path: '/schedules', name: 'schedules', component: ProviderSchedulesView, meta: { requiresAuth: true } },
  { path: '/admin', name: 'admin', component: AdminView, meta: { requiresAuth: true, requiresAdmin: true } }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()
  if (to.meta.requiresAuth && !authStore.isAuthenticated()) {
    next({ name: 'login' })
  } else if (to.meta.requiresAdmin && !authStore.isAdmin()) {
    next({ name: 'home' })
  } else {
    next()
  }
})

export default router
