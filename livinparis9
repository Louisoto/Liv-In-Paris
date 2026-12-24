-- MySQL dump 10.13  Distrib 8.0.41, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: livinparis9
-- ------------------------------------------------------
-- Server version	8.0.41

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `asso_18`
--

DROP TABLE IF EXISTS `asso_18`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `asso_18` (
  `identifiant` varchar(50) NOT NULL,
  `idcommande` varchar(50) NOT NULL,
  PRIMARY KEY (`identifiant`,`idcommande`),
  KEY `idcommande` (`idcommande`),
  CONSTRAINT `asso_18_ibfk_1` FOREIGN KEY (`identifiant`) REFERENCES `client` (`identifiant`),
  CONSTRAINT `asso_18_ibfk_2` FOREIGN KEY (`idcommande`) REFERENCES `commande` (`idcommande`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `asso_18`
--

LOCK TABLES `asso_18` WRITE;
/*!40000 ALTER TABLE `asso_18` DISABLE KEYS */;
/*!40000 ALTER TABLE `asso_18` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `client`
--

DROP TABLE IF EXISTS `client`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `client` (
  `identifiant` varchar(50) NOT NULL,
  `ID` int NOT NULL,
  `Noteclient` int DEFAULT NULL,
  `Nombreavis_client` int DEFAULT NULL,
  PRIMARY KEY (`identifiant`),
  UNIQUE KEY `ID` (`ID`),
  CONSTRAINT `client_ibfk_1` FOREIGN KEY (`ID`) REFERENCES `utilisateur` (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `client`
--

LOCK TABLES `client` WRITE;
/*!40000 ALTER TABLE `client` DISABLE KEYS */;
INSERT INTO `client` VALUES ('14',14,13,NULL),('17',17,NULL,NULL),('20',20,NULL,NULL),('23',23,NULL,NULL),('26',26,NULL,NULL),('29',29,NULL,NULL),('32',32,NULL,NULL),('35',35,NULL,NULL),('38',38,NULL,NULL),('41',41,13,1),('44',44,NULL,NULL);
/*!40000 ALTER TABLE `client` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `commande`
--

DROP TABLE IF EXISTS `commande`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `commande` (
  `idcommande` varchar(50) NOT NULL,
  `prix` decimal(15,2) DEFAULT NULL,
  `statut` tinyint(1) NOT NULL,
  `identifiant` varchar(50) NOT NULL,
  PRIMARY KEY (`idcommande`),
  KEY `identifiant` (`identifiant`),
  CONSTRAINT `commande_ibfk_1` FOREIGN KEY (`identifiant`) REFERENCES `cuisinier` (`identifiant`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `commande`
--

LOCK TABLES `commande` WRITE;
/*!40000 ALTER TABLE `commande` DISABLE KEYS */;
INSERT INTO `commande` VALUES ('0044cefc-6dde-4a88-a6e8-305e8a2ce0f7',3.00,1,'1'),('0501df02-6861-4720-95df-9b6ef014f07b',3.00,1,'1'),('1',10.00,0,'1'),('2',5.00,0,'1'),('35235870-8ce8-4e90-8001-4e1092724f16',4.00,1,'14'),('4dbc37d8-0de5-410d-8003-1765ea9816c7',4.00,1,'38'),('64b34bf9-ff54-4e29-a958-4b11fd3be6fb',4.00,1,'38'),('75638ad1-5f72-4c46-bd68-fbff9391434a',6.00,0,'14'),('77618135-3b0b-4228-affa-fd2208f01182',15.00,1,'14'),('7c466975-5d4f-4b38-b11f-5113976e76b6',4.00,1,'1'),('7f9bd74c-c8a6-4338-9082-7929db2af76b',4.00,1,'38'),('9288c9ce-b2be-4f42-b7ff-c42adf4061ac',4.00,1,'1'),('9540c190-aab0-40e4-a540-b99518866fd4',4.00,1,'38'),('b3d220bb-05a0-42ee-811b-fb441ea0131a',3.00,1,'1'),('b60b2e13-f495-44dc-a489-cb58b3755d13',4.00,1,'14'),('d641eb4a-722a-494b-838d-843d8769b4e5',4.00,1,'14'),('d8340cd0-ebf1-44c0-bae4-47ea0d1418b6',4.00,1,'38'),('e0675571-448f-41c3-a4e2-998ddc85d5eb',4.00,1,'1'),('e1be0ee4-133d-4561-898b-b1b453e9c80f',4.00,1,'38'),('e5fbdc79-0362-40d1-bbd0-1a300a60eb39',4.00,1,'14'),('fd2d0978-5835-469d-9352-c8499983d20e',4.00,1,'14');
/*!40000 ALTER TABLE `commande` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `compte`
--

DROP TABLE IF EXISTS `compte`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `compte` (
  `idcompte` varchar(50) NOT NULL,
  `montant` decimal(25,2) DEFAULT NULL,
  `date_création` datetime NOT NULL,
  PRIMARY KEY (`idcompte`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `compte`
--

LOCK TABLES `compte` WRITE;
/*!40000 ALTER TABLE `compte` DISABLE KEYS */;
INSERT INTO `compte` VALUES ('10',1400.25,'2025-03-25 11:20:00'),('11',1600.50,'2025-03-25 11:30:00'),('14',12351.00,'2025-04-01 00:37:48'),('17',241.00,'2025-04-01 00:40:50'),('2',1000.00,'2025-03-25 10:00:00'),('20',124.00,'2025-04-01 11:07:16'),('23',34000.00,'2025-04-01 14:53:43'),('26',41.00,'2025-04-01 15:22:25'),('29',93.00,'2025-04-01 15:29:03'),('3',1500.50,'2025-03-25 10:10:00'),('32',340.00,'2025-04-01 15:38:28'),('35',34000.00,'2025-04-03 19:29:59'),('38',11.00,'2025-04-03 23:04:58'),('4',1200.75,'2025-03-25 10:20:00'),('41',-11.00,'2025-04-03 23:29:31'),('44',345.00,'2025-04-04 14:02:50'),('5',1800.25,'2025-03-25 10:30:00'),('6',1100.50,'2025-03-25 10:40:00'),('7',1250.00,'2025-03-25 10:50:00'),('8',1750.75,'2025-03-25 11:00:00'),('9',1300.00,'2025-03-25 11:10:00');
/*!40000 ALTER TABLE `compte` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `contient`
--

DROP TABLE IF EXISTS `contient`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `contient` (
  `idrecette` varchar(50) NOT NULL,
  `idingrédient` varchar(50) NOT NULL,
  PRIMARY KEY (`idrecette`,`idingrédient`),
  KEY `idingrédient` (`idingrédient`),
  CONSTRAINT `contient_ibfk_1` FOREIGN KEY (`idrecette`) REFERENCES `recette` (`idrecette`),
  CONSTRAINT `contient_ibfk_2` FOREIGN KEY (`idingrédient`) REFERENCES `ingrédient` (`idingrédient`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `contient`
--

LOCK TABLES `contient` WRITE;
/*!40000 ALTER TABLE `contient` DISABLE KEYS */;
/*!40000 ALTER TABLE `contient` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `cuisinier`
--

DROP TABLE IF EXISTS `cuisinier`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cuisinier` (
  `identifiant` varchar(50) NOT NULL,
  `ID` int NOT NULL,
  `Notecuisinier` int DEFAULT NULL,
  `Nombreavis_cuisinier` int DEFAULT NULL,
  PRIMARY KEY (`identifiant`),
  UNIQUE KEY `ID` (`ID`),
  CONSTRAINT `cuisinier_ibfk_1` FOREIGN KEY (`ID`) REFERENCES `utilisateur` (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cuisinier`
--

LOCK TABLES `cuisinier` WRITE;
/*!40000 ALTER TABLE `cuisinier` DISABLE KEYS */;
INSERT INTO `cuisinier` VALUES ('1',8,NULL,NULL),('14',14,12,NULL),('17',17,NULL,NULL),('32',32,12,1),('35',35,NULL,NULL),('38',38,NULL,NULL),('44',44,NULL,NULL);
/*!40000 ALTER TABLE `cuisinier` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ingrédient`
--

DROP TABLE IF EXISTS `ingrédient`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `ingrédient` (
  `idingrédient` varchar(50) NOT NULL,
  `nom_ingédient` varchar(50) NOT NULL,
  PRIMARY KEY (`idingrédient`),
  UNIQUE KEY `nom_ingédient` (`nom_ingédient`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ingrédient`
--

LOCK TABLES `ingrédient` WRITE;
/*!40000 ALTER TABLE `ingrédient` DISABLE KEYS */;
INSERT INTO `ingrédient` VALUES ('7','cornichon'),('4','fraise'),('2','fromage_raclette'),('3','jambon'),('5','kiwi'),('1','pomme_de_terre'),('6','sucre');
/*!40000 ALTER TABLE `ingrédient` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `lignedecommande`
--

DROP TABLE IF EXISTS `lignedecommande`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `lignedecommande` (
  `idlignecommande` varchar(50) NOT NULL,
  `prix` decimal(15,2) DEFAULT NULL,
  `_date` datetime NOT NULL,
  `idcommande` varchar(50) NOT NULL,
  PRIMARY KEY (`idlignecommande`),
  KEY `idcommande` (`idcommande`),
  CONSTRAINT `lignedecommande_ibfk_1` FOREIGN KEY (`idcommande`) REFERENCES `commande` (`idcommande`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `lignedecommande`
--

LOCK TABLES `lignedecommande` WRITE;
/*!40000 ALTER TABLE `lignedecommande` DISABLE KEYS */;
INSERT INTO `lignedecommande` VALUES ('1',10.00,'2025-03-25 00:00:00','1'),('2',5.00,'2025-03-25 00:00:00','2');
/*!40000 ALTER TABLE `lignedecommande` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `noterclient`
--

DROP TABLE IF EXISTS `noterclient`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `noterclient` (
  `identifiant` varchar(50) NOT NULL,
  `identifiant_1` varchar(50) NOT NULL,
  `note` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`identifiant`,`identifiant_1`),
  KEY `identifiant_1` (`identifiant_1`),
  CONSTRAINT `noterclient_ibfk_1` FOREIGN KEY (`identifiant`) REFERENCES `client` (`identifiant`),
  CONSTRAINT `noterclient_ibfk_2` FOREIGN KEY (`identifiant_1`) REFERENCES `cuisinier` (`identifiant`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `noterclient`
--

LOCK TABLES `noterclient` WRITE;
/*!40000 ALTER TABLE `noterclient` DISABLE KEYS */;
/*!40000 ALTER TABLE `noterclient` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `notercuisinier`
--

DROP TABLE IF EXISTS `notercuisinier`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `notercuisinier` (
  `identifiant` varchar(50) NOT NULL,
  `identifiant_1` varchar(50) NOT NULL,
  `note` int DEFAULT NULL,
  PRIMARY KEY (`identifiant`,`identifiant_1`),
  KEY `identifiant_1` (`identifiant_1`),
  CONSTRAINT `notercuisinier_ibfk_1` FOREIGN KEY (`identifiant`) REFERENCES `client` (`identifiant`),
  CONSTRAINT `notercuisinier_ibfk_2` FOREIGN KEY (`identifiant_1`) REFERENCES `cuisinier` (`identifiant`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `notercuisinier`
--

LOCK TABLES `notercuisinier` WRITE;
/*!40000 ALTER TABLE `notercuisinier` DISABLE KEYS */;
/*!40000 ALTER TABLE `notercuisinier` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `p`
--

DROP TABLE IF EXISTS `p`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `p` (
  `idPlat` int NOT NULL,
  `nombredepersonnes` int NOT NULL,
  `disponibilité` int DEFAULT NULL,
  `prixparpersonne` decimal(15,2) NOT NULL,
  `date_preparation` date DEFAULT NULL,
  `date_péremption` date DEFAULT NULL,
  `photo` varchar(50) DEFAULT NULL,
  `idrecette` varchar(50) NOT NULL,
  `identifiant` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`idPlat`),
  KEY `identifiant` (`identifiant`),
  KEY `idrecette` (`idrecette`),
  CONSTRAINT `p_ibfk_1` FOREIGN KEY (`identifiant`) REFERENCES `cuisinier` (`identifiant`),
  CONSTRAINT `p_ibfk_2` FOREIGN KEY (`idrecette`) REFERENCES `recette` (`idrecette`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `p`
--

LOCK TABLES `p` WRITE;
/*!40000 ALTER TABLE `p` DISABLE KEYS */;
INSERT INTO `p` VALUES (4,1,0,14.00,'2025-04-01','2025-04-01','null','3','14'),(7,1,32,12.00,'2025-04-01','2025-04-01','null','3','14'),(10,1,4,10.00,'2025-04-01','2025-04-01','null','4','32'),(13,1,0,190000.00,'2025-08-02','2025-08-02','null','5','38');
/*!40000 ALTER TABLE `p` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `preparation`
--

DROP TABLE IF EXISTS `preparation`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `preparation` (
  `idPlat` int NOT NULL,
  `identifiant` varchar(50) NOT NULL,
  PRIMARY KEY (`idPlat`,`identifiant`),
  KEY `identifiant` (`identifiant`),
  CONSTRAINT `preparation_ibfk_1` FOREIGN KEY (`idPlat`) REFERENCES `p` (`idPlat`),
  CONSTRAINT `preparation_ibfk_2` FOREIGN KEY (`identifiant`) REFERENCES `cuisinier` (`identifiant`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `preparation`
--

LOCK TABLES `preparation` WRITE;
/*!40000 ALTER TABLE `preparation` DISABLE KEYS */;
/*!40000 ALTER TABLE `preparation` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `recette`
--

DROP TABLE IF EXISTS `recette`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `recette` (
  `idrecette` varchar(50) NOT NULL,
  `nomrecette` varchar(50) DEFAULT NULL,
  `nationalité` varchar(50) DEFAULT NULL,
  `régime_alimentaire` varchar(50) DEFAULT NULL,
  `photo` varchar(50) DEFAULT NULL,
  `catégorie` varchar(50) NOT NULL,
  PRIMARY KEY (`idrecette`),
  UNIQUE KEY `photo` (`photo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `recette`
--

LOCK TABLES `recette` WRITE;
/*!40000 ALTER TABLE `recette` DISABLE KEYS */;
INSERT INTO `recette` VALUES ('1','raclette','Française','aucun','raclette.png','plat'),('2','salade_de_fruit','indifférent','végétarien','saladefruit.png','dessert'),('3','bolognaise','italienne','non',NULL,'plat'),('4','sushi','Japonaise','pescetarien',NULL,'plat'),('5','Risotto','Italienne','végétarien',NULL,'plat'),('6','risotto','italienne','végétarien',NULL,'plat');
/*!40000 ALTER TABLE `recette` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `utilisateur`
--

DROP TABLE IF EXISTS `utilisateur`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `utilisateur` (
  `ID` int NOT NULL,
  `Nom` char(50) NOT NULL,
  `prenom` char(50) NOT NULL,
  `compteentreprise` tinyint(1) NOT NULL,
  `rôle` tinyint(1) NOT NULL,
  `Rue` varchar(50) NOT NULL,
  `Numero` int NOT NULL,
  `image` varchar(50) DEFAULT NULL,
  `pseudonyme` varchar(50) DEFAULT NULL,
  `bloqué` tinyint(1) NOT NULL,
  `metro` varchar(50) NOT NULL,
  `adressemail` varchar(50) DEFAULT NULL,
  `téléphone` varchar(50) DEFAULT NULL,
  `nomentreprise` varchar(50) DEFAULT NULL,
  `Motdepasse` varchar(50) NOT NULL,
  `idcompte` varchar(50) NOT NULL,
  PRIMARY KEY (`ID`),
  UNIQUE KEY `idcompte` (`idcompte`),
  UNIQUE KEY `pseudonyme` (`pseudonyme`),
  CONSTRAINT `utilisateur_ibfk_1` FOREIGN KEY (`idcompte`) REFERENCES `compte` (`idcompte`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `utilisateur`
--

LOCK TABLES `utilisateur` WRITE;
/*!40000 ALTER TABLE `utilisateur` DISABLE KEYS */;
INSERT INTO `utilisateur` VALUES (2,'Martin','Jean',0,0,'Avenue des Champs',45,NULL,'Jean@Martin2',0,'Champs-Élysées','user2@example.com','0639980002',NULL,'JeanMartin','2'),(3,'Durand','Sophie',0,0,'Boulevard Saint-Germain',12,NULL,'Sophie@Durand3',0,'Saint-Michel','user3@example.com','0639980003',NULL,'SophieDurand','3'),(4,'Lefevre','Pierre',0,0,'Rue de Rivoli',78,NULL,'Pierre@Lefevre4',0,'Louvre-Rivoli','user4@example.com','0639980004',NULL,'PierreLefevre','4'),(5,'Moreau','Julie',0,0,'Avenue Montaigne',22,NULL,'Julie@Moreau5',0,'Franklin D. Roosevelt','user5@example.com','0639980005',NULL,'JulieMoreau','5'),(6,'Laurent','Luc',0,0,'Rue de la Paix',9,NULL,'Luc@Laurent6',0,'Opéra','user6@example.com','0639980006',NULL,'LucLaurent','6'),(7,'Simon','Claire',0,0,'Boulevard Haussmann',56,NULL,'Claire@Simon7',0,'Saint-Lazare','user7@example.com','0639980007',NULL,'ClaireSimon','7'),(8,'Michel','Antoine',0,0,'Rue de la Pompe',34,NULL,'Antoine@Michel8',0,'La Muette','user8@example.com','0639980008',NULL,'AntoineMichel','8'),(9,'Bernard','Isabelle',0,0,'Avenue Foch',11,NULL,'Isabelle@Bernard9',0,'Porte Dauphine','user9@example.com','0639980009',NULL,'IsabelleBernard','9'),(10,'Roux','Nicolas',0,0,'Boulevard de Sébastopol',67,NULL,'Nicolas@Roux10',0,'Réaumur-Sébastopol','user10@example.com','0639980010',NULL,'NicolasRoux','10'),(11,'Petit','Emma',0,0,'Rue de la Convention',5,NULL,'Emma@Petit11',0,'Convention','user11@example.com','0639980011',NULL,'EmmaPetit','11'),(14,'Garnier','Paul',0,1,'Rivoli',23,NULL,'paulg',0,'Louvre-Rivoli','user14@example.com','0639980014',NULL,'demo','14'),(17,'Fontaine','Alice',0,1,'Rivoli',25,NULL,'alicef',0,'Louvre-Rivoli','user17@example.com','0639980017',NULL,'demo','17'),(20,'Rousseau','Hugo',0,0,'Rivoli',23,NULL,'hugor',0,'Louvre-Rivoli','user20@example.com','0639980020',NULL,'demo','20'),(23,'Blanc','Nina',0,1,'Bobillot',34,NULL,'ninab',0,'Place d\'Italie','user23@example.com','0639980023',NULL,'demo','23'),(26,'Blanc','Nina',0,1,'Bobillot',23,NULL,'ninab2',1,'Place d\'Italie','user26@example.com','0639980026',NULL,'demo','26'),(29,'Faure','Marc',0,1,'Bobillot',25,NULL,'marcf',0,'Place d\'Italie','user29@example.com','0639980029',NULL,'demo','29'),(32,'Testeur','Un',0,1,'Bobillot',49,NULL,'test1',0,'Place d\'Italie','user32@example.com','0639980032',NULL,'demo','32'),(35,'Rousseau','Hugo',0,1,'Rivoli',23,NULL,'hugor2',0,'Louvre-Rivoli','user35@example.com','0639980035',NULL,'demo','35'),(38,'Girard','Tom',0,1,'Rivoli',39,NULL,'tomg',1,'Louvre-Rivoli','user38@example.com','0639980038',NULL,'demo','38'),(41,'Lambert','Eva',0,0,'Bobillot',45,NULL,'eval',1,'Place-d\'Italie','user41@example.com','0639980041',NULL,'demo','41'),(44,'Bonnet','Yann',0,1,'Bonheur',69,NULL,'yannb',0,'Ourcq','user44@example.com','0639980044',NULL,'demo','44');
/*!40000 ALTER TABLE `utilisateur` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-04-04 16:15:26
