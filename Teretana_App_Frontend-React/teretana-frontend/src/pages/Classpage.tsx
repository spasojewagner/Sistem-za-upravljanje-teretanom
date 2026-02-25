import { useState, useEffect } from "react";
import { useParams, Link, useNavigate } from "react-router-dom";

// ─── CLASS DATA ───────────────────────────────────────────────────────────────
const classData = {
  weightlifting: {
    category: "STRENGTH",
    title: "WEIGHTLIFTING",
    tagline: "Build raw power. Sculpt iron will.",
    description:
      "Naš program dizanja tegova dizajniran je za sve nivoe — od početnika do naprednih atletičara. Kroz progresivno opterećenje i stručno vođstvo, razvijate snagu, mišićnu masu i samopouzdanje. Svaki trening je personalizovan kako biste uvek napredovali bezbedno i efikasno.",
    duration: "60 min",
    level: "Svi nivoi",
    calories: "400–600 kcal",
    capacity: "12 polaznika",
    schedule: ["Ponedeljak 08:00", "Sreda 17:00", "Petak 09:00", "Subota 10:00"],
    instructor: "Stefan Jović",
    color: "#f97316",
    gallery: [
      "https://images.unsplash.com/photo-1534438327276-14e5300c3a48?w=800&q=80",
      "https://images.unsplash.com/photo-1517963879433-6ad2b056d712?w=800&q=80",
      "https://images.unsplash.com/photo-1583454110551-21f2fa2afe61?w=800&q=80",
      "https://images.unsplash.com/photo-1526506118085-60ce8714f8c5?w=800&q=80",
      "https://images.unsplash.com/photo-1581009137042-c552e485697a?w=800&q=80",
      "https://images.unsplash.com/photo-1599058917765-a780eda07a3e?w=800&q=80",
      "https://images.unsplash.com/photo-1546519638405-a2ff18e27ca4?w=800&q=80",
      "https://images.unsplash.com/photo-1550345332-09e3ac987658?w=800&q=80",
    ],
  },
  "indoor-cycling": {
    category: "CARDIO",
    title: "INDOOR CYCLING",
    tagline: "Pedal harder. Go further. Feel alive.",
    description:
      "Indoor cycling je intenzivan kardio trening koji sagoreva kalorije, jača srce i poboljšava izdržljivost. U ritmu muzike i uz motivišuće instruktore, svaki čas je iskustvo koje nadilazi obično vežbanje. Idealan za sve koji žele brze rezultate bez opterećenja zglobova.",
    duration: "45 min",
    level: "Početni – Napredni",
    calories: "500–700 kcal",
    capacity: "20 polaznika",
    schedule: ["Utorak 07:00", "Četvrtak 18:00", "Subota 09:00", "Nedelja 11:00"],
    instructor: "Ana Nikolić",
    color: "#f97316",
    gallery: [
      "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800&q=80",
      "https://images.unsplash.com/photo-1571019614242-c5c5dee9f50b?w=800&q=80",
      "https://images.unsplash.com/photo-1593079831268-3381b0db4a77?w=800&q=80",
      "https://images.unsplash.com/photo-1520877880798-5ee004e3f11e?w=800&q=80",
      "https://images.unsplash.com/photo-1596357395217-80de13130e92?w=800&q=80",
      "https://images.unsplash.com/photo-1519311965067-36d3e5f33d39?w=800&q=80",
      "https://images.unsplash.com/photo-1574680096145-d05b474e2155?w=800&q=80",
      "https://images.unsplash.com/photo-1535743686920-55e4145369b9?w=800&q=80",
    ],
  },
  "kettlebell-power": {
    category: "STRENGTH",
    title: "KETTLEBELL POWER",
    tagline: "Functional strength. Total body control.",
    description:
      "Kettlebell Power kombinuje snagu i kardio u jednom eksplozivnom treningu. Koristeći kettlebell tegove različitih težina, razvijate funkcionalne pokrete koji se direktno primenjuju u svakodnevnom životu. Trening poboljšava stabilnost jezgra, koordinaciju i ukupnu fizičku pripremljenost.",
    duration: "50 min",
    level: "Srednji – Napredni",
    calories: "450–650 kcal",
    capacity: "15 polaznika",
    schedule: ["Ponedeljak 19:00", "Sreda 08:00", "Petak 17:00"],
    instructor: "Marko Petrović",
    color: "#f97316",
    gallery: [
      "https://images.unsplash.com/photo-1604480132736-44b781814a5d?w=800&q=80",
      "https://images.unsplash.com/photo-1517344800994-80b20463999c?w=800&q=80",
      "https://images.unsplash.com/photo-1574680178050-55c6a6a96e0a?w=800&q=80",
      "https://images.unsplash.com/photo-1598289431512-b97b0917afba?w=800&q=80",
      "https://images.unsplash.com/photo-1616803689943-5601631c7fec?w=800&q=80",
      "https://images.unsplash.com/photo-1584464491033-06628f3a6b7b?w=800&q=80",
      "https://images.unsplash.com/photo-1545346315-f4c47e3e1b55?w=800&q=80",
      "https://images.unsplash.com/photo-1541534741688-6078c6bfb5c5?w=800&q=80",
    ],
  },
  boxing: {
    category: "TRAINING",
    title: "BOXING",
    tagline: "Strike with precision. Fight with heart.",
    description:
      "Boks trening koji nije samo o borbi — to je kompletna fizička i mentalna transformacija. Naučite pravilne tehnike udaraca, pokrete stopala i odbranu dok sagorevate kalorije i gradite samopouzdanje. Idealno za sve koji žele dinamičan, zabavan i izazovan trening koji donosi stvarne rezultate.",
    duration: "60 min",
    level: "Svi nivoi",
    calories: "600–800 kcal",
    capacity: "10 polaznika",
    schedule: ["Utorak 19:00", "Četvrtak 08:00", "Subota 11:00", "Nedelja 10:00"],
    instructor: "Stefan Jović",
    color: "#f97316",
    gallery: [
      "https://images.unsplash.com/photo-1593526613712-7b4b9a707330?w=800&q=80",
      "https://images.unsplash.com/photo-1549719386-74dfcbf7dbed?w=800&q=80",
      "https://images.unsplash.com/photo-1547919307-1ecb10702e6f?w=800&q=80",
      "https://images.unsplash.com/photo-1574680096145-d05b474e2155?w=800&q=80",
      "https://images.unsplash.com/photo-1517438322307-e67111335449?w=800&q=80",
      "https://images.unsplash.com/photo-1591117207239-788bf8de6c3b?w=800&q=80",
      "https://images.unsplash.com/photo-1544367567-0f2fcb009e0b?w=800&q=80",
      "https://images.unsplash.com/photo-1558611848-73f7eb4001a1?w=800&q=80",
    ],
  },
};

