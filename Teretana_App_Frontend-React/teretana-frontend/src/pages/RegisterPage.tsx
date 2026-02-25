import { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import logo from "../assets/logo.png";
import { authApi } from "../api/authApi";
import { useAuthStore } from "../store/authStore";

export default function RegisterPage() {
  const navigate = useNavigate();
  const { setAuth } = useAuthStore();
  const [form, setForm] = useState({
    firstName: "",
    lastName: "",
    username: "",
    email: "",
    password: "",
    confirmPassword: "",
  });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleRegister = async () => {
    setError("");
    if (!form.firstName || !form.lastName || !form.username || !form.email || !form.password) {
      setError("Popuni sva polja.");
      return;
    }
    if (form.password !== form.confirmPassword) {
      setError("Lozinke se ne poklapaju.");
      return;
    }
    if (form.password.length < 6) {
      setError("Lozinka mora imati najmanje 6 karaktera.");
      return;
    }

    setLoading(true);
    try {
      const res = await authApi.register({
        firstName: form.firstName,
        lastName: form.lastName,
        username: form.username,
        email: form.email,
        password: form.password,
        confirmPassword: form.confirmPassword,
      });

      const data = res.data;
      setAuth(data.accessToken, {
        id: data.userId,
        username: data.username,
        firstName: form.firstName,
        lastName: form.lastName,
        email: data.email,
        role: data.role,
        refId: (data as any).refID ?? undefined,
        refType: data.refType ?? undefined,
      });

      // Svaka nova registracija dobija rolu Korisnik (5)
      // pa uvek ide na /korisnik — ali koristimo data.role
      // za slučaj da se u budućnosti promeni default
      if (data.role === "Korisnik") {
        navigate("/korisnik");
      } else {
        navigate("/admin");
      }
    } catch (e: any) {
      const d = e?.response?.data;
      if (!d) { setError("Greška pri registraciji. Pokušajte ponovo."); return; }
      if (typeof d === "string") { setError(d); return; }
      if (d.errors) {
        const msgs = Object.values(d.errors).flat() as string[];
        setError(msgs.join(", "));
        return;
      }
      setError(d.title || "Greška pri registraciji.");
    } finally {
      setLoading(false);
    }
  };

  const fields = [
    { key: "firstName",       label: "Ime",             type: "text",     placeholder: "Vaše ime" },
    { key: "lastName",        label: "Prezime",          type: "text",     placeholder: "Vaše prezime" },
    { key: "username",        label: "Korisničko ime",   type: "text",     placeholder: "Odaberite korisničko ime" },
    { key: "email",           label: "Email",            type: "email",    placeholder: "vas@email.com" },
    { key: "password",        label: "Lozinka",          type: "password", placeholder: "Min. 6 karaktera" },
    { key: "confirmPassword", label: "Potvrda lozinke",  type: "password", placeholder: "Ponovite lozinku" },
  ];

  return (
    <div
      className="min-h-screen bg-[#111] flex items-center justify-center px-4 py-12"
      style={{ backgroundImage: "radial-gradient(ellipse at 50% 0%, rgba(249,115,22,0.08) 0%, transparent 60%)" }}
    >
      <div className="w-full max-w-md">
        <div className="flex justify-center mb-10">
          <Link to="/"><img src={logo} alt="Metoda" className="h-16 w-auto" /></Link>
        </div>

        <div className="bg-[#1a1a1a] border border-[#2a2a2a] p-10">
          <h2 className="text-2xl font-black uppercase tracking-widest text-white mb-2">
            Registracija
          </h2>
          <p className="text-gray-500 text-sm mb-8">
            Kreirajte vaš nalog za pristup teretani.
          </p>

          {error && (
            <div className="bg-red-500/10 border border-red-500/30 text-red-400 text-sm px-4 py-3 mb-6">
              {error}
            </div>
          )}

          {fields.map((f) => (
            <div key={f.key} className="mb-5">
              <label className="text-xs font-bold tracking-widest text-gray-400 uppercase block mb-2">
                {f.label}
              </label>
              <input
                type={f.type}
                value={form[f.key as keyof typeof form]}
                onChange={(e) => setForm({ ...form, [f.key]: e.target.value })}
                onKeyDown={(e) => e.key === "Enter" && handleRegister()}
                placeholder={f.placeholder}
                className="w-full bg-[#111] border border-[#333] hover:border-[#444] focus:border-orange-500 text-white px-4 py-3 text-sm outline-none transition-colors placeholder-gray-600"
              />
            </div>
          ))}

          <button
            onClick={handleRegister}
            disabled={loading}
            className="w-full bg-orange-500 hover:bg-orange-600 disabled:bg-orange-500/50 text-white font-bold text-sm tracking-widest uppercase py-4 transition-colors duration-200 mt-3"
          >
            {loading ? "Registrovanje..." : "REGISTRUJ SE"}
          </button>

          <p className="text-center text-gray-500 text-sm mt-6">
            Već imate nalog?{" "}
            <Link to="/login" className="text-orange-500 hover:text-orange-400 font-semibold">
              Prijavite se
            </Link>
          </p>

          <p className="text-center mt-4">
            <Link
              to="/"
              className="text-gray-600 hover:text-gray-400 text-xs tracking-widest uppercase transition-colors"
            >
              ← Nazad na sajt
            </Link>
          </p>
        </div>
      </div>
    </div>
  );
}