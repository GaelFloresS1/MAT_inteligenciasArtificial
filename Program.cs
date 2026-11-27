using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen3U_SegOpor
{

    enum Hechos {
        A, //DESTINO_ALCANZADO
        B, //VIENTO_FUERTE
        C, //BATERIA_CRITICA
        D, //ZONA_DESPEJADA

        //HECHOS INTERMEDIOS/SALIDA
        E, //MODO_DECENSO
        F, //ATERRIZAJE_SEGURO
        G, //ATERRIZAJE_EMERGENCIA
        H //ABORTAR_Y_RODEAR

    };

    class Reglas
    {
        public string Nombre { get; set; }
        public int Prioridad { get; set; }
        public string Ragre { get; set;  }
        public Func<HashSet<Hechos>, bool> Antecedentes;
        public List<Hechos> agrh = new List<Hechos>();
        public List<Hechos> quith = new List<Hechos>();

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var hechos1 = new HashSet<Hechos> { Hechos.A, Hechos.D };
            var hechos2 = new HashSet<Hechos> { Hechos.A };
            var hechos3 = new HashSet<Hechos> { Hechos.B, Hechos.C };


            var reglas = new List<Reglas> {

                new Reglas{Nombre = "r1", Prioridad=65,
                Ragre = "MODO_DECENSO(E)",
                Antecedentes = rh=> rh.Contains(Hechos.A) && !rh.Contains(Hechos.B),
                agrh = new List<Hechos>{Hechos.E}
                },

                new Reglas{Nombre ="r2", Prioridad = 80,
                Ragre="ATERRIZAJE_SEGURO(F)",
                Antecedentes = rh=> rh.Contains(Hechos.A) && rh.Contains(Hechos.D),
                agrh = new List<Hechos>{Hechos.F}
                },

                new Reglas{Nombre= "r3", Prioridad= 95,
                Ragre="ATERRIZAJE_EMERGENCIA(G)",
                Antecedentes = rh=> rh.Contains(Hechos.C) && rh.Contains(Hechos.B),
                agrh = new List<Hechos>{Hechos.G}
                },

                new Reglas{Nombre = "r4", Prioridad =75,
                Ragre="ABORTAR_Y_RODEAR(H)",
                Antecedentes = rh=> rh.Contains(Hechos.E) && !rh.Contains(Hechos.D),
                agrh = new List<Hechos>{Hechos.H}
                }
            };


            var disparadores1 = new HashSet<String>();
            var disparadores2 = new HashSet<String>();
            var disparadores3 = new HashSet<String>();


            Console.WriteLine("PRIMER CASO");
            Console.WriteLine("Hechos iniciales: " + String.Join(",", hechos1));
            while (true)
            {
                var conflicto = reglas
                    .Where(r => !disparadores1.Contains(r.Nombre) && r.Antecedentes(hechos1))
                    .ToList();

                if (conflicto.Count == 0) break;

                var elegida = conflicto.OrderByDescending(r => r.Prioridad).First();
                disparadores1.Add(elegida.Nombre);
                Console.WriteLine("Disparo " + elegida.Nombre);
                Console.WriteLine("prioridad:" + elegida.Prioridad);
                Console.WriteLine("Hecho agregado:" + elegida.Ragre);


                foreach (var x in elegida.agrh) hechos1.Add(x);
                foreach (var x in elegida.quith) hechos1.Remove(x);
            }

            
            Console.WriteLine("Hechos ocurridos: "+ String.Join(",", hechos1));



            Console.WriteLine("\nSEGUNDO CASO");
            Console.WriteLine("Hechos iniciales: " + String.Join(",", hechos2));
            while (true)
            {
                var conflicto = reglas
                    .Where(r => !disparadores2.Contains(r.Nombre) && r.Antecedentes(hechos2))
                    .ToList();

                if (conflicto.Count == 0) break;

                var elegida = conflicto.OrderByDescending(r => r.Prioridad).First();
                disparadores2.Add(elegida.Nombre);
                Console.WriteLine("Disparo " + elegida.Nombre);
                Console.WriteLine("prioridad:" + elegida.Prioridad);
                Console.WriteLine("Hecho agregado:" + elegida.Ragre);


                foreach (var x in elegida.agrh) hechos2.Add(x);
                foreach (var x in elegida.quith) hechos2.Remove(x);
            }


            Console.WriteLine("Hechos ocurridos: " + String.Join(",", hechos2));



            Console.WriteLine("\nTERCER CASO");
            Console.WriteLine("Hechos iniciales: " + String.Join(",", hechos3));
            while (true)
            {
                var conflicto = reglas
                    .Where(r => !disparadores3.Contains(r.Nombre) && r.Antecedentes(hechos3))
                    .ToList();

                if (conflicto.Count == 0) break;

                var elegida = conflicto.OrderByDescending(r => r.Prioridad).First();
                disparadores3.Add(elegida.Nombre);
                Console.WriteLine("Disparo " + elegida.Nombre);
                Console.WriteLine("prioridad:" + elegida.Prioridad);
                Console.WriteLine("Hecho agregado:" + elegida.Ragre);


                foreach (var x in elegida.agrh) hechos3.Add(x);
                foreach (var x in elegida.quith) hechos3.Remove(x);
            }
            Console.WriteLine("Hechos ocurridos: " + String.Join(",", hechos3));
        }
    }
}
