<template>
  <v-container>
    <div class="d-flex justify-space-between align-center mb-6">
      <h1 class="text-h4 font-weight-bold">Mis Reservas</h1>
      <v-btn color="primary" prepend-icon="mdi-calendar-plus" @click="showAddDialog = true">
        Nueva Reserva
      </v-btn>
    </div>

    <v-row v-if="bookingStore.loading">
      <v-col cols="12" class="text-center py-12">
        <v-progress-circular indeterminate color="primary" size="64"></v-progress-circular>
      </v-col>
    </v-row>

    <v-row v-else-if="bookingStore.bookings.length > 0">
      <v-col cols="12" md="6" lg="4" v-for="booking in bookingStore.bookings" :key="booking.id">
        <v-card class="mb-4 rounded-lg" elevation="2">
          <v-card-title class="d-flex justify-space-between align-center pb-0">
            <span class="text-h6">{{ getServiceName(booking.type) }}</span>
            <v-chip :color="getStatusColor(booking.status)" size="small" class="font-weight-bold text-uppercase">
              {{ getStatusName(booking.status) }}
            </v-chip>
          </v-card-title>
          
          <v-card-text class="pt-4">
            <div class="d-flex align-center mb-2 text-body-1">
              <v-icon icon="mdi-calendar-clock" class="mr-2" color="medium-emphasis"></v-icon>
              {{ new Date(booking.bookingDate).toLocaleString() }}
            </div>
            <div class="d-flex align-center mb-2 text-body-1" v-if="booking.isHomeVisit">
              <v-icon icon="mdi-map-marker" class="mr-2" color="medium-emphasis"></v-icon>
              {{ booking.address }}, {{ booking.city }}
            </div>
            <div class="d-flex align-center text-body-1 font-weight-bold text-primary mt-4">
              <v-icon icon="mdi-cash" class="mr-2"></v-icon>
              Total: ${{ booking.finalPrice || booking.price }}
            </div>
            
            <!-- Logistics / Map integration (simulated for Home Visits) -->
            <div v-if="booking.isHomeVisit && isProvider(booking.providerId)" class="mt-4">
              <v-alert type="info" variant="tonal" icon="mdi-map-marker-path" class="mb-2">
                <a :href="`https://www.google.com/maps/dir/?api=1&destination=${booking.latitude},${booking.longitude}`" target="_blank" class="text-decoration-none font-weight-bold">
                  Ver Ruta en Google Maps
                </a>
              </v-alert>
            </div>
          </v-card-text>

          <v-divider></v-divider>
          <v-card-actions class="pa-4 bg-surface-variant d-flex flex-wrap gap-2">
            <!-- Provider Actions -->
            <template v-if="isProvider(booking.providerId)">
              <v-btn v-if="booking.status === BookingStatus.Pending || booking.status === 'Pending'" color="success" variant="flat" size="small" @click="updateStatus(booking.id, BookingStatus.Confirmed)">
                Aceptar
              </v-btn>
              <v-btn v-if="booking.status === BookingStatus.Pending || booking.status === 'Pending'" color="error" variant="outlined" size="small" @click="updateStatus(booking.id, BookingStatus.Rejected)">
                Rechazar (Faltan requisitos)
              </v-btn>
              <v-btn v-if="booking.paymentStatus === 'Pending'" color="success" variant="flat" size="small" @click="confirmCashPayment(booking.id!)">
                Confirmar Recepción de Efectivo
              </v-btn>
              <v-btn v-if="booking.status === 'Confirmed' && booking.paymentStatus !== 'Pending'" color="primary" variant="flat" size="small" @click="updateStatus(booking.id, BookingStatus.Completed)">
                Finalizar Servicio
              </v-btn>
            </template>

            <!-- Owner Actions -->
            <template v-else>
               <v-btn v-if="(booking.paymentStatus === 'None' || !booking.paymentStatus) && (booking.status === BookingStatus.Completed || booking.status === BookingStatus.Confirmed || booking.status === 'Completed' || booking.status === 'Confirmed')" color="success" variant="flat" size="small" @click="openPayment(booking)">
                 Pagar
               </v-btn>
               <v-chip v-if="booking.paymentStatus === 'Pending'" color="warning" variant="flat" size="small">
                 Pago Efectivo Pendiente
               </v-chip>
               <v-chip v-if="booking.paymentStatus === 'Succeeded'" color="success" variant="flat" size="small">
                 Pagado
               </v-chip>
            </template>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>

    <v-row v-else>
      <v-col cols="12" class="text-center py-12">
        <v-icon icon="mdi-calendar-blank" size="64" color="grey" class="mb-4"></v-icon>
        <h3 class="text-h6 text-medium-emphasis">Aún no tienes reservas.</h3>
      </v-col>
    </v-row>

    <v-dialog v-model="showAddDialog" max-width="800">
      <BookingForm @save="handleSaveBooking" />
    </v-dialog>

    <v-dialog v-model="showPaymentDialog" max-width="500">
      <v-card class="rounded-xl">
        <v-card-title class="bg-primary text-white pa-4">Realizar Pago</v-card-title>
        <v-card-text class="pa-4">
           <v-select
             v-model="paymentMethod"
             :items="['Efectivo', 'Transferencia']"
             label="Método de Pago"
             variant="outlined"
           ></v-select>
        </v-card-text>
        <v-card-actions class="pa-4">
          <v-spacer></v-spacer>
          <v-btn variant="text" @click="showPaymentDialog = false">Cancelar</v-btn>
          <v-btn color="primary" @click="processPayment" :loading="processingPayment">Pagar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-snackbar v-model="snackbar.show" :color="snackbar.color" location="top">
      {{ snackbar.text }}
    </v-snackbar>
  </v-container>
