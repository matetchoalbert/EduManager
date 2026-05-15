using System;
using System.Collections.Generic;
using System.Text;

namespace EduManager
{
    internal class Matiere
    {
        // Propriétés de la classe Matiere
        public string Nom { get; set; }
        public double noteDevoir { get; set; }
        public double noteExamen { get; set; }
        public int coef { get; set; }
        public double Moyenne { get; set; }

        public Matiere(string nom, double noteDevoir, double noteExamen, int coef)
        {
            this.Nom = nom;
            this.noteDevoir = noteDevoir;
            this.noteExamen = noteExamen;
            this.coef = coef;
        }


        public double CalculerMoyenne()
        {
            return Moyenne = (this.noteDevoir * 0.4) + (this.noteExamen * 0.6);
        }

    }
}
