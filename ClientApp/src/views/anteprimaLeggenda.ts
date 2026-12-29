import type { Leggenda } from '../types/Leggenda'

export function immagineLeggenda(leggenda: Leggenda): string | undefined {
    if (!leggenda.nomePath) return undefined
    const directory = (leggenda.directoryPath || '/images/leggende').replace(/\/$/, '')
    return directory + '/' + encodeURIComponent(leggenda.nomePath)
}

export function estraiTesto(html: string): string {
    const documento = new DOMParser().parseFromString(html, 'text/html')
    return documento.body.textContent ?? ''
}
