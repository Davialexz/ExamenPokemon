using ExamenPokemon.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPokemon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseDeDatos.CargarDatos();
            string opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("====== EXAMEN POKÉMON ======");
                Console.WriteLine("1. Crear Pokémon");
                Console.WriteLine("2. Ver todos los Pokémon");
                Console.WriteLine("3. Consultar Pokémon por ID");
                Console.WriteLine("4. Modificar Pokémon");
                Console.WriteLine("5. Eliminar Pokémon");
                Console.WriteLine("6. Crear Maestro Pokémon");
                Console.WriteLine("7. Ver todos los Maestros Pokémon");
                Console.WriteLine("8. Consultar Maestro por ID");
                Console.WriteLine("9. Modificar Maestro Pokémon");
                Console.WriteLine("10. Eliminar Maestro Pokémon");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CrearPokemon();
                        break;
                    case "2":
                        VerTodosPokemones();
                        break;
                    case "3":
                        ConsultarPokemonPorId();
                        break;
                    case "4":
                        ModificarPokemon();
                        break;
                    case "5":
                        EliminarPokemon();
                        break;
                    case "6":
                        CrearMaestro();
                        break;
                    case "7":
                        VerTodosMaestros();
                        break;
                    case "8":
                        ConsultarMaestroPorId();
                        break;
                    case "9":
                        ModificarMaestro();
                        break;
                    case "10":
                        EliminarMaestro();
                        break;
                }

            } while (opcion != "0");

            BaseDeDatos.GuardarDatos();
            Console.WriteLine("¡Datos guardados! Hasta pronto.");
            Console.ReadKey();
        }

        static void CrearPokemon()
        {
            Console.Write("Especie: ");
            string especie = Console.ReadLine();
            Console.Write("Tipo: ");
            string tipo = Console.ReadLine();
            Console.Write("Nivel: ");
            if (!int.TryParse(Console.ReadLine(), out int nivel))
            {
                Console.WriteLine("Nivel inválido.");
                Console.ReadKey();
                return;
            }

            Console.Write("Puntos de salud: ");
            if (!int.TryParse(Console.ReadLine(), out int ps))
            {
                Console.WriteLine("Puntos de salud inválidos.");
                Console.ReadKey();
                return;
            }

            var nuevo = new Pokemon(especie, tipo, nivel, ps);
            BaseDeDatos.Pokemones.Add(nuevo);
            Console.WriteLine("¡Pokémon registrado!");
            Console.ReadKey();
        }

        static void VerTodosPokemones()
        {
            if (BaseDeDatos.Pokemones.Count == 0)
            {
                Console.WriteLine("No hay Pokémon registrados.");
            }
            else
            {
                foreach (var p in BaseDeDatos.Pokemones)
                    p.Imprimir();
            }
            Console.ReadKey();
        }

        static void ConsultarPokemonPorId()
        {
            Console.Write("Ingrese ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadKey();
                return;
            }

            var poke = BaseDeDatos.Pokemones.Find(p => p.Id == id);
            if (poke != null) poke.Imprimir();
            else Console.WriteLine("No encontrado.");
            Console.ReadKey();
        }

        static void ModificarPokemon()
        {
            Console.Write("ID del Pokémon a modificar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadKey();
                return;
            }

            var poke = BaseDeDatos.Pokemones.Find(p => p.Id == id);
            if (poke == null)
            {
                Console.WriteLine("No encontrado.");
                Console.ReadKey();
                return;
            }

            Console.Write("Nuevo tipo: ");
            poke.Tipo = Console.ReadLine();

            Console.Write("Nuevo nivel: ");
            string inputNivel = Console.ReadLine();
            if (int.TryParse(inputNivel, out int nivelNuevo))
                poke.Nivel = nivelNuevo;
            else
                Console.WriteLine("Nivel inválido, no se actualizó.");

            Console.ReadKey();
        }

        static void EliminarPokemon()
        {
            Console.Write("ID a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadKey();
                return;
            }

            int eliminados = BaseDeDatos.Pokemones.RemoveAll(p => p.Id == id);
            if (eliminados > 0)
                Console.WriteLine("Pokémon eliminado.");
            else
                Console.WriteLine("No se encontró Pokémon con ese ID.");

            Console.ReadKey();
        }

        static void CrearMaestro()
        {
            Console.Write("Apodo: ");
            string apodo = Console.ReadLine();
            Console.Write("Zona: ");
            string zona = Console.ReadLine();
            Console.Write("Especialidad: ");
            string esp = Console.ReadLine();

            Console.Write("Batallas ganadas: ");
            if (!int.TryParse(Console.ReadLine(), out int batallas))
            {
                Console.WriteLine("Dato inválido para batallas ganadas.");
                Console.ReadKey();
                return;
            }

            var nuevo = new MaestroPokemon(apodo, zona, esp, batallas);
            BaseDeDatos.Maestros.Add(nuevo);
            Console.WriteLine("¡Maestro registrado!");
            Console.ReadKey();
        }

        static void VerTodosMaestros()
        {
            if (BaseDeDatos.Maestros.Count == 0)
            {
                Console.WriteLine("No hay maestros registrados.");
            }
            else
            {
                foreach (var m in BaseDeDatos.Maestros)
                    m.Imprimir();
            }
            Console.ReadKey();
        }

        static void ConsultarMaestroPorId()
        {
            Console.Write("ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadKey();
                return;
            }

            var maestro = BaseDeDatos.Maestros.Find(m => m.Id == id);
            if (maestro != null) maestro.Imprimir();
            else Console.WriteLine("No encontrado.");
            Console.ReadKey();
        }

        static void ModificarMaestro()
        {
            Console.Write("ID del maestro: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadKey();
                return;
            }

            var maestro = BaseDeDatos.Maestros.Find(m => m.Id == id);
            if (maestro == null)
            {
                Console.WriteLine("No existe.");
                Console.ReadKey();
                return;
            }

            Console.Write("Nueva zona: ");
            maestro.Zona = Console.ReadLine();

            Console.Write("Batallas ganadas: ");
            string inputBatallas = Console.ReadLine();
            if (int.TryParse(inputBatallas, out int nuevasBatallas))
            {
                maestro.BatallasGanadas = nuevasBatallas;
            }
            else
            {
                Console.WriteLine("Valor inválido para batallas ganadas.");
                Console.ReadKey();
            }
        }

        static void EliminarMaestro()
        {
            Console.Write("ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadKey();
                return;
            }

            int eliminados = BaseDeDatos.Maestros.RemoveAll(m => m.Id == id);
            if (eliminados > 0)
                Console.WriteLine("Maestro eliminado.");
            else
                Console.WriteLine("No se encontró maestro con ese ID.");

            Console.ReadKey();
        }
    }
}