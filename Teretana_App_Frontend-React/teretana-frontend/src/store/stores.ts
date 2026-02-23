// ============================================================
// src/store/clanStore.ts
// ============================================================
import { create } from 'zustand'
import api from '../api/axiosInstance'

export interface Clan {
  id_Clana: number
  ime: string
  prezime: string
  email?: string
  telefon?: string
  datum_rodjenja?: string
  adresa?: string
}

interface ClanState {
  data: Clan[]
  loading: boolean
  fetch: () => Promise<void>
  add: (c: Omit<Clan, 'id_Clana'>) => Promise<string | null>
  update: (c: Clan) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useClanStore = create<ClanState>((set) => ({
  data: [],
  loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/clan'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (c) => {
    try { await api.post('/clan', c); return null }
    catch (e: any) { return e.response?.data || 'Greška pri dodavanju.' }
  },
  update: async (c) => {
    try { await api.put(`/clan/${c.id_Clana}`, c); return null }
    catch (e: any) { return e.response?.data || 'Greška pri izmeni.' }
  },
  remove: async (id) => {
    try { await api.delete(`/clan/${id}`); return null }
    catch (e: any) { return e.response?.data || 'Greška pri brisanju.' }
  },
}))


// ============================================================
// src/store/trenerStore.ts
// ============================================================

export interface Trener {
  id_Trainer: number
  ime_Prezime: string
  specijalizacija?: string
  telefon?: string
  email?: string
}

interface TrenerState {
  data: Trener[]
  loading: boolean
  fetch: () => Promise<void>
  add: (t: Omit<Trener, 'id_Trainer'>) => Promise<string | null>
  update: (t: Trener) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useTrenerStore = create<TrenerState>((set) => ({
  data: [],
  loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/trener'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (t) => {
    try { await api.post('/trener', t); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  update: async (t) => {
    try { await api.put(`/trener/${t.id_Trainer}`, t); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  remove: async (id) => {
    try { await api.delete(`/trener/${id}`); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
}))


// ============================================================
// src/store/clanarinaStore.ts
// ============================================================

export interface Clanarina {
  id_Clanarine: number
  id_Clana: number
  duzina: number
  tip: string
  datum_Pocetka: string
  datum_Isteka: string
}

interface ClanarinaState {
  data: Clanarina[]
  loading: boolean
  fetch: () => Promise<void>
  add: (c: Omit<Clanarina, 'id_Clanarine'>) => Promise<string | null>
  update: (c: Clanarina) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useClanarinaStore = create<ClanarinaState>((set) => ({
  data: [],
  loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/clanarina'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (c) => {
    try { await api.post('/clanarina', c); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  update: async (c) => {
    try { await api.put(`/clanarina/${c.id_Clanarine}`, c); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  remove: async (id) => {
    try { await api.delete(`/clanarina/${id}`); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
}))


// ============================================================
// src/store/dolazakStore.ts
// ============================================================

export interface Dolazak {
  id_Dolaska: number
  id_Clana: number
  id_Clanarine: number
  datum: string
  vreme: string
  qR_kod?: string
}

interface DolazakState {
  data: Dolazak[]
  loading: boolean
  fetch: () => Promise<void>
  add: (d: Omit<Dolazak, 'id_Dolaska'>) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useDolazakStore = create<DolazakState>((set) => ({
  data: [],
  loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/dolazak'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (d) => {
    try { await api.post('/dolazak', d); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  remove: async (id) => {
    try { await api.delete(`/dolazak/${id}`); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
}))


// ============================================================
// src/store/radnikStore.ts
// ============================================================

export interface Radnik {
  id_Radnika: number
  ime: string
  prezime: string
  email?: string
  telefon?: string
}

interface RadnikState {
  data: Radnik[]
  loading: boolean
  fetch: () => Promise<void>
  add: (r: Omit<Radnik, 'id_Radnika'>) => Promise<string | null>
  update: (r: Radnik) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useRadnikStore = create<RadnikState>((set) => ({
  data: [],
  loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/radnik'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (r) => {
    try { await api.post('/radnik', r); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  update: async (r) => {
    try { await api.put(`/radnik/${r.id_Radnika}`, r); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  remove: async (id) => {
    try { await api.delete(`/radnik/${id}`); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
}))


// ============================================================
// src/store/zahtevStore.ts
// ============================================================

export interface Zahtev {
  id_Zahteva: number
  id_Radnika: number
  ime: string
  prezime: string
  datum_Rodjenja?: string
  email?: string
  telefon?: string
  datum_Upisa?: string
}

interface ZahtevState {
  data: Zahtev[]
  loading: boolean
  fetch: () => Promise<void>
  add: (z: Omit<Zahtev, 'id_Zahteva' | 'datum_Upisa'>) => Promise<string | null>
  update: (z: Zahtev) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useZahtevStore = create<ZahtevState>((set) => ({
  data: [],
  loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/zahtev'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (z) => {
    try { await api.post('/zahtev', z); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  update: async (z) => {
    try { await api.put(`/zahtev/${z.id_Zahteva}`, z); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
  remove: async (id) => {
    try { await api.delete(`/zahtev/${id}`); return null }
    catch (e: any) { return e.response?.data || 'Greška.' }
  },
}))