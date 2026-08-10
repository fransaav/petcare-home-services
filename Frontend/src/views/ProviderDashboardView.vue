<template>
  <v-container>
    <v-row class="mb-4">
      <v-col>
        <h1 class="text-h3 font-weight-bold text-primary">Dashboard de Proveedor</h1>
        <p class="text-subtitle-1 text-medium-emphasis">Gestiona tu perfil, promociones locales y revisa tus reservas pendientes.</p>
      </v-col>
    </v-row>

    <v-row>
      <!-- Perfil -->
      <v-col cols="12" md="6">
        <v-card class="rounded-xl h-100" elevation="2">
          <v-card-title class="d-flex align-center bg-primary text-white py-3 px-4">
            <v-icon icon="mdi-account-cog" class="mr-2"></v-icon>
            Perfil de Operación
          </v-card-title>
          <v-card-text class="pt-4">
            <v-alert v-if="profileMessage" type="success" variant="tonal" class="mb-4">
              {{ profileMessage }}
            </v-alert>
            <v-form @submit.prevent="saveProfile">
              <v-select
                v-model="profileData.providerType"
                :items="['Empleado', 'Contratista', 'Franquicia']"
                label="Tipo de Proveedor"
                variant="outlined"
                prepend-inner-icon="mdi-briefcase"
              ></v-select>
              <v-text-field
                v-model="profileData.city"
                label="Ciudad Base"
                variant="outlined"
                prepend-inner-icon="mdi-city"
              ></v-text-field>
              <v-btn type="submit" color="primary" block :loading="savingProfile">
                Guardar Perfil
              </v-btn>
            </v-form>
          </v-card-text>
        </v-card>
      </v-col>

      <!-- Resumen -->
      <v-col cols="12" md="6">
        <v-card class="rounded-xl h-100 bg-secondary text-white" elevation="2">
          <v-card-title class="py-3 px-4">
            <v-icon icon="mdi-bell-ring" class="mr-2"></v-icon>
            Atención Requerida
          </v-card-title>
          <v-card-text class="d-flex flex-column justify-center align-center h-75">
            <div class="text-h2 font-weight-bold">{{ pendingBookingsCount }}</div>
            <div class="text-h6 mt-2">Reservas Pendientes</div>
            <v-btn to="/bookings" color="white" variant="outlined" class="mt-4">
              Ver Reservas
            </v-btn>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>

    <!-- Tarifas -->
    <v-row class="mt-4">
      <v-col cols="12">
        <v-card class="rounded-xl overflow-x-auto" elevation="2">
          <v-card-title class="d-flex align-center bg-success text-white py-3 px-4">
            <v-icon icon="mdi-currency-usd" class="mr-2"></v-icon>
            Mis Tarifas por Servicio
            <v-spacer></v-spacer>
            <v-btn icon="mdi-plus" variant="text" @click="showRateDialog = true"></v-btn>
          </v-card-title>
          <v-card-text class="pt-4">
            <v-table class="text-no-wrap">
              <thead>
                <tr>
                  <th>Servicio</th>
                  <th>Tarifa Configurada</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="rate in providerRates" :key="rate.serviceType">
                  <td class="font-weight-bold">{{ getServiceTypeName(rate.serviceType) }}</td>
                  <td>${{ rate.rate.toFixed(2) }}</td>
                </tr>
                <tr v-if="providerRates.length === 0">
                  <td colspan="2" class="text-center text-medium-emphasis py-4">No has configurado tarifas para tus servicios.</td>
                </tr>
              </tbody>
            </v-table>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>

    <!-- Promociones -->
    <v-row class="mt-4">
      <v-col cols="12">
        <v-card class="rounded-xl overflow-x-auto" elevation="2">
          <v-card-title class="d-flex align-center bg-info text-white py-3 px-4">
            <v-icon icon="mdi-ticket-percent" class="mr-2"></v-icon>
            Mis Promociones Locales
            <v-spacer></v-spacer>
            <v-btn icon="mdi-plus" variant="text" @click="showPromoDialog = true"></v-btn>
          </v-card-title>
          <v-card-text class="pt-4">
            <v-table class="text-no-wrap">
              <thead>
                <tr>
                  <th>Código</th>
                  <th>Descuento</th>
                  <th>Ciudad</th>
                  <th>Válido hasta</th>
                  <th>Estado</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="promo in promotions" :key="promo.id">
                  <td class="font-weight-bold">{{ promo.code }}</td>
                  <td>{{ promo.discountPercentage }}%</td>
                  <td>{{ promo.city || 'Todas' }}</td>
                  <td>{{ new Date(promo.endDate).toLocaleDateString() }}</td>
                  <td>
                    <v-chip :color="promo.isActive ? 'success' : 'error'" size="small">
                      {{ promo.isActive ? 'Activa' : 'Inactiva' }}
                    </v-chip>
                  </td>
                </tr>
                <tr v-if="promotions.length === 0">
                  <td colspan="5" class="text-center text-medium-emphasis py-4">No tienes promociones locales creadas.</td>
                </tr>
              </tbody>
            </v-table>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>

    <!-- Dialog Promo -->
    <v-dialog v-model="showPromoDialog" max-width="500">
      <v-card rounded="xl">
        <v-card-title class="bg-primary text-white">Nueva Promoción Local</v-card-title>
        <v-card-text class="pt-4">
          <v-form @submit.prevent="savePromotion" v-model="isPromoValid">
            <v-text-field
              v-model="newPromo.code"
              label="Código (ej. MADRID20)"
              variant="outlined"
              :rules="[v => !!v || 'Requerido']"
            ></v-text-field>
            
            <v-text-field
              v-model.number="newPromo.discountPercentage"
              label="Descuento (%)"
              type="number"
              variant="outlined"
              :rules="[v => !!v || 'Requerido', v => (v > 0 && v <= 100) || 'Debe ser entre 1 y 100']"
            ></v-text-field>
            
            <v-text-field
              v-model="newPromo.city"
              label="Ciudad (Obligatorio para promos locales)"
              variant="outlined"
              readonly
              hint="Las promociones locales se atan a tu ciudad base"
            ></v-text-field>

            <v-text-field
              v-model="newPromo.endDate"
              label="Fecha de fin"
              type="date"
              variant="outlined"
              :rules="[v => !!v || 'Requerido']"
            ></v-text-field>

            <v-btn type="submit" color="primary" block class="mt-4" :loading="savingPromo" :disabled="!isPromoValid">
              Crear Promoción
            </v-btn>
          </v-form>
        </v-card-text>
      </v-card>
    </v-dialog>
    <!-- Dialog Rate -->
    <v-dialog v-model="showRateDialog" max-width="500">
      <v-card rounded="xl">
        <v-card-title class="bg-primary text-white">Configurar Tarifa</v-card-title>
        <v-card-text class="pt-4">
          <v-form @submit.prevent="saveRate" v-model="isRateValid">
            <v-select
              v-model="newRate.serviceType"
              :items="serviceTypes"
              item-title="title"
              item-value="value"
              label="Tipo de Servicio"
              variant="outlined"
              :rules="[v => v !== null || 'Requerido']"
            ></v-select>
            
            <v-text-field
              v-model.number="newRate.rate"
              label="Tarifa ($)"
              type="number"
              variant="outlined"
              :rules="[v => v > 0 || 'Debe ser mayor a 0']"
            ></v-text-field>

            <v-btn type="submit" color="primary" block class="mt-4" :loading="savingRate" :disabled="!isRateValid">
              Guardar Tarifa
            </v-btn>
          </v-form>
        </v-card-text>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue';
