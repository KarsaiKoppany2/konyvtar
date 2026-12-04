using konyvtar;

List<Konyv> konyvek = new List<Konyv>();
if (File.Exists("konyvek.txt")) 
{
    Console.WriteLine("Könyvtári kínálat:");
    foreach (string sor in File.ReadAllLines("konyvek.txt")) 
    {
        if(string.IsNullOrWhiteSpace(sor)) continue;
        else
        {
            Konyv aktkonyv = new Konyv(sor);
            konyvek.Add(aktkonyv);
            Console.WriteLine(aktkonyv);
        }
    }
}
else Console.WriteLine("A könyvek.txt fájl nem található.");
