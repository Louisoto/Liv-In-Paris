using MySql.Data.MySqlClient;
using livinparisrendu2csharp.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Reflection.Metadata;
using System.Transactions;
using System.Text.Json;
using System.Data.Common;
using System.Reflection.PortableExecutable;

namespace livinparis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Connexion
            MySqlConnection maConnexion = null;
            try
            {
                string connexionString = "SERVER=localhost;PORT=3306;" +
                                         "DATABASE=livinParis3;" +
                                         "UID=root;PASSWORD=" + Environment.GetEnvironmentVariable("LIVINPARIS_MDP");

                maConnexion = new MySqlConnection(connexionString);
                maConnexion.Open();
                Console.WriteLine("Connexion réussie !");
            }
            catch (MySqlException e)
            {
                Console.WriteLine("ErreurConnexion : " + e.Message);
                return;
            }

            //initialisation du graphe metro
            Graphe graphe = new Graphe();
            graphe.LectureCSV("MetroParis.csv");
            #endregion

            bool continuer = true;

            while (continuer)
            {
                Console.WriteLine("Que voulez-vous faire ?");
                Console.WriteLine("1. Se connecter");
                Console.WriteLine("2. Créer un compte");
                Console.WriteLine("3. Quitter");
                Console.WriteLine("");

                int choix = int.Parse(Console.ReadLine());

                switch (choix)
                {
                    case 1:
                        Console.WriteLine("Entrez votre identifiant");
                        string retouridentifiant = Console.ReadLine();
                        while (string.IsNullOrEmpty(retouridentifiant))
                        {
                            Console.WriteLine("Veuillez entrer votre identifiant");
                            retouridentifiant = Console.ReadLine();
                        }
                        Console.WriteLine("Entrez votre mot de passe");
                        string retourmotdepasse = Console.ReadLine();

                        string requeteMdp = "SELECT motdepasse, bloqué FROM utilisateur WHERE ID = @id";
                        using (MySqlCommand command1 = maConnexion.CreateCommand())
                        {
                            command1.CommandText = requeteMdp;
                            command1.Parameters.AddWithValue("@id", retouridentifiant);

                            using (MySqlDataReader reader = command1.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string mdp = reader["motdepasse"].ToString();
                                    bool bloqué = Convert.ToBoolean(reader["bloqué"]);

                                    if (!bloqué)
                                    {
                                        if (retourmotdepasse.Equals(mdp))
                                        {
                                            Console.WriteLine("Accès autorisé");

                                            reader.Close(); // Fermer le reader avant d'exécuter une nouvelle commande

                                            // Extraction de l'attribut 'role' en tant que booléen
                                            string requeteRole = "SELECT rôle FROM utilisateur WHERE ID = @id";
                                            using (MySqlCommand commandRole = maConnexion.CreateCommand())
                                            {
                                                commandRole.CommandText = requeteRole;
                                                commandRole.Parameters.AddWithValue("@id", retouridentifiant);

                                                object roleResult = commandRole.ExecuteScalar();

                                                if (roleResult != null)
                                                {
                                                    bool role = Convert.ToBoolean(roleResult); // Convertir en booléen

                                                    if (role)
                                                    {
                                                        Console.WriteLine("1. accéder à l'espace cuisinier");
                                                        Console.WriteLine("2. accéder à l'espace client");
                                                        int retour = Convert.ToInt32(Console.ReadLine());
                                                        if (retour == 1)
                                                        {
                                                            Console.WriteLine("1. Entrer un plat // 2. Entrer une recette // 3. Noter un client // 4. livrer une commande");
                                                            int réponse = int.Parse(Console.ReadLine());
                                                            if (réponse == 1)
                                                            {
                                                                Insertionplat(maConnexion, retouridentifiant);
                                                            }
                                                            else if (réponse == 2)
                                                            {
                                                                insertionrecette(maConnexion);
                                                            }
                                                            else if (réponse == 3)
                                                            {
                                                                Noterclient(maConnexion);
                                                            }
                                                            else if (réponse == 4)
                                                            {
                                                                LivrerCommande(maConnexion, retouridentifiant, graphe);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            int ID = int.Parse(retouridentifiant);
                                                            PartieClient(maConnexion, ID);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        int ID = int.Parse(retouridentifiant);
                                                        PartieClient(maConnexion, ID);
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Aucun rôle trouvé.");
                                                    System.Threading.Thread.Sleep(2500);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("Mot de passe incorrect.");
                                            System.Threading.Thread.Sleep(2500);
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Votre compte est bloqué.");
                                        System.Threading.Thread.Sleep(2500);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Aucun identifiant trouvé.");
                                    System.Threading.Thread.Sleep(2500);
                                }
                            }
                        }
                        break;

                    case 2:
                        InsererUtilisateur(maConnexion);
                        Thread.Sleep(2500);
                        break;

                    case 3:
                        continuer = false;
                        break;

                    case 4:
                        AfficherStatistiques(maConnexion);
                        break;

                    default:
                        Console.WriteLine("Choix non valide.");
                        Thread.Sleep(2500);
                        break;
                }
                Console.Clear();
            }

            // Fermer la connexion
            if (maConnexion != null)
            {
                maConnexion.Close();
            }
        }

        #region statistiques
        static void AfficherStatistiques(MySqlConnection maConnexion)
        {
            Console.WriteLine("Quelle statistique souhaitez-vous afficher ?");
            Console.WriteLine("1. Commandes selon une période de temps");
            Console.WriteLine("2. Moyenne des prix des commandes");
            Console.WriteLine("3. Moyenne des comptes clients");
            Console.WriteLine("4. Commandes d'un client par nationalité et période");
            Console.WriteLine("5. Nombre de livraisons par cuisinier");

            int choixStat = int.Parse(Console.ReadLine());

            switch (choixStat)
            {
                case 1: // Commandes selon une période de temps
                    Console.WriteLine("Entrez la date de début (format YYYY-MM-DD):");
                    string dateDebut = Console.ReadLine();
                    Console.WriteLine("Entrez la date de fin (format YYYY-MM-DD):");
                    string dateFin = Console.ReadLine();

                    string queryCommandes = @"SELECT c.idcommande, c.prix, c.statut, u.pseudonyme 
                                    FROM commande c
                                    JOIN cuisinier cu ON c.identifiant = cu.identifiant
                                    JOIN utilisateur u ON cu.ID = u.ID
                                    WHERE c.idcommande IN (
                                        SELECT idcommande FROM lignedecommande 
                                        WHERE _date BETWEEN @dateDebut AND @dateFin
                                    )";

                    using (MySqlCommand cmd = new MySqlCommand(queryCommandes, maConnexion))
                    {
                        cmd.Parameters.AddWithValue("@dateDebut", dateDebut);
                        cmd.Parameters.AddWithValue("@dateFin", dateFin);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            Console.WriteLine("Commandes entre " + dateDebut + " et " + dateFin + ":");
                            while (reader.Read())
                            {
                                Console.WriteLine($"ID: {reader["idcommande"]}, Prix: {reader["prix"]}€, Statut: {(Convert.ToBoolean(reader["statut"]) ? "En attente" : "Livrée")}, Cuisinier: {reader["pseudonyme"]}");
                            }
                        }
                    }
                    break;

                case 2: // Moyenne des prix des commandes
                    string queryMoyennePrix = "SELECT AVG(prix) as moyenne FROM commande";
                    using (MySqlCommand cmd = new MySqlCommand(queryMoyennePrix, maConnexion))
                    {
                        decimal moyenne = Convert.ToDecimal(cmd.ExecuteScalar());
                        Console.WriteLine($"Moyenne des prix des commandes: {Math.Round(moyenne, 2)}€");
                    }
                    break;

                case 3: // Moyenne des comptes clients
                    string queryMoyenneComptes = "SELECT AVG(montant) as moyenne FROM compte";
                    using (MySqlCommand cmd = new MySqlCommand(queryMoyenneComptes, maConnexion))
                    {
                        decimal moyenne = Convert.ToDecimal(cmd.ExecuteScalar());
                        Console.WriteLine($"Moyenne des soldes des comptes clients: {Math.Round(moyenne, 2)}€");
                    }
                    break;

                case 4: // Commandes d'un client par nationalité et période
                    Console.WriteLine("Entrez le pseudonyme du client:");
                    string pseudoClient = Console.ReadLine();
                    Console.WriteLine("Entrez la nationalité recherchée:");
                    string nationalite = Console.ReadLine();
                    Console.WriteLine("Entrez la date de début (format YYYY-MM-DD):");
                    string debutPeriode = Console.ReadLine();
                    Console.WriteLine("Entrez la date de fin (format YYYY-MM-DD):");
                    string finPeriode = Console.ReadLine();

                    string queryClientNat = @"SELECT c.idcommande, c.prix, r.nomrecette, r.nationalité, ld._date 
                                    FROM commande c
                                    JOIN asso_18 a ON c.idcommande = a.idcommande
                                    JOIN client cl ON a.identifiant = cl.identifiant
                                    JOIN utilisateur u ON cl.ID = u.ID
                                    JOIN lignedecommande ld ON c.idcommande = ld.idcommande
                                    JOIN p ON ld.idPlat = p.idPlat
                                    JOIN recette r ON p.idrecette = r.idrecette
                                    WHERE u.pseudonyme = @pseudo 
                                    AND r.nationalité = @nationalite
                                    AND ld._date BETWEEN @debut AND @fin";

                    using (MySqlCommand cmd = new MySqlCommand(queryClientNat, maConnexion))
                    {
                        cmd.Parameters.AddWithValue("@pseudo", pseudoClient);
                        cmd.Parameters.AddWithValue("@nationalite", nationalite);
                        cmd.Parameters.AddWithValue("@debut", debutPeriode);
                        cmd.Parameters.AddWithValue("@fin", finPeriode);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            Console.WriteLine($"Commandes de {pseudoClient} pour la nationalité {nationalite} entre {debutPeriode} et {finPeriode}:");
                            while (reader.Read())
                            {
                                Console.WriteLine($"Commande: {reader["idcommande"]}, Prix: {reader["prix"]}€, Plat: {reader["nomrecette"]}, Date: {Convert.ToDateTime(reader["_date"]).ToShortDateString()}");
                            }
                        }
                    }
                    break;

                case 5: // Nombre de livraisons par cuisinier
                    string queryLivraisons = @"SELECT u.pseudonyme, COUNT(c.idcommande) as nb_livraisons
                                     FROM commande c
                                     JOIN cuisinier cu ON c.identifiant = cu.identifiant
                                     JOIN utilisateur u ON cu.ID = u.ID
                                     WHERE c.statut = 0
                                     GROUP BY u.pseudonyme
                                     ORDER BY nb_livraisons DESC";

                    using (MySqlCommand cmd = new MySqlCommand(queryLivraisons, maConnexion))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            Console.WriteLine("Nombre de livraisons par cuisinier:");
                            while (reader.Read())
                            {
                                Console.WriteLine($"{reader["pseudonyme"]}: {reader["nb_livraisons"]} livraisons");
                            }
                        }
                    }
                    break;

                default:
                    Console.WriteLine("Option non valide.");
                    break;
            }
            Thread.Sleep(5000); // Donne le temps de lire les résultats
        }
        #endregion


        #region utilisateur
        static void InsererUtilisateur(MySqlConnection maConnexion)
        {
            Console.WriteLine("Êtes-vous un compte entreprise ? (oui/non)");
            string réponse = Console.ReadLine();
            bool entreprise = réponse.Equals("oui", StringComparison.OrdinalIgnoreCase);
            string nomentreprise = null;

            if (entreprise)
            {
                Console.WriteLine("Entrez le nom de votre entreprise :");
                nomentreprise = Console.ReadLine();
            }

            Console.WriteLine("Quel est votre nom ?");
            string nom = Console.ReadLine();

            Console.WriteLine("Quel est votre prénom ?");
            string prenom = Console.ReadLine();

            Console.WriteLine("Quelle est votre rue ?");
            string Rue = Console.ReadLine();

            Console.WriteLine("Quel est le numéro de votre adresse ?");
            int Numero = int.Parse(Console.ReadLine());

            Console.WriteLine("Quel est le métro le plus proche ?");
            string metro = Console.ReadLine();

            string pseudonyme;
            bool pseudonymeExistant;

            do
            {
                Console.WriteLine("Entrez un pseudonyme :");
                pseudonyme = Console.ReadLine();

                // Vérifier si le pseudonyme existe déjà
                string requetePseudonyme = "SELECT COUNT(*) FROM utilisateur WHERE pseudonyme = @pseudonyme";
                using (MySqlCommand command = new MySqlCommand(requetePseudonyme, maConnexion))
                {
                    command.Parameters.AddWithValue("@pseudonyme", pseudonyme);
                    pseudonymeExistant = Convert.ToInt32(command.ExecuteScalar()) > 0;
                }

                if (pseudonymeExistant)
                {
                    Console.WriteLine("Ce pseudonyme est déjà pris. Veuillez en choisir un autre.");
                }
            } while (pseudonymeExistant);

            Console.WriteLine("Quelle est votre adresse courriel ?");
            string adressemail = Console.ReadLine();

            Console.WriteLine("Quel est votre numéro de téléphone ?");
            string téléphone = Console.ReadLine();

            Console.WriteLine("Enfin, entrez votre mot de passe :");
            string Motdepasse = Console.ReadLine();

            Console.WriteLine("Souhaitez-vous être client (1) ou client et cuisinier (2) ?");
            int rep = int.Parse(Console.ReadLine());
            bool role = rep == 2;

            bool blo = false;

            // Génération d'un ID unique
            int maxId = GetMaxCompteId(maConnexion);
            int nouvelId = maxId + 2;
            string idcompte = nouvelId.ToString();
            string ID = nouvelId.ToString(); // Utiliser le même ID incrémental

            // Création du compte
            try
            {
                // Commencer une transaction
                using (MySqlTransaction transaction = maConnexion.BeginTransaction())
                {
                    try
                    {
                        string date_création = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        Console.WriteLine("Quel montant voulez vous mettre dans votre compte");
                        float montant = float.Parse(Console.ReadLine());

                        // Insertion dans la table compte
                        string insertioncompte = "INSERT INTO compte (idcompte, montant, date_création) VALUES (@idcompte, @montant, @date_création)";
                        using (MySqlCommand command = new MySqlCommand(insertioncompte, maConnexion, transaction))
                        {
                            command.Parameters.AddWithValue("@idcompte", idcompte);
                            command.Parameters.AddWithValue("@montant", montant);
                            command.Parameters.AddWithValue("@date_création", date_création);
                            command.ExecuteNonQuery();
                        }

                        // Insertion dans la table utilisateur
                        string insertionutilisateur = "INSERT INTO utilisateur " +
                            "(ID, Nom, prenom, Rue, Numero, metro, téléphone, adressemail, pseudonyme, rôle, compteentreprise, nomentreprise, Motdepasse, idcompte, bloqué) " +
                            "VALUES (@ID, @Nom, @prenom, @Rue, @Numero, @metro, @téléphone, @mail, @pseudonyme, @role, @entreprise, @nomentreprise, @motdepasse, @idcompte, @bloqué)";

                        using (MySqlCommand command = new MySqlCommand(insertionutilisateur, maConnexion, transaction))
                        {
                            command.Parameters.AddWithValue("@ID", ID);
                            command.Parameters.AddWithValue("@Nom", nom);
                            command.Parameters.AddWithValue("@prenom", prenom);
                            command.Parameters.AddWithValue("@Rue", Rue);
                            command.Parameters.AddWithValue("@Numero", Numero);
                            command.Parameters.AddWithValue("@metro", metro);
                            command.Parameters.AddWithValue("@téléphone", téléphone);
                            command.Parameters.AddWithValue("@mail", adressemail);
                            command.Parameters.AddWithValue("@pseudonyme", pseudonyme);
                            command.Parameters.AddWithValue("@role", role);
                            command.Parameters.AddWithValue("@entreprise", entreprise);
                            command.Parameters.AddWithValue("@nomentreprise", nomentreprise ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@motdepasse", Motdepasse);
                            command.Parameters.AddWithValue("@idcompte", idcompte);
                            command.Parameters.AddWithValue("@bloqué", blo);
                            command.ExecuteNonQuery();
                        }
                        Console.WriteLine("Votre identifiant est : " + ID + " (notez le bien cela sera important pour vous connecter^^)");
                        //insertion dans le client
                        string insertionclient = "INSERT INTO client " +
                        "(identifiant, ID, Noteclient, Nombreavis_client) " +
                        "VALUES (@identifiant, @ID, @note, @avis)";
                        string identifiantc = Convert.ToString(ID);
                        using (MySqlCommand command = new MySqlCommand(insertionclient, maConnexion, transaction))
                        {
                            command.Parameters.AddWithValue("@identifiant", identifiantc);
                            command.Parameters.AddWithValue("@ID", ID);
                            command.Parameters.AddWithValue("@note", null);
                            command.Parameters.AddWithValue("@avis", null);
                            command.ExecuteNonQuery();
                        }
                        if (role)
                        {
                            //insertion dans le cuisinier
                            string insertioncuisinier = "INSERT INTO cuisinier " +
                            "(identifiant, ID, Notecuisinier, Nombreavis_cuisinier) " +
                            "VALUES (@identifiant, @ID, @note, @avis)";
                            string identifiantcuisinier = Convert.ToString(ID);
                            using (MySqlCommand command = new MySqlCommand(insertioncuisinier, maConnexion, transaction))
                            {
                                command.Parameters.AddWithValue("@identifiant", identifiantcuisinier);
                                command.Parameters.AddWithValue("@ID", ID);
                                command.Parameters.AddWithValue("@note", null);
                                command.Parameters.AddWithValue("@avis", null);
                                command.ExecuteNonQuery();
                            }
                        }
                        // Si tout est bon, commit la transaction
                        transaction.Commit();
                        Console.WriteLine("Utilisateur inséré avec succès !");
                        System.Threading.Thread.Sleep(2500);

                    }
                    catch (Exception e)
                    {
                        // En cas d'erreur, rollback la transaction
                        transaction.Rollback();
                        Console.WriteLine("Erreur lors de l'insertion : " + e.Message);
                        System.Threading.Thread.Sleep(2500);

                    }
                }
            }
            catch (MySqlException e)
            {
                Console.WriteLine("Erreur lors de l'insertion : " + e.Message);
                System.Threading.Thread.Sleep(2500);

            }
            //Insertion dans la table client
            // Insertion dans la table utilisateur
        }

        #endregion
        #region recette 
        static void insertionrecette(MySqlConnection maConnexion)
        {
            int idini = GetMaxrecetteId(maConnexion);
            string idrecette = Convert.ToString(idini);
            Console.WriteLine("Commment s'appelle votre recette ?");
            string nomrecette = Console.ReadLine();
            Console.WriteLine("Combiens d'ingrédients à votre recette ?");
            int nombreing = int.Parse(Console.ReadLine());
            string[] tabnomingrédients = new string[nombreing];
            string[] tabidingrédients = new string[nombreing];
            //insertion des ingrédients
            for (int i = 1; i <= nombreing; i++)
            {
                Console.WriteLine("Quel est l'ingrédient n° " + i);
                string nomIngredient = Console.ReadLine();
                string requete = "SELECT * FROM ingrédient WHERE nom_ingédient = @nomIngredient";
                using (MySqlCommand command = maConnexion.CreateCommand())
                {
                    command.CommandText = requete;
                    command.Parameters.AddWithValue("@nomIngredient", nomIngredient);

                    using (MySqlDataReader reader1 = command.ExecuteReader())
                    {
                        while (reader1.Read())
                        {
                            if (reader1.HasRows)
                            {
                                Console.WriteLine("Ingrédients trouvés :");
                                while (reader1.Read())
                                {
                                    Console.WriteLine($"ID : {reader1["idingrédient"]}, Nom : {reader1["nomingrédient"]}");
                                }
                                tabidingrédients[i - 1] = Convert.ToString(reader1["idingrédient"]);
                                tabnomingrédients[i - 1] = Convert.ToString(reader1["nomingrédient"]);
                            }
                            else
                            {
                                int idinitialisation = GetMaxingrédientId(maConnexion) + 2;
                                string idIngredient = Convert.ToString(idinitialisation);
                                tabidingrédients[i - 1] = idIngredient;
                                tabnomingrédients[i - 1] = nomIngredient;
                                string requeteInsertion1 = "INSERT INTO ingrédient (idingrédient, nom_ingédient) VALUES (@idingrédient, @nomingrédient)";
                                using (MySqlCommand commandingr = maConnexion.CreateCommand())
                                {
                                    command.CommandText = requeteInsertion1;

                                    // Ajouter les paramètres
                                    commandingr.Parameters.AddWithValue("@idingrédient", idIngredient);
                                    commandingr.Parameters.AddWithValue("@nomingrédient", nomIngredient);

                                    try
                                    {
                                        // Exécuter la commande
                                        commandingr.ExecuteNonQuery();
                                        Console.WriteLine("Le tuple a été inséré avec succès dans la table ingrédient !");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Erreur lors de l'insertion : {ex.Message}");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine("De quelle nationalité est votre recette ? (tapez 'indifférent' si elle n'a aucune nationalité)");
            string nationalité = Console.ReadLine();
            Console.WriteLine("Votre recette est elle une entrée, un plat, ou un dessert ?");
            string catégorie = Console.ReadLine();
            Console.WriteLine("Votre recette correspond-t-elle a un régime alimentaire particulier ?");
            string régime = Console.ReadLine();
            string requeteInsertion = "INSERT INTO recette (idrecette, nomrecette, nationalité, régime_alimentaire, photo,catégorie) " +
                     "VALUES (@idrecette, @nomrecette, @nationalité, @régime, @photo, @catégorie)";
            using (MySqlCommand commandInsertion = maConnexion.CreateCommand())
            {
                commandInsertion.CommandText = requeteInsertion;

                // Ajouter les paramètres avec leurs valeurs
                commandInsertion.Parameters.AddWithValue("@idrecette", idrecette); // Supposons que vous avez généré ou récupéré l'idPlat
                commandInsertion.Parameters.AddWithValue("@nomrecette", nomrecette);
                commandInsertion.Parameters.AddWithValue("@nationalité", nationalité);
                commandInsertion.Parameters.AddWithValue("@régime", régime);
                commandInsertion.Parameters.AddWithValue("@photo", null);
                commandInsertion.Parameters.AddWithValue("catégorie", catégorie);


                // Exécuter la commande
                try
                {
                    commandInsertion.ExecuteNonQuery();
                    Console.WriteLine("Votre recette a été insérée avec succès dans notre base de données !");
                    Thread.Sleep(2500);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de l'insertion : {ex.Message}");
                    Thread.Sleep(2500);
                }
            }
            for (int j = 0; j < nombreing; j++)
            {
                string requeteInsertioningr = "INSERT INTO contient(idrecette, idingrédient) " +
                     "VALUES (@idrecette, @idrecette, @idingrédient)";
                using (MySqlCommand commandInsertion = maConnexion.CreateCommand())
                {
                    commandInsertion.CommandText = requeteInsertioningr;
                    // Ajouter les paramètres avec leurs valeurs
                    commandInsertion.Parameters.AddWithValue("@idrecette", idrecette);
                    commandInsertion.Parameters.AddWithValue("@idingrédient", tabidingrédients[j]);



                    // Exécuter la commande
                    try
                    {
                        commandInsertion.ExecuteNonQuery();
                        Console.WriteLine("Votre recette a été insérée !");
                        Thread.Sleep(2500);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erreur lors de l'insertion : {ex.Message}");
                        Thread.Sleep(2500);
                    }
                }
            }


        }


        #endregion
        #region Méthodes utilitaires
        static int GetMaxingrédientId(MySqlConnection maConnexion)
        {
            string requête = "SELECT COALESCE(MAX(idingredient), 1) FROM ingrédient";
            using (MySqlCommand command = new MySqlCommand(requête, maConnexion))
            {
                return Convert.ToInt32(command.ExecuteScalar()) + 1;
            }
        }

        static int GetMaxUserId(MySqlConnection maConnexion)
        {
            string requête = "SELECT COALESCE(MAX(ID), 1) FROM utilisateur";
            using (MySqlCommand command = new MySqlCommand(requête, maConnexion))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        static int GetMaxplatId(MySqlConnection maConnexion)
        {
            string requête = "SELECT COALESCE(MAX(idPlat), 1) FROM p";
            using (MySqlCommand command = new MySqlCommand(requête, maConnexion))
            {
                return Convert.ToInt32(command.ExecuteScalar()) + 1;
            }
        }

        static int GetMaxCompteId(MySqlConnection maConnexion)
        {
            string requête = "SELECT MAX(CAST(idcompte AS UNSIGNED)) FROM compte";
            using (MySqlCommand command = new MySqlCommand(requête, maConnexion))
            {
                return Convert.ToInt32(command.ExecuteScalar()) + 1;
            }
        }
        static int GetMaxrecetteId(MySqlConnection maConnexion)
        {
            string requête = "SELECT MAX(CAST(idrecette AS UNSIGNED)) FROM recette";
            using (MySqlCommand command = new MySqlCommand(requête, maConnexion))
            {
                return Convert.ToInt32(command.ExecuteScalar()) + 1;
            }
        }
        #endregion
        #region cuisinier
        static void Insertionplat(MySqlConnection maConnexion, string identifiant)
        {
            Console.WriteLine("Quel est votre plat ?");
            string réponsePlat = Console.ReadLine();

            string requete = "SELECT idrecette FROM recette WHERE nomrecette = @nom";
            using (MySqlCommand command = maConnexion.CreateCommand())
            {
                command.CommandText = requete;
                command.Parameters.AddWithValue("@nom", réponsePlat);

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    Console.WriteLine("Quand votre plat a-t-il été préparé ? (Format attendu : AAAA-MM-JJ)");
                    string réponseDate = Console.ReadLine();
                    bool datevalide = false;
                    DateTime datePreparation;
                    while (!datevalide)
                    {


                        try
                        {
                            // Assurez-vous que le format exact correspond à la chaîne entrée
                            DateTime datePreparationtest = DateTime.ParseExact(réponseDate.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                            Console.WriteLine($"La date de préparation est : {datePreparationtest.ToShortDateString()}");
                            datePreparation = datePreparationtest;
                            datevalide = true;

                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Format de date incorrect. Veuillez réessayer avec le format AAAA-MM-JJ (exemple : 2025-03-29).");
                            Thread.Sleep(2500);
                            return;
                        }
                    }
                    datePreparation = DateTime.ParseExact(réponseDate.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                    Console.WriteLine("Quand votre plat va-t-il périmer ? (Format attendu : AAAA-MM-JJ)");
                    string réponseDateP = Console.ReadLine();
                    bool datePvalide = false;
                    while (!datePvalide)
                    {
                        try
                        {
                            DateTime datePreparationtest = DateTime.ParseExact(réponseDateP.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                            datePvalide = true;
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Format de date incorrect. Veuillez utiliser le format : YYYY-MM-DD HH:mm:ss");
                            Thread.Sleep(2500);

                        }
                    }
                    DateTime datePeremption = DateTime.ParseExact(réponseDate.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                    Console.WriteLine("Combiens de portion de ce plat avez vous préparé ?");
                    int disponibilité = int.Parse(Console.ReadLine());
                    Console.WriteLine("Et une portion c'est pour combiens de personnes ? ^^");
                    int nombrepersonne = int.Parse(Console.ReadLine());
                    Console.WriteLine("Maintenant fixez votre prix !");
                    int prix = int.Parse(Console.ReadLine());

                    int idPlat = GetMaxplatId(maConnexion) + 2;

                    int idRecette = 0;
                    string requeterecette = "SELECT idrecette FROM recette WHERE nomrecette = @nomrecette";
                    using (MySqlCommand commandrecette = maConnexion.CreateCommand())
                    {
                        command.CommandText = requeterecette;
                        command.Parameters.AddWithValue("@nomrecette", réponsePlat);

                        object resultatrecette = command.ExecuteScalar();


                        int idRecettetest = Convert.ToInt32(resultatrecette);
                        idRecette = idRecettetest;
                    }
                    string photo = "null";
                    string requeteInsertion = "INSERT INTO p (idPlat, nombredepersonnes, disponibilité, prixparpersonne, date_preparation, date_péremption, photo, idrecette,identifiant) " +
                          "VALUES (@idPlat, @nombredepersonnes, @disponibilité, @prixparpersonne, @date_preparation, @date_péremption, @photo, @idrecette, @identifiant)";

                    using (MySqlCommand commandInsertion = maConnexion.CreateCommand())
                    {
                        commandInsertion.CommandText = requeteInsertion;

                        // Ajouter les paramètres avec leurs valeurs
                        commandInsertion.Parameters.AddWithValue("@idPlat", idPlat); // Supposons que vous avez généré ou récupéré l'idPlat
                        commandInsertion.Parameters.AddWithValue("@nombredepersonnes", nombrepersonne);
                        commandInsertion.Parameters.AddWithValue("@disponibilité", disponibilité);
                        commandInsertion.Parameters.AddWithValue("@prixparpersonne", prix);
                        commandInsertion.Parameters.AddWithValue("@date_preparation", datePreparation);
                        commandInsertion.Parameters.AddWithValue("@date_péremption", datePeremption);
                        commandInsertion.Parameters.AddWithValue("@photo", photo); // Ajoutez une photo si nécessaire, ou laissez null
                        commandInsertion.Parameters.AddWithValue("@idrecette", idRecette);
                        commandInsertion.Parameters.AddWithValue("@identifiant", identifiant);

                        // Exécuter la commande
                        try
                        {
                            commandInsertion.ExecuteNonQuery();
                            Console.WriteLine("Les informations ont été enregistrée ^^");
                            Thread.Sleep(2500);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erreur lors de l'insertion : {ex.Message}");
                            Thread.Sleep(2500);
                        }
                    }


                }
                else
                {
                    Console.WriteLine("Désolé, ce plat n'existe pas. Peut être pourriez vous créer une nouvelle recette ^^");
                    Thread.Sleep(2500);
                }
            }

        }

        static void Noterclient(MySqlConnection maConnexion)
        {
            try
            {
                using (MySqlCommand command = maConnexion.CreateCommand())
                {
                    Console.WriteLine("Quel est le pseudonyme du client que vous voulez noter ?");
                    string pseudonotec = Console.ReadLine();

                    string requete = "SELECT client.identifiant, client.Noteclient, client.Nombreavis_client " +
                                     "FROM utilisateur " +
                                     "INNER JOIN client ON utilisateur.ID = client.ID " +
                                     "WHERE utilisateur.pseudonyme = @pseudo;";

                    command.CommandText = requete;
                    command.Parameters.AddWithValue("@pseudo", pseudonotec);

                    using (MySqlDataReader reader1 = command.ExecuteReader())
                    {
                        if (reader1.Read())
                        {
                            string identifiantClient = reader1["identifiant"].ToString();
                            int noteActuelle = reader1["Noteclient"] != DBNull.Value ? Convert.ToInt32(reader1["Noteclient"]) : 0;
                            int nombreAvis = reader1["Nombreavis_client"] != DBNull.Value ? Convert.ToInt32(reader1["Nombreavis_client"]) : 0;

                            Console.WriteLine("Client trouvé ^^");
                            Console.WriteLine("Quelle note sur 20 voulez-vous lui donner ?");

                            int noteclient;
                            while (!int.TryParse(Console.ReadLine(), out noteclient) || noteclient < 0 || noteclient > 20)
                            {
                                Console.WriteLine("Veuillez entrer une note valide entre 0 et 20.");
                            }

                            reader1.Close();  // Important : fermer le reader avant de lancer une nouvelle requête

                            // Mise à jour de la note moyenne du client
                            int nouvelleNote = (noteActuelle * nombreAvis + noteclient) / (nombreAvis + 1);
                            string requeteUpdate = "UPDATE client SET Nombreavis_client = @nouveauNombreAvis, Noteclient = @nouvelleNote WHERE identifiant = @identifiant";

                            using (MySqlCommand commandnote = maConnexion.CreateCommand())
                            {
                                commandnote.CommandText = requeteUpdate;
                                commandnote.Parameters.AddWithValue("@nouvelleNote", nouvelleNote);
                                commandnote.Parameters.AddWithValue("@nouveauNombreAvis", nombreAvis + 1);
                                commandnote.Parameters.AddWithValue("@identifiant", identifiantClient);

                                try
                                {
                                    int rowsAffected = commandnote.ExecuteNonQuery();
                                    if (rowsAffected > 0)
                                    {
                                        Console.WriteLine("La note du client a été mise à jour avec succès.");
                                        Thread.Sleep(2500);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Erreur lors de la mise à jour de la note du client.");
                                        Thread.Sleep(2500);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Erreur lors de la mise à jour : {ex.Message}");
                                    Thread.Sleep(2500);
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Aucun client trouvé pour ce pseudonyme... peut être vous êtes vous trompé");
                            Thread.Sleep(2500);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erreur SQL : " + ex.Message);
                Thread.Sleep(2500);
            }
        }



        static void LivrerCommande(MySqlConnection maConnexion, string retouridentifiant, Graphe graphe)
        {
            try
            {
                // 1. Récupérer les commandes en attente de livraison
                string query = "SELECT idcommande, prix, statut, identifiant FROM commande WHERE identifiant = @identifiant AND statut = TRUE";

                using (MySqlCommand command = new MySqlCommand(query, maConnexion))
                {
                    command.Parameters.AddWithValue("@identifiant", retouridentifiant);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            Console.WriteLine("Aucune commande en attente de livraison.");
                            return;
                        }

                        Console.WriteLine("Commandes disponibles pour livraison :");
                        while (reader.Read())
                        {
                            string idCommande = reader["idcommande"].ToString();
                            decimal prixCommande2 = Convert.ToDecimal(reader["prix"]);

                            Console.WriteLine($"ID Commande : {idCommande}, Prix : {prixCommande2}€, Statut : En attente");
                        }
                    }
                }

                // 2. Demander à l'utilisateur de choisir une commande
                Console.Write("Entrez l'ID de la commande que vous voulez livrer : ");
                string idCommandeChoisie = Console.ReadLine();

                // 3. Mettre à jour le statut de la commande
                string updateQuery = "UPDATE commande SET statut = FALSE WHERE idcommande = @idCommande";

                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, maConnexion))
                {
                    updateCommand.Parameters.AddWithValue("@idCommande", idCommandeChoisie);
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("Commande livrée avec succès !");
                    }
                    else
                    {
                        Console.WriteLine("Échec de la mise à jour du statut.");
                        return;
                    }
                }

                // 4. Récupérer le prix de la commande pour augmenter le montant du compte du cuisinier
                decimal prixCommande = 0;
                string selectPrixQuery = "SELECT prix FROM commande WHERE idcommande = @idCommande";

                using (MySqlCommand selectPrixCommand = new MySqlCommand(selectPrixQuery, maConnexion))
                {
                    selectPrixCommand.Parameters.AddWithValue("@idCommande", idCommandeChoisie);
                    object result = selectPrixCommand.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        prixCommande = Convert.ToDecimal(result);
                    }
                    else
                    {
                        Console.WriteLine("Erreur : Impossible de récupérer le prix de la commande.");
                        return;
                    }
                }

                // 5. Augmenter le montant du compte du cuisinier
                string updateCompteQuery = "UPDATE compte SET montant = montant + @prix WHERE idcompte = (SELECT idcompte FROM utilisateur WHERE ID = (SELECT ID FROM cuisinier WHERE identifiant = @identifiant))";

                using (MySqlCommand updateCompteCommand = new MySqlCommand(updateCompteQuery, maConnexion))
                {
                    updateCompteCommand.Parameters.AddWithValue("@prix", prixCommande);
                    updateCompteCommand.Parameters.AddWithValue("@identifiant", retouridentifiant);

                    int rowsAffected = updateCompteCommand.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("Le montant du compte du cuisinier a été augmenté de " + prixCommande + "€.");
                    }
                    else
                    {
                        Console.WriteLine("Erreur lors de l'augmentation du montant du compte.");
                    }
                }

                // 6. Afficher le plus court chemin
                string MetroCuisinier = "SELECT metro FROM utilisateur WHERE ID = (SELECT ID FROM cuisinier WHERE identifiant = @identifiant)";
                string MetroClient = "SELECT metro FROM utilisateur WHERE ID = (SELECT ID FROM client WHERE identifiant = (SELECT identifiant FROM commande WHERE idcommande = @idCommande))";

                string stationDepart = "";
                string stationArrivee = "";

                using (MySqlCommand commandCuisinier = new MySqlCommand(MetroCuisinier, maConnexion))
                {
                    commandCuisinier.Parameters.AddWithValue("@identifiant", retouridentifiant);
                    stationDepart = commandCuisinier.ExecuteScalar()?.ToString();
                }

                using (MySqlCommand commandClient = new MySqlCommand(MetroClient, maConnexion))
                {
                    commandClient.Parameters.AddWithValue("@idCommande", idCommandeChoisie);
                    stationArrivee = commandClient.ExecuteScalar()?.ToString();
                }

                if (!string.IsNullOrEmpty(stationDepart) && !string.IsNullOrEmpty(stationArrivee))
                {
                    List<int> chemin = graphe.BellmanFordNom(stationDepart, stationArrivee);

                    if (chemin.Count > 0)
                    {
                        Console.WriteLine("Le plus court chemin est :");
                        List<string> nomsStations = graphe.IdsVersNomsLigne(chemin);
                        foreach (var nom in nomsStations)
                        {
                            Console.WriteLine(nom);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Aucun chemin trouvé.");
                    }
                }
                else
                {
                    Console.WriteLine("Impossible de déterminer les stations de départ ou d'arrivée.");
                }
                Console.ReadLine();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erreur SQL : " + ex.Message);
            }
        }

        #endregion
        #region client
        static void PartieClient(MySqlConnection maConnexion, int retouridentifiant)
        {
            string id = retouridentifiant.ToString();
            Console.WriteLine("1.Passer un commande 2.Rechercher un plat 3.Gérer mon compte 4.Noter un cuisinier 5.devenir cuisinier");
            int réponseutilisateur = int.Parse(Console.ReadLine());
            while (réponseutilisateur != 1 && réponseutilisateur != 2 && réponseutilisateur != 3 && réponseutilisateur != 4 && réponseutilisateur != 5)
            {
                Console.WriteLine("Votre réponse est invalide, veuillez retenter");
                réponseutilisateur = int.Parse(Console.ReadLine());
            }
            if (réponseutilisateur == 1)
            {
                Console.WriteLine("Voici les plats disponibles");

                try
                {



                    // Requête avec jointure
                    string query = "SELECT p.nombredepersonnes, p.prixparpersonne, p.disponibilité, recette.nomrecette, p.idPlat " +
                                   "FROM p " +
                                   "INNER JOIN recette ON p.idrecette = recette.idrecette WHERE disponibilité != 0";

                    using (MySqlCommand command = new MySqlCommand(query, maConnexion))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                string nomPlat = reader["nomrecette"].ToString();
                                decimal prix = Convert.ToDecimal(reader["prixparpersonne"]);
                                int nombreDisponible = Convert.ToInt32(reader["disponibilité"]);
                                string nomRecette = reader["nomrecette"].ToString();
                                int idplat = Convert.ToInt32(reader["idPlat"]);

                                Console.WriteLine($"Nom du plat : {nomPlat}, Prix : {prix}€, Nombre disponible : {nombreDisponible}, Recette : {nomRecette}, identifiant : {idplat}");
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine("Erreur lors de la connexion ou de l'exécution de la requête : " + ex.Message);
                    Thread.Sleep(2500);
                }

                Console.WriteLine("Combiens de plats souhaitez vous commander ? ");
                int nombrecommande = int.Parse(Console.ReadLine());
                for (int i = 1; i <= nombrecommande; i++)
                {
                    Console.WriteLine("Entrez l'id du plat n° " + i);
                    int idplatcommande = int.Parse(Console.ReadLine());
                    Console.WriteLine("Quelle quantité voulez vous ?");
                    int quantité = int.Parse(Console.ReadLine());
                    string query = "SELECT idPlat, disponibilité FROM p WHERE idPlat = @idPlat"; // Filtre avec idPlat spécifique
                    int dispo = 0;

                    try
                    {
                        // Exécution de la commande avec maConnexion
                        using (MySqlCommand command = new MySqlCommand(query, maConnexion))
                        {
                            command.Parameters.AddWithValue("@idPlat", idplatcommande); // Paramètre SQL pour éviter l'injection SQL

                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    // Lire les colonnes idPlat et disponibilité
                                    int idPlat = reader.GetInt32("idPlat"); // Récupère la valeur de idPlat
                                    dispo = reader.GetInt32("disponibilité"); // Récupère la quantité disponible

                                    // Affichage des données
                                    Console.WriteLine($"idPlat: {idPlat}, disponibilité: {dispo}");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erreur : {ex.Message}");
                    }
                    while (quantité > dispo)
                    {
                        Console.WriteLine("Veuillez demander une quantité inférieure ou égale à " + dispo);
                        quantité = int.Parse(Console.ReadLine());
                    }
                    decimal prixi = 1;

                    try
                    {



                        // Requête avec jointure
                        string query2 = "SELECT prixparpersonne FROM p WHERE idPlat = @idplatcommande";

                        using (MySqlCommand command = new MySqlCommand(query2, maConnexion))
                        {
                            command.Parameters.AddWithValue("@idplatcommande", idplatcommande);

                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    prixi = Convert.ToDecimal(reader["prixparpersonne"]);
                                }
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        Console.WriteLine("Erreur lors de la connexion ou de l'exécution de la requête : " + ex.Message);

                        Thread.Sleep(2500);
                    }


                    try
                    {



                        // Récupération d'un identifiant existant dans la table cuisinier

                        string getIdentifiantQuery = "SELECT identifiant FROM p WHERE idPlat = @idplatcommande"; // Récupère le premier identifiant (exemple)
                        string identifiant = null;
                        using (MySqlCommand getIdentifiantCommand = new MySqlCommand(getIdentifiantQuery, maConnexion))
                        {
                            getIdentifiantCommand.Parameters.AddWithValue("@idplatcommande", idplatcommande);

                            using (MySqlDataReader reader = getIdentifiantCommand.ExecuteReader()) // Ouvre un lecteur
                            {
                                if (reader.Read())
                                {
                                    identifiant = reader["identifiant"].ToString();
                                }
                            }
                        }





                        if (identifiant == null)
                        {
                            Console.WriteLine("Aucun identifiant trouvé dans la table cuisinier.");
                            Thread.Sleep(2500);
                            return;
                        }

                        // Préparation des valeurs pour l'insertion
                        string idcommande = Guid.NewGuid().ToString(); // Génère un ID unique

                        decimal totalPrix = prixi * quantité + 3;
                        // Insertion dans la table commande
                        string Query3 = "INSERT INTO commande (idcommande, prix, statut, identifiant) VALUES (@idcommande, @prix, @statut, @identifiant)";

                        using (MySqlCommand insertCommandeCommand = new MySqlCommand(Query3, maConnexion))
                        {
                            insertCommandeCommand.Parameters.AddWithValue("@idcommande", idcommande);
                            insertCommandeCommand.Parameters.AddWithValue("@prix", totalPrix);
                            insertCommandeCommand.Parameters.AddWithValue("@statut", true);
                            insertCommandeCommand.Parameters.AddWithValue("@identifiant", identifiant);

                            int rowsAffected = insertCommandeCommand.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                Console.WriteLine("Votre commande a été enregistrée¨^^");
                            }
                            else
                            {
                                Console.WriteLine("Echec de la commande :/");
                                Thread.Sleep(2500);
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        Console.WriteLine("Erreur lors de la connexion ou de l'insertion : " + ex.Message);
                        Thread.Sleep(2500);
                    }


                    try
                    {


                        string updateQuerymontant = "UPDATE compte SET montant = montant - @totalprix WHERE idcompte = @idcompte";

                        using (MySqlCommand updateCommand = new MySqlCommand(updateQuerymontant, maConnexion))
                        {
                            updateCommand.Parameters.AddWithValue("@totalprix", prixi * quantité + 3);
                            updateCommand.Parameters.AddWithValue("@idcompte", retouridentifiant);

                            int rowsAffected = updateCommand.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                Console.WriteLine($"Montant du compte est mis à jour avec succès.");
                            }
                            else
                            {
                                Console.WriteLine("Aucune mise à jour effectuée. Vérifiez que l'ID du compte existe.");
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        Console.WriteLine("Erreur lors de la mise à jour : " + ex.Message);
                    }
                    decimal montant = 0;
                    string montantQuery = "SELECT montant FROM compte WHERE idcompte = @idcompte";

                    using (MySqlCommand selectCommand = new MySqlCommand(montantQuery, maConnexion))
                    {
                        selectCommand.Parameters.AddWithValue("@idcompte", retouridentifiant);

                        object result = selectCommand.ExecuteScalar();
                        if (result != null)
                        {
                            montant = Convert.ToDecimal(result);
                            Console.WriteLine($"Le montant du compte est désormais : {montant}€");
                            Thread.Sleep(2500);
                        }
                        else
                        {
                            Console.WriteLine("Aucun compte trouvé avec cet ID.");
                            Thread.Sleep(2500);
                        }
                    }
                    if (montant < 0)
                    {
                        Console.WriteLine("Votre coompte est désormais vide. Veuillez le recharger sous peine d'être bloqué");
                        Thread.Sleep(2500);
                    }
                    if (montant < -100)
                    {

                        try
                        {

                            Console.WriteLine("Connexion réussie.");



                            // Requête SQL pour mettre à jour la valeur "bloqué"
                            string updateQueryblo = "UPDATE utilisateur SET bloqué = TRUE WHERE ID = @ID";

                            using (MySqlCommand updateCommand = new MySqlCommand(updateQueryblo, maConnexion))
                            {
                                updateCommand.Parameters.AddWithValue("@ID", retouridentifiant);

                                int rowsAffected = updateCommand.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    Console.WriteLine($"Votre compte est désormais bloqué");
                                    Thread.Sleep(2500);

                                }
                                else
                                {
                                    Console.WriteLine("Aucun utilisateur trouvé avec cet ID.");
                                    Thread.Sleep(2500);
                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            Console.WriteLine("Erreur lors de la mise à jour : " + ex.Message);
                        }

                    }
                    string updateQuery = "UPDATE p SET disponibilité = disponibilité - @n WHERE idPlat = @idPlat";

                    using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, maConnexion))
                    {
                        updateCommand.Parameters.AddWithValue("@n", quantité);
                        updateCommand.Parameters.AddWithValue("@idPlat", idplatcommande);

                        int rowsAffected = updateCommand.ExecuteNonQuery();

                    }


                }
                Thread.Sleep(300000);
            }




            else if (réponseutilisateur == 2)
            {
                Console.WriteLine("Entrez le nom du plat que vous recherchez ");
                string nomplat = Console.ReadLine();
                Rechercherplat(nomplat);
            }
            else if (réponseutilisateur == 4)
            {
                Notercuisinier(maConnexion);
            }
            else if (réponseutilisateur == 3)
            {
                GererCompte(maConnexion, id);
            }
            else if (réponseutilisateur == 5)
            {
                DevenirCuisinier(maConnexion, id);
            }
        }
        static void DevenirCuisinier(MySqlConnection maConnexion, string id)
        {
            try
            {
                // Vérifier d'abord si l'utilisateur a un rôle false
                string checkQuery = "SELECT rôle FROM utilisateur WHERE ID = @ID";
                bool roleActuel = false;

                using (MySqlCommand checkCommand = new MySqlCommand(checkQuery, maConnexion))
                {
                    checkCommand.Parameters.AddWithValue("@ID", id);
                    object result = checkCommand.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        roleActuel = Convert.ToBoolean(result);
                    }
                    else
                    {
                        Console.WriteLine("Aucun utilisateur trouvé avec cet identifiant.");
                        Thread.Sleep(2500);
                        return;
                    }
                }

                // Si le rôle est déjà true, ne rien faire
                if (roleActuel)
                {
                    Console.WriteLine("Vous êtes déjà cuisinier. ^^");
                    Thread.Sleep(2500);
                    return;
                }

                // Mettre à jour le rôle à true si il est actuellement false
                string updateQuery = "UPDATE utilisateur SET rôle = TRUE WHERE ID = @ID";
                string insertQuery = "INSERT INTO cuisinier (identifiant,ID) VALUES (@id2,@ID3)";

                using (MySqlCommand insertCommand = new MySqlCommand(insertQuery, maConnexion))
                {
                    insertCommand.Parameters.AddWithValue("@id2", id);
                    insertCommand.Parameters.AddWithValue("@ID3", int.Parse(id));
                    int rowsAffectedInsert = insertCommand.ExecuteNonQuery();

                    if (rowsAffectedInsert > 0)
                    {
                        Console.WriteLine($"Nous traitons votre demande.^^");
                    }
                    else
                    {
                        Console.WriteLine("Échec de l'ajout en tant que cuisinier.");
                        Thread.Sleep(2500);
                    }
                }
                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, maConnexion))
                {

                    updateCommand.Parameters.AddWithValue("@ID", id);

                    int rowsAffected = updateCommand.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Vous êtes désormais cuisinier ^^");
                        Thread.Sleep(2500);
                    }
                    else
                    {
                        Console.WriteLine("Echec de la demande");
                        Thread.Sleep(2500);
                    }
                }

            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erreur lors de la mise à jour du rôle : " + ex.Message);
                Thread.Sleep(2500);
            }
        }
        static void GererCompte(MySqlConnection maConnexion, string id)
        {
            Console.WriteLine("Quel montant voulez vous ajouter à votre comptee ? ");
            float somme = float.Parse(Console.ReadLine());
            while (somme < 0)
            {
                Console.WriteLine("veuillez entrer un montant positif");
                somme = float.Parse(Console.ReadLine());
            }
            try
            {
                string updateQuery = "UPDATE compte SET montant = montant + @montantAjoute WHERE idcompte = @idcompte";

                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, maConnexion))
                {
                    updateCommand.Parameters.AddWithValue("@montantAjoute", somme);
                    updateCommand.Parameters.AddWithValue("@idcompte", id);

                    int rowsAffected = updateCommand.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Montant ajouté avec succès. Nouveau solde disponible.");
                        Thread.Sleep(2500);
                    }
                    else
                    {
                        Console.WriteLine("Aucune mise à jour effectuée. Nous rencontrons des soucis techniques :/");
                        Thread.Sleep(2500);
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erreur lors de la mise à jour : " + ex.Message);
                Thread.Sleep(2500);
            }
        }
        static void Rechercherplat(string nomplat)
        {
            string connectionString = "SERVER=localhost;PORT=3306;DATABASE=livinParis9;UID=root;PASSWORD=" + Environment.GetEnvironmentVariable("LIVINPARIS_MDP");

            try
            {
                using (MySqlConnection maConnexion = new MySqlConnection(connectionString))
                {
                    maConnexion.Open(); // Ouvrir la connexion avant exécution de la requête

                    // Requête SQL pour récupérer les informations demandées
                    string query = "SELECT p.prixparpersonne, u.pseudonyme, c.Notecuisinier, p.disponibilité, p.date_péremption " +
                                   "FROM p " +
                                   "INNER JOIN recette ON p.idrecette = recette.idrecette " +
                                   "INNER JOIN cuisinier c ON p.identifiant = c.identifiant " +
                                   "INNER JOIN utilisateur u ON c.ID = u.ID " +
                                   "WHERE recette.nomrecette = @nomRecette AND p.disponibilité != 0";

                    using (MySqlCommand command = new MySqlCommand(query, maConnexion))
                    {
                        command.Parameters.AddWithValue("@nomRecette", nomplat);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal prixParPersonne = reader["prixparpersonne"] != DBNull.Value ? Convert.ToDecimal(reader["prixparpersonne"]) : 0;
                                string pseudonyme = reader["pseudonyme"] != DBNull.Value ? reader["pseudonyme"].ToString() : "Inconnu";
                                int noteCuisinier = reader["Notecuisinier"] != DBNull.Value ? Convert.ToInt32(reader["Notecuisinier"]) : 0;
                                int disponibilite = reader["disponibilité"] != DBNull.Value ? Convert.ToInt32(reader["disponibilité"]) : 0;
                                DateTime datePeremption = reader["date_péremption"] != DBNull.Value ? Convert.ToDateTime(reader["date_péremption"]) : DateTime.MinValue;

                                Console.WriteLine($"Prix par personne : {prixParPersonne}€");
                                Console.WriteLine($"Pseudonyme utilisateur : {pseudonyme}");
                                Console.WriteLine($"Note du cuisinier : {noteCuisinier}");
                                Console.WriteLine($"Disponibilité : {disponibilite}");
                                Console.WriteLine($"Date de péremption : {(datePeremption != DateTime.MinValue ? datePeremption.ToString("yyyy-MM-dd") : "Non spécifiée")}");
                                Thread.Sleep(400000);
                                Console.WriteLine("Vous allez être déconnecté(e) dans quelques secondes");
                                Thread.Sleep(2500);
                            }
                            else
                            {
                                Console.WriteLine("Aucune donnée trouvée pour cette recette.");
                                Thread.Sleep(2500);
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)  // Ajout du catch pour gérer les erreurs correctement
            {
                Console.WriteLine("Erreur du script SQL : " + ex.Message);
                Thread.Sleep(2500);
            }
        }

        static void Notercuisinier(MySqlConnection maConnexion)
        {
            try
            {
                using (MySqlCommand command = maConnexion.CreateCommand())
                {
                    Console.WriteLine("Quel est le pseudonyme du cuisinier que vous voulez noter ?");
                    string pseudonotec = Console.ReadLine();

                    string requete = "SELECT cuisinier.identifiant, cuisinier.Notecuisinier, cuisinier.Nombreavis_cuisinier " +
                                     "FROM utilisateur " +
                                     "INNER JOIN cuisinier ON utilisateur.ID = cuisinier.ID " +
                                     "WHERE utilisateur.pseudonyme = @pseudo;";

                    command.CommandText = requete;
                    command.Parameters.AddWithValue("@pseudo", pseudonotec);

                    using (MySqlDataReader reader1 = command.ExecuteReader())
                    {
                        if (reader1.Read())
                        {
                            string identifiantCuisinier = reader1["identifiant"].ToString();
                            int noteActuelle = reader1["Notecuisinier"] != DBNull.Value ? Convert.ToInt32(reader1["Notecuisinier"]) : 0;
                            int nombreAvis = reader1["Nombreavis_cuisinier"] != DBNull.Value ? Convert.ToInt32(reader1["Nombreavis_cuisinier"]) : 0;

                            Console.WriteLine("Cuisinier trouvé ^^");
                            Console.WriteLine("Quelle note sur 20 voulez-vous lui donner ?");

                            int notecuisinier;
                            while (!int.TryParse(Console.ReadLine(), out notecuisinier) || notecuisinier < 0 || notecuisinier > 20)
                            {
                                Console.WriteLine("Veuillez entrer une note valide entre 0 et 20.");
                            }

                            reader1.Close();  // Important : fermer le reader avant de lancer une nouvelle requête

                            // Mise à jour de la note moyenne du cuisinier
                            int nouvelleNote = (noteActuelle * nombreAvis + notecuisinier) / (nombreAvis + 1);
                            string requeteUpdate = "UPDATE cuisinier SET Nombreavis_cuisinier = @nouveauNombreAvis, Notecuisinier = @nouvelleNote WHERE identifiant = @identifiant";

                            using (MySqlCommand commandnote = maConnexion.CreateCommand())
                            {
                                commandnote.CommandText = requeteUpdate;
                                commandnote.Parameters.AddWithValue("@nouvelleNote", nouvelleNote);
                                commandnote.Parameters.AddWithValue("@nouveauNombreAvis", nombreAvis + 1);
                                commandnote.Parameters.AddWithValue("@identifiant", identifiantCuisinier);

                                try
                                {
                                    int rowsAffected = commandnote.ExecuteNonQuery();
                                    if (rowsAffected > 0)
                                    {
                                        Console.WriteLine("La note du cuisinier a été mise à jour avec succès.");
                                        Thread.Sleep(2500);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Erreur lors de la mise à jour de la note du cuisinier.");
                                        Thread.Sleep(2500);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Erreur lors de la mise à jour : {ex.Message}");
                                    Thread.Sleep(2500);
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Aucun cuisinier trouvé pour ce pseudonyme... peut être vous êtes vous trompé");
                            Thread.Sleep(2500);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erreur SQL : " + ex.Message);
                Thread.Sleep(2500);
            }
        }



















        #endregion
    }

}















