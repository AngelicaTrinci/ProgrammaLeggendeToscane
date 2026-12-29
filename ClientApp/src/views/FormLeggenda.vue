<script setup lang="ts">
/// <reference path="../../env.d.ts" />
import { reactive, computed, watch, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { 
    getLeggenda,
    inserisciLeggenda,
    modificaLeggenda
} from '../services/leggendeService'
import Editor from '@tinymce/tinymce-vue'
const route = useRoute()
const router = useRouter()
const input = ref<HTMLInputElement>()
const form = reactive({
    titolo: '',
    descrizione: '',
    directoryPath: '',
    nomePath: '',
    immagine: null as File | null
})
const anteprima = ref('')
const trascina = ref(false)
const errore = ref('')
const caricato = ref(false)
const editorDisponibile = ref(true)

watch(() => form.immagine, (file, _, cleanup) => {
    anteprima.value = file ? URL.createObjectURL(file) : ''
    const url = anteprima.value
    if (url) cleanup(() => URL.revokeObjectURL(url))
})

function seleziona(files?: FileList | null) {
    trascina.value = false
    const file = files?.[0]
    if (!file) return
    if (input.value) input.value.value = ''
    if (!['image/jpeg', 'image/png', 'image/webp'].includes(file.type) ||
        !file.size || file.size > 5 * 1024 * 1024) {
        errore.value = 'Scegli un’immagine JPG, PNG o WebP fino a 5 MB.'
        return
    }
    errore.value = ''
    form.immagine = file
}
const id = computed(() => { 
    const valore = Number(route.params.id)
    return Number.isSafeInteger(valore) && valore > 0 ? valore : null
})
const isModifica = computed(() => id.value != null)

const sorgente = computed(() => anteprima.value || (form.nomePath
    ? (form.directoryPath || '/images/leggende').replace(/\/$/, '') + '/' + encodeURIComponent(form.nomePath)
    : ''))

function rimuovi() {
    form.immagine = null
    form.directoryPath = ''
    form.nomePath = ''
    errore.value = ''
}

watch(id, async (nuovoId) => {
    rimuovi()
    caricato.value = false
    if (nuovoId != null) {
        const leggenda = await getLeggenda(nuovoId).catch(() => null)
        if (nuovoId !== id.value) return
        if (!leggenda) {
            errore.value = 'Impossibile caricare la leggenda.'
            return
        }
        form.titolo = leggenda.titolo
        form.descrizione = leggenda.descrizione
        form.directoryPath = leggenda.directoryPath ?? ''
        form.nomePath = leggenda.nomePath ?? ''
    } else { 
        form.titolo = ''
        form.descrizione = ''
    }
    caricato.value = true
}, { immediate: true })

async function salvaLeggenda() { 
    var successo = false
    if (id.value != null) {
        await modificaLeggenda(id.value, form)
    } else {
        await inserisciLeggenda(form)
    }
    successo = true

    await router.push({name: 'home'})
}
</script>
<template>
    <div class="container">
        <h2> {{ isModifica ? "Modifica leggenda" : "Inserisci leggenda" }} </h2>
        <p v-if="errore" role="alert" class="alert alert-danger">{{ errore }}</p>
        <div v-if="successo" class="alert alert-success" role="status">Successo! Adesso il nostro team visualizzerà la leggenda e, se consona, verrà approvata</div>
        <form v-if="caricato" @submit.prevent="salvaLeggenda">
            <div class="mb-3">
                <label for="titolo">Titolo</label>
                <input id="titolo" v-model="form.titolo" class="form-control" maxlength="250" required />
            </div>
            <div class="mb-3">
                <label for="descrizione">Descrizione</label>
                <Editor v-if="editorDisponibile" id="descrizione" @onScriptsLoadError="editorDisponibile = false"
                        tinymce-script-src="https://cdn.jsdelivr.net/npm/tinymce@8.12.0/tinymce.min.js"
                        license-key="gpl" v-model="form.descrizione" :init="{
                        height: 500,
                        menubar: false,
                        plugins: 'lists link image table code',
                        toolbar: 'undo, redo | bold italic underline | bullist numlist | link image'
                }"></Editor>
                <template v-else>
                    <p class="alert alert-warning" role="alert">Impossibile caricare TinyMCE. Puoi modificare la descrizione come testo o HTML.</p>
                    <textarea id="descrizione" v-model="form.descrizione" class="form-control" rows="6" required></textarea>
                </template>
            </div>
            <fieldset class="mb-3">
                <legend class="fs-6">Immagine della leggenda</legend>
                <div class="drop-zone" :class="{ dragover: trascina }"
                     @dragover.prevent="trascina = true" @dragleave="trascina = false"
                     @drop.prevent="seleziona($event.dataTransfer?.files)">
                    <input ref="input" type="file" accept="image/png,image/jpeg,image/webp" hidden
                           @change="seleziona(input?.files)" />
                    <img v-if="sorgente" :src="sorgente" alt="Anteprima immagine della leggenda"
                         class="d-block mx-auto img-fluid rounded mb-3" style="max-height: 280px" />
                    <template v-else>
                        <i class="bi bi-cloud-arrow-up fs-1" aria-hidden="true"></i>
                        <p class="mb-2">Trascina qui la tua immagine</p>
                        <p class="text-muted mb-2">oppure</p>
                    </template>
                    <div class="d-flex justify-content-center flex-wrap gap-2">
                        <button type="button" class="btn btn-outline-success" @click="input?.click()">
                            {{ sorgente ? 'Sostituisci immagine' : 'Seleziona immagine' }}
                        </button>
                        <button v-if="sorgente" type="button" class="btn btn-outline-danger" @click="rimuovi">
                            <i class="bi bi-trash" aria-hidden="true"></i> Rimuovi
                        </button>
                    </div>
                    <div class="form-text">JPG, PNG o WebP fino a 5 MB</div>
                </div>
            </fieldset>
            <button type="submit" class="btn btn-primary w-100">Salva</button>
        </form>
    </div>
</template>
