<script setup lang="ts">
/// <reference path="../env.d.ts" />

import { RouterView } from 'vue-router'
defineProps<{ saluto?: string }>()
</script>

<template>
    <h1 v-if="$route.name === 'home' && saluto" class="h4 mb-3">{{ saluto }}</h1>
    <RouterView />

</template>