// ─── STAT CARD ────────────────────────────────────────────────────────────────
function StatCard({ label, value }) {
  return (
    <div className="border border-[#2a2a2a] bg-[#1a1a1a] p-5 flex flex-col gap-1 hover:border-orange-500 transition-colors duration-300">
      <p className="text-orange-500 text-xs font-bold tracking-[0.25em] uppercase">{label}</p>
      <p className="text-white font-black text-lg leading-tight">{value}</p>
    </div>
  );
}

// ─── LIGHTBOX ─────────────────────────────────────────────────────────────────
function Lightbox({ images, startIndex, onClose }) {
  const [current, setCurrent] = useState(startIndex);

  useEffect(() => {
    const handler = (e) => {
      if (e.key === "Escape") onClose();
      if (e.key === "ArrowRight") setCurrent((c) => (c + 1) % images.length);
      if (e.key === "ArrowLeft") setCurrent((c) => (c - 1 + images.length) % images.length);
    };
    window.addEventListener("keydown", handler);
    return () => window.removeEventListener("keydown", handler);
  }, [images.length, onClose]);

  return (
    <div
      className="fixed inset-0 z-[100] bg-black/95 flex items-center justify-center"
      onClick={onClose}
    >
      <button
        className="absolute top-6 right-8 text-white text-4xl font-thin hover:text-orange-500 transition-colors z-10"
        onClick={onClose}
      >
        ✕
      </button>

      <button
        className="absolute left-6 text-white text-4xl hover:text-orange-500 transition-colors z-10 select-none"
        onClick={(e) => { e.stopPropagation(); setCurrent((c) => (c - 1 + images.length) % images.length); }}
      >
        ‹
      </button>

      <img
        src={images[current]}
        alt=""
        className="max-h-[85vh] max-w-[85vw] object-contain"
        onClick={(e) => e.stopPropagation()}
        style={{ boxShadow: "0 0 80px rgba(249,115,22,0.15)" }}
      />

      <button
        className="absolute right-6 text-white text-4xl hover:text-orange-500 transition-colors z-10 select-none"
        onClick={(e) => { e.stopPropagation(); setCurrent((c) => (c + 1) % images.length); }}
      >
        ›
      </button>

      <p className="absolute bottom-6 text-gray-500 text-sm tracking-widest">
        {current + 1} / {images.length}
      </p>
    </div>
  );
}

