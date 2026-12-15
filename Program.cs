using BikeRentalCLI;
using System.ComponentModel.Design;

List<Rental> rental = [];
const string FilePath = "..//..//..//Data//bike_rentals.csv";

using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var r = sr.ReadLine().Split(',');
    rental.Add(new()
    {
        Id = int.Parse(r[0]),
        Station = r[1],
        Bike_Type = r[2],
        Customer_Type = r[3],
        Day = r[4],
        Rent_Lenght = int.Parse(r[5]),
        Range = double.Parse(r[6].Replace(".", ",")),
        Price_Huf = int.Parse(r[7]),
        Rating = int.Parse(r[8])
    });
}

//1. Határozza meg és írja ki, hány kölcsönzés szerepel a naplóban! 
var f001 = rental.Count();
Console.WriteLine($"1. feladat: Kölcsönzések száma: {f001} db");

//2.Írja ki, hány kölcsönzés tartott legalább 2 órát!
var f002 = rental.Count(r => r.Rent_Lenght >= 120);
Console.WriteLine($"\n2. feladat: Legalább 2 órás kölcsönzések száma: {f002} db");

//3.Határozza meg és írja ki egész mondatban, igaz-e, hogy minden kölcsönzés díja 10 000 Ft alatt van!
var f003 = rental.All(r => r.Price_Huf < 10000);
Console.WriteLine($"\n3. feladat: {(f003 ? "Igaz" : "Nem igaz")}, hogy minden kölcsönzés díja 10 000 Ft alatt van.");

//4.Írja ki a leghosszabb távú kölcsönzés adatait!
var f004 = rental.MaxBy(r => r.Rent_Lenght);
Console.WriteLine($"\n4. feladat: A leghoszabb távú kölcsönzés:\n{f004}");

//5.Írja ki az elektromos kerékpárok átlagos kölcsönzési díját egész forintra kerekítve!
var f005 = rental.Where(r => r.Bike_Type == "Elektromos").Average(p => p.Price_Huf);
Console.WriteLine($"\n5. feladat: Elektromos kerékpárok átlagdíja: {Math.Round(f005)}");

//6.Írja ki a legrövidebb ideig tartó gyerekbicikli-kölcsönzés adatait!
var f006 = rental.Where(r => r.Bike_Type == "Gyerek").MinBy(r => r.Rent_Lenght);
Console.WriteLine($"\n6. feladat: A legrövidebb gyerekbicikli-kölcsönzés:\n{f006}");

//7.Írja ki az első olyan kölcsönzés adatait, amely a „Batthyány térˮ állomásról indult, elektromos kerékpárral,
//alkalmi ügyfél kölcsönözte, és 30 percnél rövidebb ideig tartott! Ha nincs ilyen kölcsönzés, a program hiba
//nélkül a „Nincs ilyen kölcsönzés.ˮ üzenetet írja ki.
var f007 = rental.FirstOrDefault(r => r.Station == "Batthyány tér" && r.Bike_Type == "Elektromos" && r.Customer_Type == "Alkalmi" && r.Rent_Lenght < 30);
if (f007 != null)
{
    Console.WriteLine($"\n7. feladat: Az első ilyen kölcsönzés:\n{f007}");
}
else
{
    Console.WriteLine("\n7. feladat: Nincs ilyen kölcsönzés.");
}

//8.Írja ki az első olyan tandemkölcsönzés adatait, amely hétvégén (szombaton vagy vasárnap) a „Kálvin térˮ
//állomásról indult, és 5 - ös értékelést kapott! Ha nincs ilyen kölcsönzés, a program hiba nélkül a „Nincs ilyen
//kölcsönzés.ˮ üzenetet írja ki.
var f008 = rental.FirstOrDefault(r => r.Bike_Type == "Tandem" && (r.Day == "szombat" || r.Day == "vasárnap") && r.Station == "Kálvin tér" && r.Rating == 5);
if (f008 != null)
{
    Console.WriteLine($"\n8. feladat: Az első ilyen kölcsönzés: {f008}");
}
else
    Console.WriteLine("\n8. feladat: Nincs ilyen kölcsönzés");

