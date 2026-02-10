using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_personnel
{
    class Rectangle
    {
        //Definition des attributs de la classe 
        private int largeur;
        private int hauteur;


        //Definition des getter et setter

        public int Hauteur
        {
            get { return hauteur; }
            set { hauteur = value; }
        }

        public int Largeur
        {
            get { return largeur; }
            set { largeur = value; }
        }

        //Constructeur sans argument ou par defaut 

        public Rectangle(int largeur, int hauteur)
        {
            this.largeur = largeur;
            this.hauteur = hauteur;
        }


        //Methode d'affichage
        public void Affiche()
        {
            Console.WriteLine($"Rectangle :{largeur} x {hauteur}");
        }

        public int CalculAire()
        {
            return largeur * hauteur; 
        }
    }

}

