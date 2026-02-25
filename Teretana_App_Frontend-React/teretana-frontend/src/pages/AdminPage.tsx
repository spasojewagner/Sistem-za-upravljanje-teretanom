import { useState, useEffect } from "react";
import { useNavigate, Link } from "react-router-dom";
import logo from "../assets/logo.png";
import { useAuthStore } from "../store/authStore";
import {
  useClanStore, type Clan,
  useTrenerStore, type Trener,
  useClanarinaStore, type Clanarina,
  useDolazakStore, type Dolazak,
  useRadnikStore, type Radnik,
  useZahtevStore, type Zahtev,
  useKorisnikUserStore, type KorisnikUser,
} from "../store/stores";

type MenuId =
  | "dashboard"
  | "clanovi"
  | "treneri"
  | "clanarine"
  | "dolasci"
  | "radnici"
  | "zahtevi"
  | "korisnici";

const allMenuItems = [
  { id: "dashboard" as MenuId, label: "Početna",  icon: "📊", roles: ["Admin", "Radnik", "Trener"] },
  { id: "clanovi"   as MenuId, label: "Članovi",  icon: "👥", roles: ["Admin", "Radnik", "Trener"] },
  { id: "treneri"   as MenuId, label: "Treneri",  icon: "🏋️", roles: ["Admin"] },
  { id: "clanarine" as MenuId, label: "Članarine",icon: "💳", roles: ["Admin", "Radnik"] },
  { id: "dolasci"   as MenuId, label: "Dolasci",  icon: "📅", roles: ["Admin", "Radnik"] },
  { id: "radnici"   as MenuId, label: "Radnici",  icon: "👷", roles: ["Admin"] },
  { id: "zahtevi"   as MenuId, label: "Zahtevi",  icon: "📋", roles: ["Admin", "Radnik"] },
  { id: "korisnici" as MenuId, label: "Korisnici",icon: "👤", roles: ["Admin"] },
];

// ── UI helpers ────────────────────────────────────────────────
function Modal({ title, onClose, children }: {
  title: string; onClose: () => void; children: React.ReactNode
}) {
  return (
    <div className="fixed inset-0 bg-black/70 flex items-center justify-center z-50 px-4">
      <div className="bg-[#1a1a1a] border border-[#2a2a2a] w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between px-6 py-4 border-b border-[#2a2a2a]">
          <h2 className="text-white font-black uppercase tracking-widest text-sm">{title}</h2>
          <button onClick={onClose} className="text-gray-500 hover:text-white text-xl leading-none">✕</button>
        </div>
        <div className="p-6">{children}</div>
      </div>
    </div>
  );
}

function Field({ label, value, onChange, type = "text", required = false }: {
  label: string; value: string; onChange: (v: string) => void; type?: string; required?: boolean
}) {
  return (
    <div className="mb-4">
      <label className="text-xs font-bold tracking-widest text-gray-400 uppercase block mb-1">
        {label}{required && <span className="text-orange-500 ml-1">*</span>}
      </label>
      <input
        type={type}
        value={value}
        onChange={(e) => onChange(e.target.value)}
        className="w-full bg-[#111] border border-[#333] focus:border-orange-500 text-white px-3 py-2 text-sm outline-none"
      />
    </div>
  );
}

function ErrBox({ msg }: { msg: string }) {
  return (
    <div className="bg-red-500/10 border border-red-500/30 text-red-400 text-sm px-4 py-2 mb-4 rounded">
      {msg}
    </div>
  );
}

function SaveCancel({ onClose, onSave }: { onClose: () => void; onSave: () => void }) {
  return (
    <div className="flex gap-3 mt-6">
      <button
        onClick={onClose}
        className="flex-1 border border-[#333] hover:border-gray-500 text-gray-400 hover:text-white font-bold text-xs tracking-widest uppercase py-3 transition-colors"
      >
        OTKAŽI
      </button>
      <button
        onClick={onSave}
        className="flex-1 bg-orange-500 hover:bg-orange-600 text-white font-bold text-xs tracking-widest uppercase py-3 transition-colors"
      >
        SAČUVAJ
      </button>
    </div>
  );
}

function THeader({ title, count, search, onSearch, onAdd }: {
  title: string; count: number; search: string;
  onSearch: (v: string) => void; onAdd?: () => void
}) {
  return (
    <div className="flex items-center justify-between mb-4 flex-wrap gap-3">
      <div className="flex items-center gap-3">
        <h2 className="text-white font-black uppercase tracking-widest text-sm">{title}</h2>
        <span className="bg-orange-500/20 text-orange-500 text-xs font-bold px-2 py-0.5">{count}</span>
      </div>
      <div className="flex items-center gap-3">
        <input
          value={search}
          onChange={(e) => onSearch(e.target.value)}
          placeholder="Pretraži..."
          className="bg-[#111] border border-[#333] focus:border-orange-500 text-white px-3 py-2 text-sm outline-none w-44 placeholder-gray-600"
        />
        {onAdd && (
          <button
            onClick={onAdd}
            className="bg-orange-500 hover:bg-orange-600 text-white font-bold text-xs tracking-widest uppercase px-4 py-2 transition-colors"
          >
            + DODAJ
          </button>
        )}
      </div>
    </div>
  );
}

