<template>
  <v-app>
    <!-- Navigation Drawer for Mobile -->
    <v-navigation-drawer v-model="drawer" temporary v-if="authStore.isAuthenticated()">
      <v-list nav>
        <v-list-item v-if="!authStore.isProvider() && !authStore.isAdmin()" to="/pets" prepend-icon="mdi-paw" title="Mascotas" @click="drawer = false"></v-list-item>
        <v-list-item v-if="authStore.isProvider()" to="/dashboard" prepend-icon="mdi-view-dashboard" title="Dashboard" @click="drawer = false"></v-list-item>
        <v-list-item v-if="!authStore.isAdmin()" to="/bookings" prepend-icon="mdi-calendar-check" title="Reservas" @click="drawer = false"></v-list-item>
        <v-list-item v-if="authStore.isProvider()" to="/schedules" prepend-icon="mdi-clock-outline" title="Mis Horarios" @click="drawer = false"></v-list-item>
        <v-list-item v-if="authStore.isAdmin()" to="/admin" prepend-icon="mdi-shield-account" title="Panel de Control" class="text-secondary font-weight-bold" @click="drawer = false"></v-list-item>
      </v-list>
    </v-navigation-drawer>

    <v-app-bar color="primary" prominent>
      <v-app-bar-nav-icon class="d-md-none" v-if="authStore.isAuthenticated()" @click="drawer = !drawer"></v-app-bar-nav-icon>
      
      <v-toolbar-title class="font-weight-bold text-wrap" style="min-width: fit-content;">
        <v-icon icon="mdi-paw" class="mr-2"></v-icon>
        PetCare Home Services
      </v-toolbar-title>
      
      <v-spacer></v-spacer>

      <div v-if="authStore.isAuthenticated()" class="d-flex align-center">
        <!-- Desktop Links -->
        <div class="d-none d-md-flex">
          <v-btn v-if="!authStore.isProvider() && !authStore.isAdmin()" to="/pets" variant="text" class="mx-1">Mascotas</v-btn>
          <v-btn v-if="authStore.isProvider()" to="/dashboard" variant="text" class="mx-1">Dashboard</v-btn>
          <v-btn v-if="!authStore.isAdmin()" to="/bookings" variant="text" class="mx-1">Reservas</v-btn>
          <v-btn v-if="authStore.isProvider()" to="/schedules" variant="text" class="mx-1">Mis Horarios</v-btn>
          <v-btn v-if="authStore.isAdmin()" to="/admin" variant="text" class="mx-1 font-weight-bold" color="secondary">Panel de Control</v-btn>
        </div>

        <v-btn icon @click="toggleTheme" class="ml-2">
          <v-icon>mdi-theme-light-dark</v-icon>
        </v-btn>

        <v-menu v-if="authStore.user">
          <template v-slot:activator="{ props }">
            <v-btn
              v-bind="props"
              variant="tonal"
              class="mx-2 text-none"
              rounded="pill"
            >
              <span class="d-none d-sm-inline">{{ authStore.user.firstName }} {{ authStore.user.lastName }}</span>
              <v-icon class="d-sm-none" icon="mdi-account-circle"></v-icon>
            </v-btn>
          </template>
          <v-card min-width="250" class="mt-2 rounded-lg" elevation="4">
            <v-card-text class="pa-4">
              <div class="text-subtitle-1 font-weight-bold text-primary">
                {{ authStore.user.firstName }} {{ authStore.user.lastName }}
              </div>
              <div class="text-body-2 text-medium-emphasis mb-4">
                {{ authStore.user.email }}
              </div>
              <v-btn
                variant="text"
                color="primary"
                block
                class="justify-start text-none px-0"
                prepend-icon="mdi-logout"
                @click="logout"
              >
                Cerrar Sesión
              </v-btn>
            </v-card-text>
          </v-card>
        </v-menu>
      </div>
      <div v-else>
        <v-btn icon @click="toggleTheme">
          <v-icon>mdi-theme-light-dark</v-icon>
        </v-btn>
        <v-btn to="/login" variant="outlined" class="mx-2">Login</v-btn>
      </div>
    </v-app-bar>

    <v-main>
      <router-view v-slot="{ Component }">
        <v-fade-transition mode="out-in">
          <component :is="Component" />
        </v-fade-transition>
      </router-view>
    </v-main>

    <v-footer app color="surface">
      <div class="px-4 py-2 text-center w-100">
        {{ new Date().getFullYear() }} — <strong>PetCare Services</strong>
      </div>
    </v-footer>
  </v-app>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useTheme } from 'vuetify'
import { useAuthStore } from './stores/authStore'
import { useRouter } from 'vue-router'

const theme = useTheme()
const authStore = useAuthStore()
const router = useRouter()

const drawer = ref(false)

const toggleTheme = () => {
  theme.global.name.value = theme.global.current.value.dark ? 'light' : 'dark'
}

const logout = () => {
  authStore.logout()
  drawer.value = false
  router.push('/login')
}
</script>

<style>
body {
  font-family: 'Outfit', sans-serif;
}
.v-toolbar-title {
  font-family: 'Outfit', sans-serif;
  letter-spacing: 0.5px;
}
</style>
