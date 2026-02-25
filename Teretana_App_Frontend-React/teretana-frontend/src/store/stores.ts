import { create } from 'zustand'
import api from '../api/axiosInstance'

// ── Helper za parsiranje greške ──────────────────────────────
function parseError(e: any): string {
  const data = e?.response?.data
  if (!data) return 'Greška.'
  if (typeof data === 'string') return data
  if (data.errors) {
    // ModelState validation errors
    const msgs = Object.values(data.errors).flat() as string[]
    return msgs.join(', ')
  }
  if (data.title) return data.title
  return 'Greška.'
}

// ════════════════════════════════════════════════════════════
// CLAN
// ════════════════════════════════════════════════════════════
export interface Clan {
  iD_Clana: number
  ime: string
  prezime: string
  email?: string
  telefon?: string
  datum_rodjenja?: string
  adresa?: string
}

interface ClanState {
  data: Clan[]; loading: boolean
  fetch: () => Promise<void>
  add: (c: Omit<Clan, 'iD_Clana'>) => Promise<string | null>
  update: (c: Clan) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useClanStore = create<ClanState>((set) => ({
  data: [], loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/clan'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (c) => {
    try { await api.post('/clan', c); return null }
    catch (e: any) { return parseError(e) }
  },
  update: async (c) => {
    try { await api.put(`/clan/${c.iD_Clana}`, c); return null }
    catch (e: any) { return parseError(e) }
  },
  remove: async (id) => {
    try { await api.delete(`/clan/${id}`); return null }
    catch (e: any) {
      if (e?.response?.status === 204 || e?.response?.status === 200) return null
      return parseError(e)
    }
  },
}))

// ════════════════════════════════════════════════════════════
// TRENER
// ════════════════════════════════════════════════════════════
export interface Trener {
  iD_Trainer: number
  ime_Prezime: string
  specijalizacija?: string
  telefon?: string
  email?: string
}

interface TrenerState {
  data: Trener[]; loading: boolean
  fetch: () => Promise<void>
  add: (t: Omit<Trener, 'iD_Trainer'>) => Promise<string | null>
  update: (t: Trener) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useTrenerStore = create<TrenerState>((set) => ({
  data: [], loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/trener'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (t) => {
    try { await api.post('/trener', t); return null }
    catch (e: any) { return parseError(e) }
  },
  update: async (t) => {
    try { await api.put(`/trener/${t.iD_Trainer}`, t); return null }
    catch (e: any) { return parseError(e) }
  },
  remove: async (id) => {
    try { await api.delete(`/trener/${id}`); return null }
    catch (e: any) {
      if (e?.response?.status === 204 || e?.response?.status === 200) return null
      return parseError(e)
    }
  },
}))

// ════════════════════════════════════════════════════════════
// CLANARINA
// ════════════════════════════════════════════════════════════
export interface Clanarina {
  iD_Clanarine: number
  iD_Clana: number
  duzina: number
  tip: string
  datum_Pocetka: string
  datum_Isteka: string
}

interface ClanarinaState {
  data: Clanarina[]; loading: boolean
  fetch: () => Promise<void>
  add: (c: Omit<Clanarina, 'iD_Clanarine'>) => Promise<string | null>
  update: (c: Clanarina) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useClanarinaStore = create<ClanarinaState>((set) => ({
  data: [], loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/clanarina'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (c) => {
    try { await api.post('/clanarina', c); return null }
    catch (e: any) { return parseError(e) }
  },
  update: async (c) => {
    try { await api.put(`/clanarina/${c.iD_Clanarine}`, c); return null }
    catch (e: any) { return parseError(e) }
  },
  remove: async (id) => {
    try { await api.delete(`/clanarina/${id}`); return null }
    catch (e: any) {
      if (e?.response?.status === 204 || e?.response?.status === 200) return null
      return parseError(e)
    }
  },
}))

// ════════════════════════════════════════════════════════════
// DOLAZAK
// ════════════════════════════════════════════════════════════
export interface Dolazak {
  iD_Dolaska: number
  iD_Clana: number
  iD_Clanarine: number
  datum: string
  vreme: string
  qR_kod?: string
}

