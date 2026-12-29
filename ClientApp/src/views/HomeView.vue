<script setup lang="ts">
/// <reference path="../../env.d.ts" />

import { ref, onMounted, computed } from 'vue'
import Cards from './Cards.vue'
import { estraiTesto, immagineLeggenda } from './anteprimaLeggenda'
import { getLeggende } from '../services/leggendeService'
import type { Leggenda } from '../types/Leggenda'

const leggende = ref<Leggenda[]>([])
const ultimeLeggende = computed<Leggenda[]>(() => { 
    return [...leggende.value]
        .sort((a, b) => {
            if (a.ultimaData === null) return b.ultimaData === null ? 0 : 1
            if (b.ultimaData === null) return -1
            return Date.parse(b.ultimaData) - Date.parse(a.ultimaData)
        })
        .slice(0, 3)
})
const ricerca = ref('')
const caricamento = ref(false)
const errore = ref('')

async function caricaLeggende() {
    caricamento.value = true
    errore.value = ''
    try {
        leggende.value = await getLeggende(ricerca.value)
    } catch (error) {
        if (error instanceof Error) {
            errore.value = error.message
        } else {
            errore.value = "Un errore è avvenuto"
        }
    } finally {
        caricamento.value = false
    }
}
onMounted(caricaLeggende)
</script>

<template>

    <p v-if="caricamento" role="status">Caricamento delle leggende…</p>
    <p v-else-if="errore" role="alert">{{ errore }}</p>
    <p v-else-if="!ultimeLeggende.length">Nessuna leggenda disponibile.</p>
    <div v-else id="carosello" class="carousel slide" aria-label="Ultime leggende">
        <div class="carousel-inner">
            <div v-for="(leggenda, index) in ultimeLeggende" :key="leggenda.id" class="carousel-item" :class="{active: index === 0}">
                <img v-if="leggenda.nomePath" :src="immagineLeggenda(leggenda)"
                     :alt="leggenda.titolo" class="d-block w-100 rounded mb-3"
                     style="height: clamp(180px, 35vw, 380px); object-fit: cover">
                <h3>{{ leggenda.titolo }}</h3>
                <p>{{ estraiTesto(leggenda.descrizione) }}</p>
            </div>
        </div>
        <div v-if="ultimeLeggende.length > 1" class="d-flex justify-content-between">
            <button type="button" class="btn btn-outline-secondary" data-bs-target="#carosello" data-bs-slide="prev">Precedente</button>
            <button type="button" class="btn btn-outline-secondary" data-bs-target="#carosello" data-bs-slide="next">Successiva</button>
        </div>
    </div>
    <section class="container mt-5">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2 class="mb-4">Elenco di tutte le leggende</h2>
            <RouterLink :to="{name: 'leggenda'}" class="text-decoration-none fw.semibold">
                <i class="bi bi-plus-circle me-1"></i> Aggiungi leggenda
            </RouterLink>
        </div>
        
        <div class="row g-4">
            <div v-for="leggenda in leggende" :key="leggenda.id" class="col-12">
                <Cards :leggenda="leggenda"></Cards>
            </div>
        </div>
    </section>
</template>
