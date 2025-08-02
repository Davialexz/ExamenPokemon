using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPokemon.Clases
{
    [Serializable]
    public class Pokemon
    {
        private static int ultimoId = 0;

        public int Id { get; set; }
        public string Especie { get; set; }
        public string Tipo { get; set; }
        public int Nivel { get; set; }
        public int PuntosSalud { get; set; }
        public int Ataque { get; set; }
        public int Defensa { get; set; }

        // Constructor por defecto (necesario para deserialización)
        public Pokemon()
        {
            Id = ++ultimoId;
            Especie = "";
            Tipo = "";
            Nivel = 1;
            PuntosSalud = 10;
            Ataque = 2;
            Defensa = 6;
        }

        // Constructor personalizado
        public Pokemon(string especie, string tipo, int nivel, int puntosSalud)
        {
            Id = ++ultimoId;
            Especie = especie;
            Tipo = tipo;
            Nivel = nivel;
            PuntosSalud = puntosSalud;
            Ataque = nivel * 2;
            Defensa = nivel + 5;
        }

        public void Imprimir()
        {
            Console.WriteLine($"ID: {Id} | Especie: {Especie} | Tipo: {Tipo} | Nivel: {Nivel} | PS: {PuntosSalud} | Atk: {Ataque} | Def: {Defensa}");
        }

        public static void ActualizarUltimoId(int maxId)
        {
            if (maxId > ultimoId)
                ultimoId = maxId;
        }
    }
}
