using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPokemon.Clases
{
    public static class BaseDeDatos
    {
        public static List<Pokemon> Pokemones = new List<Pokemon>();
        public static List<MaestroPokemon> Maestros = new List<MaestroPokemon>();

        private static readonly string pathPokemones = "pokemones.dat";
        private static readonly string pathMaestros = "maestros.dat";

        public static void GuardarDatos()
        {
            GuardarLista(pathPokemones, Pokemones);
            GuardarLista(pathMaestros, Maestros);
        }

        public static void CargarDatos()
        {
            Pokemones = CargarLista<Pokemon>(pathPokemones);
            Maestros = CargarLista<MaestroPokemon>(pathMaestros);

            // Corregir el ID para no duplicar
            if (Maestros.Count > 0)
            {
                int maxId = Maestros.Max(m => m.Id);
                MaestroPokemon.ActualizarUltimoId(maxId);
            }

            if (Pokemones.Count > 0)
            {
                int maxId = Pokemones.Max(p => p.Id);
                Pokemon.ActualizarUltimoId(maxId);
            }
        }

        private static void GuardarLista<T>(string path, List<T> lista)
        {
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
#pragma warning disable SYSLIB0011
                    bf.Serialize(fs, lista);
#pragma warning restore SYSLIB0011
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar {typeof(T).Name}s: {ex.Message}");
            }
        }

        private static List<T> CargarLista<T>(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
#pragma warning disable SYSLIB0011
                        return (List<T>)bf.Deserialize(fs);
#pragma warning restore SYSLIB0011
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar {typeof(T).Name}s: {ex.Message}");
            }
            return new List<T>();
        }
    }
}