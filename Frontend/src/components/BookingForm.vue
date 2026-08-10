<template>
  <v-card elevation="4" class="rounded-xl">
    <v-card-title class="bg-primary text-white pa-4">
      <v-icon icon="mdi-calendar-check" class="mr-2"></v-icon>
      Nueva Reserva
    </v-card-title>
    <v-card-text class="pa-4">
      <v-form @submit.prevent="submitBooking" v-model="isValid">
        <v-row>
          <v-col cols="12" sm="6">
            <v-select
              v-model="booking.type"
              :items="serviceTypes"
              item-title="title"
              item-value="value"
              label="Tipo de Servicio"
              variant="outlined"
              prepend-inner-icon="mdi-toolbox"
            ></v-select>
          </v-col>
          <v-col cols="12" sm="6">
            <v-select
              v-model="booking.petId"
              :items="pets"
              item-title="name"
              item-value="id"
              label="Mascota"
              variant="outlined"
              prepend-inner-icon="mdi-paw"
            ></v-select>
          </v-col>
          <v-col cols="12">
            <v-select
              v-model="booking.providerId"
              :items="availableProviders"
              item-title="name"
              item-value="id"
              label="Seleccionar Proveedor"
              variant="outlined"
              prepend-inner-icon="mdi-account-hard-hat"
              :hint="availableProviders.length === 0 ? 'No hay proveedores disponibles' : ''"
              persistent-hint
            ></v-select>
          </v-col>
          <v-col cols="12" sm="6">
             <v-text-field
              v-model="selectedDate"
              label="Fecha de la reserva"
              type="date"
              variant="outlined"
            ></v-text-field>
          </v-col>
          <v-col cols="12" sm="6">
            <v-select
              v-model="selectedTime"
              :items="availableSlots"
              label="Hora de Inicio"
              variant="outlined"
              prepend-inner-icon="mdi-clock-outline"
              :disabled="!booking.providerId || !selectedDate"
              :hint="(!booking.providerId || !selectedDate) ? 'Selecciona un proveedor y una fecha' : (availableSlots.length === 0 ? 'No hay horarios disponibles' : '')"
              persistent-hint
            ></v-select>
          </v-col>
          <v-col cols="12">
            <v-switch
              v-model="booking.isHomeVisit"
              label="Servicio a Domicilio"
              color="primary"
            ></v-switch>
          </v-col>

          <!-- Address Fields, visible only if home visit -->
          <template v-if="booking.isHomeVisit">
            <v-col cols="12" sm="6">
              <v-text-field v-model="booking.city" label="Ciudad" variant="outlined"></v-text-field>
            </v-col>
            <v-col cols="12" sm="6">
              <v-text-field v-model="booking.address" label="Dirección" variant="outlined" prepend-inner-icon="mdi-map-marker"></v-text-field>
            </v-col>
            <v-col cols="12">
               <!-- In a real app, this would be a Google Maps component to pick lat/lng -->
               <v-alert type="info" variant="tonal" icon="mdi-map">
                 La ubicación GPS se capturará automáticamente (Lat: 4.6097, Lng: -74.0817)
               </v-alert>
            </v-col>
          </template>

          <v-col cols="12" sm="6">
            <v-text-field v-model="booking.promotionCode" label="Código de Promoción" variant="outlined" prepend-inner-icon="mdi-ticket-percent"></v-text-field>
          </v-col>
          <v-col cols="12">
            <v-textarea v-model="booking.notes" label="Notas adicionales (Ej. Tocar el timbre)" variant="outlined" rows="2"></v-textarea>
          </v-col>
        </v-row>
      </v-form>
    </v-card-text>
    <v-divider></v-divider>
    <v-card-actions class="pa-4 bg-surface">
      <div class="text-h6 font-weight-bold">Total estimado: ${{ booking.price.toFixed(2) }}</div>
      <v-spacer></v-spacer>
      <v-btn color="primary" variant="flat" size="large" @click="submitBooking" :loading="loading">
        Confirmar Reserva
      </v-btn>
    </v-card-actions>
  </v-card>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { ServiceType } from '../types/api'
