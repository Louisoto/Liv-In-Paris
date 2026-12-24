using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace livinparisrendu2csharp.Models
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
        public void AjouterNoeud(int id, string libelleLine, string libelleStation, double longitude, double latitude, string communeNom, string communeCodeInsee)
        {
            noeuds.Add(new Noeud(id, libelleLine, libelleStation, longitude, latitude, communeNom, communeCodeInsee));
        }

        public void AjouterLien(Noeud noeud1, Noeud noeud2, int poids)
        {
            noeud1.Voisins.Add(noeud2);
            noeud2.Voisins.Add(noeud1);
            liens.Add(new Lien(noeud1, noeud2, poids, Color.Black)); // Utilisation d'une couleur par défaut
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
                        double longitude = double.Parse(valeurs[3], CultureInfo.InvariantCulture);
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

        public (Dictionary<int, int> distances, Dictionary<int, int> predecessors) BellmanFordComplete(int startId)
        {
            var distances = new Dictionary<int, int>();
            var predecessors = new Dictionary<int, int>();

            foreach (var noeud in noeuds)
            {
                distances[noeud.Id] = int.MaxValue;
                predecessors[noeud.Id] = -1;
            }
            distances[startId] = 0;

            for (int i = 0; i < noeuds.Count - 1; i++)
            {
                bool modifie = false;

                foreach (var lien in liens)
                {
                    int u = lien.Noeud1.Id;
                    int v = lien.Noeud2.Id;
                    int poids = lien.Poids;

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

                if (!modifie) break;
            }

            return (distances, predecessors);
        }

        public List<int> GetCheminBellmanFord(int startId, int endId)
        {
            var (distances, predecessors) = BellmanFordComplete(startId);

            if (distances[endId] == int.MaxValue)
                return new List<int>();

            var chemin = new List<int>();
            int current = endId;

            while (current != startId && current != -1)
            {
                chemin.Add(current);
                current = predecessors[current];
            }

            if (current == -1)
                return new List<int>();

            chemin.Add(startId);
            chemin.Reverse();

            return chemin;
        }

        public List<int> BellmanFordNom(string nomDepart, string nomArrivee)
        {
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

            return meilleurChemin ?? new List<int>();
        }

        public List<int> NomVersIds(string nomStation)
        {
            return noeuds.Where(n => n.LibelleStation == nomStation).Select(n => n.Id).ToList();
        }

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
        #endregion
    }
}
