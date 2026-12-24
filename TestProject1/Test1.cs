using Microsoft.VisualStudio.TestTools.UnitTesting;
using Projet_PSI.Models;
using System.Collections.Generic;
using System.Linq;

namespace Projet_PSI
{
    [TestClass]
    public class Test1
    {
        private Graphe CreateTestGraph()
        {
            var graphe = new Graphe();

            // Ajout de noeuds simples
            graphe.AjouterNoeud(1, "1", "A", 2.0, 48.0, "Paris", "75000");
            graphe.AjouterNoeud(2, "1", "B", 2.1, 48.1, "Paris", "75000");
            graphe.AjouterNoeud(3, "2", "C", 2.2, 48.2, "Paris", "75000");
            graphe.AjouterNoeud(4, "2", "D", 2.3, 48.3, "Paris", "75000");

            // Correspondance (même nom de station)
            graphe.AjouterNoeud(5, "3", "Correspondance", 2.4, 48.4, "Paris", "75000");
            graphe.AjouterNoeud(6, "4", "Correspondance", 2.4, 48.4, "Paris", "75000");

            // Ajout de liens
            graphe.AjouterLien(graphe.Noeuds[0], graphe.Noeuds[1], 10);
            graphe.AjouterLien(graphe.Noeuds[1], graphe.Noeuds[2], 5);
            graphe.AjouterLien(graphe.Noeuds[2], graphe.Noeuds[3], 8);
            graphe.AjouterLien(graphe.Noeuds[5], graphe.Noeuds[4], 3);

            return graphe;
        }

        [TestMethod]

        public void TestAjoutNoeudEtLien()
        {
            var graphe = new Graphe();
            graphe.AjouterNoeud(1, "1", "Test", 2.0, 48.0, "Paris", "75000");

            Assert.AreEqual(1, graphe.Noeuds.Count);
            Assert.AreEqual("Test", graphe.Noeuds[0].LibelleStation);
        }

        [TestMethod]
        public void TestLectureCSV()
        {
            var graphe = new Graphe();
            graphe.LectureCSV("MetroParis.csv");

            Assert.IsTrue(graphe.Noeuds.Count > 0, "Le CSV devrait contenir des stations");
            Assert.IsTrue(graphe.Noeuds.Any(n => n.LibelleStation == "Charles de Gaulle - Etoile"));
        }

        [TestMethod]
        public void TestDijkstra()
        {
            var graphe = CreateTestGraph();
            var chemin = graphe.Dijkstra(1, 3); // A vers D

            CollectionAssert.AreEqual(new List<int> { 1, 2, 3 }, chemin);
        }

        [TestMethod]
        public void TestBellmanFord()
        {
            var graphe = CreateTestGraph();
            var (distances, _) = graphe.BellmanFordComplete(1);

            Assert.AreEqual(15, distances[3]); // Distance A-D
            Assert.AreEqual(0, distances[1]); // Distance A-A
        }

        [TestMethod]
        public void TestFloydWarshall()
        {
            var graphe = CreateTestGraph();
            var (distances, _) = graphe.FloydWarshall();
            int indexA = graphe.Noeuds.FindIndex(n => n.Id == 1);
            int indexD = graphe.Noeuds.FindIndex(n => n.Id == 3);

            Assert.AreEqual(15, distances[indexA, indexD]);
        }

        [TestMethod]
        public void TestCorrespondances()
        {
            var graphe = CreateTestGraph();
            var ids = graphe.NomVersIds("Correspondance");

            Assert.AreEqual(2, ids.Count);
            CollectionAssert.Contains(ids, 5);
            CollectionAssert.Contains(ids, 6);
        }

        [TestMethod]
        public void TestEstConnexe()
        {
            var graphe = CreateTestGraph();

            // Test avec un graphe non connexe
            graphe.AjouterNoeud(99, "99", "Isolé", 0, 0, "Paris", "75000");
            Assert.IsFalse(graphe.EstConnexe());
        }

    }
}