import type { ServiceBooking, Pet } from '../types/api'
import { usePetStore } from '../stores/petStore'
import { useScheduleStore } from '../stores/scheduleStore'
import { getAvailableSlots } from '../services/scheduleService'
import { getProviderRates } from '../services/providerRateService'

const petStore = usePetStore()
const scheduleStore = useScheduleStore()

const pets = computed(() => petStore.pets)

const availableProviders = computed(() => {
  const uniqueProviders = new Map<string, string>()
  scheduleStore.schedules.forEach(s => {
    if (s.providerId && s.providerName) {
      uniqueProviders.set(s.providerId, s.providerName)
    }
  })
  
  return Array.from(uniqueProviders.entries()).map(([id, name]) => ({
    id,
    name
  }))
})

onMounted(() => {
  scheduleStore.fetchSchedules()
})

const isValid = ref(false)
const loading = ref(false)

const emit = defineEmits(['save'])

const serviceTypes = [
  { title: 'Peluquería (Grooming)', value: ServiceType.Grooming },
  { title: 'Veterinaria', value: ServiceType.Veterinary },
  { title: 'Paseo (Walking)', value: ServiceType.Walking },
  { title: 'Guardería (Daycare)', value: ServiceType.Daycare },
]

const getDefaultDateString = () => {
  const d = new Date()
  d.setDate(d.getDate() + 1) // Tomorrow
  return d.toISOString().slice(0, 10)
}

const selectedDate = ref(getDefaultDateString())
const selectedTime = ref('')
const availableSlots = ref<string[]>([])

const booking = ref<ServiceBooking>({
  type: ServiceType.Veterinary,
  bookingDate: '',
  endTime: '',
  isHomeVisit: true,
  price: 0, // Starts at 0, updated by provider rates
  notes: '',
  city: 'Bogotá',
  address: '',
  latitude: 4.6097,
  longitude: -74.0817,
  petId: pets.value.length > 0 ? pets.value[0].id || 0 : 0,
  ownerId: '', // To be filled by backend if modified, or left empty
  providerId: '',
  promotionCode: ''
})

watch([() => booking.value.providerId, selectedDate], async ([newProviderId, newDate]) => {
  if (newProviderId && newDate) {
    try {
      availableSlots.value = await getAvailableSlots(newProviderId, newDate)
      if (!availableSlots.value.includes(selectedTime.value)) {
        selectedTime.value = '' // Reset if current selection is no longer available
      }
    } catch (e) {
      console.error('Failed to load slots', e)
      availableSlots.value = []
      selectedTime.value = ''
    }
  } else {
    availableSlots.value = []
    selectedTime.value = ''
  }
})

watch([() => booking.value.providerId, () => booking.value.type], async ([newProviderId, newType]) => {
  if (newProviderId) {
    try {
      const rates = await getProviderRates(newProviderId);
      const specificRate = rates.find(r => r.serviceType === newType);
      if (specificRate) {
        booking.value.price = specificRate.rate;
      } else {
        booking.value.price = 0; // The provider hasn't set a rate, so we set it to 0 and the backend will reject it, or we could block submit here.
      }
    } catch (e) {
      console.error('Failed to load provider rates', e);
      booking.value.price = 0;
    }
  } else {
    booking.value.price = 0;
  }
})

const submitBooking = async () => {
  if (booking.value.price === 0) {
    alert("El proveedor seleccionado no ha configurado una tarifa para este servicio o no lo ofrece.");
    return;
  }

  if (!selectedDate.value || !selectedTime.value) {
    alert("Por favor selecciona una fecha y hora válidas.")
    return
  }

  // Combine Date and Time
  const startDateTime = new Date(`${selectedDate.value}T${selectedTime.value}:00`)
  // EndTime is 1 hour later
  const endDateTime = new Date(startDateTime.getTime() + 60 * 60 * 1000)

  booking.value.bookingDate = startDateTime.toISOString()
  booking.value.endTime = endDateTime.toISOString()

  emit('save', booking.value)
}
</script>
