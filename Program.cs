using System.Reflection;

namespace EduManager
{
    class Program
{
    public static void Main()
    {
        Gestion gestion = new Gestion();

        bool run = true;

        // Salutations
        Console.WriteLine("============ Bienvenue dans EduManager – Système de gestion des étudiants ============");
        Console.WriteLine("Appuyer une touche pour continuer...");
        Console.ReadKey();

        while (run)
        {
            

            Console.Clear();

            // Debut du menu

            Console.WriteLine("==== EDU MANAGER ====");
            Console.WriteLine("1. Ajouter étudiants");
            Console.WriteLine("2. Ajouter matières");
            Console.WriteLine("3. Afficher étudiants");
            Console.WriteLine("4. Quitter EduManager");
            Console.WriteLine("Saisissez un numero pour faire votre choix...\n");
            Console.Write("Votre Choix : ");
            string choix = Console.ReadLine();

            
            Console.Clear();

            bool matiereAjoute = false;
            switch (choix)
            {
                case "1":

                    if (matiereAjoute)
                    {
                        Console.WriteLine("\nImpossible d'ajouter un étudiant après l'ajout des matières.");
                        Console.Write("Appuyer une touche pour continuer...");
                        Console.ReadKey();
                        break;
                    }

                    Console.WriteLine("===== AJOUTER ETUDIANTS =====");
                    bool again = true;
                    while (again)
                    {
                        string nom;
                        while (true)
                        {
                            Console.Write("Le nom complet de l'étudiant (nom + prenoms): ");
                            nom = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(nom))
                            {
                                Console.WriteLine("Nom invalide, veuillez réessayer...");
                                continue;
                            }
                        
                            break;
                        }
                        
                        gestion.AjouterEtudiant(nom);

                        Console.WriteLine("Étudiant ajouté !");
                        
                        while (true)
                        {
                            Console.Write("Voulez vous ajouter un autre étudiant(Oui/Non) : ");
                            string choice = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(choice)) continue;
                            choice = choice.Trim().ToLower();
                            if (!choice.StartsWith("o")) again = false;
                            break;
                        }

                        
                    }

                    break;


                case "2":

                    if (gestion.ListeEtudiants.Count == 0)
                    {
                        Console.WriteLine("\nAjoutez d'abord des étudiants.");
                        Console.Write("Appuyer une touche pour continuer...");
                        Console.ReadKey();
                        break;
                    }

                    matiereAjoute = true;

                    Console.WriteLine("===== AJOUTER MATIERES AUX ETUDIANTS =====");
                    bool again1 = true;
                    while (again1)
                    {
                        // Nom de la matière
                        string nomMatiere;
                        while (true)
                        {
                            Console.Write("\nLe nom de la matières: ");
                            nomMatiere = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(nomMatiere))
                            {
                                Console.WriteLine("Nom invalide, veuillez réessayer...");
                                continue;
                            }
                        
                            break;
                        }

                        // Coefficient de la matière
                        int coef;

                        while (true)
                        {
                            
                            Console.Write("Coefficient: ");
                    
                            bool ok = int.TryParse(Console.ReadLine(), out coef);
                            
                            if (!ok)
                            {
                                Console.WriteLine("Coefficient invalide.");
                                continue;
                            }
                            break;
                        }

                        // Ajouter les notes des etudiants

                        foreach (var etudiant in gestion.ListeEtudiants)
                        {
                            int id = etudiant.Id;

                            Console.WriteLine($"\nEtudiant: {etudiant.Nom}");
                            Console.WriteLine($"Matiere: {nomMatiere}\n");

                            // Ajouter la note de devoir

                            double noteDevoir;

                            while (true)
                            {
                                
                                Console.Write("Note Devoir: ");
                        
                                bool ok = double.TryParse(Console.ReadLine(), out noteDevoir);
                                
                                if (!ok || noteDevoir > 20)
                                {
                                    Console.WriteLine("note de devoir invalide.");
                                    continue;
                                }
                                break;
                            }

                            
                            // Ajouter la note d'examen

                            double noteExamen;

                            while (true)
                            {
                                
                                Console.Write("Note Examen: ");
                        
                                bool ok = double.TryParse(Console.ReadLine(), out noteExamen);
                                
                                if (!ok || noteExamen > 20)
                                {
                                    Console.WriteLine("note d'examen invalide.");
                                    continue;
                                }
                                break;
                            }
                            
                            gestion.AjouterMatiere(id, nomMatiere, noteDevoir, noteExamen, coef);

                        }

                        Console.WriteLine("Matière ajoutée à tous les étudiants !\n");
                        
                        
                        while (true)
                        {
                            Console.Write("Voulez vous ajouter une autre matière aux étudiants(Oui/Non) : ");
                            string choice = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(choice)) continue;
                            choice = choice.Trim().ToLower();
                            if (!choice.StartsWith("o")) again1 = false;
                            break;
                        }
                        
                    }

                    break;


                case "3":

                    gestion.Afficher();
                    Console.WriteLine($"Moyenne de la classe: {gestion.CalculerMoyenne()}");
                    Console.ReadKey();

                    break;


                case "4":
                    return;

                default:

                    Console.WriteLine("\nChoix invalide.");
                    Console.WriteLine("Appuyez une touche pour continuer");
                    Console.ReadKey();
                    break;
                
            }

            



        }
    }
}
}