<template>
  <v-card class="pet-card rounded-xl overflow-hidden h-100" elevation="3">
    <v-img
      height="200"
      :src="imageUrl"
      cover
      class="align-end bg-grey-lighten-2"
    >
      <v-card-title class="text-white text-h5 font-weight-bold" style="background: linear-gradient(to top, rgba(0,0,0,0.8), transparent)">
        {{ pet.name }}
      </v-card-title>
    </v-img>

    <v-card-text class="pt-4">
      <div class="d-flex align-center mb-2">
        <v-icon icon="mdi-paw" color="primary" class="mr-2" size="small"></v-icon>
        <span class="text-subtitle-1">{{ pet.species }} - {{ pet.breed }}</span>
      </div>
      <div class="d-flex align-center mb-2">
        <v-icon icon="mdi-cake-variant" color="secondary" class="mr-2" size="small"></v-icon>
        <span>{{ pet.age }} años</span>
      </div>
      <div class="d-flex align-center mb-2" v-if="pet.specialRequirements">
        <v-icon icon="mdi-alert-circle-outline" color="warning" class="mr-2" size="small"></v-icon>
        <span class="text-caption">{{ pet.specialRequirements }}</span>
      </div>
      
      <v-chip
        :color="pet.hasVaccinationRecord ? 'success' : 'error'"
        size="small"
        class="mt-2 mb-2 d-block"
        prepend-icon="mdi-needle"
      >
        {{ pet.hasVaccinationRecord ? 'Vacunas al día' : 'Faltan vacunas' }}
      </v-chip>

      <v-btn
        v-if="!pet.hasVaccinationRecord"
        color="info"
        variant="tonal"
        size="small"
        prepend-icon="mdi-upload"
        class="mt-1"
        @click="triggerUpload"
      >
        Subir Carnet (PDF/JPG)
      </v-btn>
      <v-btn
        v-else-if="pet.vaccinationRecordUrl"
        color="info"
        variant="text"
        size="small"
        prepend-icon="mdi-file-eye"
        class="mt-1"
        @click="viewCarnet"
      >
        Ver Carnet
      </v-btn>

      <input
        type="file"
        ref="fileInput"
        style="display: none"
        accept=".pdf, image/jpeg, image/png"
        @change="handleFileUpload"
      />
    </v-card-text>

    <v-divider></v-divider>
    
    <v-card-actions>
      <v-btn color="primary" variant="text" prepend-icon="mdi-calendar-plus" @click="$emit('book', pet.id)">
        Reservar
      </v-btn>
      <v-spacer></v-spacer>
      <v-btn icon color="medium-emphasis" variant="text">
        <v-icon>mdi-pencil</v-icon>
      </v-btn>
    </v-card-actions>
  </v-card>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { api as viewerApi } from 'v-viewer'
import type { Pet } from '../types/api'

const props = defineProps<{
  pet: Pet
}>()

const emit = defineEmits(['book', 'upload-vaccine'])

const fileInput = ref<HTMLInputElement | null>(null)

const triggerUpload = () => {
  fileInput.value?.click()
}

const handleFileUpload = (event: Event) => {
  const target = event.target as HTMLInputElement
  if (target.files && target.files.length > 0) {
    const file = target.files[0]
    emit('upload-vaccine', { petId: props.pet.id, file })
  }
  // reset input
  if (fileInput.value) fileInput.value.value = ''
}

const isImage = (url: string | null) => {
  if (!url) return false
  const lowerUrl = url.toLowerCase()
  return lowerUrl.match(/\.(jpeg|jpg|gif|png)$/) != null || lowerUrl.includes('image')
}

const viewCarnet = () => {
  const url = props.pet.vaccinationRecordUrl
  if (!url) return

  if (isImage(url)) {
    viewerApi({
      images: [url]
    })
  } else {
    window.open(url, '_blank')
  }
}

const imageUrl = computed(() => {
  if (props.pet.species.toLowerCase().includes('perro')) {
    return 'https://images.unsplash.com/photo-1543466835-00a7907e9de1?auto=format&fit=crop&w=400&q=80'
  } else if (props.pet.species.toLowerCase().includes('gato')) {
    return 'https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=400&q=80'
  }
  return 'https://images.unsplash.com/photo-1450778869180-41d0601e046e?auto=format&fit=crop&w=400&q=80'
})
</script>

<style scoped>
.pet-card {
  transition: transform 0.2s ease-in-out;
}
.pet-card:hover {
  transform: translateY(-5px);
}
</style>