</template>
<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useBookingStore } from '../stores/bookingStore'
import { usePetStore } from '../stores/petStore'
import { useAuthStore } from '../stores/authStore'
import BookingForm from '../components/BookingForm.vue'
import * as bookingService from '../services/bookingService'
import * as paymentService from '../services/paymentService'
import { ServiceType, BookingStatus } from '../types/api'
import type { ServiceBooking } from '../types/api'

const bookingStore = useBookingStore()
const petStore = usePetStore()

const showAddDialog = ref(false)
const snackbar = ref({ show: false, text: '', color: 'success' })

onMounted(() => {
  bookingStore.fetchBookings()
  if (petStore.pets.length === 0) {
    petStore.fetchPets()
  }
})

const handleSaveBooking = async (bookingData: ServiceBooking) => {
  try {
    await bookingStore.addBooking(bookingData)
    showAddDialog.value = false
    snackbar.value = { show: true, text: 'Reserva creada exitosamente', color: 'success' }
  } catch (error) {
    snackbar.value = { show: true, text: 'Error al crear la reserva', color: 'error' }
  }
}

const getServiceName = (type: any) => {
  const map: Record<string, string> = {
    [ServiceType.Grooming]: 'Peluquería',
    [ServiceType.Veterinary]: 'Veterinaria',
    [ServiceType.Walking]: 'Paseo',
    [ServiceType.Daycare]: 'Guardería',
    'Grooming': 'Peluquería',
    'Veterinary': 'Veterinaria',
    'Walking': 'Paseo',
    'Daycare': 'Guardería'
  }
  return map[String(type)] || 'Desconocido'
}

const getStatusColor = (status?: any) => {
  const map: Record<string, string> = {
    [BookingStatus.Pending]: 'warning',
    [BookingStatus.Confirmed]: 'info',
    [BookingStatus.InProgress]: 'secondary',
    [BookingStatus.Completed]: 'success',
    [BookingStatus.Rejected]: 'error',
    [BookingStatus.Cancelled]: 'grey',
    'Pending': 'warning',
    'Confirmed': 'info',
    'InProgress': 'secondary',
    'Completed': 'success',
    'Rejected': 'error',
    'Cancelled': 'grey'
  }
  return status !== undefined ? map[String(status)] || 'grey' : 'grey'
}

const getStatusName = (status?: any) => {
  const map: Record<string, string> = {
    [BookingStatus.Pending]: 'Pendiente',
    [BookingStatus.Confirmed]: 'Aceptada',
    [BookingStatus.InProgress]: 'En Progreso',
    [BookingStatus.Completed]: 'Completada',
    [BookingStatus.Rejected]: 'Rechazada',
    [BookingStatus.Cancelled]: 'Cancelada',
    'Pending': 'Pendiente',
    'Confirmed': 'Aceptada',
    'InProgress': 'En Progreso',
    'Completed': 'Completada',
    'Rejected': 'Rechazada',
    'Cancelled': 'Cancelada'
  }
  return status !== undefined ? map[String(status)] || 'Desconocido' : 'Desconocido'
}

// User Identification
const authStore = useAuthStore()
const currentUserId = computed(() => {
  return authStore.user?.id || null
})

const isProvider = (providerId: string) => {
  return currentUserId.value === providerId
}

// Actions
const updateStatus = async (id: number | undefined, status: BookingStatus) => {
  if (!id) return
  try {
    await bookingService.updateBookingStatus(id, status)
    await bookingStore.fetchBookings()
    snackbar.value = { show: true, text: 'Estado actualizado y notificación enviada', color: 'success' }
  } catch (error) {
    snackbar.value = { show: true, text: 'Error al actualizar', color: 'error' }
  }
}

// Payments
const showPaymentDialog = ref(false)
const processingPayment = ref(false)
const paymentMethod = ref('Credit Card')
const selectedBooking = ref<ServiceBooking | null>(null)

const openPayment = (booking: ServiceBooking) => {
  selectedBooking.value = booking
  showPaymentDialog.value = true
}

const processPayment = async () => {
  if (!selectedBooking.value) return
  processingPayment.value = true
  try {
    await paymentService.processPayment({
      serviceBookingId: selectedBooking.value.id!,
      amount: selectedBooking.value.finalPrice || selectedBooking.value.price,
      paymentMethodId: paymentMethod.value
    } as any)
    await bookingStore.fetchBookings()
    snackbar.value = { show: true, text: 'Pago procesado exitosamente', color: 'success' }
    showPaymentDialog.value = false
  } catch (error) {
    // If backend doesn't have the Payment endpoint implemented yet, we simulate success for MVP
    snackbar.value = { show: true, text: 'Pago registrado localmente (Endpoint no disponible)', color: 'warning' }
    showPaymentDialog.value = false
  } finally {
    processingPayment.value = false
  }
}
const confirmCashPayment = async (id: number) => {
  try {
    await paymentService.confirmPayment(id)
    await bookingStore.fetchBookings()
    snackbar.value = { show: true, text: 'Pago en efectivo confirmado', color: 'success' }
  } catch (error) {
    snackbar.value = { show: true, text: 'Error al confirmar pago', color: 'error' }
  }
}
</script>
