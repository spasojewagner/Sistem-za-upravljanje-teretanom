using DAL.Abstract;
using DAL.Impl;
using Entities;

namespace TestConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TEST TERETANA API ===\n");

            try
            {
                // ===== TEST RADNIK =====
                Console.WriteLine(">>> TEST RADNIK <<<");
                IRadnikRepository radnikRepo = new RadnikRepository();

                // Proveri da li radnik sa ovim emailom već postoji
                var postojeciRadnik = radnikRepo.GetByEmail("jovana@gym.com");
                if (postojeciRadnik != null && postojeciRadnik.ID_Radnika > 0)
                {
                    Console.WriteLine("⚠ Radnik sa ovim emailom već postoji, preskačem dodavanje.");
                }
                else
                {
                    Radnik radnik = new Radnik
                    {
                        Ime = "Jovana",
                        Prezime = "Jović",
                        Email = "jovana@gym.com",
                        Telefon = "0609876543"
                    };

                    if (radnikRepo.Add(radnik))
                    {
                        Console.WriteLine("✓ Radnik uspešno dodat!");
                    }
                    else
                    {
                        Console.WriteLine("✗ Greška pri dodavanju radnika.");
                    }
                }

                var sviRadnici = radnikRepo.GetAll();
                Console.WriteLine($"Broj radnika u bazi: {sviRadnici.Count}");
                foreach (var r in sviRadnici)
                {
                    Console.WriteLine($"  - ID: {r.ID_Radnika}, {r.Ime} {r.Prezime} ({r.Email})");
                }

                // ===== TEST TRENER =====
                Console.WriteLine("\n>>> TEST TRENER <<<");
                ITrenerRepository trenerRepo = new TrenerRepository();

                // Proveri da li trener sa ovim emailom već postoji
                var postojeciTrener = trenerRepo.GetByEmail("marko@gym.com");
                if (postojeciTrener != null && postojeciTrener.ID_Trainer > 0)
                {
                    Console.WriteLine("⚠ Trener sa ovim emailom već postoji, preskačem dodavanje.");
                }
                else
                {
                    Trener trener = new Trener
                    {
                        Ime_Prezime = "Marko Marković",
                        Specijalizacija = "Fitnes",
                        Email = "marko@gym.com",
                        Telefon = "0601234567"
                    };

                    if (trenerRepo.Add(trener))
                    {
                        Console.WriteLine("✓ Trener uspešno dodat!");
                    }
                    else
                    {
                        Console.WriteLine("✗ Greška pri dodavanju trenera.");
                    }
                }

                var sviTreneri = trenerRepo.GetAll();
                Console.WriteLine($"Broj trenera u bazi: {sviTreneri.Count}");
                foreach (var t in sviTreneri)
                {
                    Console.WriteLine($"  - ID: {t.ID_Trainer}, {t.Ime_Prezime}, Specijalizacija: {t.Specijalizacija}");
                }

                // ===== TEST CLAN =====
                Console.WriteLine("\n>>> TEST CLAN <<<");
                IClanRepository clanRepo = new ClanRepository();

                // Proveri da li član sa ovim emailom već postoji
                var postojeciClan = clanRepo.GetByEmail("stefan@email.com");
                if (postojeciClan != null && postojeciClan.ID_Clana > 0)
                {
                    Console.WriteLine("⚠ Član sa ovim emailom već postoji, preskačem dodavanje.");
                }
                else
                {
                    Clan clan = new Clan
                    {
                        Ime = "Stefan",
                        Prezime = "Stefanović",
                        Email = "stefan@email.com",
                        Telefon = "0601111111",
                        Datum_rodjenja = new DateTime(1995, 5, 15),
                        Adresa = "Beograd, Kneza Miloša 10"
                    };

                    if (clanRepo.Add(clan))
                    {
                        Console.WriteLine("✓ Član uspešno dodat!");
                    }
                    else
                    {
                        Console.WriteLine("✗ Greška pri dodavanju člana.");
                    }
                }

                var sviClanovi = clanRepo.GetAll();
                Console.WriteLine($"Broj članova u bazi: {sviClanovi.Count}");
                foreach (var c in sviClanovi)
                {
                    Console.WriteLine($"  - ID: {c.ID_Clana}, {c.Ime} {c.Prezime}, Email: {c.Email}, Datum rođenja: {c.Datum_rodjenja?.ToString("dd.MM.yyyy")}");
                }

                // ===== TEST CLANARINA =====
                Console.WriteLine("\n>>> TEST CLANARINA <<<");
                if (sviClanovi.Count > 0)
                {
                    IClanarinaRepository clanarinaRepo = new ClanarinaRepository();

                    // Proveri da li član već ima aktivnu članarinu
                    var aktivnaClanarina = clanarinaRepo.GetAktivnaClanarina(sviClanovi[0].ID_Clana);
                    if (aktivnaClanarina != null && aktivnaClanarina.ID_Clanarine > 0)
                    {
                        Console.WriteLine($"⚠ Član {sviClanovi[0].Ime} već ima aktivnu članarinu (ID: {aktivnaClanarina.ID_Clanarine}), preskačem dodavanje nove.");
                    }
                    else
                    {
                        Clanarina clanarina = new Clanarina
                        {
                            ID_Clana = sviClanovi[0].ID_Clana,
                            Tip = "Mesečna",
                            Duzina = 30,
                            Datum_Pocetka = DateTime.Now,
                            Datum_Isteka = DateTime.Now.AddDays(30)
                        };

                        if (clanarinaRepo.Add(clanarina))
                        {
                            Console.WriteLine("✓ Članarina uspešno dodata!");
                        }
                        else
                        {
                            Console.WriteLine("✗ Greška pri dodavanju članarine.");
                        }
                    }

                    var clanarine = clanarinaRepo.GetByIdClana(sviClanovi[0].ID_Clana);
                    Console.WriteLine($"Broj članarina za člana {sviClanovi[0].Ime}: {clanarine.Count}");
                    foreach (var cl in clanarine)
                    {
                        Console.WriteLine($"  - ID: {cl.ID_Clanarine}, Tip: {cl.Tip}, Od: {cl.Datum_Pocetka:dd.MM.yyyy}, Do: {cl.Datum_Isteka:dd.MM.yyyy}");
                    }

                    // ===== TEST DOLAZAK =====
                    Console.WriteLine("\n>>> TEST DOLAZAK <<<");
                    if (clanarine.Count > 0)
                    {
                        IDolazakRepository dolazakRepo = new DolazakRepository();

                        // Proveri da li dolazak sa ovim QR kodom već postoji
                        string testQRKod = $"QR_TEST_{DateTime.Now:yyyyMMdd}";
                        var postojeciDolazak = dolazakRepo.GetByQRKod(testQRKod);

                        if (postojeciDolazak != null && postojeciDolazak.ID_Dolaska > 0)
                        {
                            Console.WriteLine($"⚠ Dolazak sa QR kodom {testQRKod} već postoji, preskačem dodavanje.");
                        }
                        else
                        {
                            Dolazak dolazak = new Dolazak
                            {
                                ID_Clana = sviClanovi[0].ID_Clana,
                                ID_Clanarine = clanarine[0].ID_Clanarine,
                                Datum = DateTime.Now,
                                Vreme = DateTime.Now.TimeOfDay,
                                QR_kod = testQRKod
                            };

                            if (dolazakRepo.Add(dolazak))
                            {
                                Console.WriteLine("✓ Dolazak uspešno evidentiran!");
                            }
                            else
                            {
                                Console.WriteLine("✗ Greška pri evidenciji dolaska.");
                            }
                        }

                        var dolasci = dolazakRepo.GetByIdClana(sviClanovi[0].ID_Clana);
                        Console.WriteLine($"Broj dolazaka za člana {sviClanovi[0].Ime}: {dolasci.Count}");
                        foreach (var d in dolasci)
                        {
                            Console.WriteLine($"  - ID: {d.ID_Dolaska}, Datum: {d.Datum:dd.MM.yyyy}, Vreme: {d.Vreme}, QR: {d.QR_kod}");
                        }

                        // Broj dolazaka danas
                        int brojDanasnjih = dolazakRepo.GetBrojDolazakaZaDanas();
                        Console.WriteLine($"Ukupno dolazaka danas: {brojDanasnjih}");
                    }
                }

                // ===== TEST ZAHTEV ZA UCLANJENJE =====
                Console.WriteLine("\n>>> TEST ZAHTEV ZA UCLANJENJE <<<");
                if (sviRadnici.Count > 0)
                {
                    IZahtevZaUclanjenjeRepository zahtevRepo = new ZahtevZaUclanjenjeRepository();

                    // Za zahteve nema unique constraint, ali možemo proveriti da li već postoji sličan zahtev
                    var postojeciZahtevi = zahtevRepo.GetByIdRadnika(sviRadnici[0].ID_Radnika);
                    bool imaSlicniZahtev = false;

                    foreach (var z in postojeciZahtevi)
                    {
                        if (z.Email == "nikola@email.com" && z.Datum_Upisa.Date == DateTime.Now.Date)
                        {
                            imaSlicniZahtev = true;
                            break;
                        }
                    }

                    if (imaSlicniZahtev)
                    {
                        Console.WriteLine("⚠ Sličan zahtev već postoji za danas, preskačem dodavanje.");
                    }
                    else
                    {
                        ZahtevZaUclanjenje zahtev = new ZahtevZaUclanjenje
                        {
                            ID_Radnika = sviRadnici[0].ID_Radnika,
                            Ime = "Nikola",
                            Prezime = "Nikolić",
                            Datum_Rodjenja = new DateTime(1998, 8, 20),
                            Email = "nikola@email.com",
                            Telefon = "0603333333",
                            Datum_Upisa = DateTime.Now
                        };

                        if (zahtevRepo.Add(zahtev))
                        {
                            Console.WriteLine("✓ Zahtev za učlanjenje uspešno kreiran!");
                        }
                        else
                        {
                            Console.WriteLine("✗ Greška pri kreiranju zahteva.");
                        }
                    }

                    var zahtevi = zahtevRepo.GetByIdRadnika(sviRadnici[0].ID_Radnika);
                    Console.WriteLine($"Broj zahteva radnika {sviRadnici[0].Ime}: {zahtevi.Count}");
                    foreach (var z in zahtevi)
                    {
                        Console.WriteLine($"  - ID: {z.ID_Zahteva}, {z.Ime} {z.Prezime}, Datum upisa: {z.Datum_Upisa:dd.MM.yyyy HH:mm}");
                    }
                }

                // ===== TEST TRENER-CLAN VEZA =====
                Console.WriteLine("\n>>> TEST TRENER-CLAN VEZA <<<");
                if (sviTreneri.Count > 0 && sviClanovi.Count > 0)
                {
                    ITrenerClanRepository trenerClanRepo = new TrenerClanRepository();

                    // Proveri da li veza već postoji
                    if (trenerClanRepo.Exists(sviTreneri[0].ID_Trainer, sviClanovi[0].ID_Clana))
                    {
                        Console.WriteLine($"⚠ Veza između trenera {sviTreneri[0].Ime_Prezime} i člana {sviClanovi[0].Ime} {sviClanovi[0].Prezime} već postoji, preskačem dodavanje.");
                    }
                    else
                    {
                        if (trenerClanRepo.Add(sviTreneri[0].ID_Trainer, sviClanovi[0].ID_Clana))
                        {
                            Console.WriteLine($"✓ Veza trener-član uspešno kreirana!");
                        }
                        else
                        {
                            Console.WriteLine("✗ Greška pri kreiranju veze.");
                        }
                    }

                    var clanoviTrenera = trenerClanRepo.GetClanoviByIdTrenera(sviTreneri[0].ID_Trainer);
                    Console.WriteLine($"Broj članova trenera {sviTreneri[0].Ime_Prezime}: {clanoviTrenera.Count}");
                    foreach (var c in clanoviTrenera)
                    {
                        Console.WriteLine($"  - ID: {c.ID_Clana}, {c.Ime} {c.Prezime}");
                    }

                    var treneriClana = trenerClanRepo.GetTreneriByIdClana(sviClanovi[0].ID_Clana);
                    Console.WriteLine($"Broj trenera člana {sviClanovi[0].Ime}: {treneriClana.Count}");
                    foreach (var t in treneriClana)
                    {
                        Console.WriteLine($"  - ID: {t.ID_Trainer}, {t.Ime_Prezime}");
                    }

                    bool postoji = trenerClanRepo.Exists(sviTreneri[0].ID_Trainer, sviClanovi[0].ID_Clana);
                    Console.WriteLine($"Veza postoji: {postoji}");
                }

                // ===== TEST AKTIVNA CLANARINA =====
                Console.WriteLine("\n>>> TEST AKTIVNA ČLANARINA <<<");
                if (sviClanovi.Count > 0)
                {
                    IClanarinaRepository clanarinaRepo = new ClanarinaRepository();
                    var aktivnaClanarina = clanarinaRepo.GetAktivnaClanarina(sviClanovi[0].ID_Clana);

                    if (aktivnaClanarina != null && aktivnaClanarina.ID_Clanarine > 0)
                    {
                        Console.WriteLine($"✓ Član {sviClanovi[0].Ime} ima aktivnu članarinu!");
                        Console.WriteLine($"  ID: {aktivnaClanarina.ID_Clanarine}");
                        Console.WriteLine($"  Tip: {aktivnaClanarina.Tip}");
                        Console.WriteLine($"  Važi od: {aktivnaClanarina.Datum_Pocetka:dd.MM.yyyy}");
                        Console.WriteLine($"  Važi do: {aktivnaClanarina.Datum_Isteka:dd.MM.yyyy}");
                    }
                    else
                    {
                        Console.WriteLine($"✗ Član {sviClanovi[0].Ime} nema aktivnu članarinu.");
                    }

                    // Istekle članarine
                    var istekleClanarine = clanarinaRepo.GetIstekleClanarine();
                    Console.WriteLine($"\nBroj isteklih članarina: {istekleClanarine.Count}");
                    foreach (var ic in istekleClanarine)
                    {
                        Console.WriteLine($"  - Član ID: {ic.ID_Clana}, Tip: {ic.Tip}, Istekla: {ic.Datum_Isteka:dd.MM.yyyy}");
                    }
                }

                // ===== TEST UPDATE OPERACIJA =====
                Console.WriteLine("\n>>> TEST UPDATE <<<");
                if (sviClanovi.Count > 0)
                {
                    var clanZaUpdate = sviClanovi[0];
                    Console.WriteLine($"Stara adresa: {clanZaUpdate.Adresa}");

                    clanZaUpdate.Adresa = "Nova adresa - Novi Sad, Bulevar Oslobođenja 50";

                    if (clanRepo.Update(clanZaUpdate))
                    {
                        Console.WriteLine("✓ Član uspešno ažuriran!");

                        var azuriranClan = clanRepo.Get(clanZaUpdate.ID_Clana);
                        Console.WriteLine($"Nova adresa: {azuriranClan.Adresa}");
                    }
                    else
                    {
                        Console.WriteLine("✗ Greška pri ažuriranju člana.");
                    }
                }

                // ===== SAFE DELETE TEST =====
                Console.WriteLine("\n>>> SAFE DELETE TEST <<<");
                Console.WriteLine("Da li želiš da testiraš DELETE operaciju? (da/ne)");
                string odgovor = Console.ReadLine();

                if (odgovor?.ToLower() == "da")
                {
                    // Kreiraj novog člana samo za brisanje
                    Clan clanZaBrisanje = new Clan
                    {
                        Ime = "Test",
                        Prezime = "Za Brisanje",
                        Email = "test.delete@email.com"
                    };

                    if (clanRepo.Add(clanZaBrisanje))
                    {
                        Console.WriteLine("✓ Testni član kreiran.");

                        // Odmah ga obriši
                        var sviClanoviTemp = clanRepo.GetAll();
                        var poslednji = sviClanoviTemp[sviClanoviTemp.Count - 1];

                        if (clanRepo.Delete(poslednji.ID_Clana))
                        {
                            Console.WriteLine("✓ Testni član uspešno obrisan!");
                        }
                        else
                        {
                            Console.WriteLine("✗ Greška pri brisanju testnog člana.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("✗ Greška pri kreiranju testnog člana.");
                    }
                }
                else
                {
                    Console.WriteLine("⚠ DELETE test preskočen.");
                }

                Console.WriteLine("\n=== TESTIRANJE ZAVRŠENO USPEŠNO ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗✗✗ KRITIČNA GREŠKA ✗✗✗");
                Console.WriteLine($"Poruka: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            Console.WriteLine("\nPritisni Enter za izlaz...");
            Console.ReadLine();
        }
    }
}