import { useAuthStore } from '../stores/authStore';
import { updateProfile } from '../services/providerService';
import { getPromotions, createPromotion, Promotion } from '../services/promotionService';
import { getBookings } from '../services/bookingService';
import { getProviderRates, setProviderRate, ProviderServiceRate } from '../services/providerRateService';
import { ServiceType } from '../types/api';

const authStore = useAuthStore();

// Profile state
const profileData = ref({
  providerType: authStore.profile?.providerType || 'Contratista',
  city: authStore.profile?.city || ''
});
const savingProfile = ref(false);
const profileMessage = ref('');

// Summary State
const pendingBookingsCount = ref(0);

// Promotions State
const promotions = ref<Promotion[]>([]);
const showPromoDialog = ref(false);
const isPromoValid = ref(false);
const savingPromo = ref(false);
const newPromo = ref<Promotion>({
  code: '',
  discountPercentage: 10,
  city: profileData.value.city,
  startDate: new Date().toISOString().split('T')[0],
  endDate: '',
  isActive: true
});

// Rates State
const providerRates = ref<ProviderServiceRate[]>([]);
const showRateDialog = ref(false);
const isRateValid = ref(false);
const savingRate = ref(false);
const newRate = ref<ProviderServiceRate>({
  serviceType: ServiceType.Grooming,
  rate: 0
});

