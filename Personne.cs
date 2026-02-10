using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_personnel
{
   class Personne
    {
        //Definition des attributs de la classe 
        private string nom;

        private int age;

        //Definition des getter et setter

        public string Nom
        {
            get {  return nom; }
            set { nom = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; } 
        }

        //Constructeur sans argument ou par defaut 
        public Personne()
        {
            nom = "inconnu";
            age = 0;
        }

        //Constructeur d'initialisation 
        public Personne(string nom, int age)
        {
            this.nom = nom;
            this.age = age;
        }

        //Affichage
        public void AfficheInfo()
        {
            Console.WriteLine($"Nom:{nom}, Age:{age}"); 
        }
    }

    
}
