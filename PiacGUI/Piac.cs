using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiacGUI
{
    class Piac
    {
        public Piac(int id, string nev, string tipus, string telepules, string irsz, string cim)
        {
            Id = id;
            Nev = nev;
            Tipus = tipus;
            Telepules = telepules;
            Irsz = irsz;
            Cim = cim;
        }

        public int Id { get; set; }
        public string Nev { get; set; }
        public string Tipus { get; set; }
        public string Telepules { get; set; }
        public string Irsz { get; set; }
        public string Cim { get; set; }
    }
}
