using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz
{
    internal class Pytania
    {
        public string Tresc {  get; set; }
        public string[] Odpowiedzi { get; set; }
        public int PoprawnaOdpowiedz { get; set; }
        public string Obraz {  get; set; }

        public Pytania(string tresc, string[] odpowiedzi, 
            int poprawnaOdpowiedz, string obraz )
        {
            Tresc = tresc;
            Odpowiedzi = odpowiedzi;
            PoprawnaOdpowiedz = poprawnaOdpowiedz;
             Obraz = obraz;
        }


    }
}

