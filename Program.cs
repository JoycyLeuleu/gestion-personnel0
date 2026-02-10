//Definition du programme principal 
using System;
using gestion_personnel;

class Program
{

    static void Main()
    {
        //creation des instance
        Personne personne1 = new Personne();
        Personne personne2 = new Personne("Joyce", 23);

        //Appel de la methode affiche infos 
        //personne1.AfficheInfo();
        //personne2.AfficheInfo();

        //Manipulation des getters et des setters 
        //Console.WriteLine($"nom : {personne1.Nom}");
        //personne1.Age = 30;
        //personne1.AfficheInfo(); 

        //Creation des rectangles 
        Rectangle rectangle = new Rectangle(8, 4);
        rectangle.Affiche();
        Console.WriteLine($"Surface : {rectangle.CalculAire()}"); 
        Console.ReadLine();
    }
}