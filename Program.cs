using AutoszervizKezelo;

List<Munkalap> adatok=new List<Munkalap>();
foreach(string sor in File.ReadAllLines("munkalapok.txt").Skip(1))
{
    adatok.Add(new Munkalap(sor));
}
foreach(Munkalap aktualis in adatok)
{
    Console.WriteLine(aktualis);
}