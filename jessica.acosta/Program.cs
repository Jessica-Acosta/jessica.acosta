using jessica.acosta.clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jessica.acosta
{
    public class Program

    {
        private static List<Pokemon> listaPokemones = new List<Pokemon>();
        private static List<MaestroPokemon> listaMaestros = new List<MaestroPokemon>();

        public static void Main(string[] args)
        {
            // --- Inicialización de datos de ejemplo con IDs numéricos simples ---

            // Añadir algunos Pokémon con IDs fáciles: "1", "2", "3", etc.
            // Constructor: id, tipo, nivel, ataque, defensa
            listaPokemones.Add(new Pokemon("1", "Fuego", 25, 60, 45));
            listaPokemones.Add(new Pokemon("2", "Agua", 30, 55, 50));
            listaPokemones.Add(new Pokemon("3", "Planta", 20, 50, 40));
            listaPokemones.Add(new Pokemon("4", "Eléctrico", 35, 70, 40));
            listaPokemones.Add(new Pokemon("5", "Normal", 15, 30, 30));

            // Añadir algunos Maestros Pokémon con IDs fáciles: "1", "2", "3", etc.
            // Constructor: id, edad, regionOrigen, numeroMedallas, pokemonesCapturados
            listaMaestros.Add(new MaestroPokemon("1", 20, "Kanto", 6, 35));
            listaMaestros.Add(new MaestroPokemon("2", 25, "Johto", 8, 60));
            listaMaestros.Add(new MaestroPokemon("3", 18, "Hoenn", 3, 15));
            listaMaestros.Add(new MaestroPokemon("4", 30, "Sinnoh", 10, 80));
            listaMaestros.Add(new MaestroPokemon("5", 22, "Teselia", 5, 25));

            // --- Fin de la inicialización de datos de ejemplo ---

            MenuPrincipal();
        }

        static void MenuPrincipal()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("--- MENÚ PRINCIPAL ---");
                Console.WriteLine("1. Operaciones con Pokémon");
                Console.WriteLine("2. Operaciones con Maestro Pokémon");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        MenuPokemon();
                        break;
                    case "2":
                        MenuMaestroPokemon();
                        break;
                    case "3":
                        salir = true;
                        Console.WriteLine("¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void MenuPokemon()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("--- MENÚ POKÉMON ---");
                Console.WriteLine("a. Crear Pokémon");
                Console.WriteLine("b. Consultar todos los Pokémon");
                Console.WriteLine("c. Consultar Pokémon por ID");
                Console.WriteLine("d. Modificar Pokémon");
                Console.WriteLine("e. Eliminar Pokémon");
                Console.WriteLine("f. Volver al menú principal");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine().ToLower();

                switch (opcion)
                {
                    case "a":
                        CrearPokemon();
                        break;
                    case "b":
                        ConsultarTodosPokemones();
                        break;
                    case "c":
                        ConsultarPokemonPorId();
                        break;
                    case "d":
                        ModificarPokemon();
                        break;
                    case "e":
                        EliminarPokemon();
                        break;
                    case "f":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CrearPokemon()
        {
            Console.Clear();
            Console.WriteLine("--- CREAR NUEVO POKÉMON ---");

            // ** CAMBIO CLAVE: Pedir al usuario el ID manualmente **
            string idNuevoPokemon;
            while (true)
            {
                Console.Write("Ingrese el ID del nuevo Pokémon (ej. P006, 6, etc.): ");
                idNuevoPokemon = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(idNuevoPokemon))
                {
                    Console.WriteLine("El ID no puede estar vacío. Intente de nuevo.");
                }
                else if (listaPokemones.Any(p => p.Id == idNuevoPokemon))
                {
                    Console.WriteLine($"El ID '{idNuevoPokemon}' ya existe. Por favor, ingrese un ID único.");
                }
                else
                {
                    break; // El ID es válido y único
                }
            }

            Console.Write("Ingrese el Tipo del Pokémon: ");
            string tipo = Console.ReadLine();

            int nivel;
            Console.Write("Ingrese el Nivel del Pokémon: ");
            while (!int.TryParse(Console.ReadLine(), out nivel) || nivel <= 0)
            {
                Console.WriteLine("Nivel inválido. Ingrese un número entero positivo.");
                Console.Write("Ingrese el Nivel del Pokémon: ");
            }

            int ataque;
            Console.Write("Ingrese el Ataque del Pokémon: ");
            while (!int.TryParse(Console.ReadLine(), out ataque) || ataque < 0)
            {
                Console.WriteLine("Ataque inválido. Ingrese un número entero no negativo.");
                Console.Write("Ingrese el Ataque del Pokémon: ");
            }

            int defensa;
            Console.Write("Ingrese la Defensa del Pokémon: ");
            while (!int.TryParse(Console.ReadLine(), out defensa) || defensa < 0)
            {
                Console.WriteLine("Defensa inválida. Ingrese un número entero no negativo.");
                Console.Write("Ingrese la Defensa del Pokémon: ");
            }

            Pokemon nuevoPokemon = new Pokemon(idNuevoPokemon, tipo, nivel, ataque, defensa);
            listaPokemones.Add(nuevoPokemon);
            Console.WriteLine($"\nPokémon creado con éxito. ID: {nuevoPokemon.Id}");
            Console.WriteLine("Presione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void ConsultarTodosPokemones()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE POKÉMONES ---");
            if (listaPokemones.Any())
            {
                foreach (var pokemon in listaPokemones)
                {
                    Console.WriteLine($"ID: {pokemon.Id}, Tipo: {pokemon.Tipo}, Nivel: {pokemon.Nivel}, HP: {pokemon.Hp}, Ataque: {pokemon.Ataque}, Defensa: {pokemon.Defensa}, Legendario: {pokemon.EsLegendario}");
                }
            }
            else
            {
                Console.WriteLine("No hay Pokémon registrados.");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void ConsultarPokemonPorId()
        {
            Console.Clear();
            Console.WriteLine("--- CONSULTAR POKÉMON POR ID ---");
            // Indicación clara de los IDs de ejemplo
            Console.Write("Ingrese el ID del Pokémon a buscar (ej. 1, 2, 3, etc. para los predefinidos): ");
            string idBuscar = Console.ReadLine();

            Pokemon pokemonEncontrado = listaPokemones.FirstOrDefault(p => p.Id == idBuscar);

            if (pokemonEncontrado != null)
            {
                Console.WriteLine($"\nPokémon encontrado:");
                Console.WriteLine($"ID: {pokemonEncontrado.Id}");
                Console.WriteLine($"Tipo: {pokemonEncontrado.Tipo}");
                Console.WriteLine($"Nivel: {pokemonEncontrado.Nivel}");
                Console.WriteLine($"HP: {pokemonEncontrado.Hp}");
                Console.WriteLine($"Ataque: {pokemonEncontrado.Ataque}");
                Console.WriteLine($"Defensa: {pokemonEncontrado.Defensa}");
                Console.WriteLine($"Legendario: {pokemonEncontrado.EsLegendario}");
            }
            else
            {
                Console.WriteLine("Pokémon no encontrado con el ID proporcionado.");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void ModificarPokemon()
        {
            Console.Clear();
            Console.WriteLine("--- MODIFICAR POKÉMON ---");
            Console.Write("Ingrese el ID del Pokémon a modificar: ");
            string idModificar = Console.ReadLine();

            Pokemon pokemonModificar = listaPokemones.FirstOrDefault(p => p.Id == idModificar);

            if (pokemonModificar != null)
            {
                Console.WriteLine("\nPokémon encontrado. Ingrese los nuevos valores (deje en blanco para mantener el actual):");

                Console.Write($"Nuevo Tipo ({pokemonModificar.Tipo}): ");
                string nuevoTipo = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoTipo))
                {
                    pokemonModificar.Tipo = nuevoTipo;
                }

                Console.Write($"Nuevo Nivel ({pokemonModificar.Nivel}): ");
                string nuevoNivelStr = Console.ReadLine();
                if (int.TryParse(nuevoNivelStr, out int nuevoNivel) && nuevoNivel > 0)
                {
                    pokemonModificar.Nivel = nuevoNivel;
                }
                else if (!string.IsNullOrWhiteSpace(nuevoNivelStr))
                {
                    Console.WriteLine("Nivel inválido, se mantiene el actual.");
                }

                Console.Write($"Nuevo Ataque ({pokemonModificar.Ataque}): ");
                string nuevoAtaqueStr = Console.ReadLine();
                if (int.TryParse(nuevoAtaqueStr, out int nuevoAtaque) && nuevoAtaque >= 0)
                {
                    pokemonModificar.Ataque = nuevoAtaque;
                }
                else if (!string.IsNullOrWhiteSpace(nuevoAtaqueStr))
                {
                    Console.WriteLine("Ataque inválido, se mantiene el actual.");
                }

                Console.Write($"Nueva Defensa ({pokemonModificar.Defensa}): ");
                string nuevaDefensaStr = Console.ReadLine();
                if (int.TryParse(nuevaDefensaStr, out int nuevaDefensa) && nuevaDefensa >= 0)
                {
                    pokemonModificar.Defensa = nuevaDefensa;
                }
                else if (!string.IsNullOrWhiteSpace(nuevaDefensaStr))
                {
                    Console.WriteLine("Defensa inválida, se mantiene la actual.");
                }

                Console.Write($"Es Legendario? (si/no - actual: {pokemonModificar.EsLegendario}): ");
                string esLegendarioStr = Console.ReadLine().ToLower();
                if (esLegendarioStr == "si")
                {
                    pokemonModificar.EsLegendario = true;
                }
                else if (esLegendarioStr == "no")
                {
                    pokemonModificar.EsLegendario = false;
                }
                else if (!string.IsNullOrWhiteSpace(esLegendarioStr))
                {
                    Console.WriteLine("Opción no válida para 'Es Legendario', se mantiene el actual.");
                }

                Console.WriteLine("Pokémon modificado con éxito.");
            }
            else
            {
                Console.WriteLine("Pokémon no encontrado con el ID proporcionado.");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void EliminarPokemon()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR POKÉMON ---");
            Console.Write("Ingrese el ID del Pokémon a eliminar: ");
            string idEliminar = Console.ReadLine();

            Pokemon pokemonEliminar = listaPokemones.FirstOrDefault(p => p.Id == idEliminar);

            if (pokemonEliminar != null)
            {
                listaPokemones.Remove(pokemonEliminar);
                Console.WriteLine("Pokémon eliminado con éxito.");
            }
            else
            {
                Console.WriteLine("Pokémon no encontrado con el ID proporcionado.");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void MenuMaestroPokemon()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("--- MENÚ MAESTRO POKÉMON ---");
                Console.WriteLine("a. Crear Maestro Pokémon");
                Console.WriteLine("b. Consultar todos los Maestros Pokémon");
                Console.WriteLine("c. Consultar Maestro Pokémon por ID");
                Console.WriteLine("d. Modificar Maestro Pokémon");
                Console.WriteLine("e. Eliminar Maestro Pokémon");
                Console.WriteLine("f. Volver al menú principal");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine().ToLower();

                switch (opcion)
                {
                    case "a":
                        CrearMaestroPokemon();
                        break;
                    case "b":
                        ConsultarTodosMaestrosPokemon();
                        break;
                    case "c":
                        ConsultarMaestroPokemonPorId();
                        break;
                    case "d":
                        ModificarMaestroPokemon();
                        break;
                    case "e":
                        EliminarMaestroPokemon();
                        break;
                    case "f":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CrearMaestroPokemon()
        {
            Console.Clear();
            Console.WriteLine("--- CREAR NUEVO MAESTRO POKÉMON ---");

            // ** CAMBIO CLAVE: Pedir al usuario el ID manualmente **
            string idNuevoMaestro;
            while (true)
            {
                Console.Write("Ingrese el ID del nuevo Maestro Pokémon (ej. M006, 6, etc.): ");
                idNuevoMaestro = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(idNuevoMaestro))
                {
                    Console.WriteLine("El ID no puede estar vacío. Intente de nuevo.");
                }
                else if (listaMaestros.Any(m => m.Id == idNuevoMaestro))
                {
                    Console.WriteLine($"El ID '{idNuevoMaestro}' ya existe. Por favor, ingrese un ID único.");
                }
                else
                {
                    break; // El ID es válido y único
                }
            }

            int edad;
            Console.Write("Ingrese la Edad del Maestro: ");
            while (!int.TryParse(Console.ReadLine(), out edad) || edad <= 0)
            {
                Console.WriteLine("Edad inválida. Ingrese un número entero positivo.");
                Console.Write("Ingrese la Edad del Maestro: ");
            }

            Console.Write("Ingrese la Región de Origen del Maestro: ");
            string regionOrigen = Console.ReadLine();

            int numeroMedallas;
            Console.Write("Ingrese el Número de Medallas del Maestro: ");
            while (!int.TryParse(Console.ReadLine(), out numeroMedallas) || numeroMedallas < 0)
            {
                Console.WriteLine("Número de medallas inválido. Ingrese un número entero no negativo.");
                Console.Write("Ingrese el Número de Medallas del Maestro: ");
            }

            int pokemonesCapturados;
            Console.Write("Ingrese la Cantidad de Pokémon capturados por el Maestro: ");
            while (!int.TryParse(Console.ReadLine(), out pokemonesCapturados) || pokemonesCapturados < 0)
            {
                Console.WriteLine("Cantidad de Pokémon inválida. Ingrese un número entero no negativo.");
                Console.Write("Ingrese la Cantidad de Pokémon capturados por el Maestro: ");
            }

            MaestroPokemon nuevoMaestro = new MaestroPokemon(idNuevoMaestro, edad, regionOrigen, numeroMedallas, pokemonesCapturados);
            listaMaestros.Add(nuevoMaestro);
            Console.WriteLine($"\nMaestro Pokémon creado con éxito. ID: {nuevoMaestro.Id}");
            Console.WriteLine("Presione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void ConsultarTodosMaestrosPokemon()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE MAESTROS POKÉMON ---");
            if (listaMaestros.Any())
            {
                foreach (var maestro in listaMaestros)
                {
                    Console.WriteLine($"ID: {maestro.Id}, Edad: {maestro.Edad}, Región: {maestro.RegionOrigen}, Medallas: {maestro.NumeroMedallas}, Capturados: {maestro.PokemonesCapturados}, Liga Ganada: {maestro.HaGanadoLiga}, Categoría: {maestro.CategoriaEntrenador}");
                }
            }
            else
            {
                Console.WriteLine("No hay Maestros Pokémon registrados.");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void ConsultarMaestroPokemonPorId()
        {
            Console.Clear();
            Console.WriteLine("--- CONSULTAR MAESTRO POKÉMON POR ID ---");
            // Indicación clara de los IDs de ejemplo
            Console.Write("Ingrese el ID del Maestro Pokémon a buscar (ej. 1, 2, 3, etc. para los predefinidos): ");
            string idBuscar = Console.ReadLine();

            MaestroPokemon maestroEncontrado = listaMaestros.FirstOrDefault(m => m.Id == idBuscar);

            if (maestroEncontrado != null)
            {
                Console.WriteLine($"\nMaestro Pokémon encontrado:");
                Console.WriteLine($"ID: {maestroEncontrado.Id}");
                Console.WriteLine($"Edad: {maestroEncontrado.Edad}");
                Console.WriteLine($"Región: {maestroEncontrado.RegionOrigen}");
                Console.WriteLine($"Medallas: {maestroEncontrado.NumeroMedallas}");
                Console.WriteLine($"Pokémon Capturados: {maestroEncontrado.PokemonesCapturados}");
                Console.WriteLine($"Liga Ganada: {maestroEncontrado.HaGanadoLiga}");
                Console.WriteLine($"Categoría Entrenador: {maestroEncontrado.CategoriaEntrenador}");
            }
            else
            {
                Console.WriteLine("Maestro Pokémon no encontrado con el ID proporcionado.");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void ModificarMaestroPokemon()
        {
            Console.Clear();
            Console.WriteLine("--- MODIFICAR MAESTRO POKÉMON ---");
            Console.Write("Ingrese el ID del Maestro Pokémon a modificar: ");
            string idModificar = Console.ReadLine();

            MaestroPokemon maestroModificar = listaMaestros.FirstOrDefault(m => m.Id == idModificar);

            if (maestroModificar != null)
            {
                Console.WriteLine("\nMaestro Pokémon encontrado. Ingrese los nuevos valores (deje en blanco para mantener el actual):");

                Console.Write($"Nueva Edad ({maestroModificar.Edad}): ");
                string nuevaEdadStr = Console.ReadLine();
                if (int.TryParse(nuevaEdadStr, out int nuevaEdad) && nuevaEdad > 0)
                {
                    maestroModificar.Edad = nuevaEdad;
                }
                else if (!string.IsNullOrWhiteSpace(nuevaEdadStr))
                {
                    Console.WriteLine("Edad inválida, se mantiene la actual.");
                }

                Console.Write($"Nueva Región de Origen ({maestroModificar.RegionOrigen}): ");
                string nuevaRegion = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaRegion))
                {
                    maestroModificar.RegionOrigen = nuevaRegion;
                }

                Console.Write($"Nuevo Número de Medallas ({maestroModificar.NumeroMedallas}): ");
                string nuevoNumeroMedallasStr = Console.ReadLine();
                if (int.TryParse(nuevoNumeroMedallasStr, out int nuevoNumeroMedallas) && nuevoNumeroMedallas >= 0)
                {
                    maestroModificar.NumeroMedallas = nuevoNumeroMedallas;
                }
                else if (!string.IsNullOrWhiteSpace(nuevoNumeroMedallasStr))
                {
                    Console.WriteLine("Número de medallas inválido, se mantiene el actual.");
                }

                Console.Write($"Nueva Cantidad de Pokémon capturados ({maestroModificar.PokemonesCapturados}): ");
                string nuevosPokemonesCapturadosStr = Console.ReadLine();
                if (int.TryParse(nuevosPokemonesCapturadosStr, out int nuevosPokemonesCapturados) && nuevosPokemonesCapturados >= 0)
                {
                    maestroModificar.PokemonesCapturados = nuevosPokemonesCapturados;
                }
                else if (!string.IsNullOrWhiteSpace(nuevosPokemonesCapturadosStr))
                {
                    Console.WriteLine("Cantidad de Pokémon inválida, se mantiene la actual.");
                }

                Console.Write($"Ha ganado la Liga? (si/no - actual: {maestroModificar.HaGanadoLiga}): ");
                string haGanadoLigaStr = Console.ReadLine().ToLower();
                if (haGanadoLigaStr == "si")
                {
                    maestroModificar.HaGanadoLiga = true;
                }
                else if (haGanadoLigaStr == "no")
                {
                    maestroModificar.HaGanadoLiga = false;
                }
                else if (!string.IsNullOrWhiteSpace(haGanadoLigaStr))
                {
                    Console.WriteLine("Opción no válida para 'Ha ganado la Liga', se mantiene el actual.");
                }

                Console.WriteLine("Maestro Pokémon modificado con éxito.");
            }
            else
            {
                Console.WriteLine("Maestro Pokémon no encontrado con el ID proporcionado.");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar.");
            Console.ReadKey();
        }

        static void EliminarMaestroPokemon()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR MAESTRO POKÉMON ---");
            Console.Write("Ingrese el ID del Maestro Pokémon a eliminar: ");
            string idEliminar = Console.ReadLine();

            MaestroPokemon maestroEliminar = listaMaestros.FirstOrDefault(m => m.Id == idEliminar);

            if (maestroEliminar != null)
            {
                listaMaestros.Remove(maestroEliminar);
                Console.WriteLine("Maestro Pokémon eliminado con éxito.");
            }
            else
            {
                Console.WriteLine("Maestro Pokémon no encontrado con el ID proporcionado.");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar.");
            Console.ReadKey();
        }
    }
}