const serviceTypes = [
  { title: 'Peluquería (Grooming)', value: ServiceType.Grooming },
  { title: 'Veterinaria', value: ServiceType.Veterinary },
  { title: 'Paseo (Walking)', value: ServiceType.Walking },
  { title: 'Guardería (Daycare)', value: ServiceType.Daycare },
];

const getServiceTypeName = (type: ServiceType) => {
  const match = serviceTypes.find(t => t.value === type);
  return match ? match.title : type.toString();
};

watch(() => profileData.value.city, (newCity) => {
  newPromo.value.city = newCity;
});

const loadDashboardData = async () => {
  try {
    // Sync profile
    if (authStore.profile) {
      profileData.value.providerType = authStore.profile.providerType || 'Contratista';
      profileData.value.city = authStore.profile.city || '';
    }

    // Load bookings to calculate pending
    const bookings = await getBookings();
    pendingBookingsCount.value = bookings.filter(b => b.status === 0 || b.status === 'Pending').length;

    // Load promotions (ideally filtered by city in a real app)
    const allPromos = await getPromotions();
    promotions.value = allPromos.filter(p => p.city === profileData.value.city);

    // Load provider rates
    if (authStore.user?.id) {
      providerRates.value = await getProviderRates(authStore.user.id);
    }
  } catch (error) {
    console.error('Error loading dashboard', error);
  }
};

const saveProfile = async () => {
  savingProfile.value = true;
  try {
    await updateProfile({
      providerType: profileData.value.providerType,
      city: profileData.value.city
    });
    // Update local store profile
    if (authStore.profile) {
      authStore.profile.providerType = profileData.value.providerType;
      authStore.profile.city = profileData.value.city;
    }
    profileMessage.value = 'Perfil actualizado exitosamente.';
    setTimeout(() => profileMessage.value = '', 3000);
    // Reload data to reflect city change in promotions
    loadDashboardData();
  } catch (e) {
    console.error(e);
  } finally {
    savingProfile.value = false;
  }
};

const savePromotion = async () => {
  savingPromo.value = true;
  try {
    const created = await createPromotion({
      ...newPromo.value,
      // API expects proper Date strings
      startDate: new Date(newPromo.value.startDate).toISOString(),
      endDate: new Date(newPromo.value.endDate).toISOString()
    });
    promotions.value.push(created);
    showPromoDialog.value = false;
    // reset form
    newPromo.value = {
      code: '',
      discountPercentage: 10,
      city: profileData.value.city,
      startDate: new Date().toISOString().split('T')[0],
      endDate: '',
      isActive: true
    };
  } catch (error) {
    console.error('Error creating promo', error);
  } finally {
    savingPromo.value = false;
  }
};

const saveRate = async () => {
  savingRate.value = true;
  try {
    await setProviderRate(newRate.value);
    // Reload rates
    if (authStore.user?.id) {
      providerRates.value = await getProviderRates(authStore.user.id);
    }
    showRateDialog.value = false;
    newRate.value = {
      serviceType: ServiceType.Grooming,
      rate: 0
    };
  } catch (error) {
    console.error('Error saving rate', error);
  } finally {
    savingRate.value = false;
  }
};

onMounted(() => {
  loadDashboardData();
});
</script>
