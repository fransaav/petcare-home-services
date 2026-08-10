import 'vuetify/styles'
import { createVuetify } from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'
import '@mdi/font/css/materialdesignicons.css'

export default createVuetify({
  components,
  directives,
  theme: {
    defaultTheme: 'dark',
    themes: {
      dark: {
        colors: {
          primary: '#1E88E5',
          secondary: '#F48FB1',
          accent: '#FFC107',
          error: '#FF5252',
          info: '#2196F3',
          success: '#4CAF50',
          warning: '#FFC107',
          background: '#121212',
          surface: '#1E1E1E'
        }
      },
      light: {
        colors: {
          primary: '#1976D2',
          secondary: '#C2185B',
          accent: '#FF9800',
          error: '#D32F2F',
          info: '#1976D2',
          success: '#388E3C',
          warning: '#F57C00',
          background: '#F5F5F5',
          surface: '#FFFFFF'
        }
      }
    }
  },
  defaults: {
    VBtn: {
      rounded: 'pill',
      elevation: 2,
    },
    VCard: {
      rounded: 'xl',
      elevation: 4,
    }
  }
})