//9.Írja ki az állomások nevét ismétlődés nélkül, ábécérendben, vesszővel elválasztva! 
var f009 = rental.Select(r => r.Station).Distinct().OrderBy(r => r);
Console.WriteLine($"\n9.feladat: Állomások: {string.Join(",", f009)}");

//10.Díj szerint csökkenő sorrendben írja ki a 4., 5. és 6. helyen álló kölcsönzés azonosítóját, állomását, típusát és
//díját!
var f010 = rental.OrderByDescending(r => r.Price_Huf).Skip(3).Take(3);
Console.WriteLine($"\n10. feladat:  A 4–6. legdrágább kölcsönzés:\n");
foreach (var r in f010)
{
    Console.WriteLine($"\t- {r.Id} {r.Station}, {r.Bike_Type}: {r.Price_Huf:C0}");
}

//11.Írja ki a bérletes ügyfelek 5 leghosszabb ideig tartó kölcsönzésének azonosítóját, időtartamát, távját és
//állomását! Azonos időtartam esetén a hosszabb távú kerüljön előre.
var f011 = rental.Where(r => r.Customer_Type == "Bérletes").OrderByDescending(r => r.Rent_Lenght).ThenByDescending(r => r.Range).Take(5);
Console.WriteLine("\n11. feladat: A bérletesek 5 leghosszabb kölcsönzése:\n");
foreach (var r in f011)
{
    Console.WriteLine($"\t- [{r.Id}] {r.Rent_Lenght} perc, {r.Range} km, ({r.Station})");
}


//12.Kérje be egy állomás nevét, majd írja ki az onnan indult kölcsönzések időtartamát, kerékpártípusát és napját,
//időtartam szerint növekvő sorrendben! Ha a megadott állomásról nem volt kölcsönzés, ezt jelezze a
//program!
Console.Write("\n12. feladat: Kérem, adja meg egy állomás nevét: ");
var allomas = Console.ReadLine();
var f012 = rental.Where(r => r.Station == allomas).OrderBy(r => r.Rent_Lenght);
if (f012.Any())
{
    foreach (var r in f012)
    {
        Console.WriteLine($"\t- {r.Rent_Lenght, -5} perc {r.Bike_Type,-10} {r.Day}");

    }
}
else
{
    Console.WriteLine("\t-A megadott állomásról nem volt kölcsönzés"); 
}


//13.Írja ki kerékpártípusonként a kölcsönzések számát, darabszám szerint csökkenő, azonos darabszám esetén
//típusnév szerint ábécérendben!
Console.WriteLine("\n13. feladat: Kölcsönzések típusonként:");
var f013 = rental.GroupBy(r => r.Bike_Type).Select(r => new { Bike_Type = r.Key, Db = r.Count() }).OrderByDescending(r => r.Db).ThenBy(r => r.Bike_Type);
foreach (var r in f013)
{
    Console.WriteLine($"\t- {r.Bike_Type, -10} {r.Db} db");
}


//14.Írja ki naponként a bevételt (a díjak összegét), bevétel szerint csökkenő sorrendben! 
Console.WriteLine("\n14. feladat: Bevétel naponként:");
var f014 = rental.GroupBy(r => r.Day).Select(r => new { Day = r.Key, Ossz = r.Sum(r => r.Price_Huf) }).OrderByDescending(r => r.Ossz);
foreach (var r in f014)
{
    Console.WriteLine($"\t- {r.Day, -10} {r.Ossz}");
}


//15.Írja ki ábécérendben azoknak az állomásoknak a nevét és kölcsönzéseik számát, ahonnan legalább 15
//kölcsönzés indult!
Console.Write("\n15. feladat: Legalább 15 kölcsönzés: ");
var f015 = rental.GroupBy(r => r.Station).Select(r => new { Station = r.Key, Db = r.Count() }).Where(r => r.Db >= 15).OrderBy(r => r.Station);
foreach (var r in f015)
{
    Console.Write($"{r.Station} ({r.Db}), ");
}