function TTable({ cols, rows, onEdit, onDelete }: {
  cols: { key: string; label: string }[];
  rows: any[];
  onEdit?: (r: any) => void;
  onDelete?: (r: any) => void;
}) {
  if (rows.length === 0)
    return <div className="p-10 text-center text-gray-600 text-sm">Nema podataka.</div>;
  const hasAct = !!(onEdit || onDelete);
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-sm">
        <thead>
          <tr className="border-b border-[#2a2a2a]">
            {cols.map((c) => (
              <th key={c.key} className="text-left px-4 py-3 text-xs font-bold tracking-widest text-gray-500 uppercase whitespace-nowrap">
                {c.label}
              </th>
            ))}
            {hasAct && (
              <th className="px-4 py-3 text-right text-xs font-bold tracking-widest text-gray-500 uppercase">
                Akcije
              </th>
            )}
          </tr>
        </thead>
        <tbody>
          {rows.map((row, i) => (
            <tr key={i} className="border-b border-[#1e1e1e] hover:bg-white/[0.02] transition-colors">
              {cols.map((c) => (
                <td key={c.key} className="px-4 py-3 text-gray-300 whitespace-nowrap max-w-[200px] truncate">
                  {String(row[c.key] ?? "—")}
                </td>
              ))}
              {hasAct && (
                <td className="px-4 py-3 text-right">
                  <div className="flex items-center justify-end gap-2">
                    {onEdit && (
                      <button
                        onClick={() => onEdit(row)}
                        className="text-xs font-bold text-gray-500 hover:text-orange-500 border border-[#333] hover:border-orange-500 px-3 py-1 transition-colors"
                      >
                        UREDI
                      </button>
                    )}
                    {onDelete && (
                      <button
                        onClick={() => onDelete(row)}
                        className="text-xs font-bold text-gray-500 hover:text-red-400 border border-[#333] hover:border-red-400 px-3 py-1 transition-colors"
                      >
                        BRIŠI
                      </button>
                    )}
                  </div>
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

function Spinner() {
  return <div className="p-10 text-center text-gray-600 text-sm">Učitavanje...</div>;
}

// ── CLANOVI ───────────────────────────────────────────────────
function ClanSection({ role }: { role: string }) {
  const { data, loading, fetch, add, update, remove } = useClanStore();
  const [search, setSearch] = useState("");
  const [modal, setModal] = useState<"add" | "edit" | null>(null);
  const [sel, setSel] = useState<Clan | null>(null);
  const [f, setF] = useState({ ime: "", prezime: "", email: "", telefon: "", datum_rodjenja: "", adresa: "" });
  const [err, setErr] = useState("");
  const canWrite = role === "Admin" || role === "Radnik";

  useEffect(() => { fetch(); }, []);

  const filtered = data.filter((d) =>
    `${d.ime} ${d.prezime} ${d.email ?? ""}`.toLowerCase().includes(search.toLowerCase())
  );

  const openAdd = () => {
    setF({ ime: "", prezime: "", email: "", telefon: "", datum_rodjenja: "", adresa: "" });
    setErr(""); setModal("add");
  };
  const openEdit = (r: Clan) => {
    setSel(r);
    setF({ ime: r.ime, prezime: r.prezime, email: r.email ?? "", telefon: r.telefon ?? "",
      datum_rodjenja: r.datum_rodjenja?.substring(0, 10) ?? "", adresa: r.adresa ?? "" });
    setErr(""); setModal("edit");
  };

  const save = async () => {
    if (!f.ime || !f.prezime) { setErr("Ime i prezime su obavezni."); return; }
    const e = modal === "add"
      ? await add({ ime: f.ime, prezime: f.prezime, email: f.email || undefined,
          telefon: f.telefon || undefined, datum_rodjenja: f.datum_rodjenja || undefined, adresa: f.adresa || undefined })
      : await update({ iD_Clana: sel!.iD_Clana, ime: f.ime, prezime: f.prezime,
          email: f.email || undefined, telefon: f.telefon || undefined,
          datum_rodjenja: f.datum_rodjenja || undefined, adresa: f.adresa || undefined });
    if (e) { setErr(e); return; }
    setModal(null); fetch();
  };

  const del = async (r: Clan) => {
    if (!confirm(`Obrisati člana ${r.ime} ${r.prezime}?`)) return;
    const e = await remove(r.iD_Clana);
    if (e) { alert(e); return; }
    fetch();
  };

  return (
    <div>
      <THeader title="Članovi" count={filtered.length} search={search} onSearch={setSearch} onAdd={canWrite ? openAdd : undefined} />
      <div className="bg-[#1a1a1a] border border-[#2a2a2a]">
        {loading ? <Spinner /> : (
          <TTable
            cols={[{ key: "iD_Clana", label: "ID" }, { key: "ime", label: "Ime" }, { key: "prezime", label: "Prezime" },
              { key: "email", label: "Email" }, { key: "telefon", label: "Telefon" }, { key: "adresa", label: "Adresa" }]}
            rows={filtered}
            onEdit={canWrite ? openEdit : undefined}
            onDelete={role === "Admin" ? del : undefined}
          />
        )}
      </div>
      {modal && (
        <Modal title={modal === "add" ? "Dodaj člana" : "Uredi člana"} onClose={() => setModal(null)}>
          {err && <ErrBox msg={err} />}
          <Field label="Ime" value={f.ime} onChange={(v) => setF({ ...f, ime: v })} required />
          <Field label="Prezime" value={f.prezime} onChange={(v) => setF({ ...f, prezime: v })} required />
          <Field label="Email" value={f.email} onChange={(v) => setF({ ...f, email: v })} type="email" />
          <Field label="Telefon" value={f.telefon} onChange={(v) => setF({ ...f, telefon: v })} />
          <Field label="Datum rođenja" value={f.datum_rodjenja} onChange={(v) => setF({ ...f, datum_rodjenja: v })} type="date" />
          <Field label="Adresa" value={f.adresa} onChange={(v) => setF({ ...f, adresa: v })} />
          <SaveCancel onClose={() => setModal(null)} onSave={save} />
        </Modal>
      )}
    </div>
  );
}

// ── TRENERI ───────────────────────────────────────────────────
function TrenerSection() {
  const { data, loading, fetch, add, update, remove } = useTrenerStore();
  const [search, setSearch] = useState("");
  const [modal, setModal] = useState<"add" | "edit" | null>(null);
  const [sel, setSel] = useState<Trener | null>(null);
  const [f, setF] = useState({ ime_Prezime: "", specijalizacija: "", telefon: "", email: "" });
  const [err, setErr] = useState("");

  useEffect(() => { fetch(); }, []);

  const filtered = data.filter((d) =>
    `${d.ime_Prezime} ${d.email ?? ""}`.toLowerCase().includes(search.toLowerCase())
  );

  const openAdd = () => { setF({ ime_Prezime: "", specijalizacija: "", telefon: "", email: "" }); setErr(""); setModal("add"); };
  const openEdit = (r: Trener) => {
    setSel(r);
    setF({ ime_Prezime: r.ime_Prezime, specijalizacija: r.specijalizacija ?? "", telefon: r.telefon ?? "", email: r.email ?? "" });
    setErr(""); setModal("edit");
  };

  const save = async () => {
    if (!f.ime_Prezime) { setErr("Ime i prezime su obavezni."); return; }
    const e = modal === "add"
      ? await add({ ime_Prezime: f.ime_Prezime, specijalizacija: f.specijalizacija || undefined,
          telefon: f.telefon || undefined, email: f.email || undefined })
      : await update({ iD_Trainer: sel!.iD_Trainer, ime_Prezime: f.ime_Prezime,
          specijalizacija: f.specijalizacija || undefined, telefon: f.telefon || undefined, email: f.email || undefined });
    if (e) { setErr(e); return; }
    setModal(null); fetch();
  };

  const del = async (r: Trener) => {
    if (!confirm(`Obrisati trenera ${r.ime_Prezime}?`)) return;
    const e = await remove(r.iD_Trainer);
    if (e) { alert(e); return; }
    fetch();
  };

  return (
    <div>
      <THeader title="Treneri" count={filtered.length} search={search} onSearch={setSearch} onAdd={openAdd} />
      <div className="bg-[#1a1a1a] border border-[#2a2a2a]">
        {loading ? <Spinner /> : (
          <TTable
            cols={[{ key: "iD_Trainer", label: "ID" }, { key: "ime_Prezime", label: "Ime i Prezime" },
              { key: "specijalizacija", label: "Specijalizacija" }, { key: "email", label: "Email" }, { key: "telefon", label: "Telefon" }]}
            rows={filtered} onEdit={openEdit} onDelete={del}
          />
        )}
      </div>
      {modal && (
        <Modal title={modal === "add" ? "Dodaj trenera" : "Uredi trenera"} onClose={() => setModal(null)}>
          {err && <ErrBox msg={err} />}
          <Field label="Ime i Prezime" value={f.ime_Prezime} onChange={(v) => setF({ ...f, ime_Prezime: v })} required />
          <Field label="Specijalizacija" value={f.specijalizacija} onChange={(v) => setF({ ...f, specijalizacija: v })} />
          <Field label="Email" value={f.email} onChange={(v) => setF({ ...f, email: v })} type="email" />
          <Field label="Telefon" value={f.telefon} onChange={(v) => setF({ ...f, telefon: v })} />
          <SaveCancel onClose={() => setModal(null)} onSave={save} />
        </Modal>
      )}
    </div>
  );
}

// ── CLANARINE ─────────────────────────────────────────────────
function ClanarinaSection({ role }: { role: string }) {
  const { data, loading, fetch, add, update, remove } = useClanarinaStore();
  const [search, setSearch] = useState("");
  const [modal, setModal] = useState<"add" | "edit" | null>(null);
  const [sel, setSel] = useState<Clanarina | null>(null);
  const [f, setF] = useState({ iD_Clana: "", duzina: "", tip: "", datum_Pocetka: "", datum_Isteka: "" });
  const [err, setErr] = useState("");

  useEffect(() => { fetch(); }, []);

  const filtered = data.filter((d) =>
    `${d.iD_Clana} ${d.tip}`.toLowerCase().includes(search.toLowerCase())
  );

  const openAdd = () => { setF({ iD_Clana: "", duzina: "", tip: "", datum_Pocetka: "", datum_Isteka: "" }); setErr(""); setModal("add"); };
  const openEdit = (r: Clanarina) => {
    setSel(r);
    setF({ iD_Clana: String(r.iD_Clana), duzina: String(r.duzina), tip: r.tip,
      datum_Pocetka: r.datum_Pocetka?.substring(0, 10) ?? "", datum_Isteka: r.datum_Isteka?.substring(0, 10) ?? "" });
    setErr(""); setModal("edit");
  };

  const save = async () => {
    if (!f.iD_Clana || !f.tip) { setErr("ID člana i tip su obavezni."); return; }
    const payload = { iD_Clana: Number(f.iD_Clana), duzina: Number(f.duzina), tip: f.tip,
      datum_Pocetka: f.datum_Pocetka, datum_Isteka: f.datum_Isteka };
    const e = modal === "add" ? await add(payload) : await update({ iD_Clanarine: sel!.iD_Clanarine, ...payload });
    if (e) { setErr(e); return; }
    setModal(null); fetch();
  };

  const del = async (r: Clanarina) => {
    if (!confirm("Obrisati članarinu?")) return;
    const e = await remove(r.iD_Clanarine);
    if (e) { alert(e); return; }
    fetch();
  };

  return (
    <div>
      <THeader title="Članarine" count={filtered.length} search={search} onSearch={setSearch} onAdd={openAdd} />
      <div className="bg-[#1a1a1a] border border-[#2a2a2a]">
        {loading ? <Spinner /> : (
          <TTable
            cols={[{ key: "iD_Clanarine", label: "ID" }, { key: "iD_Clana", label: "ID Člana" },
              { key: "tip", label: "Tip" }, { key: "duzina", label: "Dužina (dana)" },
              { key: "datum_Pocetka", label: "Početak" }, { key: "datum_Isteka", label: "Istek" }]}
            rows={filtered} onEdit={openEdit} onDelete={role === "Admin" ? del : undefined}
          />
        )}
      </div>
      {modal && (
        <Modal title={modal === "add" ? "Dodaj članarinu" : "Uredi članarinu"} onClose={() => setModal(null)}>
          {err && <ErrBox msg={err} />}
          <Field label="ID Člana" value={f.iD_Clana} onChange={(v) => setF({ ...f, iD_Clana: v })} required />
          <Field label="Tip (npr. Mesečna)" value={f.tip} onChange={(v) => setF({ ...f, tip: v })} required />
          <Field label="Dužina (dana)" value={f.duzina} onChange={(v) => setF({ ...f, duzina: v })} type="number" />
          <Field label="Datum početka" value={f.datum_Pocetka} onChange={(v) => setF({ ...f, datum_Pocetka: v })} type="date" />
          <Field label="Datum isteka" value={f.datum_Isteka} onChange={(v) => setF({ ...f, datum_Isteka: v })} type="date" />
          <SaveCancel onClose={() => setModal(null)} onSave={save} />
        </Modal>
      )}
    </div>
  );
}

// ── DOLASCI ───────────────────────────────────────────────────
function DolazakSection({ role }: { role: string }) {
  const { data, loading, fetch, add, remove } = useDolazakStore();
  const [search, setSearch] = useState("");
  const [modal, setModal] = useState(false);
  const [f, setF] = useState({ iD_Clana: "", iD_Clanarine: "", datum: "", vreme: "", qR_kod: "" });
  const [err, setErr] = useState("");

  useEffect(() => { fetch(); }, []);

  const filtered = data.filter((d) =>
    `${d.iD_Clana} ${d.datum}`.toLowerCase().includes(search.toLowerCase())
  );

  const save = async () => {
    if (!f.iD_Clana || !f.datum) { setErr("ID člana i datum su obavezni."); return; }
    const e = await add({ iD_Clana: Number(f.iD_Clana), iD_Clanarine: Number(f.iD_Clanarine),
      datum: f.datum, vreme: f.vreme || "00:00:00", qR_kod: f.qR_kod || undefined });
    if (e) { setErr(e); return; }
    setModal(false); fetch();
  };

  const del = async (r: Dolazak) => {
    if (!confirm("Obrisati dolazak?")) return;
    const e = await remove(r.iD_Dolaska);
    if (e) { alert(e); return; }
    fetch();
  };

  return (
    <div>
      <THeader title="Dolasci" count={filtered.length} search={search} onSearch={setSearch}
        onAdd={() => { setF({ iD_Clana: "", iD_Clanarine: "", datum: "", vreme: "", qR_kod: "" }); setErr(""); setModal(true); }}
      />
      <div className="bg-[#1a1a1a] border border-[#2a2a2a]">
        {loading ? <Spinner /> : (
          <TTable
            cols={[{ key: "iD_Dolaska", label: "ID" }, { key: "iD_Clana", label: "ID Člana" },
              { key: "iD_Clanarine", label: "ID Čln." }, { key: "datum", label: "Datum" },
              { key: "vreme", label: "Vreme" }, { key: "qR_kod", label: "QR" }]}
            rows={filtered} onDelete={role === "Admin" ? del : undefined}
          />
        )}
      </div>
      {modal && (
        <Modal title="Dodaj dolazak" onClose={() => setModal(false)}>
          {err && <ErrBox msg={err} />}
          <Field label="ID Člana" value={f.iD_Clana} onChange={(v) => setF({ ...f, iD_Clana: v })} required />
          <Field label="ID Članarine" value={f.iD_Clanarine} onChange={(v) => setF({ ...f, iD_Clanarine: v })} />
          <Field label="Datum" value={f.datum} onChange={(v) => setF({ ...f, datum: v })} type="date" required />
          <Field label="Vreme" value={f.vreme} onChange={(v) => setF({ ...f, vreme: v })} type="time" />
          <Field label="QR Kod" value={f.qR_kod} onChange={(v) => setF({ ...f, qR_kod: v })} />
          <SaveCancel onClose={() => setModal(false)} onSave={save} />
        </Modal>
      )}
    </div>
  );
}

// ── RADNICI ───────────────────────────────────────────────────
function RadnikSection() {
  const { data, loading, fetch, add, update, remove } = useRadnikStore();
  const [search, setSearch] = useState("");
  const [modal, setModal] = useState<"add" | "edit" | null>(null);
  const [sel, setSel] = useState<Radnik | null>(null);
  const [f, setF] = useState({ ime: "", prezime: "", email: "", telefon: "" });
  const [err, setErr] = useState("");

  useEffect(() => { fetch(); }, []);

  const filtered = data.filter((d) =>
    `${d.ime} ${d.prezime} ${d.email ?? ""}`.toLowerCase().includes(search.toLowerCase())
  );

  const openAdd = () => { setF({ ime: "", prezime: "", email: "", telefon: "" }); setErr(""); setModal("add"); };
  const openEdit = (r: Radnik) => {
    setSel(r); setF({ ime: r.ime, prezime: r.prezime, email: r.email ?? "", telefon: r.telefon ?? "" });
    setErr(""); setModal("edit");
  };

  const save = async () => {
    if (!f.ime || !f.prezime) { setErr("Ime i prezime su obavezni."); return; }
    const e = modal === "add"
      ? await add({ ime: f.ime, prezime: f.prezime, email: f.email || undefined, telefon: f.telefon || undefined })
      : await update({ iD_Radnika: sel!.iD_Radnika, ime: f.ime, prezime: f.prezime,
          email: f.email || undefined, telefon: f.telefon || undefined });
    if (e) { setErr(e); return; }
    setModal(null); fetch();
  };

  const del = async (r: Radnik) => {
    if (!confirm(`Obrisati radnika ${r.ime} ${r.prezime}?`)) return;
    const e = await remove(r.iD_Radnika);
    if (e) { alert(e); return; }
    fetch();
  };

  return (
    <div>
      <THeader title="Radnici" count={filtered.length} search={search} onSearch={setSearch} onAdd={openAdd} />
      <div className="bg-[#1a1a1a] border border-[#2a2a2a]">
        {loading ? <Spinner /> : (
          <TTable
            cols={[{ key: "iD_Radnika", label: "ID" }, { key: "ime", label: "Ime" }, { key: "prezime", label: "Prezime" },
              { key: "email", label: "Email" }, { key: "telefon", label: "Telefon" }]}
            rows={filtered} onEdit={openEdit} onDelete={del}
          />
        )}
      </div>
      {modal && (
        <Modal title={modal === "add" ? "Dodaj radnika" : "Uredi radnika"} onClose={() => setModal(null)}>
          {err && <ErrBox msg={err} />}
          <Field label="Ime" value={f.ime} onChange={(v) => setF({ ...f, ime: v })} required />
          <Field label="Prezime" value={f.prezime} onChange={(v) => setF({ ...f, prezime: v })} required />
          <Field label="Email" value={f.email} onChange={(v) => setF({ ...f, email: v })} type="email" />
          <Field label="Telefon" value={f.telefon} onChange={(v) => setF({ ...f, telefon: v })} />
          <SaveCancel onClose={() => setModal(null)} onSave={save} />
        </Modal>
      )}
    </div>
  );
}

// ── ZAHTEVI ───────────────────────────────────────────────────
function ZahtevSection({ role }: { role: string }) {
  const { data, loading, fetch, add, update, remove } = useZahtevStore();
  const [search, setSearch] = useState("");
  const [modal, setModal] = useState<"add" | "edit" | null>(null);
  const [sel, setSel] = useState<Zahtev | null>(null);
  const [f, setF] = useState({ iD_Radnika: "", ime: "", prezime: "", email: "", telefon: "", datum_Rodjenja: "" });
  const [err, setErr] = useState("");

  useEffect(() => { fetch(); }, []);

  const filtered = data.filter((d) =>
    `${d.ime} ${d.prezime} ${d.email ?? ""}`.toLowerCase().includes(search.toLowerCase())
  );

  const openAdd = () => {
    setF({ iD_Radnika: "", ime: "", prezime: "", email: "", telefon: "", datum_Rodjenja: "" });
    setErr(""); setModal("add");
  };
  const openEdit = (r: Zahtev) => {
    setSel(r);
    setF({ iD_Radnika: String(r.iD_Radnika), ime: r.ime, prezime: r.prezime,
      email: r.email ?? "", telefon: r.telefon ?? "", datum_Rodjenja: r.datum_Rodjenja?.substring(0, 10) ?? "" });
    setErr(""); setModal("edit");
  };

  const save = async () => {
    if (!f.ime || !f.prezime) { setErr("Ime i prezime su obavezni."); return; }
    const payload = { iD_Radnika: Number(f.iD_Radnika) || 0, ime: f.ime, prezime: f.prezime,
      email: f.email || undefined, telefon: f.telefon || undefined, datum_Rodjenja: f.datum_Rodjenja || undefined };
    const e = modal === "add" ? await add(payload)
      : await update({ iD_Zahteva: sel!.iD_Zahteva, datum_Upisa: sel!.datum_Upisa, ...payload });
    if (e) { setErr(e); return; }
    setModal(null); fetch();
  };

  const del = async (r: Zahtev) => {
    if (!confirm(`Obrisati zahtev za ${r.ime} ${r.prezime}?`)) return;
    const e = await remove(r.iD_Zahteva);
    if (e) { alert(e); return; }
    fetch();
  };

  return (
    <div>
      <THeader title="Zahtevi za učlanjenje" count={filtered.length} search={search} onSearch={setSearch} onAdd={openAdd} />
      <div className="bg-[#1a1a1a] border border-[#2a2a2a]">
        {loading ? <Spinner /> : (
          <TTable
            cols={[{ key: "iD_Zahteva", label: "ID" }, { key: "ime", label: "Ime" }, { key: "prezime", label: "Prezime" },
              { key: "email", label: "Email" }, { key: "telefon", label: "Telefon" }, { key: "datum_Upisa", label: "Datum upisa" }]}
            rows={filtered} onEdit={openEdit} onDelete={role === "Admin" ? del : undefined}
          />
        )}
      </div>
      {modal && (
        <Modal title={modal === "add" ? "Dodaj zahtev" : "Uredi zahtev"} onClose={() => setModal(null)}>
          {err && <ErrBox msg={err} />}
          <Field label="ID Radnika" value={f.iD_Radnika} onChange={(v) => setF({ ...f, iD_Radnika: v })} />
          <Field label="Ime" value={f.ime} onChange={(v) => setF({ ...f, ime: v })} required />
          <Field label="Prezime" value={f.prezime} onChange={(v) => setF({ ...f, prezime: v })} required />
          <Field label="Email" value={f.email} onChange={(v) => setF({ ...f, email: v })} type="email" />
          <Field label="Telefon" value={f.telefon} onChange={(v) => setF({ ...f, telefon: v })} />
          <Field label="Datum rođenja" value={f.datum_Rodjenja} onChange={(v) => setF({ ...f, datum_Rodjenja: v })} type="date" />
          <SaveCancel onClose={() => setModal(null)} onSave={save} />
        </Modal>
      )}
    </div>
  );
}

// ── KORISNICI (Admin only) ─────────────────────────────────────
function KorisnikSection() {
  const { data, loading, fetch, changeRole } = useKorisnikUserStore();
  const [search, setSearch] = useState("");
  const [modal, setModal] = useState(false);
  const [sel, setSel] = useState<KorisnikUser | null>(null);
  const [newRole, setNewRole] = useState("");
  const [err, setErr] = useState("");

  const roleNames: Record<number, string> = {
    1: "Admin", 2: "Radnik", 3: "Trener", 4: "Clan", 5: "Korisnik"
  };

  useEffect(() => { fetch(); }, []);

  const filtered = data.filter((d) =>
    `${d.username} ${d.email} ${d.firstName} ${d.lastName}`
      .toLowerCase().includes(search.toLowerCase())
  );

  const openEdit = (u: KorisnikUser) => {
    setSel(u); setNewRole(String(u.iD_Role)); setErr(""); setModal(true);
  };

  const save = async () => {
    if (!sel) return;
    const e = await changeRole(sel.iD_Korisnika, Number(newRole));
    if (e) { setErr(e); return; }
    setModal(false); fetch();
  };

  const rows = filtered.map((u) => ({
    ...u,
    roleName: roleNames[u.iD_Role] ?? "Nepoznato",
    statusText: u.status ? "Aktivan" : "Neaktivan",
  }));

  return (
    <div>
      <THeader title="Korisnici" count={filtered.length} search={search} onSearch={setSearch} />
      <div className="bg-[#1a1a1a] border border-[#2a2a2a]">
        {loading ? <Spinner /> : (
          <TTable
            cols={[
              { key: "iD_Korisnika", label: "ID" },
              { key: "username",     label: "Username" },
              { key: "firstName",    label: "Ime" },
              { key: "lastName",     label: "Prezime" },
              { key: "email",        label: "Email" },
              { key: "roleName",     label: "Rola" },
              { key: "statusText",   label: "Status" },
            ]}
            rows={rows}
            onEdit={openEdit}
          />
        )}
      </div>
      {modal && sel && (
        <Modal title={`Promeni rolu — ${sel.username}`} onClose={() => setModal(false)}>
          {err && <ErrBox msg={err} />}
          <div className="mb-2 text-sm text-gray-400">
            Trenutna rola: <span className="text-orange-500 font-bold">{roleNames[sel.iD_Role]}</span>
          </div>
          <div className="mb-4">
            <label className="text-xs font-bold tracking-widest text-gray-400 uppercase block mb-1">
              Nova rola
            </label>
            <select
              value={newRole}
              onChange={(e) => setNewRole(e.target.value)}
              className="w-full bg-[#111] border border-[#333] focus:border-orange-500 text-white px-3 py-2 text-sm outline-none"
            >
              <option value="1">Admin</option>
              <option value="2">Radnik</option>
              <option value="3">Trener</option>
              <option value="4">Clan</option>
              <option value="5">Korisnik</option>
            </select>
          </div>
          <SaveCancel onClose={() => setModal(false)} onSave={save} />
        </Modal>
      )}
    </div>
  );
}

// ── MAIN ──────────────────────────────────────────────────────
export default function AdminPage() {
  const { user, logout } = useAuthStore();
  const navigate = useNavigate();
  const [active, setActive] = useState<MenuId>("dashboard");
  const [sidebarOpen, setSidebarOpen] = useState(true);

  const clanStore = useClanStore();
  const trenerStore = useTrenerStore();
  const clanarinaStore = useClanarinaStore();
  const dolazakStore = useDolazakStore();

  useEffect(() => {
    clanStore.fetch();
    trenerStore.fetch();
    clanarinaStore.fetch();
    dolazakStore.fetch();
  }, []);

  const today = new Date().toISOString().substring(0, 10);
  const dolasciDanas = dolazakStore.data.filter((d) => d.datum?.substring(0, 10) === today).length;
  const aktivneClanarine = clanarinaStore.data.filter((d) => {
    const istek = d.datum_Isteka?.substring(0, 10);
    return istek && istek >= today;
  }).length;

  if (!user) return (
    <div className="min-h-screen bg-[#0f0f0f] flex items-center justify-center">
      <p className="text-gray-500">Učitavanje...</p>
    </div>
  );

  const role = user.role;
  const menuItems = allMenuItems.filter((m) => m.roles.includes(role));
  const activeItem = menuItems.find((m) => m.id === active) ?? menuItems[0];

  return (
    <div className="min-h-screen bg-[#0f0f0f] flex text-white">
      {/* Sidebar */}
      <aside className={`${sidebarOpen ? "w-60" : "w-16"} bg-[#1a1a1a] border-r border-[#2a2a2a] flex flex-col fixed h-full z-40 transition-all duration-300`}>
        <div className="h-16 flex items-center justify-between px-4 border-b border-[#2a2a2a]">
          {sidebarOpen && <img src={logo} alt="Metoda" className="h-9 w-auto" />}
          <button
            onClick={() => setSidebarOpen(!sidebarOpen)}
            className="text-gray-500 hover:text-orange-500 transition-colors ml-auto text-lg"
          >
            {sidebarOpen ? "◀" : "▶"}
          </button>
        </div>
        {sidebarOpen && (
          <div className="px-4 py-4 border-b border-[#2a2a2a]">
            <div className="flex items-center gap-3">
              <div className="w-9 h-9 rounded-full bg-orange-500 flex items-center justify-center font-black text-sm flex-shrink-0">
                {user.username[0].toUpperCase()}
              </div>
              <div className="overflow-hidden">
                <p className="text-white text-sm font-bold truncate">{user.username}</p>
                <p className="text-orange-500 text-xs font-semibold tracking-widest">{role.toUpperCase()}</p>
              </div>
            </div>
          </div>
        )}
        <nav className="flex-1 py-3 overflow-y-auto">
          {menuItems.map((item) => (
            <button
              key={item.id}
              onClick={() => setActive(item.id)}
              className={`w-full flex items-center gap-3 px-4 py-3 text-sm font-semibold transition-all duration-200 ${
                active === item.id
                  ? "bg-orange-500/10 text-orange-500 border-r-2 border-orange-500"
                  : "text-gray-400 hover:text-white hover:bg-white/5"
              }`}
            >
              <span className="text-base flex-shrink-0">{item.icon}</span>
              {sidebarOpen && <span className="tracking-wide">{item.label}</span>}
            </button>
          ))}
        </nav>
        <div className="p-4 border-t border-[#2a2a2a]">
          <button
            onClick={() => { logout(); navigate("/"); }}
            className="w-full flex items-center gap-3 px-2 py-2 text-gray-500 hover:text-red-400 text-sm font-semibold transition-colors"
          >
            <span className="text-base flex-shrink-0">🚪</span>
            {sidebarOpen && <span>Odjavi se</span>}
          </button>
        </div>
      </aside>

      {/* Main content */}
      <main className={`flex-1 ${sidebarOpen ? "ml-60" : "ml-16"} transition-all duration-300 flex flex-col min-h-screen`}>
        <header className="bg-[#1a1a1a] border-b border-[#2a2a2a] h-16 flex items-center justify-between px-6 sticky top-0 z-30">
          <div className="flex items-center gap-3">
            <span className="text-xl">{activeItem.icon}</span>
            <h1 className="text-white font-black uppercase tracking-widest text-base">{activeItem.label}</h1>
          </div>
          <div className="flex items-center gap-3">
            <Link to="/" className="text-gray-500 hover:text-orange-500 text-xs tracking-widest uppercase transition-colors">
              ← Sajt
            </Link>
            <div className="w-px h-5 bg-[#333]" />
            <span className="text-gray-400 text-sm">{user.username}</span>
            <div className="w-8 h-8 rounded-full bg-orange-500 flex items-center justify-center font-black text-xs">
              {user.username[0].toUpperCase()}
            </div>
          </div>
        </header>

        <div className="p-6 flex-1">
          {active === "dashboard" && (
            <div>
              <p className="text-gray-500 text-sm mb-6">
                Dobrodošli, <span className="text-orange-500 font-bold">{user.username}</span>!
              </p>
              <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
                {[
                  { label: "Ukupno članova",   value: clanStore.data.length,  icon: "👥", color: "border-orange-500", bg: "bg-orange-500/10" },
                  { label: "Aktivne članarine", value: aktivneClanarine,       icon: "💳", color: "border-blue-500",   bg: "bg-blue-500/10" },
                  { label: "Treneri",           value: trenerStore.data.length, icon: "🏋️", color: "border-green-500", bg: "bg-green-500/10" },
                  { label: "Dolasci danas",     value: dolasciDanas,           icon: "📅", color: "border-yellow-500", bg: "bg-yellow-500/10" },
                ].map((s) => (
                  <div key={s.label} className={`${s.bg} border-l-4 ${s.color} bg-[#1a1a1a] p-5`}>
                    <div className="flex items-center justify-between mb-2">
                      <span className="text-2xl">{s.icon}</span>
                      <span className="text-3xl font-black text-white">{s.value}</span>
                    </div>
                    <p className="text-gray-400 text-xs font-bold tracking-widest uppercase">{s.label}</p>
                  </div>
                ))}
              </div>
              <div className="bg-[#1a1a1a] border border-[#2a2a2a] p-6">
                <h3 className="text-white font-bold text-xs uppercase tracking-widest mb-4">Brze akcije</h3>
                <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
                  {menuItems.filter((m) => m.id !== "dashboard").slice(0, 4).map((item) => (
                    <button
                      key={item.id}
                      onClick={() => setActive(item.id)}
                      className="bg-[#222] hover:bg-orange-500/10 hover:border-orange-500 border border-[#333] text-gray-300 hover:text-orange-500 p-4 text-xs font-bold tracking-widest uppercase transition-all text-center"
                    >
                      <div className="text-2xl mb-2">{item.icon}</div>
                      {item.label}
                    </button>
                  ))}
                </div>
              </div>
            </div>
          )}
          {active === "clanovi"   && <ClanSection role={role} />}
          {active === "treneri"   && <TrenerSection />}
          {active === "clanarine" && <ClanarinaSection role={role} />}
          {active === "dolasci"   && <DolazakSection role={role} />}
          {active === "radnici"   && <RadnikSection />}
          {active === "zahtevi"   && <ZahtevSection role={role} />}
          {active === "korisnici" && <KorisnikSection />}
        </div>
      </main>
    </div>
  );
}