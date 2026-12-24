using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Projet_PSI.Models
{
    public class Graphe
    {
        #region Attributs et propriétés
        private List<Noeud> noeuds;
        private List<Lien> liens;
        public long TempsExecution { get; set; }

        #endregion

        #region Constructeurs
        public Graphe()
        {
            noeuds = new List<Noeud>();
            liens = new List<Lien>();
        }
        #endregion

        public List<Noeud> Noeuds => noeuds;
        public List<Lien> Liens => liens;

        #region Méthodes
        /// <summary>
        /// Permet d'ajouter un noeud au graphe
        /// </summary>
        /// <param name="id"></param>
        public void AjouterNoeud(int id, string libelleLine, string libelleStation, double longitude, double latitude, string communeNom, string communeCodeInsee)
        {
            noeuds.Add(new Noeud(id, libelleLine, libelleStation, longitude, latitude, communeNom, communeCodeInsee));
        }
        /// <summary>
        /// Pour ajouter un lien au graphe
        /// </summary>
        /// <param name="noeud1"></param>
        /// <param name="noeud2"></param>
        /// <param name="poids"></param>
        public void AjouterLien(Noeud noeud1, Noeud noeud2, int poids)
        {
            Color couleur = ObtenirCouleurLigne(noeud1.LibelleLine);
            noeud1.Voisins.Add(noeud2);
            noeud2.Voisins.Add(noeud1);
            liens.Add(new Lien(noeud1, noeud2, poids, couleur));
        }

        public Color ObtenirCouleurLigne(string nomLigne)
        {
            switch (nomLigne)
            {
                case "1":
                    return ColorTranslator.FromHtml("#FFCD00"); // Jaune
                case "2":
                    return ColorTranslator.FromHtml("#003CA6"); // Bleu
                case "3":
                    return ColorTranslator.FromHtml("#83B601"); // Vert
                case "3bis":
                    return ColorTranslator.FromHtml("#6EC4E8"); // Cyan
                case "4":
                    return ColorTranslator.FromHtml("#EA7317"); // Rose
                case "5":
                    return ColorTranslator.FromHtml("#FF7E2E"); // Orange
                case "6":
                    return ColorTranslator.FromHtml("#6ECA97"); // Vert clair
                case "7":
                    return ColorTranslator.FromHtml("#F596AA"); // Rose saumon
                case "7bis":
                    return ColorTranslator.FromHtml("#F596AA"); // Rose saumon
                case "8":
                    return ColorTranslator.FromHtml("#E19BDF"); // Violet
                case "9":
                    return ColorTranslator.FromHtml("#B6A758"); // Or
                case "10":
                    return ColorTranslator.FromHtml("#F9E485"); // Jaune clair
                case "11":
                    return ColorTranslator.FromHtml("#6B4226"); // Brun
                case "12":
                    return ColorTranslator.FromHtml("#008851"); // Vert foncé
                case "13":
                    return ColorTranslator.FromHtml("#B6D0E2"); // Bleu clair
                case "14":
                    return ColorTranslator.FromHtml("#602C8C"); // Violet foncé
                default:
                    return Color.Gray; // Gris par défaut
            }
        }


        public void LectureCSV(string cheminFichier)
        {
            try
            {
                using (var reader = new StreamReader(cheminFichier))
                {
                    string ligne;
                    bool SkipPremiereLigne = true;
                    while ((ligne = reader.ReadLine()) != null)
                    {
                        if (SkipPremiereLigne)
                        {
                            SkipPremiereLigne = false;
                            continue;
                        }

                        var valeurs = ligne.Split(';');
                        int id = int.Parse(valeurs[0]);
                        string libelleLine = valeurs[1];
                        string libelleStation = valeurs[2];
                        double longitude = double.Parse(valeurs[3], CultureInfo.InvariantCulture); //Pour convertir les string en double, et le CultureInfo.InvariantCulture c'est pour qu'il considere les . comme des virgules
                        double latitude = double.Parse(valeurs[4], CultureInfo.InvariantCulture);
                        string communeNom = valeurs[5];
                        string communeCodeInsee = valeurs[6];

                        AjouterNoeud(id, libelleLine, libelleStation, longitude, latitude, communeNom, communeCodeInsee);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la lecture du fichier CSV : " + ex.Message);
            }
        }

        public void LienLigne()
        {
            var noeudsParLigne = noeuds.OrderBy(n => n.LibelleLine).ThenBy(n => n.Id).ToList(); 
            for (int i = 0; i < noeudsParLigne.Count - 1; i++)
            {
                Noeud noeudActuel = noeudsParLigne[i];
                Noeud noeudSuivant = noeudsParLigne[i + 1];

                if (noeudActuel.LibelleLine == noeudSuivant.LibelleLine && noeudActuel.Id + 1 == noeudSuivant.Id) //normallement la deuxieme condition est inutile
                {
                    int poids = CalculerPoidsHaversine(noeudActuel, noeudSuivant);
                    AjouterLien(noeudActuel, noeudSuivant, poids);
                }
            }
        }

        public void LienChangements()
        {
            var stationsMemeNom = noeuds.GroupBy(n => n.LibelleStation).Where(g => g.Count() > 1).ToList();
            foreach (var groupe in stationsMemeNom)
            {
                int poids = groupe.Count();
                foreach (var noeud1 in groupe)
                {
                    foreach (var noeud2 in groupe)
                    {
                        if (noeud1.Id != noeud2.Id)
                        {
                            AjouterLien(noeud1, noeud2, poids);
                        }
                    }
                }
            }
        }

        private int CalculerPoidsHaversine(Noeud noeud1, Noeud noeud2)
        {

            var lat1 = Convertion_deg_a_rad(noeud1.Latitude);
            var lon1 = Convertion_deg_a_rad(noeud1.Longitude);
            var lat2 = Convertion_deg_a_rad(noeud2.Latitude);
            var lon2 = Convertion_deg_a_rad(noeud2.Longitude);

            var dLat = lat2 - lat1;
            var dLon = lon2 - lon1;

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                     Math.Cos(lat1) * Math.Cos(lat2) *
                     Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var b = 12756 * Math.Asin(Math.Sqrt(a));

            return (int)Math.Round(b * 10);
        }

        private double Convertion_deg_a_rad(double degrees)
        {
            return degrees * Math.PI / 180;
        }



        #region Methode non utilisé

        /// <summary>
        /// Parcours le graphe en largeur
        /// </summary>
        /// <param name="startId"></param>
        /// <returns></returns>
        public List<int> ParcoursEnLargeur(int startId)
        {
            List<int> ordreVisite = new List<int>();
            Queue<Noeud> file = new Queue<Noeud>();
            HashSet<int> visites = new HashSet<int>();

            Noeud startNoeud = noeuds.Find(n => n.Id == startId);
            if (startNoeud != null)
            {
                file.Enqueue(startNoeud);
                visites.Add(startId);
            }

            while (file.Count > 0)
            {
                Noeud noeud = file.Dequeue();
                ordreVisite.Add(noeud.Id);

                foreach (var voisin in noeud.Voisins)
                {
                    if (!visites.Contains(voisin.Id))
                    {
                        visites.Add(voisin.Id);
                        file.Enqueue(voisin);
                    }
                }
            }

            return ordreVisite;
        }

        /// <summary>
        /// Verifie si le graphe est connexe. On utilise simplement le parcours en largeur,
        /// puis on regarde si on a bien pu visiter tout les sommets
        /// </summary>
        /// <returns></returns>
        public bool EstConnexe()
        {
            if (noeuds.Count == 0) return true;
            return ParcoursEnLargeur(noeuds[0].Id).Count == noeuds.Count;
        }

        /// <summary>
        /// Renvoie l'ordre du graphe
        /// </summary>
        /// <returns></returns>
        public int Ordre()
        {
            return noeuds.Count;
        }

        /// <summary>
        /// Renvoie la taille du graphe
        /// </summary>
        /// <returns></returns>
        public int Taille()
        {
            return liens.Count;
        }
        #endregion


        #region plus court chemins
        public List<int> DijkstraNom(string nomDepart, string nomArrivee)
        {
            var stopwatch = Stopwatch.StartNew();

            var idsDepart = NomVersIds(nomDepart);
            var idsArrivee = NomVersIds(nomArrivee);

            List<int> meilleurChemin = null;
            int meilleureDistance = int.MaxValue;

            foreach (var idDepart in idsDepart)
            {
                foreach (var idArrivee in idsArrivee)
                {
                    var chemin = Dijkstra(idDepart, idArrivee);
                    int distance = chemin.Count > 0 ? chemin.Sum(id => liens.First(l => l.Noeud1.Id == id || l.Noeud2.Id == id).Poids) : int.MaxValue;

                    if (distance < meilleureDistance)
                    {
                        meilleureDistance = distance;
                        meilleurChemin = chemin;
                    }
                }
            }

            stopwatch.Stop();
            TempsExecution = stopwatch.ElapsedMilliseconds;

            return meilleurChemin ?? new List<int>();
        }

        public List<int> Dijkstra(int Iddebut, int Idfin)
        {
            //Initialisation
            var distancesmin = new Dictionary<int, int>();
            var precedent = new Dictionary<int, int>();
            var noeuds_restant = new List<int>();

            foreach (var noeud in noeuds)
            {
                distancesmin[noeud.Id] = int.MaxValue;
                noeuds_restant.Add(noeud.Id);
            }

            distancesmin[Iddebut] = 0;

            while (noeuds_restant.Count > 0)
            {

                int Idactuel = noeuds_restant.OrderBy(n => distancesmin[n]).First();
                noeuds_restant.Remove(Idactuel);

                if (Idactuel == Idfin)
                {
                    break;
                }

                var Noeudactuel = noeuds.Find(n => n.Id == Idactuel);
                foreach (var voisin in Noeudactuel.Voisins)
                {
                    int poids = liens.First(l =>
                        (l.Noeud1.Id == Idactuel && l.Noeud2.Id == voisin.Id) ||
                        (l.Noeud2.Id == Idactuel && l.Noeud1.Id == voisin.Id)).Poids;

                    int distance = distancesmin[Idactuel] + poids;
                    if (distance < distancesmin[voisin.Id])
                    {
                        distancesmin[voisin.Id] = distance;
                        precedent[voisin.Id] = Idactuel;
                    }
                }
            }

            var chemin = new List<int>();
            for (int i = Idfin; i != Iddebut; i = precedent[i])
            {
                chemin.Add(i);
            }

            if (chemin.Count == 0 || !precedent.ContainsKey(Idfin))
            {
                return new List<int>();
            }
            chemin.Add(Iddebut);
            chemin.Reverse();

            return chemin;
        }

        public (Dictionary<int, int> distances, Dictionary<int, int> predecessors) BellmanFordComplete(int startId)
        {
            // Initialisation
            var distances = new Dictionary<int, int>();
            var predecessors = new Dictionary<int, int>();

            foreach (var noeud in noeuds)
            {
                distances[noeud.Id] = int.MaxValue; // ∞
                predecessors[noeud.Id] = -1; // -1 = pas de prédécesseur
            }
            distances[startId] = 0;

            // Relâchement des arcs |V|-1 fois
            for (int i = 0; i < noeuds.Count - 1; i++)
            {
                bool modifie = false;

                foreach (var lien in liens)
                {
                    int u = lien.Noeud1.Id;
                    int v = lien.Noeud2.Id;
                    int poids = lien.Poids;

                    // Vérifier dans les deux sens (graphe non orienté)
                    if (distances[u] != int.MaxValue && distances[u] + poids < distances[v])
                    {
                        distances[v] = distances[u] + poids;
                        predecessors[v] = u;
                        modifie = true;
                    }

                    if (distances[v] != int.MaxValue && distances[v] + poids < distances[u])
                    {
                        distances[u] = distances[v] + poids;
                        predecessors[u] = v;
                        modifie = true;
                    }
                }

                if (!modifie) break; // Optimisation : s'arrête si aucune modification
            }

            return (distances, predecessors);
        }

        public List<int> GetCheminBellmanFord(int startId, int endId)
        {
            var (distances, predecessors) = BellmanFordComplete(startId);

            // Vérifier si un chemin existe
            if (distances[endId] == int.MaxValue)
                return new List<int>();

            // Reconstruire le chemin à partir des prédécesseurs
            var chemin = new List<int>();
            int current = endId;

            while (current != startId && current != -1)
            {
                chemin.Add(current);
                current = predecessors[current];
            }

            if (current == -1) // Cas où aucun chemin n'existe
                return new List<int>();

            chemin.Add(startId);
            chemin.Reverse();

            return chemin;
        }
        public List<int> BellmanFordNom(string nomDepart, string nomArrivee)
        {
            var stopwatch = Stopwatch.StartNew();

            var idsDepart = NomVersIds(nomDepart);
            var idsArrivee = NomVersIds(nomArrivee);

            List<int> meilleurChemin = null;
            int meilleureDistance = int.MaxValue;

            foreach (var idDepart in idsDepart)
            {
                foreach (var idArrivee in idsArrivee)
                {
                    var chemin = GetCheminBellmanFord(idDepart, idArrivee);
                    int distance = chemin.Count > 0 ?
                        liens.Where(l => chemin.Contains(l.Noeud1.Id) && chemin.Contains(l.Noeud2.Id))
                            .Sum(l => l.Poids) : int.MaxValue;

                    if (distance < meilleureDistance)
                    {
                        meilleureDistance = distance;
                        meilleurChemin = chemin;
                    }
                }
            }

            stopwatch.Stop();
            TempsExecution = stopwatch.ElapsedMilliseconds;

            return meilleurChemin ?? new List<int>();
        }


        public (int[,] distances, int[,] predecesseurs) FloydWarshall()
        {
            int n = noeuds.Count;
            int[,] dist = new int[n, n];
            int[,] pred = new int[n, n];

            // Initialisation
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    dist[i, j] = (i == j) ? 0 : int.MaxValue;
                    pred[i, j] = -1;
                }
            }

            // Remplissage des connexions directes
            foreach (var lien in liens)
            {
                int u = noeuds.IndexOf(lien.Noeud1);
                int v = noeuds.IndexOf(lien.Noeud2);
                dist[u, v] = lien.Poids;
                dist[v, u] = lien.Poids; // Métro = non orienté
                pred[u, v] = u;
                pred[v, u] = v;
            }

            // Algorithme principal
            for (int k = 0; k < n; k++)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (dist[i, k] != int.MaxValue &&
                            dist[k, j] != int.MaxValue &&
                            dist[i, k] + dist[k, j] < dist[i, j])
                        {
                            dist[i, j] = dist[i, k] + dist[k, j];
                            pred[i, j] = pred[k, j];
                        }
                    }
                }
            }

            return (dist, pred);
        }
        public List<int> GetCheminFloydWarshall(int startId, int endId, int[,] pred)
        {
            int u = noeuds.FindIndex(n => n.Id == startId);
            int v = noeuds.FindIndex(n => n.Id == endId);

            if (u == -1 || v == -1 || pred[u, v] == -1)
                return new List<int>();

            var chemin = new Stack<int>();
            int current = v;

            while (current != u)
            {
                chemin.Push(noeuds[current].Id);
                current = pred[u, current];
                if (current == -1) return new List<int>(); // Cas d'erreur
            }
            chemin.Push(startId);

            return chemin.ToList();
        }

        public List<int> FloydWarshallAvecNoms(string nomDepart, string nomArrivee)
        {
            var stopwatch = Stopwatch.StartNew();

            var (dist, pred) = FloydWarshall();
            var idsDepart = NomVersIds(nomDepart);
            var idsArrivee = NomVersIds(nomArrivee);

            // Trouver le chemin le plus court parmi toutes les combinaisons
            List<int> meilleurChemin = null;
            int meilleureDistance = int.MaxValue;

            foreach (int idDepart in idsDepart)
            {
                foreach (int idArrivee in idsArrivee)
                {
                    var chemin = GetCheminFloydWarshall(idDepart, idArrivee, pred);
                    if (chemin.Count == 0) continue;

                    // Calculer la distance réelle
                    int distance = 0;
                    for (int i = 0; i < chemin.Count - 1; i++)
                    {
                        var lien = liens.First(l =>
                            (l.Noeud1.Id == chemin[i] && l.Noeud2.Id == chemin[i + 1]) ||
                            (l.Noeud2.Id == chemin[i] && l.Noeud1.Id == chemin[i + 1]));
                        distance += lien.Poids;
                    }

                    if (distance < meilleureDistance)
                    {
                        meilleureDistance = distance;
                        meilleurChemin = chemin;
                    }
                }
            }

            stopwatch.Stop();
            TempsExecution = stopwatch.ElapsedMilliseconds;

            return meilleurChemin ?? new List<int>();
        }
        #endregion


        public List<string> IdsVersNoms(List<int> ids)
        {
            return ids.Select(id => noeuds.Find(n => n.Id == id)?.LibelleStation).ToList();
        }

        public List<string> IdsVersNomsLigne(List<int> ids)
        {
            return ids.Select(id =>
            {
                var noeud = noeuds.Find(n => n.Id == id);
                return noeud != null ? noeud.LibelleStation + " (" + noeud.LibelleLine + ")" : string.Empty;
            }).ToList();
        }

        public List<int> NomVersIds(string nomStation)
        {
            return noeuds.Where(n => n.LibelleStation == nomStation).Select(n => n.Id).ToList();
        }

        #region Coloration de graphe
        public Dictionary<string, Color> ColorierGraphe()
        {
            var coloration = new Dictionary<string, Color>();
            var couleursDisponibles = new List<Color>
            {
                Color.Green,
                Color.Orange,
                Color.Purple,
                Color.Brown,
                Color.Cyan,
                Color.Magenta
            };

            var stations = noeuds.Select(n => n.LibelleStation).Distinct().ToList();
            var grapheStations = ConstruireGrapheStations();

            foreach (var station in stations)
            {
                var couleursVoisins = new HashSet<Color>();
                foreach (var voisin in grapheStations[station])
                {
                    if (coloration.ContainsKey(voisin))
                    {
                        couleursVoisins.Add(coloration[voisin]);
                    }
                }

                var couleurDisponible = couleursDisponibles.FirstOrDefault(c => !couleursVoisins.Contains(c));
                if (couleurDisponible == default(Color))
                {
                    couleurDisponible = Color.Black; // Couleur par défaut si toutes les couleurs sont utilisées, mais normalement dans le cas du graphe sur les metro on est à 4 couleur donc ça va
                }

                coloration[station] = couleurDisponible;
            }

            return coloration;
        }

        private Dictionary<string, List<string>> ConstruireGrapheStations()
        {
            var grapheStations = new Dictionary<string, List<string>>();
            foreach (var noeud in noeuds)
            {
                if (!grapheStations.ContainsKey(noeud.LibelleStation))
                {
                    grapheStations[noeud.LibelleStation] = new List<string>();
                }

                foreach (var voisin in noeud.Voisins)
                {
                    if (!grapheStations[noeud.LibelleStation].Contains(voisin.LibelleStation))
                    {
                        grapheStations[noeud.LibelleStation].Add(voisin.LibelleStation);
                    }
                }
            }

            return grapheStations;
        }
        #endregion

        #endregion
    }
}

