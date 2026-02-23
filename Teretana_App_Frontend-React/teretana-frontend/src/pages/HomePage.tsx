import { useState, useEffect } from "react";
import logo from "../assets/logo.png";
import img1 from "../assets/class-weightlifting.jpg";
import heroImg from "../assets/heroImg.jpg";
import img2 from "../assets/class-cycling.jpg";
import img3 from "../assets/class-kettlebell.jpg";
import img4 from "../assets/class-cycling2.jpg";
import img5 from "../assets/class-boxing.jpg";
import img6 from "../assets/trainer1.jpg";
import img7 from "../assets/trainer2.jpg";
import img8 from "../assets/trainer3.jpg";
import { Link } from "react-router-dom";

export default function HomePage() {
  const [scrolled, setScrolled] = useState(false);
  const [menuOpen, setMenuOpen] = useState(false);

  useEffect(() => {
    const onScroll = () => setScrolled(window.scrollY > 50);
    window.addEventListener("scroll", onScroll);
    return () => window.removeEventListener("scroll", onScroll);
  }, []);

  const classes = [
    { category: "STRENGTH", title: "WEIGHTLIFTING", img: img1 },
    { category: "CARDIO", title: "INDOOR CYCLING", img: img2 },
    { category: "STRENGTH", title: "KETTLEBELL POWER", img: img3 },
    { category: "CARDIO", title: "INDOOR CYCLING", img: img4 },
    { category: "TRAINING", title: "BOXING", img: img5 },
  ];

  const trainers = [
    { name: "Marko Petrović", role: "GYM TRAINER", img: img6 },
    { name: "Ana Nikolić", role: "CARDIO COACH", img: img7 },
    { name: "Stefan Jović", role: "STRENGTH COACH", img: img8 },
  ];

  const features = [
    {
      icon: "🏃",
      title: "Modern equipment",
      desc: "Najsavremenija oprema za sve vrste treninga i nivoe pripremljenosti.",
    },
    {
      icon: "🥗",
      title: "Healthy nutrition plan",
      desc: "Personalizovani planovi ishrane prilagođeni vašim ciljevima.",
    },
    {
      icon: "🏋️",
      title: "Professional training plan",
      desc: "Stručni treneri kreiraju program specijalno za vas.",
    },
    {
      icon: "❤️",
      title: "Unique to your needs",
      desc: "Svaki trening prilagođen isključivo vašim potrebama i ciljevima.",
    },
  ];

  const plans = [
    {
      name: "Class drop-in",
      price: "39",
      period: "SINGLE CLASS",
      perks: [
        "Slobodan pristup opremom",
        "Unlimited equipments",
        "Personal trainer",
        "Weight losing classes",
        "Month to month",
        "No time restriction",
      ],
    },
    {
      name: "12 Month unlimited",
      price: "99",
      period: "SINGLE CLASS",
      perks: [
        "Slobodan pristup opremom",
        "Unlimited equipments",
        "Personal trainer",
        "Weight losing classes",
        "Month to month",
        "No time restriction",
      ],
    },
    {
      name: "6 Month unlimited",
      price: "59",
      period: "SINGLE CLASS",
      perks: [
        "Slobodan pristup opremom",
        "Unlimited equipments",
        "Personal trainer",
        "Weight losing classes",
        "Month to month",
        "No time restriction",
      ],
    },
  ];

  return (
    <div className="bg-[#111] text-white font-sans overflow-x-hidden">
      {/* ===== NAVBAR ===== */}
      <nav
        className={`fixed top-0 left-0 right-0 z-50 transition-all duration-300 ${scrolled ? "bg-[#0a0a0a] shadow-lg shadow-black/50" : "bg-transparent"}`}
      >
        <div className="max-w-7xl mx-auto px-6 py-3 flex items-center justify-between">
          {/* Logo */}
          <img src={logo} alt="Metoda" className="h-16 w-60" />

          {/* Desktop nav links */}
          <div className="hidden md:flex items-center gap-8">
            {[
              "HOME",
              "ABOUT US",
              "CLASSES",
              "SERVICES",
              "OUR TEAM",
              "CONTACT",
            ].map((item, i) => (
              <a
                key={item}
                href={`#${item.toLowerCase().replace(" ", "-")}`}
                className={`text-sm font-semibold tracking-widest transition-colors hover:text-orange-500 ${i === 0 ? "text-orange-500" : "text-gray-300"}`}
              >
                {item}
              </a>
            ))}
          </div>

          {/* Login dugme */}
          <div className="hidden md:flex items-center gap-4">
            <Link
              to="/login"
              className="text-sm font-bold tracking-widest text-white border border-orange-500 px-5 py-2 hover:bg-orange-500 transition-colors duration-200"
            >
              LOGIN
            </Link>
          </div>

          {/* Mobile hamburger */}
          <button
            className="md:hidden text-white text-2xl"
            onClick={() => setMenuOpen(!menuOpen)}
          >
            {menuOpen ? "✕" : "☰"}
          </button>
        </div>

        {/* Mobile menu */}
        {menuOpen && (
          <div className="md:hidden bg-[#0a0a0a] px-6 py-4 flex flex-col gap-4">
            {[
              "HOME",
              "ABOUT US",
              "CLASSES",
              "SERVICES",
              "OUR TEAM",
              "CONTACT",
            ].map((item) => (
              <a
                key={item}
                href="#"
                className="text-sm font-semibold tracking-widest text-gray-300 hover:text-orange-500"
              >
                {item}
              </a>
            ))}
            <a
              href="/login"
              className="text-sm font-bold text-orange-500 border border-orange-500 px-4 py-2 text-center"
            >
              LOGIN
            </a>
          </div>
        )}
      </nav>

      {/* ===== HERO ===== */}
      <section
        id="home"
        className="relative min-h-screen flex items-center"
        style={{
          backgroundImage: `url(${heroImg})`,
          backgroundSize: "cover",
          backgroundPosition: "center",
        }}
      >
        <div className="absolute inset-0 bg-gradient-to-r from-black/85 via-black/50 to-black/20" />

        <div className="relative z-10 max-w-7xl mx-auto px-6 w-full">
          <div className="max-w-xl">
            <p className="text-gray-400 text-sm font-semibold tracking-[0.3em] mb-4 uppercase">
              Shape Your Body
            </p>
            <h1 className="text-6xl md:text-8xl font-black leading-none mb-6 uppercase">
              BE <span className="text-orange-500">STRONG</span>
              <br />
              TRAINING <span className="text-white">HARD</span>
            </h1>
            <p className="text-gray-400 text-lg mb-10 leading-relaxed">
              Pridruži se najboljoj teretani u gradu. Profesionalni treneri,
              moderna oprema i personalizovani treninzi čekaju te.
            </p>
            <div className="flex gap-4">
              <button className="bg-orange-500 hover:bg-orange-600 text-white font-bold text-sm tracking-widest px-8 py-4 transition-colors duration-200 uppercase">
                GET INFO
              </button>
              <button className="border border-white/30 hover:border-orange-500 text-white font-bold text-sm tracking-widest px-8 py-4 transition-colors duration-200 uppercase">
                OUR CLASSES
              </button>
            </div>
          </div>
        </div>

        <div className="absolute bottom-8 left-1/2 -translate-x-1/2 flex flex-col items-center gap-2 animate-bounce">
          <div className="w-px h-10 bg-orange-500/50" />
          <span className="text-orange-500 text-xs tracking-widest">
            SCROLL
          </span>
        </div>
      </section>

      {/* ===== WHY CHOOSE US ===== */}
      <section id="about-us" className="bg-[#111] py-24">
        <div className="max-w-7xl mx-auto px-6">
          <div className="text-center mb-16">
            <p className="text-orange-500 text-sm font-bold tracking-[0.3em] uppercase mb-3">
              WHY CHOSE US?
            </p>
            <h2 className="text-4xl md:text-5xl font-black uppercase tracking-tight">
              PUSH YOUR LIMITS FORWARD
            </h2>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-10">
            {features.map((f) => (
              <div
                key={f.title}
                className="flex flex-col items-center text-center group"
              >
                <div className="w-20 h-20 rounded-full bg-[#222] flex items-center justify-center text-3xl mb-6 group-hover:bg-orange-500 transition-colors duration-300">
                  {f.icon}
                </div>
                <h3 className="text-white font-bold text-lg mb-3">{f.title}</h3>
                <p className="text-gray-400 text-sm leading-relaxed">
                  {f.desc}
                </p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ===== OUR CLASSES ===== */}
      <section id="classes" className="bg-[#0d0d0d] py-24">
        <div className="max-w-7xl mx-auto px-6">
          <div className="text-center mb-16">
            <p className="text-orange-500 text-sm font-bold tracking-[0.3em] uppercase mb-3">
              OUR CLASSES
            </p>
            <h2 className="text-4xl md:text-5xl font-black uppercase tracking-tight">
              WHAT WE CAN OFFER
            </h2>
          </div>

          {/* Top 3 */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-10">
            {classes.slice(0, 3).map((cls, i) => (
              <div
                key={i}
                className="relative group overflow-hidden cursor-pointer"
                style={{ height: "320px" }}
              >
                <div
                  className="absolute inset-0 bg-cover bg-center transition-transform duration-500 group-hover:scale-110"
                  style={{ backgroundImage: `url(${cls.img})` }}
                />
                <div className="absolute inset-0 bg-gradient-to-t from-black/90 via-black/20 to-transparent" />
                <div className="absolute bottom-0 left-0 right-0 p-6 flex items-end justify-between">
                  <div>
                    <p className="text-orange-500 text-xs font-bold tracking-widest mb-1">
                      {cls.category}
                    </p>
                    <h3 className="text-white text-xl font-black uppercase">
                      {cls.title}
                    </h3>
                  </div>
                  <button className="w-10 h-10 bg-[#333]/80 hover:bg-orange-500 flex items-center justify-center transition-colors duration-200 text-white font-bold">
                    ›
                  </button>
                </div>
              </div>
            ))}
          </div>

          {/* Bottom 2 */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-1 mt-1">
            {classes.slice(3).map((cls, i) => (
              <div
                key={i}
                className="relative group overflow-hidden cursor-pointer"
                style={{ height: "320px" }}
              >
                <div
                  className="absolute inset-0 bg-cover bg-center transition-transform duration-500 group-hover:scale-110"
                  style={{ backgroundImage: `url(${cls.img})` }}
                />
                <div className="absolute inset-0 bg-gradient-to-t from-black/90 via-black/20 to-transparent" />
                <div className="absolute bottom-0 left-0 right-0 p-6 flex items-end justify-between">
                  <div>
                    <p className="text-orange-500 text-xs font-bold tracking-widest mb-1">
                      {cls.category}
                    </p>
                    <h3 className="text-white text-xl font-black uppercase">
                      {cls.title}
                    </h3>
                  </div>
                  <button className="w-10 h-10 bg-[#333]/80 hover:bg-orange-500 flex items-center justify-center transition-colors duration-200 text-white font-bold">
                    ›
                  </button>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ===== CTA BANNER ===== */}
      <section
        className="relative py-32 flex items-center justify-center text-center"
        style={{ backgroundColor: "#1a1208" }}
      >
        <div className="absolute inset-0 bg-black/60" />
        <div className="relative z-10 px-6">
          <h2 className="text-4xl md:text-6xl font-black uppercase mb-4 leading-tight">
            REGISTRATION NOW TO
            <br />
            GET MORE DEALS
          </h2>
          <p className="text-gray-300 text-lg mb-10 tracking-widest uppercase">
            Where health, beauty and fitness meet.
          </p>
          <button className="border-2 border-white hover:bg-orange-500 hover:border-orange-500 text-white font-bold text-sm tracking-[0.3em] px-12 py-4 transition-all duration-200 uppercase">
            APPOINTMENT
          </button>
        </div>
      </section>

      {/* ===== PRICING PLANS ===== */}
      <section id="services" className="bg-[#111] py-24">
        <div className="max-w-7xl mx-auto px-6">
          <div className="text-center mb-16">
            <p className="text-orange-500 text-sm font-bold tracking-[0.3em] uppercase mb-3">
              OUR PLAN
            </p>
            <h2 className="text-4xl md:text-5xl font-black uppercase tracking-tight">
              CHOOSE YOUR PRICING PLAN
            </h2>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 max-w-5xl mx-auto">
            {plans.map((plan) => (
              <div
                key={plan.name}
                className="group relative p-8 flex flex-col transition-all duration-300 hover:-translate-y-2 cursor-pointer border border-[#2a2a2a] hover:border-orange-500 bg-[#1a1a1a] hover:bg-white"
              >
                <h3 className="text-xl font-bold mb-2 text-white group-hover:text-black transition-colors duration-300">
                  {plan.name}
                </h3>
                <span className="text-5xl font-black text-orange-500 mb-1">
                  $ {plan.price}
                </span>
                <p className="text-xs font-bold tracking-widest mb-8 text-gray-500">
                  {plan.period}
                </p>
                <ul className="flex flex-col gap-3 mb-10 flex-1">
                  {plan.perks.map((perk) => (
                    <li
                      key={perk}
                      className="text-sm text-center text-gray-400 group-hover:text-gray-600 transition-colors duration-300"
                    >
                      {perk}
                    </li>
                  ))}
                </ul>
                <button className="w-full py-4 font-bold text-sm tracking-widest uppercase transition-all duration-300 bg-[#2a2a2a] group-hover:bg-orange-500 text-white">
                  ENROLL NOW
                </button>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ===== OUR TEAM ===== */}
      <section id="our-team" className="bg-[#0d0d0d] py-24">
        <div className="max-w-7xl mx-auto px-6">
          <div className="flex items-start justify-between mb-16">
            <div>
              <p className="text-orange-500 text-sm font-bold tracking-[0.3em] uppercase mb-3">
                OUR TEAM
              </p>
              <h2 className="text-4xl md:text-5xl font-black uppercase tracking-tight">
                TRAIN WITH EXPERTS
              </h2>
            </div>
            <button className="hidden md:block border border-white/40 hover:border-orange-500 text-white hover:text-orange-500 font-bold text-xs tracking-widest px-8 py-4 transition-colors duration-200 uppercase">
              APPOINTMENT
            </button>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            {trainers.map((trainer, i) => (
              <div
                key={i}
                className="relative group overflow-hidden cursor-pointer"
                style={{ height: "400px" }}
              >
                <div
                  className="absolute inset-0 bg-cover bg-center transition-transform duration-500 group-hover:scale-105"
                  style={{ backgroundImage: `url(${trainer.img})` }}
                />
                <div className="absolute inset-0 bg-gradient-to-t from-black/80 via-transparent to-transparent opacity-0 group-hover:opacity-100 transition-opacity duration-300" />
                <div
                  className={`absolute bottom-0 left-0 right-0 p-6 transition-all duration-300 ${i === 0 ? "opacity-100" : "opacity-0 group-hover:opacity-100 translate-y-4 group-hover:translate-y-0"}`}
                  style={{
                    background:
                      "linear-gradient(to top, rgba(0,0,0,0.9), transparent)",
                  }}
                >
                  <h3 className="text-white text-xl font-black">
                    {trainer.name}
                  </h3>
                  <p className="text-gray-400 text-xs font-bold tracking-widest">
                    {trainer.role}
                  </p>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ===== CONTACT INFO BAR ===== */}
      <section
        id="contact"
        className="bg-[#0a0a0a] py-12 border-t border-[#1a1a1a]"
      >
        <div className="max-w-7xl mx-auto px-6">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
            {[
              { icon: "📍", lines: ["Ulica sportista 12,", "Beograd, Srbija"] },
              { icon: "📱", lines: ["011-123-456", "060-123-456"] },
              { icon: "✉️", lines: ["support@metoda.com"] },
            ].map((item, i) => (
              <div key={i} className="flex items-center gap-5">
                <div className="w-14 h-14 rounded-full bg-orange-500 flex items-center justify-center text-xl flex-shrink-0">
                  {item.icon}
                </div>
                <div>
                  {item.lines.map((line, j) => (
                    <p
                      key={j}
                      className={
                        j === 0
                          ? "text-white font-semibold"
                          : "text-gray-400 text-sm"
                      }
                    >
                      {line}
                    </p>
                  ))}
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ===== FOOTER ===== */}
      <footer className="bg-[#0a0a0a] py-16 border-t border-[#1a1a1a]">
        <div className="max-w-7xl mx-auto px-6">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-12 mb-12">
            <div className="md:col-span-1">
              <img src={logo} alt="Metoda" className="h-12 w-auto mb-4" />
              <p className="text-gray-400 text-sm leading-relaxed mb-6">
                Najsavremenija teretana u gradu. Posvećeni smo vašem zdravlju i
                fitnesu sa profesionalnim pristupom.
              </p>
              <div className="flex gap-4">
                {["f", "tw", "yt", "ig", "✉"].map((social) => (
                  <a
                    key={social}
                    href="#"
                    className="text-gray-500 hover:text-orange-500 transition-colors text-sm font-bold"
                  >
                    {social}
                  </a>
                ))}
              </div>
            </div>

            <div>
              <h4 className="text-white font-bold text-lg mb-6">
                Useful links
              </h4>
              <ul className="flex flex-col gap-3">
                {["About", "Blog", "Classes", "Contact"].map((link) => (
                  <li key={link}>
                    <a
                      href="#"
                      className="text-gray-400 hover:text-orange-500 text-sm transition-colors"
                    >
                      {link}
                    </a>
                  </li>
                ))}
              </ul>
            </div>

            <div>
              <h4 className="text-white font-bold text-lg mb-6">Support</h4>
              <ul className="flex flex-col gap-3">
                {["Login", "My account", "Subscribe", "Contact"].map((link) => (
                  <li key={link}>
                    <a
                      href="#"
                      className="text-gray-400 hover:text-orange-500 text-sm transition-colors"
                    >
                      {link}
                    </a>
                  </li>
                ))}
              </ul>
            </div>

            <div>
              <h4 className="text-white font-bold text-lg mb-6">
                Tips & Guides
              </h4>
              <div className="flex flex-col gap-6">
                {[
                  "Physical fitness may help prevent depression, anxiety",
                  "Fitness: The best exercise to lose belly fat and tone up...",
                ].map((tip, i) => (
                  <div key={i} className="border-b border-[#1a1a1a] pb-4">
                    <a
                      href="#"
                      className="text-white hover:text-orange-500 text-sm font-medium transition-colors leading-relaxed block mb-2"
                    >
                      {tip}
                    </a>
                    <p className="text-gray-500 text-xs">
                      3 min read &nbsp;|&nbsp; 20 Comment
                    </p>
                  </div>
                ))}
              </div>
            </div>
          </div>

          <div className="border-t border-[#1a1a1a] pt-8 text-center">
            <p className="text-gray-500 text-sm">
              Copyright ©2026 All rights reserved | Metoda
            </p>
          </div>
        </div>
      </footer>
    </div>
  );
}
