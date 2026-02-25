import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuthStore } from "../store/authStore";
import { useZahtevStore } from "../store/stores";
import logo from "../assets/logo.png";

export default function KorisnikPage() {
  const { user, logout } = useAuthStore();
  const { add } = useZahtevStore();
  const navigate = useNavigate();

  const [f, setF] = useState({
    ime: "", prezime: "", email: "", telefon: "", datum_Rodjenja: ""
  });
  const [err, setErr] = useState("");
  const [success, setSuccess] = useState(false);
  const [loading, setLoading] = useState(false);

  const handleSubmit = async () => {
    if (!f.ime || !f.prezime) { setErr("Ime i prezime su obavezni."); return; }
    setLoading(true);
    const e = await add({
      iD_Radnika: 0, // Korisnik sam podnosi, nije vezan za radnika
      ime: f.ime,
      prezime: f.prezime,
      email: f.email || undefined,
      telefon: f.telefon || undefined,
      datum_Rodjenja: f.datum_Rodjenja || undefined,
    });
    setLoading(false);
    if (e) { setErr(e); return; }
    setSuccess(true);
    setErr("");
  };

  return (
    <div className="min-h-screen bg-[#0f0f0f] text-white flex flex-col">
      {/* Header */}
      <header className="bg-[#1a1a1a] border-b border-[#2a2a2a] h-16 flex items-center justify-between px-6">
        <img src={logo} alt="Metoda" className="h-9 w-auto" />
        <div className="flex items-center gap-4">
          <span className="text-gray-400 text-sm">{user?.username}</span>
          <span className="bg-orange-500/20 text-orange-500 text-xs font-bold px-2 py-1">KORISNIK</span>
          <button
            onClick={() => { logout(); navigate("/"); }}
            className="text-gray-500 hover:text-red-400 text-sm transition-colors"
          >
            Odjavi se
          </button>
        </div>
      </header>

      {/* Content */}
      <main className="flex-1 flex items-center justify-center p-6">
        <div className="w-full max-w-md">
          <div className="bg-[#1a1a1a] border border-[#2a2a2a] p-8">
            <div className="mb-6">
              <h1 className="text-white font-black uppercase tracking-widest text-lg mb-1">
                Zahtev za učlanjenje
              </h1>
              <p className="text-gray-500 text-sm">
                Popunite obrazac i vaš zahtev će biti pregledan od strane administratora.
              </p>
            </div>

            {success ? (
              <div className="text-center py-8">
                <div className="text-5xl mb-4">✅</div>
                <h2 className="text-white font-bold text-lg mb-2">Zahtev je poslat!</h2>
                <p className="text-gray-400 text-sm mb-6">
                  Administrator će pregledati vaš zahtev i kontaktirati vas.
                </p>
                <button
                  onClick={() => { setSuccess(false); setF({ ime:"", prezime:"", email:"", telefon:"", datum_Rodjenja:"" }); }}
                  className="border border-[#333] hover:border-orange-500 text-gray-400 hover:text-orange-500 text-xs font-bold tracking-widest uppercase px-6 py-3 transition-colors"
                >
                  NOVI ZAHTEV
                </button>
              </div>
            ) : (
              <>
                {err && (
                  <div className="bg-red-500/10 border border-red-500/30 text-red-400 text-sm px-4 py-2 mb-4 rounded">
                    {err}
                  </div>
                )}

                {(["ime","prezime","email","telefon"] as const).map((key) => (
                  <div key={key} className="mb-4">
                    <label className="text-xs font-bold tracking-widest text-gray-400 uppercase block mb-1">
                      {key === "ime" ? "Ime" : key === "prezime" ? "Prezime" : key === "email" ? "Email" : "Telefon"}
                      {(key === "ime" || key === "prezime") && <span className="text-orange-500 ml-1">*</span>}
                    </label>
                    <input
                      type={key === "email" ? "email" : "text"}
                      value={f[key]}
                      onChange={(e) => setF({ ...f, [key]: e.target.value })}
                      className="w-full bg-[#111] border border-[#333] focus:border-orange-500 text-white px-3 py-2 text-sm outline-none"
                    />
                  </div>
                ))}

                <div className="mb-4">
                  <label className="text-xs font-bold tracking-widest text-gray-400 uppercase block mb-1">
                    Datum rođenja
                  </label>
                  <input
                    type="date"
                    value={f.datum_Rodjenja}
                    onChange={(e) => setF({ ...f, datum_Rodjenja: e.target.value })}
                    className="w-full bg-[#111] border border-[#333] focus:border-orange-500 text-white px-3 py-2 text-sm outline-none"
                  />
                </div>

                <button
                  onClick={handleSubmit}
                  disabled={loading}
                  className="w-full bg-orange-500 hover:bg-orange-600 disabled:opacity-50 text-white font-bold text-xs tracking-widest uppercase py-3 transition-colors mt-2"
                >
                  {loading ? "SLANJE..." : "POŠALJI ZAHTEV"}
                </button>
              </>
            )}
          </div>
        </div>
      </main>
    </div>
  );
}