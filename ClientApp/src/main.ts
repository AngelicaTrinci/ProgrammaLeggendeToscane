import { createApp } from 'vue'
import App from './App.vue'
import router from './router'

const root = document.getElementById('app')!
const app = createApp(App, { saluto: root.dataset.saluto })
app.use(router)

app.mount(root)
