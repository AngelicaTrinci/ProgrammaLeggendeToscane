<script setup lang="ts">
/// <reference path="../../env.d.ts" />
import type { Leggenda } from '../types/Leggenda'
import { estraiTesto, immagineLeggenda } from './anteprimaLeggenda'
defineProps<{ leggenda: Leggenda }>()
</script>

<template>
    <div class="card flex-row h-100 shadow-sm overflow-hidden">
        <div v-if="leggenda.nomePath" class="position-relative flex-shrink-0"
             style="width: min(30%, 240px)">
            <img :src="immagineLeggenda(leggenda)"
                 :alt="leggenda.titolo" loading="lazy"
                 class="position-absolute w-100 h-100" style="object-fit: cover">
        </div>
        <div class="card-body d-flex flex-column" style="min-width: 0">
            <h4 class="card-title">{{ leggenda.titolo }}</h4>
            <p class="card-text descrizione">{{ estraiTesto(leggenda.descrizione) }}</p>
            <div class="mt-auto">
                <a href="/" class="btn btn-outline-dark">Leggi di più</a>
            </div>
        </div>
    </div>
</template>
<style scoped>
    .card {
        border-radius: 15px;
        transition: transform 0.3s ease, box-shadow 0.3s ease;
    }

        .card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.2) !important;
        }

    .descrizione {
        display: -webkit-box;
        -webkit-line-clamp: 4;
        -webkit-box-orient: vertical;
        overflow: hidden;
    }
</style>