// ─── MAIN COMPONENT ───────────────────────────────────────────────────────────
export default function ClassPage() {
  const { slug } = useParams();
  const navigate = useNavigate();
  const [lightbox, setLightbox] = useState(null); // null or index
  const [scrolled, setScrolled] = useState(false);

  const cls = classData[slug];

  useEffect(() => {
    window.scrollTo(0, 0);
    const onScroll = () => setScrolled(window.scrollY > 50);
    window.addEventListener("scroll", onScroll);
    return () => window.removeEventListener("scroll", onScroll);
  }, [slug]);

  if (!cls) {
    return (
      <div className="min-h-screen bg-[#111] flex items-center justify-center text-white">
        <div className="text-center">
          <p className="text-orange-500 text-6xl font-black mb-4">404</p>
          <p className="text-gray-400 mb-8">Klasa nije pronađena.</p>
          <Link to="/" className="bg-orange-500 text-white font-bold px-8 py-4 text-sm tracking-widest uppercase hover:bg-orange-600 transition-colors">
            NAZAD NA POČETNU
          </Link>
        </div>
      </div>
    );
  }

  return (
    <div className="bg-[#111] text-white font-sans overflow-x-hidden min-h-screen">
      {lightbox !== null && (
        <Lightbox images={cls.gallery} startIndex={lightbox} onClose={() => setLightbox(null)} />
      )}

      {/* ── NAVBAR ── */}
      <nav
        className={`fixed top-0 left-0 right-0 z-50 transition-all duration-300 ${
          scrolled ? "bg-[#0a0a0a] shadow-lg shadow-black/50" : "bg-transparent"
        }`}
      >
        <div className="max-w-7xl mx-auto px-6 py-3 flex items-center justify-between">
          <button
            onClick={() => navigate("/")}
            className="flex items-center gap-3 group"
          >
            <span className="text-orange-500 text-2xl group-hover:text-white transition-colors">←</span>
            <span className="text-sm font-bold tracking-[0.25em] text-gray-400 group-hover:text-white transition-colors uppercase">
              Sve klase
            </span>
          </button>

          <div className="flex items-center gap-2">
            <span className="text-orange-500 text-xs font-bold tracking-[0.3em] uppercase">{cls.category}</span>
            <span className="text-[#333] mx-2">|</span>
            <span className="text-white text-sm font-black tracking-widest uppercase">{cls.title}</span>
          </div>

          <button className="bg-orange-500 hover:bg-orange-600 text-white font-bold text-xs tracking-widest px-6 py-3 transition-colors duration-200 uppercase">
            Prijavi se
          </button>
        </div>
      </nav>

      {/* ── HERO ── */}
      <div className="relative h-[65vh] flex items-end overflow-hidden">
        {/* BG image from gallery[0] */}
        <div
          className="absolute inset-0 bg-cover bg-center scale-105"
          style={{ backgroundImage: `url(${cls.gallery[0]})` }}
        />
        <div className="absolute inset-0 bg-gradient-to-r from-black/95 via-black/70 to-black/30" />
        <div className="absolute inset-0 bg-gradient-to-t from-black/80 via-transparent to-transparent" />

        {/* Decorative accent line */}
        <div className="absolute left-0 top-0 bottom-0 w-1 bg-orange-500" />

        <div className="relative z-10 max-w-7xl mx-auto px-6 w-full pb-16 pt-32">
          <p className="text-orange-500 text-xs font-bold tracking-[0.4em] uppercase mb-4">
            {cls.category}
          </p>
          <h1
            className="font-black uppercase leading-none mb-6"
            style={{
              fontSize: "clamp(3rem, 8vw, 7rem)",
              textShadow: "0 0 80px rgba(249,115,22,0.2)",
            }}
          >
            {cls.title}
          </h1>
          <p className="text-gray-300 text-xl italic tracking-wide" style={{ fontFamily: "Georgia, serif" }}>
            "{cls.tagline}"
          </p>
        </div>
      </div>

      {/* ── INFO SECTION ── */}
      <section className="bg-[#0d0d0d] py-20 border-t border-[#1a1a1a]">
        <div className="max-w-7xl mx-auto px-6">
          <div className="grid grid-cols-1 lg:grid-cols-5 gap-12">
            {/* Description */}
            <div className="lg:col-span-3">
              <p className="text-orange-500 text-xs font-bold tracking-[0.4em] uppercase mb-4">O KLASI</p>
              <p className="text-gray-300 text-lg leading-relaxed mb-10" style={{ fontFamily: "Georgia, serif" }}>
                {cls.description}
              </p>

              {/* Schedule */}
              <div>
                <p className="text-orange-500 text-xs font-bold tracking-[0.4em] uppercase mb-4">RASPORED</p>
                <div className="flex flex-wrap gap-3">
                  {cls.schedule.map((s) => (
                    <span
                      key={s}
                      className="text-xs font-bold tracking-widest text-white border border-[#333] px-4 py-2 hover:border-orange-500 hover:text-orange-500 transition-colors duration-200 cursor-default"
                    >
                      {s}
                    </span>
                  ))}
                </div>
              </div>
            </div>

            {/* Stats */}
            <div className="lg:col-span-2 flex flex-col gap-3">
              <StatCard label="Trajanje" value={cls.duration} />
              <StatCard label="Nivo" value={cls.level} />
              <StatCard label="Kalorije" value={cls.calories} />
              <StatCard label="Kapacitet" value={cls.capacity} />
              <StatCard label="Instruktor" value={cls.instructor} />

              <button className="mt-2 w-full py-5 bg-orange-500 hover:bg-orange-600 text-white font-black text-sm tracking-[0.3em] uppercase transition-colors duration-200">
                PRIJAVI SE NA KLASU →
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* ── GALLERY ── */}
      <section className="bg-[#111] py-20">
        <div className="max-w-7xl mx-auto px-6">
          <div className="flex items-end justify-between mb-12">
            <div>
              <p className="text-orange-500 text-xs font-bold tracking-[0.4em] uppercase mb-3">GALERIJA</p>
              <h2 className="text-3xl md:text-4xl font-black uppercase tracking-tight">
                POGLEDAJ ATMOSFERU
              </h2>
            </div>
            <p className="text-gray-600 text-sm tracking-widest hidden md:block">
              {cls.gallery.length} FOTOGRAFIJA
            </p>
          </div>

          {/* Masonry-style grid */}
          <div
            className="grid gap-2"
            style={{
              gridTemplateColumns: "repeat(4, 1fr)",
              gridAutoRows: "220px",
            }}
          >
            {cls.gallery.map((img, i) => {
              // Make first image large, every 5th wide, vary heights
              const isHero = i === 0;
              const isWide = i === 4;

              return (
                <div
                  key={i}
                  className="relative group overflow-hidden cursor-pointer"
                  style={{
                    gridColumn: isHero ? "span 2" : isWide ? "span 2" : "span 1",
                    gridRow: isHero ? "span 2" : "span 1",
                  }}
                  onClick={() => setLightbox(i)}
                >
                  <img
                    src={img}
                    alt=""
                    className="absolute inset-0 w-full h-full object-cover transition-transform duration-700 group-hover:scale-110"
                  />
                  {/* Overlay */}
                  <div className="absolute inset-0 bg-black/0 group-hover:bg-black/40 transition-all duration-300" />
                  {/* Zoom icon */}
                  <div className="absolute inset-0 flex items-center justify-center opacity-0 group-hover:opacity-100 transition-opacity duration-300">
                    <div className="w-12 h-12 border-2 border-white flex items-center justify-center text-white text-xl font-thin">
                      ⊕
                    </div>
                  </div>
                  {/* Orange corner accent */}
                  <div className="absolute bottom-0 left-0 w-0 h-1 bg-orange-500 group-hover:w-full transition-all duration-500" />
                </div>
              );
            })}
          </div>
        </div>
      </section>

      {/* ── OTHER CLASSES CTA ── */}
      <section className="bg-[#0a0a0a] py-16 border-t border-[#1a1a1a]">
        <div className="max-w-7xl mx-auto px-6 text-center">
          <p className="text-gray-500 text-xs font-bold tracking-[0.4em] uppercase mb-4">ISTRAŽI VIŠE</p>
          <h3 className="text-2xl md:text-3xl font-black uppercase mb-8">
            POGLEDAJ I OSTALE KLASE
          </h3>
          <div className="flex flex-wrap justify-center gap-3">
            {Object.entries(classData)
              .filter(([key]) => key !== slug)
              .map(([key, val]) => (
                <Link
                  key={key}
                  to={`/class/${key}`}
                  className="border border-[#2a2a2a] hover:border-orange-500 text-gray-400 hover:text-white px-6 py-3 text-xs font-bold tracking-widest uppercase transition-all duration-200 group"
                >
                  <span className="text-orange-500 group-hover:text-orange-400 text-[10px] block tracking-[0.3em] mb-0.5">{val.category}</span>
                  {val.title}
                </Link>
              ))}
          </div>
        </div>
      </section>

      {/* ── MINI FOOTER ── */}
      <footer className="bg-[#0a0a0a] py-6 border-t border-[#111]">
        <div className="max-w-7xl mx-auto px-6 flex items-center justify-between">
          <p className="text-gray-600 text-xs tracking-widest">© 2026 METODA</p>
          <Link to="/" className="text-gray-500 hover:text-orange-500 text-xs font-bold tracking-widest uppercase transition-colors">
            ← Nazad na početnu
          </Link>
        </div>
      </footer>
    </div>
  );
}