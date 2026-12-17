# Panzió foglalási rendszer API

ASP.NET Core Web API alkalmazás egy panzió szobatípusainak, szobáinak, vendégeinek, foglalásainak és értékeléseinek kezelésére. Az adatbázis SQLite, az adatkezelés Entity Framework Core Code First migrációkkal történik.

## Követelmények

- .NET 10 SDK
- Az EF Core parancssori eszköze (`dotnet-ef`), 10.0.16-os verzió

Ha a `dotnet ef` parancs még nem érhető el, telepítsd:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

## Indítás

A projekt gyökérmappájában futtasd:

```powershell
dotnet restore
dotnet watch run --launch-profile http
```

Az alkalmazás induláskor automatikusan ellenőrzi és alkalmazza az adatbázis-migrációkat. Amennyiben az adatbázis még nem létezik, automatikusan létrehozza, és betölti a migrációkban meghatározott kezdőadatokat.

Az `http` indítási profil automatikusan megnyitja a Swagger UI-t a böngészőben: `http://localhost:5295/swagger`. Az alkalmazás API-ként fut, a Swagger felületén lehet a végpontokat megtekinteni és kipróbálni.

Az SQLite adatbázis útvonala az `appsettings.json` fájlban található `PanzioDbConnection` kapcsolati karakterlánc szerint `Data/PanzioDb.db`. A migráció létrehozza az adatbázis szerkezetét és betölti a projektben megadott kezdőadatokat. Új migráció létrehozása és alkalmazása:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef migrations add UpdateSchema
dotnet ef database update
```

A migráció alkalmazása futtatáskor automatikusan megtörténik.

## Adatmodell

- **RoomType**: szobatípus neve, kapacitása, éjszakánkénti ára és leírása.
- **Room**: szobaszám, emelet, szobatípus és foglalhatósági állapot.
- **Guest**: név, egyedi e-mail-cím, opcionális telefonszám és regisztráció ideje.
- **Booking**: vendég, szoba, érkezés és távozás dátuma, vendégszám, állapot, teljes ár és rögzítés ideje.
- **Review**: egy foglaláshoz tartozó pontszám, opcionális szöveges vélemény és rögzítés ideje.

Az adatbázis egyedi korlátozást alkalmaz a szobatípus nevére, a szobaszámra és a vendég e-mail-címére. A kapacitás, ár, dátumok, vendégszám és értékelési pontszám megengedett tartományát adatbázis-korlátozások is védik.

## Üzleti szabályok

- Foglaláshoz csak létező vendég és szobatípus választható.
- Új foglalás létrehozásakor a rendszer aktív, az időszakban szabad szobát választ. Azonos szobára nem kerülhet két, időben átfedő, nem lemondott foglalás.
- A vendégek száma nem lehet nagyobb a szobatípus kapacitásánál.
- A távozás dátumának az érkezés dátuma után kell lennie. A teljes ár az éjszakák száma és a szobatípus éjszakánkénti ára alapján számítódik ki.
- Foglalási állapotok: `Pending`, `Confirmed`, `CheckedIn`, `CheckedOut`, `Cancelled`. Engedélyezett állapotváltások: `Pending` → `Confirmed` vagy `Cancelled`; `Confirmed` → `CheckedIn` vagy `Cancelled`; `CheckedIn` → `CheckedOut`. A lezárt foglalás nem módosítható.
- Foglalást lemondani csak az érkezés napja előtt lehet.
- Értékelés csak `CheckedOut` állapotú foglaláshoz rögzíthető, foglalásonként legfeljebb egy. A pontszám 1 és 5 közötti.
- A kérések hibás vagy hiányzó mezőit az API validálja. A foglalási állapotot JSON-kérésben a fenti enumnevek egyikeként kell megadni.

## Törlési szabályok

-Foglalás → Értékelés: Cascade
	Foglalás törlésekor a hozzá tartozó értékelés is automatikusan törlődik. Az értékelés önállóan nem értelmezhető a hozzá tartozó foglalás nélkül, ezért nincs szükség annak külön megtartására.

-Értékelés → Foglalás: Restrict
	Értékelés törlésekor a foglalás megmarad. A foglalás önálló üzleti adat, amelynek az értékelés törlése nélkül is meg kell őriznie az adatait.

-Szoba → Foglalás: Restrict
	Szoba nem törölhető, ha foglalás tartozik hozzá, mert a foglalásoknak meg kell őrizniük a hozzájuk rendelt szobára vonatkozó információkat.

-Vendég → Foglalás: Restrict
	Vendég nem törölhető, ha foglalása van, mert a foglalásokhoz szükséges a vendég személyének visszakövethetősége.

-Szobatípus → Szoba: Restrict
	Szobatípus nem törölhető, ha szoba tartozik hozzá, mert a szobáknak szükségük van a hozzájuk rendelt szobatípus adataira.

## Végpontok

Az összes végpont az `/api` útvonal alatt érhető el. A létrehozás jellemzően `201 Created`, a sikeres módosítás és törlés `204 No Content` választ ad. Lekérdezésnél `200 OK`, hibás kérésnél `400 Bad Request`, nem található erőforrásnál `404 Not Found`, ütközésnél — például már használt e-mail-címnél — `409 Conflict` használatos.

### Szobatípusok — `/api/RoomTypes`

- `GET /api/RoomTypes`: lapozott lista; rendezés `SortBy` (`capacity`, `price`), `SortDesc` paraméterekkel.
- `GET /api/RoomTypes/{id}`: szobatípus és a hozzá tartozó szobák.
- `POST /api/RoomTypes`: szobatípus létrehozása.
- `PUT /api/RoomTypes/{id}`: szobatípus módosítása.
- `DELETE /api/RoomTypes/{id}`: törlés, ha nem tartozik hozzá szoba.

### Szobák — `/api/Rooms`

- `GET /api/Rooms`: lapozott, rendezhető lista. Szűrők: `Floor`, `RoomTypeName`, `IsActive`, `Guests`, `CheckIn`, `CheckOut`. Szabad szobák időszakos kereséséhez mindkét dátumot meg kell adni. Rendezési mezők: `floor`, `capacity`, `price`.
- `GET /api/Rooms/{id}`: szoba adatai.
- `POST /api/Rooms`: szoba létrehozása.
- `PUT /api/Rooms/{id}`: szoba módosítása.
- `DELETE /api/Rooms/{id}`: törlés, ha nem tartozik hozzá foglalás.

### Vendégek — `/api/Guests`

- `GET /api/Guests`: lapozott lista (`page`, `pageSize`). Rendezési mezők: `name`, `registeredat`.
- `GET /api/Guests/{id}`: vendég adatai.
- `POST /api/Guests`: vendég létrehozása.
- `PUT /api/Guests/{id}`: vendég módosítása.
- `DELETE /api/Guests/{id}`: törlés, ha nincs foglalása.

### Foglalások — `/api/Bookings`

- `GET /api/Bookings`: lapozott, rendezhető lista. Szűrők: `dateFrom`, `dateTo`, `status`, `guestId`. Rendezési mezők: `totalprice`, `createdat`, `status`.
- `GET /api/Bookings/{id}`: foglalás adatai.
- `POST /api/Bookings`: foglalás létrehozása. A szobát a rendszer a kért szobatípusból választja ki.
- `PUT /api/Bookings/{id}`: foglalás adatainak és állapotának módosítása.
- `DELETE /api/Bookings/{id}`: foglalás törlése; a kapcsolódó értékelés is törlődik.

Foglalás létrehozásának példa törzse:

```json
{
  "guestId": 1,
  "roomTypeId": 2,
  "checkIn": "2027-01-10",
  "checkOut": "2027-01-13",
  "numberOfGuests": 2
}
```

### Értékelések — `/api/Reviews`

- `GET /api/Reviews`: lapozott lista; szűrők: `bookingId`, `rating`; rendezési mezők: `rating`, `createdat`.
- `GET /api/Reviews/{id}`: értékelés adatai.
- `POST /api/Reviews`: értékelés rögzítése.
- `PUT /api/Reviews/{id}`: pontszám vagy megjegyzés módosítása.
- `DELETE /api/Reviews/{id}`: értékelés törlése.

Értékelés létrehozásának példa törzse:

```json
{
  "bookingId": 1,
  "rating": 5,
  "comment": "Tiszta szoba és kedves személyzet."
}
```

### Kimutatások — `/api/Statistics`

- `GET /api/Statistics/occupancy?from=2026-12-01&to=2027-01-01`: szobatípusonkénti foglaltság egy dátumtartományban. A `to` dátum a tartomány vége, nem része annak.
- `GET /api/Statistics/revenue?from=2026-10-01&to=2027-01-01`: havi bevétel és foglalásszám; a csoportosítás a foglalás érkezési hónapja szerint történik. A függő és lemondott foglalások nem számítanak bele.
- `GET /api/Statistics/room-ratings`: szobánkénti értékelésszám és átlagpontszám.
- `GET /api/Statistics/top-guests?from=2026-01-01&to=2027-01-01`: vendégek foglalásszám szerinti rangsora, opcionális időszakkal; lemondott foglalások nélkül.

A kimutatások lapozási paraméterei: `page`, `pageSize` (1–100). Az időszakos kimutatások `from` és `to` dátumokat használnak.

## Kipróbálás

Fejlesztői módban a Swagger UI interaktív végpontleírást ad: `http://localhost:5295/swagger`. A kérés- és válaszmodellek, köztük a DTO-k mezői ott megtekinthetők. A projekt teszteléséhez, API-kérésekhez egyelőre a Swagger UI-t használd.
