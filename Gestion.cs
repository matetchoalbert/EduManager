using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Spectre.Console;

namespace EduManager
{
    internal class Gestion
    {
        public List<Etudiant> ListeEtudiants { get; set; }
        public List<Matiere> Matieres { get; set; }

        public Gestion()
        {
            ListeEtudiants = new List<Etudiant>();
            Matieres = new List<Matiere>();
        }

        public void AjouterEtudiant(string nom)
        {
            Etudiant etud = new Etudiant(nom);
            ListeEtudiants.Add(etud);

        }

        public bool AjouterMatiere(int id, string nom, double noteDevoir, double noteExamen, int coef)
        {
            Matiere matiere = new Matiere(nom, noteDevoir, noteExamen, coef);
            foreach (var etudiant in ListeEtudiants)
            {
                if (etudiant.Id == id)
                {
                    etudiant.ListeMatieres.Add(matiere);

                    if (!Matieres.Any(m => m.Nom == matiere.Nom))
                    {
                        Matieres.Add(matiere);
                    }
                    return true;
                }

            }
            return false;
        }


        // Pour calculer la moyenne de la classe

        public double CalculerMoyenne() 
        {
            double sommeMoyG = 0.0;
            foreach (var etudiant in ListeEtudiants)
            {
                sommeMoyG += etudiant.CalculerMoyenneGenerale();
            }

            if (ListeEtudiants.Count() != 0)
            {
                return sommeMoyG / ListeEtudiants.Count();
            }

            return 0.0;
        }


        // classement des etudiants par ordre de merite

        public List<Etudiant> TrierEtudiant() 
        {
            var triCroissant = ListeEtudiants.OrderBy(etud => etud.CalculerMoyenneGenerale());
            return triCroissant.ToList();
        }



        // Afficher les etudiants dans un tableau

        public void Afficher()
        {
            var table = new Table();
            table.Border = TableBorder.Ascii;
            table.ShowRowSeparators = true;
            table.AddColumn("[green]N°[/]");
            table.AddColumn("[green]Nom et Prénoms[/]");

            foreach (var matiere in Matieres)
            {
                string column1 = $"[green]{matiere.Nom} Devoir[/]";
                string column2 = $"[green]{matiere.Nom} Examen[/]";
                table.AddColumn(new TableColumn(column1).Centered());
                table.AddColumn(new TableColumn(column2).Centered());

            }

            table.AddColumn("[green]Moyenne[/]");

            var classement = TrierEtudiant();
            classement.Reverse();

            foreach (var etudiant in classement)
            {
                List<string> ligne = new List<string>();
                var num = classement.IndexOf(etudiant) + 1;
                ligne.Add(num.ToString());
                ligne.Add(etudiant.Nom);
                foreach(var matiere in Matieres)
                {
                    var mat = etudiant.ListeMatieres.FirstOrDefault(m => m.Nom == matiere.Nom);
                    if (mat != null)
                    {
                        ligne.Add(mat.noteDevoir.ToString("00.00"));
                        ligne.Add(mat.noteExamen.ToString("00.00"));
                    }
                    else
                    {
                        ligne.Add("N/A");
                        ligne.Add("N/A");
                    }
                }

                ligne.Add(etudiant.CalculerMoyenneGenerale().ToString("00.00"));


                table.AddRow(ligne.ToArray());
            }

            AnsiConsole.Write(table);

 

        }



    }
}
