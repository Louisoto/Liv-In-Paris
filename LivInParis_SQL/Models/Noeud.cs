using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace livinparisrendu2csharp.Models
{
    public class Noeud
    {
        #region Attributs et propriétés
        public int Id { get; set; }
        public string LibelleLine { get; set; }
        public string LibelleStation { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public string CommuneNom { get; set; }
        public string CommuneCodeInsee { get; set; }
        public List<Noeud> Voisins { get; set; }
        #endregion 

        #region Constructeurs
        public Noeud(int id, string libelleLine, string libelleStation, double longitude, double latitude, string communeNom, string communeCodeInsee)
        {
            Id = id;
            LibelleLine = libelleLine;
            LibelleStation = libelleStation;
            Longitude = longitude;
            Latitude = latitude;
            CommuneNom = communeNom;
            CommuneCodeInsee = communeCodeInsee;
            Voisins = new List<Noeud>();
        }
        #endregion
    }
}
