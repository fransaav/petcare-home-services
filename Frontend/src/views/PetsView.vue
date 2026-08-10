<template>
  <v-container>
    <div class="d-flex justify-space-between align-center mb-6">
      <h1 class="text-h4 font-weight-bold">Mis Mascotas</h1>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="showAddDialog = true">
        Nueva Mascota
      </v-btn>
    </div>

    <v-row v-if="petStore.loading">
      <v-col cols="12" class="text-center py-12">
        <v-progress-circular indeterminate color="primary" size="64"></v-progress-circular>
      </v-col>
    </v-row>

    <v-row v-else-if="petStore.pets.length > 0">
      <v-col cols="12" sm="6" md="4" lg="3" v-for="pet in petStore.pets" :key="pet.id">
        <PetCard :pet="pet" @book="goToBooking(pet.id)" @upload-vaccine="handleUploadVaccine" />
      </v-col>
    </v-row>

    <v-row v-else>
      <v-col cols="12" class="text-center py-12">
        <v-icon icon="mdi-emoticon-sad-outline" size="64" color="grey" class="mb-4"></v-icon>
        <h3 class="text-h6 text-medium-emphasis">Aún no tienes mascotas registradas.</h3>
        <v-btn color="primary" variant="outlined" class="mt-4" @click="showAddDialog = true">
          Registrar mi primera mascota
        </v-btn>
      </v-col>
    </v-row>

    <!-- Dialog for Adding Pet -->
    <v-dialog v-model="showAddDialog" max-width="600">
      <v-card class="rounded-xl">
        <v-card-title class="pa-4 bg-primary text-white">
          <v-icon icon="mdi-plus-circle" class="mr-2"></v-icon>
          Registrar Mascota
        </v-card-title>
        
        <v-card-text class="pa-4">
          <v-form @submit.prevent="savePet" v-model="isValid">
            <v-row>
              <v-col cols="12" sm="6">
                <v-text-field v-model="newPet.name" label="Nombre" variant="outlined" required></v-text-field>
              </v-col>
              <v-col cols="12" sm="6">
                <v-select
                  v-model="newPet.species"
                  :items="['Perro', 'Gato', 'Ave', 'Otro']"
                  label="Especie"
                  variant="outlined"
                  required
                ></v-select>
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field v-model="newPet.breed" label="Raza" variant="outlined" required></v-text-field>
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field v-model.number="newPet.age" label="Edad (años)" type="number" variant="outlined" required></v-text-field>
              </v-col>
              <v-col cols="12">
                <v-textarea v-model="newPet.specialRequirements" label="Requerimientos Especiales (Ej. Ansiedad)" variant="outlined" rows="2"></v-textarea>
              </v-col>
              <v-col cols="12">
                <v-file-input
                  v-model="vaccineFile"
                  label="Subir Carnet de Vacunación (Opcional)"
                  accept=".pdf, image/jpeg, image/png"
                  variant="outlined"
                  prepend-icon=""
                  prepend-inner-icon="mdi-paperclip"
                  show-size
                  hint="Subir el carnet marcará automáticamente que la mascota tiene vacunas al día"
                  persistent-hint
                ></v-file-input>
              </v-col>
            </v-row>
          </v-form>
        </v-card-text>

        <v-card-actions class="pa-4">
          <v-spacer></v-spacer>
          <v-btn variant="text" @click="showAddDialog = false">Cancelar</v-btn>
          <v-btn color="primary" @click="savePet" :loading="saving">Guardar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { usePetStore } from '../stores/petStore'
import * as petService from '../services/petService'
import PetCard from '../components/PetCard.vue'
import type { Pet } from '../types/api'

const petStore = usePetStore()
const router = useRouter()

const showAddDialog = ref(false)
const isValid = ref(false)
const saving = ref(false)
const vaccineFile = ref<File | null>(null)

const newPet = ref<Pet>({
  name: '',
  species: 'Perro',
  breed: '',
  age: 0,
  specialRequirements: '',
  hasVaccinationRecord: false,
  ownerId: 'USER_GUID' // Typically fetched from Auth store in real app
})

onMounted(() => {
  petStore.fetchPets()
})

const savePet = async () => {
  saving.value = true
  try {
    newPet.value.hasVaccinationRecord = !!vaccineFile.value
    
    const createdPet = await petStore.addPet(newPet.value)
    
    if (vaccineFile.value && createdPet.id) {
      await petService.uploadVaccinationRecord(createdPet.id, vaccineFile.value)
      await petStore.fetchPets() // Refresh to get the URL
    }
    
    showAddDialog.value = false
    // Reset form
    newPet.value = {
      name: '',
      species: 'Perro',
      breed: '',
      age: 0,
      specialRequirements: '',
      hasVaccinationRecord: false,
      ownerId: 'USER_GUID'
    }
    vaccineFile.value = null
  } catch (error) {
    console.error(error)
  } finally {
    saving.value = false
  }
}

const goToBooking = (petId: number) => {
  router.push({ name: 'bookings', query: { petId } })
}

const handleUploadVaccine = async ({ petId, file }: { petId: number, file: File }) => {
  try {
    // We would ideally have loading state per pet card, using global saving for simplicity
    saving.value = true
    await petService.uploadVaccinationRecord(petId, file)
    await petStore.fetchPets() // refresh to show new status
  } catch (error) {
    console.error("Error uploading vaccine:", error)
  } finally {
    saving.value = false
  }
}
</script>
