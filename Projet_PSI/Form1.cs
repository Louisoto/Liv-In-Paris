using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Projet_PSI.Models;

namespace Projet_PSI
{
    public partial class Form1 : Form
    {
        private Graphe graphe;
        private Dictionary<int, Point> PosNoeuds;
        private HashSet<int> visitedNodes;
        private bool AffichageNomStation = true;
        private Color originalColor = Color.LightBlue;
        private Color visitedColor = Color.Red;
        private bool estColorie = false;
        private Dictionary<string, Color> colorationStations;

        public Form1()
        {
            InitializeComponent();
            InitGraphe("MetroParis.csv");
            InitPosNoeuds();
            visitedNodes = new HashSet<int>();
        }

        private void InitGraphe(string cheminfichier)
        {
            graphe = new Graphe();
            graphe.LectureCSV(cheminfichier);
            graphe.LienLigne();
            graphe.LienChangements();
        }

        private void InitPosNoeuds()
        {
            if (graphe.Noeuds == null || graphe.Noeuds.Count == 0)
            {
                MessageBox.Show("No nodes loaded - check CSV file");
                return;
            }

            PosNoeuds = new Dictionary<int, Point>();

            PosNoeuds = new Dictionary<int, Point>();
            double minLongitude = graphe.Noeuds.Min(n => n.Longitude);
            double maxLongitude = graphe.Noeuds.Max(n => n.Longitude);
            double minLatitude = graphe.Noeuds.Min(n => n.Latitude);
            double maxLatitude = graphe.Noeuds.Max(n => n.Latitude);

            foreach (var noeud in graphe.Noeuds)
            {
                int x = (int)((noeud.Longitude - minLongitude) / (maxLongitude - minLongitude) * this.ClientSize.Width * 0.85) + 50;
                int y = (int)((maxLatitude - noeud.Latitude) / (maxLatitude - minLatitude) * this.ClientSize.Height * 0.85) + 50;
                PosNoeuds[noeud.Id] = new Point(x, y);
            }
        }

        private void DrawGraph(Graphics g, bool AffichageNom)
        {
            foreach (var lien in graphe.Liens)
            {
                using (Pen pen = new Pen(lien.Couleur, 2))
                {
                    g.DrawLine(pen, PosNoeuds[lien.Noeud1.Id], PosNoeuds[lien.Noeud2.Id]);
                }
            }

            foreach (var noeud in graphe.Noeuds)
            {
                Brush nodeBrush;
                if (estColorie && colorationStations != null && colorationStations.ContainsKey(noeud.LibelleStation))
                {
                    nodeBrush = new SolidBrush(colorationStations[noeud.LibelleStation]);
                }
                else
                {
                    nodeBrush = visitedNodes.Contains(noeud.Id) ? Brushes.Red : Brushes.LightBlue;
                }
                g.FillEllipse(nodeBrush, PosNoeuds[noeud.Id].X - 10, PosNoeuds[noeud.Id].Y - 10, 20, 20);

                if (AffichageNom)
                {
                    g.DrawString(noeud.LibelleStation, this.Font, Brushes.Black, PosNoeuds[noeud.Id]);
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawGraph(e.Graphics, AffichageNomStation);
        }

        private void VisualisationChemin(List<int> chemin)
        {
            var nomsStations = graphe.IdsVersNoms(chemin);

            var idsVisites = new HashSet<int>();
            foreach (var nomStation in nomsStations)
            {
                idsVisites.UnionWith(graphe.NomVersIds(nomStation));
            }

            visitedNodes.Clear();
            visitedNodes.UnionWith(idsVisites);

            this.Invalidate();
        }

        private void Dijkstra_Click(object sender, EventArgs e)
        {
            string nomDepart = txtStartNode.Text;
            string nomArrivee = txtEndNode.Text;
            List<int> plusCourtChemin = graphe.DijkstraNom(nomDepart, nomArrivee);
            if (plusCourtChemin.Count > 0)
            {
                VisualisationChemin(plusCourtChemin);
                MessageBox.Show("Chemin trouvé: " + string.Join(" - ", graphe.IdsVersNomsLigne(plusCourtChemin)));
                MessageBox.Show("Temps d'exécution: " + graphe.TempsExecution + " ms");
            }
            else
            {
                MessageBox.Show("Aucun chemin trouvé entre ces stations");
            }
        }

        private void BellmanFord_Click(object sender, EventArgs e)
        {
            string nomDepart = txtStartNode.Text;
            string nomArrivee = txtEndNode.Text;
            List<int> plusCourtChemin = graphe.BellmanFordNom(nomDepart, nomArrivee);

            if (plusCourtChemin.Count > 0)
            {
                VisualisationChemin(plusCourtChemin);
                MessageBox.Show("Chemin trouvé: " + string.Join(" - ", graphe.IdsVersNomsLigne(plusCourtChemin)));
                MessageBox.Show("Temps d'exécution: " + graphe.TempsExecution + " ms");
            }
            else
            {
                MessageBox.Show("Aucun chemin trouvé entre ces stations");
            }
        }

        private void btnFloydWarshall_Click(object sender, EventArgs e)
        {
            string depart = txtStartNode.Text;
            string arrivee = txtEndNode.Text;

            List<int> plusCourtChemin = graphe.FloydWarshallAvecNoms(depart, arrivee);

            if (plusCourtChemin.Count > 0)
            {
                VisualisationChemin(plusCourtChemin);
                MessageBox.Show("Chemin trouvé " + string.Join(" - ", graphe.IdsVersNomsLigne(plusCourtChemin)));
                MessageBox.Show("Temps d'exécution: " + graphe.TempsExecution + " ms");
            }
            else
            {
                MessageBox.Show("Aucun chemin trouvé entre ces stations");
            }
        }

        private void Information_Click(object sender, EventArgs e)
        {
            string nomStation = txtStartNode.Text;
            var noeuds = graphe.Noeuds.Where(n => n.LibelleStation == nomStation).ToList();
            if (noeuds.Count == 0)
            {
                MessageBox.Show("Station non trouvée.");
            }

            else
            {
                var premierNoeud = noeuds.First();
                string communeInfo = "Commune: " + premierNoeud.CommuneNom + "(" + premierNoeud.CommuneCodeInsee + ")";

                var lignes = noeuds.Select(n => n.LibelleLine).Distinct().ToList();
                string lignesInfo = "Lignes: " + string.Join(", ", lignes);

                MessageBox.Show("Informations pour la station " + nomStation + ":\n" + communeInfo + "\n" + lignesInfo);
            }
        }

        private void BtnAffichageNomStation_Click(object sender, EventArgs e)
        {
            AffichageNomStation = !AffichageNomStation;
            btnAffichageNom.Text = AffichageNomStation ? "Masquer noms des stations" : "Afficher noms des stations";
            this.Invalidate(); // Redessine le graphique
        }

        private void BtnColorierGraphe_Click(object sender, EventArgs e)
        {
            estColorie = !estColorie;
            if (estColorie)
            {
                colorationStations = graphe.ColorierGraphe();
                btnColorierGraphe.Text = "Enlever Colorier Graphe";
            }
            else
            {
                colorationStations = null;
                btnColorierGraphe.Text = "Colorier Graphe";
            }
            this.Invalidate();
        }
    }
}