//16.Írja ki, a hét melyik napján volt a legtöbb kölcsönzés, és hány!
var f016 = rental.GroupBy(r => r.Day).Select(r => new { Day = r.Key, Db = r.Count() }).OrderByDescending(r => r.Db).Take(1);
foreach (var r in f016)
{
    Console.WriteLine($"\n16. feladat: A legtöbb kölcsönzés: ({r.Db} db) {r.Day} napon volt.");
}

//17.Írja ki, melyik kerékpártípus kapta a legjobb átlagos értékelést, és mennyit (két tizedesjegyre)!
var f017 = rental.GroupBy(r => r.Bike_Type).Select(r => new { Bike_Type = r.Key, AvRate = r.Average(r => r.Rating)}).OrderByDescending(r => r.AvRate).Take(1);
foreach (var r in f017)
{
    Console.WriteLine($"\n17.feladat: A legjobb átlagos értékelés: {r.Bike_Type} ({r.AvRate:0.00})");
}


//18.Készítsen állomásonkénti statisztikát! Állomásonként írja ki az állomás nevét, a kölcsönzések számát, az
//összes kölcsönzési időt óra és perc alakban, az átlagos távot egy tizedesjegyre, a bevételt, a bérletes
//kölcsönzések számát, valamint a leghosszabb ideig tartó kölcsönzés azonosítóját és időtartamát! Az
//állomások bevétel szerint csökkenő sorrendben jelenjenek meg.
var f018 = rental.GroupBy(r => r.Station).Select(r => new { Station = r.Key, Db = r.Count(), Time = r.Sum(r => r.Rent_Lenght), Km = r.Average(r => r.Range), Cash = r.Sum(r => r.Price_Huf), Berlet = r.Count(r => r.Customer_Type == "Bérletes"), Max = r.MaxBy(r => r.Rent_Lenght)}).OrderByDescending(r => r.Cash);
foreach (var r in f018)
{
    Console.WriteLine($"\t{r.Station}: {r.Db} kölcsönzés, {r.Time / 60} óra {r.Time % 60} perc, átlagosan {r.Km:0.0} km, bevétel {r.Cash} Ft\n\t\tebből bérletes: {r.Berlet} db\n\t\tleghosszabb: [{r.Max.Id}] {r.Max.Rent_Lenght} perc");
}


//19. A 12. feladatban a program fogadja el az állomás nevét kis- és nagybetűtől függetlenül, a felesleges szóközöket levágva is
//(például kálvin TÉR )
Console.Write("\n19. feladat: Kérem, adja meg egy állomás nevét: ");
var allomas2 = Console.ReadLine();
var f019 = rental.Where(r => string.Equals(r.Station.Trim(), allomas2, StringComparison.CurrentCultureIgnoreCase)).OrderBy(r => r.Rent_Lenght).ToList();
if (f012.Any())
{
    foreach (var r in f019)
    {
        Console.WriteLine($"\t- {r.Rent_Lenght,-5} perc {r.Bike_Type,-10} {r.Day}");
    }
}
else
{
    Console.WriteLine("\t-A megadott állomásról nem volt kölcsönzés");
}


//20. Írja ki kerékpártípusonként és azon belül ügyféltípusonként az átlagos díjat egész forintra kerekítve (például
//Elektromos / Bérletes: … Ft !
Console.WriteLine("\n20. feladat: Kerékpártípusonként és azon belül ügyféltípusonként az átlagos díj:\n");
var f020 = rental.GroupBy(r => new { r.Bike_Type, r.Customer_Type }).Select(g => new{g.Key.Bike_Type, g.Key.Customer_Type, AtlagDij = g.Average(r => r.Price_Huf)}).OrderBy(x => x.Bike_Type).ThenBy(x => x.Customer_Type);

foreach (var item in f020)
{
    Console.WriteLine($"\t- {item.Bike_Type} / {item.Customer_Type}: {Math.Round(item.AtlagDij, MidpointRounding.AwayFromZero):0} Ft");
}




Console.ReadKey();