import type { Leggenda } from '../types/Leggenda'
export async function getLeggende(ricerca = "") {
    const parametri = new URLSearchParams({ ricerca: ricerca });
    const response = await fetch("/api/leggende?" + parametri.toString());
    if (!response.ok) {
        throw new Error("Errore nel recupero delle leggende");
    }
    return await response.json();
}

export async function getLeggenda(id: number): Promise<Leggenda> {
    const response = await fetch(`/api/leggende/${id}`);
    if (!response.ok) {
        throw new Error("Errore nel recupero delle leggende");
    }
    return await response.json();
}

type LeggendaForm = Pick<Leggenda, 'titolo' | 'descrizione' | 'directoryPath' | 'nomePath'> & {
    immagine: File | null
}

function corpo({ immagine, ...leggenda }: LeggendaForm): RequestInit {
    if (!immagine) return {
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(leggenda)
    }
    const body = new FormData()
    body.append('titolo', leggenda.titolo)
    body.append('descrizione', leggenda.descrizione)
    body.append('immagine', immagine)
    return { body }
}

export async function modificaLeggenda(id: number, leggenda: LeggendaForm): Promise<void> {
    const response = await fetch(`/api/leggende/${id}`, {
        method: "PUT",
        ...corpo(leggenda)
    })
    if (!response.ok) {
        throw new Error("Errore nella modifica della leggenda")
    }
}

export async function inserisciLeggenda(leggenda: LeggendaForm): Promise<void> {
    const response = await fetch("/api/leggende", {
        method: "POST",
        ...corpo(leggenda)
    })
    if (!response.ok) {
        throw new Error("Errore nell'inserimento della leggenda")
    }
}
