using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fajlkezeles
{
    internal class Feladatok
    {
        private List<Verseny> lista;
        public Feladatok()
        {
            lista = new List<Verseny>();
            Beolvas("jackie.txt");
            Console.WriteLine($"3. feladat. Az adatsorok száma: {lista.Count}");
            F04();
            F05();
            F06();
            F07();
        }

        private void Beolvas(string v)
        {
            StreamReader sr = new StreamReader(v);
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                string[] reszek = sr.ReadLine().Split("\t");
                int ev = int.Parse(reszek[0]);
                int versenyekSzama = int.Parse(reszek[1]);
                int nyeres = int.Parse(reszek[2]);
                int dobogo = int.Parse(reszek[3]);
                int pole = int.Parse(reszek[4]);
                int leggyorsabb = int.Parse(reszek[5]);

                lista.Add(new Verseny(ev, versenyekSzama, nyeres, dobogo, pole, leggyorsabb));

                foreach (var item in lista)
                {
                    Console.WriteLine(item);

                }

            }

        }

        private void F04()
        {
            Verseny maxi = lista[0];
            foreach (var item in lista)
            {
                if (item.VersenyekSzama > maxi.VersenyekSzama)
                {
                    maxi = item;
                }

            }
            Console.WriteLine($"4.feladat:{maxi.Ev}");

        }

        private void F05()
        {
            //kulcs?60,70-es évek
            // value: hany megnyert verseny volt
            Dictionary<string, int> stat = new Dictionary<string, int>();
            foreach (var item in lista)
            {
                string kulcs = ("" + item.Ev)[2] + "0";
                if (!stat.ContainsKey(kulcs))
                {
                    stat[kulcs] = 0;
                }
                stat[kulcs] += item.Nyeres;

            }

            foreach (var item in stat)
            {
                Console.WriteLine($"{item.Key}-as évek: {item.Value}");

            }
        }

        private void F06()
        {
            string s = @"
				<!DOCTYPE html>
				<html lang=en>
				<head>
				</head>
				<body>
				<p>Jackie Stewart</p>
				<table>
				";

            StreamWriter sw = new StreamWriter("jackie.html");
            sw.WriteLine(s);
            foreach (var item in lista)
            {
                string seged = $"<tr><td>{item.Ev} </td><td>{item.VersenyekSzama} </td><td>{item.Nyeres} </td></tr>\n";
                sw.WriteLine(seged);
            }
            sw.WriteLine("</table></body>\r\n</html>");
            sw.Close();
        }

        private void F07()
        {
            int evekszama = 0;
            foreach (var item in lista)
            {
                if (item.VersenyekSzama > 15 && item.Pole >= 4)
                {
                    evekszama++;
                }
            }
        }
    }
}
