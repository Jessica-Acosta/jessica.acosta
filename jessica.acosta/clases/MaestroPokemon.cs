using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jessica.acosta.clases
{
    public class MaestroPokemon
    {
        private string id; // Identificador único
        private int edad;
        private string regionOrigen;
        private int numeroMedallas;
        private int pokemonesCapturados; // Cantidad de Pokémon capturados
        private bool haGanadoLiga;
        private string categoriaEntrenador; // Calculado automáticamente

        // Propiedades (Getters y Setters)
        public string Id
        {
            get { return id; }
            // Setter ahora es público para asignar IDs directamente.
            set { id = value; }
        }

        public int Edad
        {
            get { return edad; }
            set { edad = value; }
        }

        public string RegionOrigen
        {
            get { return regionOrigen; }
            set { regionOrigen = value; }
        }

        public int NumeroMedallas
        {
            get { return numeroMedallas; }
            set
            {
                numeroMedallas = value;
                ActualizarCategoriaEntrenador(); // Actualiza la categoría al cambiar las medallas
            }
        }

        public int PokemonesCapturados
        {
            get { return pokemonesCapturados; }
            set { pokemonesCapturados = value; }
        }

        public bool HaGanadoLiga
        {
            get { return haGanadoLiga; }
            set { haGanadoLiga = value; }
        }

        public string CategoriaEntrenador
        {
            get { return categoriaEntrenador; }
            private set { categoriaEntrenador = value; } // Calculado automáticamente
        }

        // Constructor principal que permite especificar el ID
        // Este es el constructor que se usará para asignar IDs como "1", "2", etc.
        public MaestroPokemon(string id, int edad, string regionOrigen, int numeroMedallas, int pokemonesCapturados)
        {
            Id = id;
            Edad = edad;
            RegionOrigen = regionOrigen;
            NumeroMedallas = numeroMedallas;
            PokemonesCapturados = pokemonesCapturados;
            HaGanadoLiga = false; // Valor por defecto
            ActualizarCategoriaEntrenador(); // Calcula la categoría al inicializar
        }

        // Constructor alternativo (si necesitas uno con menos parámetros y los Pokémon capturados se asignan después)
        public MaestroPokemon(string id, int edad, string regionOrigen, int numeroMedallas)
        {
            Id = id;
            Edad = edad;
            RegionOrigen = regionOrigen;
            NumeroMedallas = numeroMedallas;
            PokemonesCapturados = 0; // Valor inicial por defecto
            HaGanadoLiga = false;
            ActualizarCategoriaEntrenador();
        }

        // Método para calcular la categoría del entrenador automáticamente
        private void ActualizarCategoriaEntrenador()
        {
            if (NumeroMedallas >= 8 && PokemonesCapturados >= 50)
            {
                CategoriaEntrenador = "Campeón";
            }
            else if (NumeroMedallas >= 4 && PokemonesCapturados >= 20)
            {
                CategoriaEntrenador = "Élite";
            }
            else
            {
                CategoriaEntrenador = "Novato";
            }
        }
    }
}