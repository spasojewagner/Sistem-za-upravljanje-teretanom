import { useState } from "react";
import { Link } from "react-router-dom";
import logo from "../assets/logo.png";

type MenuItem = {
  id: string;
  label: string;
  icon: string;
};

const menuItems: MenuItem[] = [
  { id: "dashboard", label: "Dashboard", icon: "📊" },
  { id: "clanovi", label: "Članovi", icon: "👥" },
  { id: "treneri", label: "Treneri", icon: "🏋️" },
  { id: "radnici", label: "Radnici", icon: "👷" },
  { id: "clanarine", label: "Članarine", icon: "💳" },
  { id: "dolasci", label: "Dolasci", icon: "📅" },
  { id: "zahtevi", label: "Zahtevi", icon: "📋" },
];

const stats = [
  { label: "Ukupno članova", value: "—", icon: "👥", color: "border-orange-500" },
  { label: "Aktivne članarine", value: "—", icon: "💳", color: "border-blue-500" },
  { label: "Treneri", value: "—", icon: "🏋️", color: "border-green-500" },
  { label: "Dolasci danas", value: "—", icon: "📅", color: "border-purple-500" },
];

export default function AdminPage() {
  const [activeMenu, setActiveMenu] = useState("dashboard");
  const [sidebarOpen, setSidebarOpen] = useState(true);

  const handleLogout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("role");
    window.location.href = "/";
  };

  return (
    <div className="min-h-screen bg-[#0f0f0f] flex">

      {/* ===== SIDEBAR ===== */}
      <aside
        className={`${sidebarOpen ? "w-64" : "w-16"} bg-[#1a1a1a] border-r border-[#2a2a2a] flex flex-col transition-all duration-300 fixed h-full z-40`}
      >
        {/* Logo */}
        <div className="p-4 border-b border-[#2a2a2a] flex items-center justify-between h-16">
          {sidebarOpen && (
            <img src={logo} alt="Metoda" className="h-9 w-auto" />
          )}
          <button
            onClick={() => setSidebarOpen(!sidebarOpen)}
            className="text-gray-400 hover:text-white transition-colors ml-auto"
          >
            {sidebarOpen ? "◀" : "▶"}
          </button>
        </div>

        {/* Menu */}
        <nav className="flex-1 py-4 overflow-y-auto">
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
              <span className="text-lg flex-shrink-0">{item.icon}</span>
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
            className={`w-full flex items-center gap-3 px-2 py-2 text-sm font-semibold text-gray-500 hover:text-red-400 transition-colors`}
          >
            <span className="text-lg flex-shrink-0">🚪</span>
            {sidebarOpen && <span>Odjavi se</span>}
          </button>
        </div>
      </aside>

      {/* ===== MAIN CONTENT ===== */}
      <main className={`flex-1 ${sidebarOpen ? "ml-64" : "ml-16"} transition-all duration-300`}>

        {/* Top bar */}
        <header className="bg-[#1a1a1a] border-b border-[#2a2a2a] h-16 flex items-center justify-between px-6">
          <div>
            <h1 className="text-white font-black uppercase tracking-widest text-lg">
              {menuItems.find((m) => m.id === activeMenu)?.label ?? "Dashboard"}
            </h1>
          </div>
          <div className="flex items-center gap-4">
            <span className="text-gray-500 text-sm">Admin</span>
            <div className="w-8 h-8 rounded-full bg-orange-500 flex items-center justify-center text-white font-bold text-sm">
              A
            </div>
          </div>
        </header>

        {/* Page content */}
        <div className="p-6">

          {/* ===== DASHBOARD ===== */}
          {activeMenu === "dashboard" && (
            <div>
              <p className="text-gray-500 text-sm mb-8">
                Dobrodošli u admin panel. Ovde možete upravljati svim podacima teretane.
              </p>

              {/* Stats */}
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
                {stats.map((stat) => (
                  <div
                    key={stat.label}
                    className={`bg-[#1a1a1a] border-l-4 ${stat.color} p-6`}
                  >
                    <div className="flex items-center justify-between mb-3">
                      <span className="text-2xl">{stat.icon}</span>
                      <span className="text-3xl font-black text-white">{stat.value}</span>
                    </div>
                    <p className="text-gray-400 text-sm font-semibold">{stat.label}</p>
                  </div>
                ))}
              </div>

              {/* Quick actions */}
              <div className="bg-[#1a1a1a] border border-[#2a2a2a] p-6">
                <h3 className="text-white font-bold text-lg mb-4 uppercase tracking-widest">
                  Brze akcije
                </h3>
                <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
                  {[
                    { label: "Dodaj člana", menu: "clanovi", icon: "➕" },
                    { label: "Dodaj trenera", menu: "treneri", icon: "➕" },
                    { label: "Nova članarina", menu: "clanarine", icon: "💳" },
                    { label: "Zahtevi", menu: "zahtevi", icon: "📋" },
                  ].map((action) => (
                    <button
                      key={action.label}
                      onClick={() => setActiveMenu(action.menu)}
                      className="bg-[#222] hover:bg-orange-500/10 hover:border-orange-500 border border-[#333] text-gray-300 hover:text-orange-500 p-4 text-sm font-semibold transition-all duration-200 text-center"
                    >
                      <div className="text-2xl mb-2">{action.icon}</div>
                      {action.label}
                    </button>
                  ))}
                </div>
              </div>
            </div>
          )}

          {/* ===== OSTALE SEKCIJE - placeholder ===== */}
          {activeMenu !== "dashboard" && (
            <div className="bg-[#1a1a1a] border border-[#2a2a2a] p-10 text-center">
              <div className="text-5xl mb-4">
                {menuItems.find((m) => m.id === activeMenu)?.icon}
              </div>
              <h3 className="text-white font-black text-2xl uppercase tracking-widest mb-3">
                {menuItems.find((m) => m.id === activeMenu)?.label}
              </h3>
              <p className="text-gray-500 text-sm">
                Ova sekcija će biti implementirana kada backend API bude gotov.
              </p>
            </div>
          )}

        </div>
      </main>
    </div>
  );
}