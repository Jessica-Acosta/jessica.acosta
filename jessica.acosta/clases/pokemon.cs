using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jessica.acosta.clases
{
    public class Pokemon

    {
        private string id; 
        private string tipo;
        private int nivel;
        private int hp;
        private int ataque;
        private int defensa;
        private bool esLegendario;

        
        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Tipo
        {
            get { return tipo; }
            set { tipo = value; }
        }

        public int Nivel
        {
            get { return nivel; }
            set { nivel = value; }
        }

        public int Hp
        {
            get { return hp; }
            private set { hp = value; } 
        }

        public int Ataque
        {
            get { return ataque; }
            set { ataque = value; }
        }

        public int Defensa
        {
            get { return defensa; }
            set { defensa = value; }
        }

        public bool EsLegendario
        {
            get { return esLegendario; }
            set { esLegendario = value; }
        }

        public Pokemon(string id, string tipo, int nivel, int ataque, int defensa)
        {
            Id = id;
            Tipo = tipo;
            Nivel = nivel;
            Ataque = ataque;
            Defensa = defensa;
            CalcularHp(); 
            EsLegendario = false;
        }

        public Pokemon(string id, string tipo, int nivel, int ataque)
        {
            Id = id;
            Tipo = tipo;
            Nivel = nivel;
            Ataque = ataque;
            Defensa = 0;
            CalcularHp();
            EsLegendario = false;
        }


      
        private void CalcularHp()
        {
           
            Hp = (Nivel * 2) + Defensa + 50;
        }
    }
}