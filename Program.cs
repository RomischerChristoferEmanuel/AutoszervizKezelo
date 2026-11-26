using AutoszervizKezelo;
using System.Net.WebSockets;
Console.WriteLine("Rögzített munkalapok:");
List<Munkalap> adatok=new List<Munkalap>();
foreach(string sor in File.ReadAllLines("munkalapok.txt").Skip(1))
{
    adatok.Add(new Munkalap(sor));
}
foreach(Munkalap aktualis in adatok)
{
    Console.WriteLine(aktualis);
}

Console.WriteLine("\nAlapvető statisztikák:");
int telj = adatok.Sum(x => x.FizetendoOsszeg());
int min = adatok.Min(x => x.Munkaora);
int max = adatok.Max(x => x.Munkaora);
double avg = adatok.Average(x => x.Munkaora);
Munkalap leg=adatok.MaxBy(x => x.FizetendoOsszeg());
int fiz = adatok.Count(x=>x.Garancialis==false);

Console.WriteLine($"Szerviz teljes bevétele: {telj} Ft");
Console.WriteLine($"Legrövidebb javítás: {min} óra, leghosszabb javítás: {max} óra");
Console.WriteLine($"Átlagos munkaidő: {avg:F1} óra");
Console.WriteLine($"Legtöbbet fizető ügyfél: {leg.UgyfelNev} ({leg.FizetendoOsszeg()} Ft)");
Console.WriteLine($"Fizetős munkalapok száma: {fiz} db");
