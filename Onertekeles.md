# Önértékelés – Panzió foglalási rendszer

## Mi sikerült

Az adatmodellt az előírt öt táblával (RoomType, Room, Guest, Booking, Review) valósítottuk meg Code First módszerrel, migrációkkal. A megszorítások az adatbázisban is érvényesülnek: kötelező mezők, egyedi indexek (szobatípus neve, szobaszám, vendég e-mail-címe, egy foglaláshoz legfeljebb egy értékelés), CHECK-korlátok az értéktartományokra, valamint idegen kulcsok kifejezett törlési viselkedéssel. A törlési döntéseinket (Restrict a szobára, vendégre és szobatípusra, Cascade a foglalás értékelésére) a README-ben dokumentáltuk.

Az API mind az öt erőforrásra elkészült, REST elvek szerint, DTO-kkal, így az adatbázis-entitások sehol sem kerülnek ki közvetlenül. A listák szűrhetők, rendezhetők és lapozhatók, a válasz tartalmazza az összes találat számát, a szűrés és a lapozás pedig az adatbázis oldalán fut. A szobák szabad időszak és kapacitás szerint kereshetők. Elkészült négy összesítő kimutatás is: szobatípusonkénti foglaltság, havi bevétel, szobánkénti átlagos értékelés és a legtöbbet foglaló vendégek.

Az üzleti szabályokat a foglalásnál egy külön, függőséginjektálással használt `BookingRules` osztályba szerveztük. Ez kezeli az ütközésmentes szobakiválasztást szobatípus alapján, a kapacitásellenőrzést, az ár kiszámítását az éjszakák számából, az állapotváltások sorrendjét és a lemondás határidejét. A kezdeti adatokat ellenőriztük a szabályokkal szemben: nincs átfedő foglalás, a vendégszám sehol nem haladja meg a kapacitást, és minden ár egyezik az éjszakák számának és az éjszakánkénti árnak a szorzatával.

A csapatmunka is jól ment. Már az elején felosztottuk egymás között a projektet, így mindenkinek világos volt a saját része. A munka közben is rendszeresen egyeztettünk, hogy ki ér rá foglalkozni vele, így nem akadtunk el, és nem dolgoztunk ugyanazon.

## Mi okozott nehézséget

A legtöbb időt a foglalás módosítása vitte el. Egyetlen PUT-kéréssel egyszerre változhat a dátum, a szobatípus és az állapot, ezért az átfedés-, kapacitás-, állapotváltási és lemondási szabályok egymásra hatnak, és ezek kombinációit kellett végiggondolnunk. A dátumintervallumoknál (az érkezés napja benne van, a távozásé nem) is többször elrontottuk az összehasonlítást, mire az azonos napi távozás és érkezés helyesen működött.

A kimutatásokat úgy kellett megírnunk EF Core lekérdezésekben, hogy a csoportosítást és az összegzést az adatbázis végezze, ne a memória. Ez különösen a foglalt éjszakák számításánál volt bonyolult, mert az SQLite-szolgáltató a dátumkivonást nem fordítja le, ezért az adatbázis saját dátumfüggvényét kellett használnunk.

A pénzösszegek típusát többször változtattuk (decimal, double, majd egész szám forintban), és ez extra migrációkat eredményezett. A tesztelés során a verziókezelésbe került adatbázisfájl is összeszennyeződött kézzel felvitt adatokkal, ezért kivettük a repóból, és a migrációkat tiszta lappal újrageneráltuk.

## Mit csinálnánk másképp

- Automatizált teszteket írnánk a `BookingRules` osztályra, mert az könnyen tesztelhető.
- Az összes üzleti szabályt, az értékelésieket és a törlési szabályokat is, egy helyre, szolgáltatásrétegbe tennénk, és a kontrollerek csak továbbítanának.
- Központi hibakezelést használnánk egységes formátumú hibaüzenetekkel, és jobban megkülönböztetnénk a 404, 409 és 422 válaszokat. Jelenleg több szabálysértés egyszerű 400-as választ ad.
- Az adatbázisfájlt eleve kihagynánk a verziókezelésből.
- Legközelebb előre megbeszélnénk, hogy milyen nyelven írjuk a commit üzeneteket, hogy az előzmények egységesek és könnyen követhetők legyenek.

## Ismert hiányosságok

A bővítési lehetőségek közül egyet sem valósítottunk meg: a kiegészítő szolgáltatásokat (több-a-többhöz kapcsolattal), a szezonális árakat, az automatizált teszteket, a naplózást és központi hibakezelést, a felhasználókezelést és jogosultságokat, illetve a kliensoldali felületet.
