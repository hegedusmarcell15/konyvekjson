using System;
using System.Collections.Generic;

namespace Konyvek_JSON
{
    public class Kiado
    {
        public String nev { get; set; }
        public int kiadas_ev { get; set; }
        public String orszag { get; set; }

        public override string ToString()
        {
            return nev + " (" + kiadas_ev + ", " + orszag + ")";
        }
    }

    public class Konyv
    {
        public String cim { get; set; }
        public List<String> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<String> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }
    }

    // A JSON fájl legkülső objektuma: { "konyvtar": [ ... ] }
    public class Konyvtar
    {
        public List<Konyv> konyvtar { get; set; }
    }
}
