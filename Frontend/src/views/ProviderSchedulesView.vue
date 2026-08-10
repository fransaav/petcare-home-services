<template>
  <v-container>
    <div class="d-flex justify-space-between align-center mb-6">
      <h1 class="text-h4 font-weight-bold">Mis Horarios (Proveedor)</h1>
      <v-btn color="primary" prepend-icon="mdi-clock-plus" @click="showAddDialog = true">
        Agregar Disponibilidad
      </v-btn>
    </div>

    <v-row v-if="scheduleStore.loading">
      <v-col cols="12" class="text-center py-12">
        <v-progress-circular indeterminate color="primary" size="64"></v-progress-circular>
      </v-col>
    </v-row>

    <!-- My schedules: filter local schedules to show just the ones you own, 
         but for MVP we just show all schedules in the system to see them.
         In a real app, we'd filter by our own ProviderId (authStore.user?.id) -->
    <v-row v-else-if="mySchedules.length > 0">
      <v-col cols="12" sm="6" md="4" v-for="schedule in mySchedules" :key="schedule.id">
        <v-card class="mb-4 rounded-lg" elevation="2">
          <v-card-title class="d-flex align-center bg-primary text-white pb-2">
            <v-icon icon="mdi-calendar-today" class="mr-2"></v-icon>
            {{ getDayName(schedule.dayOfWeek) }}
          </v-card-title>
          <v-card-text class="pt-4 text-center">
            <div class="text-h5 font-weight-bold">
              {{ schedule.startTime }} - {{ schedule.endTime }}
            </div>
            <div class="text-caption text-medium-emphasis mt-2">
              Provider ID: {{ schedule.providerId }}
            </div>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>

    <v-row v-else>
      <v-col cols="12" class="text-center py-12">
        <v-icon icon="mdi-calendar-blank" size="64" color="grey" class="mb-4"></v-icon>
        <h3 class="text-h6 text-medium-emphasis">No tienes horarios definidos.</h3>
      </v-col>
    </v-row>

    <v-dialog v-model="showAddDialog" max-width="500">
      <v-card class="rounded-xl">
        <v-card-title class="bg-primary text-white pa-4">
          Nueva Disponibilidad
        </v-card-title>
        <v-card-text class="pa-4">
          <v-form @submit.prevent="saveSchedule" v-model="isValid">
            <v-select
              v-model="newSchedule.dayOfWeek"
              :items="days"
              item-title="title"
              item-value="value"
              label="Día de la semana"
              variant="outlined"
              required
            ></v-select>
            
            <v-row>
              <v-col cols="6">
                <v-text-field
                  v-model="newSchedule.startTime"
                  label="Hora Inicio"
                  type="time"
                  variant="outlined"
                  required
                ></v-text-field>
              </v-col>
              <v-col cols="6">
                <v-text-field
                  v-model="newSchedule.endTime"
                  label="Hora Fin"
                  type="time"
                  variant="outlined"
                  required
                ></v-text-field>
              </v-col>
            </v-row>
          </v-form>
        </v-card-text>
        <v-card-actions class="pa-4">
          <v-spacer></v-spacer>
          <v-btn variant="text" @click="showAddDialog = false">Cancelar</v-btn>
          <v-btn color="primary" @click="saveSchedule" :loading="saving" :disabled="!isValid">
            Guardar
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useScheduleStore } from '../stores/scheduleStore'
import { useAuthStore } from '../stores/authStore'
import type { ProviderSchedule } from '../types/api'

const scheduleStore = useScheduleStore()
const authStore = useAuthStore()

const mySchedules = computed(() => {
  return scheduleStore.schedules.filter(s => s.providerId === authStore.user?.id)
})

const showAddDialog = ref(false)
const isValid = ref(false)
const saving = ref(false)

const days = [
  { title: 'Domingo', value: 0 },
  { title: 'Lunes', value: 1 },
  { title: 'Martes', value: 2 },
  { title: 'Miércoles', value: 3 },
  { title: 'Jueves', value: 4 },
  { title: 'Viernes', value: 5 },
  { title: 'Sábado', value: 6 },
]

const newSchedule = ref<ProviderSchedule>({
  dayOfWeek: 1,
  startTime: '08:00:00',
  endTime: '18:00:00',
  providerId: '' // The backend will ignore this and use the authenticated user's ID
})

onMounted(() => {
  scheduleStore.fetchSchedules()
})

const saveSchedule = async () => {
  if (mySchedules.value.some(s => s.dayOfWeek === newSchedule.value.dayOfWeek)) {
    alert('Ya tienes un horario configurado para este día. Si deseas cambiarlo, por el momento deberás pedirle al administrador que lo elimine.');
    return;
  }

  saving.value = true
  try {
    // Format times to include seconds if they don't have them
    const scheduleToSave = { ...newSchedule.value }
    if (scheduleToSave.startTime.length === 5) scheduleToSave.startTime += ':00'
    if (scheduleToSave.endTime.length === 5) scheduleToSave.endTime += ':00'

    await scheduleStore.addSchedule(scheduleToSave)
    showAddDialog.value = false
    // refresh list
    await scheduleStore.fetchSchedules()
  } catch (error) {
    console.error(error)
  } finally {
    saving.value = false
  }
}

const getDayName = (val: number) => {
  return days.find(d => d.value === val)?.title || 'Desconocido'
}
</script>
