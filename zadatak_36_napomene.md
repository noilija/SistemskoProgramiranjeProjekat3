# Napomene za izradu trećeg projekta

## Web server i klijentska aplikacija

- Web server implementirati kao konzolnu aplikaciju koja loguje sve primljene zahteve i informacije o njihovoj obradi:
  - da li je došlo do greške,
  - da li je zahtev uspešno obrađen,
  - ostale ključne detalje.

- Kao klijentsku aplikaciju možete koristiti Web browser ili možete po potrebi kreirati zasebnu konzolnu aplikaciju.

## Biblioteke i arhitektura sistema

Za realizaciju koristiti biblioteke **Reactive Extensions for .NET (Rx.NET)** i **Akka.NET**.

- Rx.NET se koristi za:
  - pozivanje eksternih API-ja,
  - osnovno filtriranje i mapiranje dobijenih podataka,
  - emitovanje podataka kao poruka ka aktorima.

- Aktori (**Akka.NET**):
  - primaju te poruke,
  - ažuriraju sopstveno interno stanje,
  - implementiraju kompleksniju obradu podataka.

- Web server:
  - prevodi primljene HTTP zahteve u poruke koje se šalju odgovarajućim aktorima,
  - rezultate dobijene od aktora vraća korisniku kao HTTP odgovor.

Korišćenje obe biblioteke je neophodno.

Po potrebi možete uključiti i dodatne biblioteke zavisno od zahteva navedenih u zadacima — biblioteke su date kao preporuka, dozvoljena je upotreba i drugih rešenja, na primer za Sentiment analizu, Topic Modeling.

Implementacije koje uključuju multithreading kroz kombinaciju Rx Scheduler-a i Akka Dispatcher-a biće ocenjene većim brojem poena.

---

# Zadatak 36

Koristeći **Rx.NET**, **Akka.NET** i **VireSports API**, implementirati aplikaciju za analizu mečeva na esport turnirima.

## Opis zadatka

- Rx vrši prikupljanje podataka o mečevima i učesnicima i emituje ih kao poruke aktorima.
- Aktori čuvaju podatke o mečevima kao interno stanje.
- Za svaki tim određuju:
  - broj pobeda,
  - broj poraza,
  - procenat uspešnosti na izabranom turniru.
- Web server prima HTTP GET zahteve i prevodi ih u poruke aktorima.
- Prikazati rezultate mečeva i izračunate statistike za sve timove koji učestvuju na turniru.

## Dokumentacija

Dokumentacija dostupna na linku:

- **Vlresports** — nezvanični Valorant API na GitHub-u:  
  https://github.com/Orloxx23/vlresports

---

# Dodatno pojašnjenje

## Rx.NET komponenta

Rx.NET komponenta periodično upućuje zahteve ka odgovarajućem eksternom API-ju, vrši osnovnu obradu dobijenih podataka:

- filtriranje,
- mapiranje,
- izdvajanje relevantnih informacija.

Nakon toga ih emituje kao poruke ka odgovarajućim aktorima.

## Akka.NET aktori

Aktori (**Akka.NET**) čuvaju interno stanje aplikacije koje se kontinuirano ažurira na osnovu poruka pristiglih od Rx komponente.

Pored održavanja stanja, aktori implementiraju složenije operacije definisane zadatkom.

## Web server

Web server ne komunicira direktno sa eksternim API-jima.

Njegova uloga je da:

- prima zahteve korisnika,
- prevodi ih u poruke namenjene odgovarajućim aktorima,
- vraća rezultate dobijene od aktora.

Na ovaj način korisnik dobija trenutno stanje koje aktori održavaju, dok se njegovo ažuriranje odvija nezavisno i periodično kroz Rx.NET tokove.

## Dodatni aktori i poruke

Po potrebi mogu se implementirati dodatni aktori i poruke radi bolje organizacije sistema i podele odgovornosti.
