using System;
using System.Collections.Generic;
using System.Text;

namespace EduManager
{
    internal class Etudiant
    {
        private static int Compteur = 0;

        public int Id = Compteur;
        public string Nom { get; private set; }
        public List<Matiere> ListeMatieres { get; set; }

        public Etudiant(string nom)
        {
            Compteur++;
            this.Nom = nom;
            ListeMatieres = new List<Matiere>();
        }

        // Calculer la moyenne de l'étudiant dans toutes les matieres
        public double CalculerMoyenneGenerale()
        {
            double sommeMoy = 0.0;
            int somCoef = 0;
            foreach (var matiere in ListeMatieres)
            {
                matiere.CalculerMoyenne();
                sommeMoy += matiere.Moyenne * matiere.coef;
                somCoef += matiere.coef;
            }

            if (somCoef != 0)
            {
                return sommeMoy / somCoef;
            }

            return 0.0;

        }







    }
}