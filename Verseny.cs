using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fajlkezeles
{
    internal class Verseny
    {

        private int ev;
        private int versenyekSzama;
        private int nyeres;
        private int dobogo;
        private int pole;
        private int leggyorsabb;

        public Verseny(int ev, int versenyekSzama, int nyeres, int dobogo, int pole, int leggyorsabb)
        {
            this.ev = ev;
            this.versenyekSzama = versenyekSzama;
            this.nyeres = nyeres;
            this.dobogo = dobogo;
            this.pole = pole;
            this.leggyorsabb = leggyorsabb;
        }

        public int Ev { get => ev; set => ev = value; }
        public int VersenyekSzama { get => versenyekSzama; set => versenyekSzama = value; }
        public int Nyeres { get => nyeres; set => nyeres = value; }
        public int Dobogo { get => dobogo; set => dobogo = value; }
        public int Pole { get => pole; set => pole = value; }
        public int Leggyorsabb { get => leggyorsabb; set => leggyorsabb = value; }


        public override string ToString()
        {
            return $"{this.ev} évben versenyekSzama: {this.versenyekSzama} győzelem: {this.nyeres} dobogo: {this.dobogo} pole pozíció: {this.pole} leggyorsabb = {this.leggyorsabb}";

        }





    }
}
