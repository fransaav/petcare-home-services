<template>
  <v-container class="fill-height">
    <v-row align="center" justify="center">
      <v-col cols="12" md="8" class="text-center">
        <h1 class="text-h2 font-weight-bold mb-4 text-primary">
          El Mejor Cuidado para tu Mascota
        </h1>
        <p class="text-h5 text-medium-emphasis mb-8">
          Peluquería, veterinaria, paseos y guardería. Todo en un solo lugar.
        </p>
        <v-btn
          color="secondary"
          size="x-large"
          to="/login"
          prepend-icon="mdi-rocket-launch"
          class="text-none font-weight-bold"
        >
          Comenzar Ahora
        </v-btn>
      </v-col>
    </v-row>
    
    <v-row class="mt-12" justify="center">
      <v-col cols="12" sm="6" md="3" v-for="(feature, i) in features" :key="i">
        <v-card class="h-100 text-center py-6 hover-card" variant="elevated">
          <v-icon :icon="feature.icon" size="64" color="primary" class="mb-4"></v-icon>
          <h3 class="text-h6 font-weight-bold mb-2">{{ feature.title }}</h3>
          <p class="text-body-2 text-medium-emphasis px-4">{{ feature.description }}</p>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup lang="ts">
import { ref } from 'vue'

const features = ref([
  {
    icon: 'mdi-scissors-cutting',
    title: 'Peluquería',
    description: 'Los mejores cortes y baños para que tu mascota luzca increíble.'
  },
  {
    icon: 'mdi-hospital-box',
    title: 'Veterinaria',
    description: 'Atención médica general y a domicilio con profesionales.'
  },
  {
    icon: 'mdi-dog-service',
    title: 'Paseos',
    description: 'Paseadores certificados para la energía de tu mascota.'
  },
  {
    icon: 'mdi-home-heart',
    title: 'Guardería',
    description: 'Un lugar seguro y divertido cuando no estás en casa.'
  }
])
</script>

<style scoped>
.hover-card {
  transition: transform 0.3s ease, box-shadow 0.3s ease;
}
.hover-card:hover {
  transform: translateY(-10px);
  box-shadow: 0 12px 24px rgba(0,0,0,0.2) !important;
}
</style>