interface DolazakState {
  data: Dolazak[]; loading: boolean
  fetch: () => Promise<void>
  add: (d: Omit<Dolazak, 'iD_Dolaska'>) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useDolazakStore = create<DolazakState>((set) => ({
  data: [], loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/dolazak'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (d) => {
    try { await api.post('/dolazak', d); return null }
    catch (e: any) { return parseError(e) }
  },
  remove: async (id) => {
    try { await api.delete(`/dolazak/${id}`); return null }
    catch (e: any) {
      if (e?.response?.status === 204 || e?.response?.status === 200) return null
      return parseError(e)
    }
  },
}))

// ════════════════════════════════════════════════════════════
// RADNIK
// ════════════════════════════════════════════════════════════
export interface Radnik {
  iD_Radnika: number
  ime: string
  prezime: string
  email?: string
  telefon?: string
}

interface RadnikState {
  data: Radnik[]; loading: boolean
  fetch: () => Promise<void>
  add: (r: Omit<Radnik, 'iD_Radnika'>) => Promise<string | null>
  update: (r: Radnik) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useRadnikStore = create<RadnikState>((set) => ({
  data: [], loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/radnik'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (r) => {
    try { await api.post('/radnik', r); return null }
    catch (e: any) { return parseError(e) }
  },
  update: async (r) => {
    try { await api.put(`/radnik/${r.iD_Radnika}`, r); return null }
    catch (e: any) { return parseError(e) }
  },
  remove: async (id) => {
    try { await api.delete(`/radnik/${id}`); return null }
    catch (e: any) {
      if (e?.response?.status === 204 || e?.response?.status === 200) return null
      return parseError(e)
    }
  },
}))

// ════════════════════════════════════════════════════════════
// ZAHTEV
// ════════════════════════════════════════════════════════════
export interface Zahtev {
  iD_Zahteva: number
  iD_Radnika: number
  ime: string
  prezime: string
  datum_Rodjenja?: string
  email?: string
  telefon?: string
  datum_Upisa?: string
}

interface ZahtevState {
  data: Zahtev[]; loading: boolean
  fetch: () => Promise<void>
  add: (z: Omit<Zahtev, 'iD_Zahteva' | 'datum_Upisa'>) => Promise<string | null>
  update: (z: Zahtev) => Promise<string | null>
  remove: (id: number) => Promise<string | null>
}

export const useZahtevStore = create<ZahtevState>((set) => ({
  data: [], loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/zahtev'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  add: async (z) => {
    try { await api.post('/zahtev', z); return null }
    catch (e: any) { return parseError(e) }
  },
  update: async (z) => {
    try { await api.put(`/zahtev/${z.iD_Zahteva}`, z); return null }
    catch (e: any) { return parseError(e) }
  },
  remove: async (id) => {
    try { await api.delete(`/zahtev/${id}`); return null }
    catch (e: any) {
      if (e?.response?.status === 204 || e?.response?.status === 200) return null
      return parseError(e)
    }
  },
}))
// ════════════════════════════════════════════════════════════
// KORISNICI (Admin only)
// ════════════════════════════════════════════════════════════
export interface KorisnikUser {
  iD_Korisnika: number
  username: string
  firstName: string
  lastName: string
  email: string
  iD_Role: number
  refID?: number
  refType?: string
  status: boolean
}

interface KorisnikUserState {
  data: KorisnikUser[]; loading: boolean
  fetch: () => Promise<void>
  changeRole: (id: number, newRoleId: number, refId?: number, refType?: string) => Promise<string | null>
}

export const useKorisnikUserStore = create<KorisnikUserState>((set) => ({
  data: [], loading: false,
  fetch: async () => {
    set({ loading: true })
    try { const r = await api.get('/korisnik'); set({ data: r.data }) }
    catch {} finally { set({ loading: false }) }
  },
  changeRole: async (id, newRoleId, refId, refType) => {
    try {
      await api.put(`/korisnik/${id}/rola`, { newRoleId, refId, refType })
      return null
    }
    catch (e: any) { return parseError(e) }
  },
}))