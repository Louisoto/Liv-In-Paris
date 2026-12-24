using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace livinparisrendu2csharp.Models
{
    public class Lien
    {
        #region Attributs et propriétés
        public Noeud Noeud1 { get; set; }
        public Noeud Noeud2 { get; set; }
        public int Poids { get; set; }
        public Color Couleur { get; set; }
        #endregion

        #region Constructeurs
        public Lien(Noeud noeud1, Noeud noeud2, int poids, Color couleur)
        {
            Noeud1 = noeud1;
            Noeud2 = noeud2;
            Poids = poids;
            Couleur = couleur;
        }
        #endregion
    }
}
