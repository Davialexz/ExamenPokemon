using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPokemon.Clases
{
    [Serializable]
    public class MaestroPokemon
    {
        private static int ultimoId = 0;

        public int Id { get; set; }
        public string Apodo { get; set; }
        public string Zona { get; set; }
        public string Especialidad { get; set; }
        public int BatallasGanadas { get; set; }
        public int EdadEstim { get; set; }
        public string Insignia { get; set; }
        public string Ranking { get; set; }

        private static Random rnd = new Random();

        // Constructor por defecto (necesario para deserialización)
        public MaestroPokemon()
        {
            Id = ++ultimoId;
            Apodo = "";
            Zona = "";
            Especialidad = "";
            BatallasGanadas = 0;
            EdadEstim = 0;
            Insignia = "";
            Ranking = "";
        }

        // Constructor personalizado
        public MaestroPokemon(string apodo, string zona, string especialidad, int batallasGanadas)
        {
            Id = ++ultimoId;
            Apodo = apodo;
            Zona = zona;
            Especialidad = especialidad;
            BatallasGanadas = batallasGanadas;
            EdadEstim = rnd.Next(18, 40);
            Insignia = zona.Substring(0, Math.Min(2, zona.Length)).ToUpper() + "-" + Id;
            Ranking = "Novato";
        }

        public void Imprimir()
        {
            Console.WriteLine("*******************************************");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Apodo: {Apodo}");
            Console.WriteLine($"Zona: {Zona}");
            Console.WriteLine($"Especialidad: {Especialidad}");
            Console.WriteLine($"Batallas ganadas: {BatallasGanadas}");
            Console.WriteLine($"Edad estimada: {EdadEstim}");
            Console.WriteLine($"Insignia: {Insignia}");
            Console.WriteLine($"Ranking: {Ranking}");
        }

        public static void ActualizarUltimoId(int maxId)
        {
            if (maxId > ultimoId)
                ultimoId = maxId;
        }
    }
}
