import { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import logo from "../assets/logo.png";
import { authApi } from "../api/authApi";
import { useAuthStore } from "../store/authStore";

export default function LoginPage() {
  const navigate = useNavigate();
  const { setAuth } = useAuthStore();
  const [form, setForm] = useState({ username: "", password: "" });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleLogin = async () => {
    setError("");
    if (!form.username || !form.password) {
      setError("Popuni sva polja.");
      return;
    }
    setLoading(true);
    try {
      const res = await authApi.login(form);
      const data = res.data;

      setAuth(data.accessToken, {
        id: data.userId,
        username: data.username,
        firstName: data.username,
        lastName: "",
        email: data.email,
        role: data.role,
        refId: (data as any).refID ?? undefined,
        refType: data.refType ?? undefined,
      });

      // Redirect na osnovu role
      if (data.role === "Korisnik") {
        navigate("/korisnik");
      } else {
        navigate("/admin");
      }
    } catch (err: any) {
      setError(err.response?.data || "Pogrešno korisničko ime ili lozinka.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div
      className="min-h-screen bg-[#111] flex items-center justify-center px-4"
      style={{
        backgroundImage:
          "radial-gradient(ellipse at 50% 0%, rgba(249,115,22,0.08) 0%, transparent 60%)",
      }}
    >
      <div className="w-full max-w-md">
        <div className="flex justify-center mb-10">
          <Link to="/">
            <img src={logo} alt="Metoda" className="h-16 w-auto" />
          </Link>
        </div>

        <div className="bg-[#1a1a1a] border border-[#2a2a2a] p-10">
          <h2 className="text-2xl font-black uppercase tracking-widest text-white mb-2">
            Prijava
          </h2>
          <p className="text-gray-500 text-sm mb-8">
            Unesite vaše podatke za pristup sistemu.
          </p>

          {error && (
            <div className="bg-red-500/10 border border-red-500/30 text-red-400 text-sm px-4 py-3 mb-6">
              {error}
            </div>
          )}

          <div className="mb-5">
            <label className="text-xs font-bold tracking-widest text-gray-400 uppercase block mb-2">
              Korisničko ime
            </label>
            <input
              type="text"
              value={form.username}
              onChange={(e) => setForm({ ...form, username: e.target.value })}
              onKeyDown={(e) => e.key === "Enter" && handleLogin()}
              placeholder="Unesite korisničko ime"
              className="w-full bg-[#111] border border-[#333] hover:border-[#444] focus:border-orange-500 text-white px-4 py-3 text-sm outline-none transition-colors placeholder-gray-600"
            />
          </div>

          <div className="mb-8">
            <label className="text-xs font-bold tracking-widest text-gray-400 uppercase block mb-2">
              Lozinka
            </label>
            <input
              type="password"
              value={form.password}
              onChange={(e) => setForm({ ...form, password: e.target.value })}
              onKeyDown={(e) => e.key === "Enter" && handleLogin()}
              placeholder="Unesite lozinku"
              className="w-full bg-[#111] border border-[#333] hover:border-[#444] focus:border-orange-500 text-white px-4 py-3 text-sm outline-none transition-colors placeholder-gray-600"
            />
          </div>

          <button
            onClick={handleLogin}
            disabled={loading}
            className="w-full bg-orange-500 hover:bg-orange-600 disabled:bg-orange-500/50 text-white font-bold text-sm tracking-widest uppercase py-4 transition-colors duration-200"
          >
            {loading ? "Prijavljivanje..." : "PRIJAVI SE"}
          </button>

          <p className="text-center text-gray-500 text-sm mt-6">
            Nemate nalog?{" "}
            <Link
              to="/register"
              className="text-orange-500 hover:text-orange-400 font-semibold"
            >
              Registrujte se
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