-- MySQL dump 10.13  Distrib 8.0.40, for Win64 (x86_64)
--
-- Host: localhost    Database: tabprod
-- ------------------------------------------------------
-- Server version	8.0.40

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
-- Table structure for table `tabprod`
--

DROP TABLE IF EXISTS `tabprod`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tabprod` (
  `codprod` int NOT NULL,
  `nomeprod` varchar(50) NOT NULL,
  `descprod` varchar(100) NOT NULL,
  `valor` decimal(5,2) NOT NULL,
  `codfor` int NOT NULL,
  PRIMARY KEY (`codprod`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tabprod`
--

LOCK TABLES `tabprod` WRITE;
/*!40000 ALTER TABLE `tabprod` DISABLE KEYS */;
INSERT INTO `tabprod` VALUES (1,'CANETA AZUL','CANETA BIC AZUL',5.85,2),(2,'CANETA VERMELHA','CANETA BIC VERMELHA',4.50,1),(3,'CANETA VERDE','CANETA BIC VERDE',4.50,1),(4,'CANETA PRETA','CANETA BIC PRETA',4.50,2),(5,'MARCADOR TEXTO','MARCADOR TEXTO AZUL',5.55,2),(6,'MARCADOR TEXO','MARCADOR TEXTO AMARELO',5.55,2),(7,'SULFITE A4','PACOTE C/500 FLS',14.55,2),(8,'SULFITE A3','PACOTE C500',17.67,3),(9,'PINCEL PILOT','PINCEL P QUADRO BRANCO AZUL',5.55,4),(10,'PINCEL PILOT','PINCEL P QUADRO BRANCO PRETO',5.55,4),(11,'PINCEL PILOT','PINCEL P QUADRO BRANCO VERMELHO',5.55,4),(12,'PINCEL PILOT','PINCEL P QUADRO BRANCO VERDE',5.55,4),(13,'RECARGA PINCEL','RECARGA PINCEL AZUL',4.00,4),(14,'RECARGA PINCEL','RECARGA PINCEL PRETO',4.00,4),(15,'RECARGA PINCEL','RECARGA PINCEL VERMELHO',4.00,4),(16,'PAPEL CANSON','PAPEL CANSON A4 AMARELO',8.55,1),(17,'PAPEL CANSON ','PAPEL CANSON A4 BRANCO',8.55,1),(18,'PAPEL CANSON','PAPEL CANSON A3',13.55,2),(60,'PLÁSTICO PARA FICHÁRIO','PACOTE COM 100 UNIDADES',15.65,1),(61,'MARCADOR DE TEXTO','MARCADOR DE TEXTO AMARELO',7.80,3),(62,'RÉGUA DESETEC','RÉGUA DESETEC 30CM',8.50,1),(63,'APAGADOR','APAGADOR PARA QUADRO BRANCO',8.55,2),(100,'TESTE','TESTANDO',73.82,2),(200,'GRAMPEADOR','MINI GRAMPEADOR C/GRAMPO TAM 26',18.00,5);
/*!40000 ALTER TABLE `tabprod` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'tabprod'
--

--
-- Dumping routines for database 'tabprod'
--
/*!50003 DROP PROCEDURE IF EXISTS `new_procedure` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb3_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `new_procedure`(
codi int, 
nomepro varchar(50), 
descpro varchar(100), 
vl decimal(5,2), 
fornec int)
BEGIN
Insert into tabprod values(codi, nomepro, descpro, vl, fornec);
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-08-06 11:39:40
