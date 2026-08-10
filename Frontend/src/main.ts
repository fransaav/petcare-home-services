import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import vuetify from './plugins/vuetify'
import router from './plugins/router'
import 'viewerjs/dist/viewer.css'
import VueViewer from 'v-viewer'

// Import global styles if needed, e.g., a simple reset or font definition
// import './style.css'

const app = createApp(App)

app.use(createPinia())
app.use(router)
app.use(vuetify)
app.use(VueViewer)

app.mount('#app')
