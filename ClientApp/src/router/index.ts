import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import FormLeggenda from '../views/FormLeggenda.vue'
import PaginaNonTrovata from '../views/PaginaNonTrovata.vue'

const router = createRouter({
    history: createWebHistory(),
    routes: [
        {
            path: '/',
            alias: '/Index',
            name: 'home',
            component: HomeView
        },
        {
            path: '/leggende/gestione/:id?',
            name: 'leggenda',
            component: FormLeggenda
        },
        {
            path: '/:pathMatch(.*)*',
            component: PaginaNonTrovata
        }
    ]
})

export default router
