<template>
  <v-container>
    <v-row class="mb-4" align="center">
      <v-col>
        <h1 class="text-h4 font-weight-bold">Panel de Administrador</h1>
        <p class="text-medium-emphasis">Gestión de Proveedores de Servicios</p>
      </v-col>
      <v-col cols="auto">
        <v-btn color="primary" prepend-icon="mdi-plus" @click="openDialog()">
          Nuevo Proveedor
        </v-btn>
      </v-col>
    </v-row>

    <!-- Tabla de Proveedores -->
    <v-card elevation="2" class="rounded-lg overflow-x-auto">
      <v-data-table
        :headers="headers"
        :items="providers"
        :loading="loading"
        mobile-breakpoint="md"
        loading-text="Cargando proveedores..."
        no-data-text="No hay proveedores registrados"
      >
        <template v-slot:item.name="{ item }">
          <span class="font-weight-medium">{{ item.firstName }} {{ item.lastName }}</span>
        </template>
        <template v-slot:item.providerType="{ item }">
          <v-chip size="small" color="secondary" variant="flat">
            {{ item.providerType || 'N/A' }}
          </v-chip>
        </template>
        <template v-slot:item.actions="{ item }">
          <v-btn icon="mdi-pencil" variant="text" size="small" color="primary" @click="openDialog(item)"></v-btn>
        </template>
      </v-data-table>
    </v-card>

    <!-- Dialogo para crear/editar proveedor -->
    <v-dialog v-model="dialog" max-width="600px">
      <v-card class="rounded-lg">
        <v-card-title class="bg-primary text-white pa-4">
          <span class="text-h6">{{ isEditing ? 'Editar Proveedor' : 'Registrar Nuevo Proveedor' }}</span>
        </v-card-title>
        <v-card-text class="pa-4">
          <v-alert v-if="error" type="error" variant="tonal" class="mb-4">
            {{ error }}
          </v-alert>
          <v-form ref="form" v-model="isValid" @submit.prevent="saveProvider">
            <v-row>
              <v-col cols="12" sm="6">
                <v-text-field v-model="formData.firstName" label="Nombre" variant="outlined" :rules="[rules.required]"></v-text-field>
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field v-model="formData.lastName" label="Apellido" variant="outlined" :rules="[rules.required]"></v-text-field>
              </v-col>
              <v-col cols="12" v-if="!isEditing">
                <v-text-field v-model="formData.email" label="Correo Electrónico" variant="outlined" type="email" :rules="[rules.required, rules.email]"></v-text-field>
              </v-col>
              <v-col cols="12" v-if="!isEditing">
                <v-text-field v-model="formData.password" label="Contraseña Temporal" variant="outlined" type="password" :rules="[rules.required, rules.password]"></v-text-field>
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field v-model="formData.phoneNumber" label="Teléfono" variant="outlined" :rules="[rules.required]"></v-text-field>
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field v-model="formData.city" label="Ciudad" variant="outlined" :rules="[rules.required]"></v-text-field>
              </v-col>
              <v-col cols="12">
                <v-select
                  v-model="formData.providerType"
                  :items="['Empleado', 'Contratista', 'Franquicia']"
                  label="Tipo de Proveedor"
                  variant="outlined"
                  :rules="[rules.required]"
                ></v-select>
              </v-col>
              <v-col cols="12">
                <v-text-field v-model="formData.address" label="Dirección (Opcional)" variant="outlined"></v-text-field>
              </v-col>
            </v-row>
          </v-form>
        </v-card-text>
        <v-card-actions class="pa-4 pt-0">
          <v-spacer></v-spacer>
          <v-btn variant="text" @click="closeDialog" :disabled="saving">Cancelar</v-btn>
          <v-btn color="primary" variant="flat" @click="saveProvider" :loading="saving" :disabled="!isValid">Guardar</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getProviders, createProvider, updateProvider, ProviderData } from '../services/adminService'

const providers = ref<ProviderData[]>([])
const loading = ref(false)
const saving = ref(false)
const dialog = ref(false)
const isValid = ref(false)
const isEditing = ref(false)
const editingId = ref<string | null>(null)
const error = ref<string | null>(null)
const form = ref<any>(null)

const headers = [
  { title: 'Nombre', key: 'name', sortable: true },
  { title: 'Correo', key: 'email', sortable: true },
  { title: 'Teléfono', key: 'phoneNumber', sortable: false },
  { title: 'Ciudad', key: 'city', sortable: true },
  { title: 'Tipo', key: 'providerType', sortable: true },
  { title: 'Acciones', key: 'actions', sortable: false, align: 'end' as const }
]

const initialFormData = {
  firstName: '',
  lastName: '',
  email: '',
  password: '',
  phoneNumber: '',
  city: '',
  providerType: '',
  address: 'No especificada'
}

const formData = ref({ ...initialFormData })

const rules = {
  required: (v: string) => !!v || 'Este campo es requerido',
  email: (v: string) => /.+@.+\..+/.test(v) || 'El correo no es válido',
  password: (v: string) => v.length >= 6 || 'La contraseña debe tener al menos 6 caracteres'
}

const loadProviders = async () => {
  loading.value = true
  try {
    providers.value = await getProviders()
  } catch (err) {
    console.error('Error cargando proveedores:', err)
  } finally {
    loading.value = false
  }
}

const closeDialog = () => {
  dialog.value = false
  error.value = null
  isEditing.value = false
  editingId.value = null
  if (form.value) form.value.reset()
  formData.value = { ...initialFormData }
}

const openDialog = (item?: ProviderData) => {
  if (item) {
    isEditing.value = true
    editingId.value = item.id
    formData.value = {
      firstName: item.firstName,
      lastName: item.lastName,
      email: item.email,
      password: '', // Ignored in update
      phoneNumber: item.phoneNumber,
      city: item.city,
      providerType: item.providerType,
      address: item.address || 'No especificada' // Since address isn't returned currently, we default it or use an API update
    } as any
  } else {
    isEditing.value = false
    editingId.value = null
    formData.value = { ...initialFormData }
  }
  dialog.value = true
}

const saveProvider = async () => {
  if (!isValid.value) return
  
  saving.value = true
  error.value = null
  try {
    if (isEditing.value && editingId.value) {
      await updateProvider(editingId.value, formData.value)
    } else {
      await createProvider(formData.value)
    }
    await loadProviders() // Refresh the list
    closeDialog()
  } catch (err: any) {
    error.value = err.response?.data?.message || 'Error al guardar el proveedor'
  } finally {
    saving.value = false
  }
}

onMounted(() => {
  loadProviders()
})
</script>
