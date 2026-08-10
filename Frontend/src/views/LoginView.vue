<template>
  <v-container class="fill-height" fluid>
    <v-row justify="center" align="center">
      <v-col cols="12" sm="8" md="6" lg="4">
        <v-card elevation="8" class="px-6 py-8 rounded-xl">
          <div class="text-center mb-6">
            <v-icon icon="mdi-paw" color="primary" size="64"></v-icon>
            <h2 class="text-h4 font-weight-bold mt-4">{{ isLogin ? 'Bienvenido' : 'Regístrate' }}</h2>
            <p class="text-medium-emphasis">Ingresa a tu cuenta de PetCare</p>
          </div>

          <v-alert v-if="authStore.error" type="error" class="mb-4" variant="tonal">
            {{ authStore.error }}
          </v-alert>

          <v-form @submit.prevent="handleSubmit" v-model="isValid">
            <v-text-field
              v-model="email"
              label="Correo Electrónico"
              prepend-inner-icon="mdi-email"
              variant="outlined"
              :rules="[v => !!v || 'Email es requerido', v => /.+@.+\..+/.test(v) || 'Email no válido']"
              required
            ></v-text-field>

            <v-text-field
              v-model="password"
              label="Contraseña"
              prepend-inner-icon="mdi-lock"
              variant="outlined"
              type="password"
              :rules="[v => !!v || 'Contraseña es requerida', v => v.length >= 6 || 'Mínimo 6 caracteres']"
              required
            ></v-text-field>

            <template v-if="!isLogin">
              <v-text-field
                v-model="firstName"
                label="Nombre"
                prepend-inner-icon="mdi-account"
                variant="outlined"
                :rules="[v => !!v || 'Nombre es requerido']"
                required
              ></v-text-field>

              <v-text-field
                v-model="lastName"
                label="Apellido"
                prepend-inner-icon="mdi-account"
                variant="outlined"
                :rules="[v => !!v || 'Apellido es requerido']"
                required
              ></v-text-field>

              <v-text-field
                v-model="address"
                label="Dirección"
                prepend-inner-icon="mdi-map-marker"
                variant="outlined"
                :rules="[v => !!v || 'Dirección es requerida']"
                required
              ></v-text-field>

              <v-text-field
                v-model="phoneNumber"
                label="Teléfono"
                prepend-inner-icon="mdi-phone"
                variant="outlined"
                :rules="[v => !!v || 'Teléfono es requerido']"
                required
              ></v-text-field>
            </template>

            <v-btn
              type="submit"
              color="primary"
              size="large"
              block
              class="mt-4 text-none"
              :loading="loading"
              :disabled="!isValid"
            >
              {{ isLogin ? 'Iniciar Sesión' : 'Registrarse' }}
            </v-btn>
          </v-form>

          <div class="text-center mt-6">
            <v-btn variant="text" @click="isLogin = !isLogin" class="text-none">
              {{ isLogin ? '¿No tienes cuenta? Regístrate' : '¿Ya tienes cuenta? Inicia Sesión' }}
            </v-btn>
          </div>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/authStore'

const router = useRouter()
const authStore = useAuthStore()

const isLogin = ref(true)
const isValid = ref(false)
const loading = ref(false)
const email = ref('')
const password = ref('')
const firstName = ref('')
const lastName = ref('')
const address = ref('')
const phoneNumber = ref('')

const handleSubmit = async () => {
  if (!isValid.value) return
  
  loading.value = true
  try {
    if (isLogin.value) {
      await authStore.login({ email: email.value, password: password.value })
      const isProv = authStore.isProvider()
      router.push(isProv ? '/dashboard' : '/pets')
    } else {
      await authStore.register({ 
        email: email.value, 
        password: password.value,
        firstName: firstName.value,
        lastName: lastName.value,
        address: address.value,
        phoneNumber: phoneNumber.value
      })
      // Auto login after register for better UX
      await authStore.login({ email: email.value, password: password.value })
      const isProv = authStore.isProvider()
      router.push(isProv ? '/dashboard' : '/pets')
    }
  } catch (error) {
    // Error is handled in the store and displayed via authStore.error
  } finally {
    loading.value = false
  }
}
</script>
