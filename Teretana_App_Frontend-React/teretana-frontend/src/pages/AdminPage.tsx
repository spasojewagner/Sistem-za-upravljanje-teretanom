import { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import logo from "../assets/logo.png";
import { useAuthStore } from "../store/authStore";

type MenuId =
  | "dashboard"
  | "clanovi"
  | "treneri"
  | "clanarine"
  | "dolasci"
  | "radnici"
  | "zahtevi"
  | "administratori"
  | "korisnici";

interface MenuItem {
  id: MenuId;
  label: string;
  icon: string;
  roles: string[];
}

const allMenuItems: MenuItem[] = [
  {
    id: "dashboard",
    label: "Početna",
    icon: "📊",
    roles: ["Admin", "Radnik", "Trener"],
  },
  {
    id: "clanovi",
    label: "Članovi",
    icon: "👥",
    roles: ["Admin", "Radnik", "Trener"],
  },
  { id: "treneri", label: "Treneri", icon: "🏋️", roles: ["Admin"] },
  {
    id: "clanarine",
    label: "Članarine",
    icon: "💳",
    roles: ["Admin", "Radnik"],
  },
  { id: "dolasci", label: "Dolasci", icon: "📅", roles: ["Admin", "Radnik"] },
  { id: "radnici", label: "Radnici", icon: "👷", roles: ["Admin"] },
  { id: "zahtevi", label: "Zahtevi", icon: "📋", roles: ["Admin", "Radnik"] },
  {
    id: "administratori",
    label: "Administratori",
    icon: "🔑",
    roles: ["Admin"],
  },
  { id: "korisnici", label: "Korisnici", icon: "👤", roles: ["Admin"] },
];

const stats = [
  {
    label: "Ukupno članova",
    value: "—",
    icon: "👥",
    color: "border-orange-500",
    bg: "bg-orange-500/10",
  },
  {
    label: "Aktivne članarine",
    value: "—",
    icon: "💳",
    color: "border-blue-500",
    bg: "bg-blue-500/10",
  },
  {
    label: "Treneri",
    value: "—",
    icon: "🏋️",
    color: "border-green-500",
    bg: "bg-green-500/10",
  },
  {
    label: "Dolasci danas",
    value: "—",
    icon: "📅",
    color: "border-yellow-500",
    bg: "bg-yellow-500/10",
  },
];

export default function AdminPage() {
  const { user, logout } = useAuthStore();

  const navigate = useNavigate();
  const [activeMenu, setActiveMenu] = useState<MenuId>("dashboard");
  const [sidebarOpen, setSidebarOpen] = useState(true);

  const role = user?.role ?? "";
  const menuItems = allMenuItems.filter((item) => item.roles.includes(role));
  if (!user) {
    return (
      <div className="min-h-screen bg-[#0f0f0f] flex items-center justify-center">
        <p className="text-gray-500">Učitavanje...</p>
      </div>
    );
  }
  const handleLogout = () => {
    logout();
    navigate("/");
  };

  const activeItem = menuItems.find((m) => m.id === activeMenu) ?? menuItems[0];

  return (
    <div className="min-h-screen bg-[#0f0f0f] flex text-white">
      {/* ===== SIDEBAR ===== */}
      <aside
        className={`${sidebarOpen ? "w-60" : "w-16"} bg-[#1a1a1a] border-r border-[#2a2a2a] flex flex-col fixed h-full z-40 transition-all duration-300`}
      >
        {/* Logo + toggle */}
        <div className="h-16 flex items-center justify-between px-4 border-b border-[#2a2a2a]">
          {sidebarOpen && (
            <img src={logo} alt="Metoda" className="h-9 w-auto" />
          )}
          <button
            onClick={() => setSidebarOpen(!sidebarOpen)}
            className="text-gray-500 hover:text-orange-500 transition-colors ml-auto text-lg"
          >
            {sidebarOpen ? "◀" : "▶"}
          </button>
        </div>

        {/* User info */}
        {sidebarOpen && user && (
          <div className="px-4 py-4 border-b border-[#2a2a2a]">
            <div className="flex items-center gap-3">
              <div className="w-9 h-9 rounded-full bg-orange-500 flex items-center justify-center font-black text-sm flex-shrink-0">
                {user.firstName[0]}
                {user.lastName[0]}
              </div>
              <div className="overflow-hidden">
                <p className="text-white text-sm font-bold truncate">
                  {user.firstName} {user.lastName}
                </p>
                <p className="text-orange-500 text-xs font-semibold tracking-widest">
                  {user.role.toUpperCase()}
                </p>
              </div>
            </div>
          </div>
        )}

        {/* Nav */}
        <nav className="flex-1 py-3 overflow-y-auto">
          {menuItems.map((item) => (
            <button
              key={item.id}
              onClick={() => setActiveMenu(item.id)}
              className={`w-full flex items-center gap-3 px-4 py-3 text-sm font-semibold transition-all duration-200 ${
                activeMenu === item.id
                  ? "bg-orange-500/10 text-orange-500 border-r-2 border-orange-500"
                  : "text-gray-400 hover:text-white hover:bg-white/5"
              }`}
            >
              <span className="text-base flex-shrink-0">{item.icon}</span>
              {sidebarOpen && (
                <span className="tracking-wide">{item.label}</span>
              )}
            </button>
          ))}
        </nav>

        {/* Logout */}
        <div className="p-4 border-t border-[#2a2a2a]">
          <button
            onClick={handleLogout}
            className="w-full flex items-center gap-3 px-2 py-2 text-gray-500 hover:text-red-400 text-sm font-semibold transition-colors"
          >
            <span className="text-base flex-shrink-0">🚪</span>
            {sidebarOpen && <span>Odjavi se</span>}
          </button>
        </div>
      </aside>

      {/* ===== MAIN ===== */}
      <main
        className={`flex-1 ${sidebarOpen ? "ml-60" : "ml-16"} transition-all duration-300 flex flex-col min-h-screen`}
      >
        {/* Top bar */}
        <header className="bg-[#1a1a1a] border-b border-[#2a2a2a] h-16 flex items-center justify-between px-6 sticky top-0 z-30">
          <div className="flex items-center gap-3">
            <span className="text-xl">{activeItem.icon}</span>
            <h1 className="text-white font-black uppercase tracking-widest text-base">
              {activeItem.label}
            </h1>
          </div>
          <div className="flex items-center gap-3">
            <Link
              to="/"
              className="text-gray-500 hover:text-orange-500 text-xs tracking-widest uppercase transition-colors"
            >
              ← Sajt
            </Link>
            <div className="w-px h-5 bg-[#333]" />
            <span className="text-gray-400 text-sm">{user?.username}</span>
            <div className="w-8 h-8 rounded-full bg-orange-500 flex items-center justify-center font-black text-xs">
              {user?.firstName?.[0] ?? "A"}
              {user?.lastName?.[0] ?? ""}
            </div>
          </div>
        </header>

        {/* Content */}
        <div className="p-6 flex-1">
          {/* DASHBOARD */}
          {activeMenu === "dashboard" && (
            <div>
              <p className="text-gray-500 text-sm mb-8">
                Dobrodošli,{" "}
                <span className="text-orange-500 font-bold">
                  {user?.firstName}
                </span>
                ! Ovde možete upravljati podacima teretane.
              </p>

              {/* Stats grid */}
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
                {stats.map((stat) => (
                  <div
                    key={stat.label}
                    className={`${stat.bg} border-l-4 ${stat.color} bg-[#1a1a1a] p-5`}
                  >
                    <div className="flex items-center justify-between mb-2">
                      <span className="text-2xl">{stat.icon}</span>
                      <span className="text-3xl font-black text-white">
                        {stat.value}
                      </span>
                    </div>
                    <p className="text-gray-400 text-xs font-bold tracking-widest uppercase">
                      {stat.label}
                    </p>
                  </div>
                ))}
              </div>

              {/* Quick actions - role based */}
              <div className="bg-[#1a1a1a] border border-[#2a2a2a] p-6">
                <h3 className="text-white font-bold text-sm uppercase tracking-widest mb-4">
                  Brze akcije
                </h3>
                <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
                  {menuItems
                    .filter((m) => m.id !== "dashboard")
                    .slice(0, 4)
                    .map((item) => (
                      <button
                        key={item.id}
                        onClick={() => setActiveMenu(item.id)}
                        className="bg-[#222] hover:bg-orange-500/10 hover:border-orange-500 border border-[#333] text-gray-300 hover:text-orange-500 p-4 text-xs font-bold tracking-widest uppercase transition-all duration-200 text-center"
                      >
                        <div className="text-2xl mb-2">{item.icon}</div>
                        {item.label}
                      </button>
                    ))}
                </div>
              </div>
            </div>
          )}

          {/* SVE OSTALE SEKCIJE - placeholder dok ne implementujemo tabele */}
          {activeMenu !== "dashboard" && (
            <div>
              <div className="flex items-center justify-between mb-6">
                <p className="text-gray-500 text-sm">
                  Upravljanje — {activeItem.label}
                </p>
                <button className="bg-orange-500 hover:bg-orange-600 text-white font-bold text-xs tracking-widest uppercase px-5 py-3 transition-colors">
                  + DODAJ NOVO
                </button>
              </div>

              {/* Placeholder tabela */}
              <div className="bg-[#1a1a1a] border border-[#2a2a2a] overflow-hidden">
                <div className="px-6 py-4 border-b border-[#2a2a2a] flex items-center justify-between">
                  <h3 className="text-white font-bold text-sm uppercase tracking-widest">
                    {activeItem.label}
                  </h3>
                  <input
                    type="text"
                    placeholder="Pretraži..."
                    className="bg-[#111] border border-[#333] focus:border-orange-500 text-white px-4 py-2 text-sm outline-none w-48 placeholder-gray-600"
                  />
                </div>
                <div className="p-12 text-center">
                  <div className="text-5xl mb-4 opacity-20">
                    {activeItem.icon}
                  </div>
                  <p className="text-gray-600 text-sm">
                    Tabela za{" "}
                    <span className="text-orange-500">{activeItem.label}</span>{" "}
                    će biti popunjena kada se poveže sa API-jem.
                  </p>
                </div>
              </div>
            </div>
          )}
        </div>
      </main>
    </div>
  );
}
