using System;
using System.Collections.Generic;
using System.Text;

namespace AutoszervizKezelo
{
     public class Munkalap
    {
        public string UgyfelNev {  get; set; }
        public string Kategoria { get; set; }
        public int Munkaora { get; set; }
        public int AlkatreszAr { get; set; }
        public bool Garancialis { get; set; }


        public Munkalap(string sor)
        {
            string[] darabol=sor.Split(';');
            UgyfelNev = darabol[0];
            Kategoria = darabol[1];
            Munkaora=int.Parse(darabol[2]);
            AlkatreszAr=int.Parse(darabol[3]);
            Garancialis=bool.Parse(darabol[4]);
        }
        public int FizetendoOsszeg()
        {
            
            int ossz = 0;
            if (Garancialis == true)
            {
                ossz = 0;
            }
            if (Kategoria == "MOTOR")
            {
                ossz = 15000 * Munkaora;
            }
            else if(Kategoria !="MOTOR")
            {
                ossz = 12000 * Munkaora;
            }
            int teljossz = ossz+AlkatreszAr;
            return teljossz;


        }
        
        public override string ToString()
        {
            string gar = "";
            if (Garancialis == true)
            {
                gar = "Garanciális";
            }
            else
            {
                gar = "Fizetős";
            }
            return $"{UgyfelNev} ({Kategoria}): {Munkaora} óra, alkatrész: {AlkatreszAr} Ft [{gar}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }




    }
}
