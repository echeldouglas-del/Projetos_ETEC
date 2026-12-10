CREATE DATABASE  IF NOT EXISTS `produtos` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `produtos`;
-- MySQL dump 10.13  Distrib 8.0.40, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: produtos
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
-- Temporary view structure for view `lista_fornecedor_1`
--

DROP TABLE IF EXISTS `lista_fornecedor_1`;
/*!50001 DROP VIEW IF EXISTS `lista_fornecedor_1`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `lista_fornecedor_1` AS SELECT 
 1 AS `CODPROD`,
 1 AS `NOMEPROD`,
 1 AS `DESCPROD`,
 1 AS `VALOR`,
 1 AS `CODFOR`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `lista_fornecedor_2`
--

DROP TABLE IF EXISTS `lista_fornecedor_2`;
/*!50001 DROP VIEW IF EXISTS `lista_fornecedor_2`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `lista_fornecedor_2` AS SELECT 
 1 AS `CODPROD`,
 1 AS `NOMEPROD`,
 1 AS `DESCPROD`,
 1 AS `VALOR`,
 1 AS `CODFOR`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `lista_fornecedor_3`
--

DROP TABLE IF EXISTS `lista_fornecedor_3`;
/*!50001 DROP VIEW IF EXISTS `lista_fornecedor_3`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `lista_fornecedor_3` AS SELECT 
 1 AS `CODPROD`,
 1 AS `NOMEPROD`,
 1 AS `DESCPROD`,
 1 AS `VALOR`,
 1 AS `CODFOR`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `lista_fornecedor_4`
--

DROP TABLE IF EXISTS `lista_fornecedor_4`;
/*!50001 DROP VIEW IF EXISTS `lista_fornecedor_4`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `lista_fornecedor_4` AS SELECT 
 1 AS `CODPROD`,
 1 AS `NOMEPROD`,
 1 AS `DESCPROD`,
 1 AS `VALOR`,
 1 AS `CODFOR`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `lista_geral`
--

DROP TABLE IF EXISTS `lista_geral`;
/*!50001 DROP VIEW IF EXISTS `lista_geral`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `lista_geral` AS SELECT 
 1 AS `CODPROD`,
 1 AS `NOMEPROD`,
 1 AS `DESCPROD`,
 1 AS `VALOR`,
 1 AS `CODFOR`*/;
SET character_set_client = @saved_cs_client;

--
-- Table structure for table `tabprod`
--

DROP TABLE IF EXISTS `tabprod`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tabprod` (
  `CODPROD` int NOT NULL,
  `NOMEPROD` varchar(50) NOT NULL,
  `DESCPROD` varchar(100) NOT NULL,
  `VALOR` decimal(5,2) NOT NULL,
  `CODFOR` int NOT NULL,
  PRIMARY KEY (`CODPROD`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tabprod`
--

LOCK TABLES `tabprod` WRITE;
/*!40000 ALTER TABLE `tabprod` DISABLE KEYS */;
INSERT INTO `tabprod` VALUES (61,'MARCADOR DE TEXTO','MARCADOR DE TEXTO AMARELO',7.80,3),(60,'PLÁSTICO PARA FICHÁRIO','PACOTE COM 100 UNIDADES',15.65,1),(16,'PAPEL CANSON','PAPEL CANSON A4 AMARELO',8.55,1),(17,'PAPEL CANSON ','PAPEL CANSON A4 BRANCO',8.55,1),(18,'PAPEL CANSON','PAPEL CANSON A3',13.55,2),(15,'RECARGA PINCEL','RECARGA PINCEL VERMELHO',4.00,4),(14,'RECARGA PINCEL','RECARGA PINCEL PRETO',4.00,4),(13,'RECARGA PINCEL','RECARGA PINCEL AZUL',4.00,4),(12,'PINCEL PILOT','PINCEL P QUADRO BRANCO VERDE',5.55,4),(11,'PINCEL PILOT','PINCEL P QUADRO BRANCO VERMELHO',5.55,4),(10,'PINCEL PILOT','PINCEL P QUADRO BRANCO PRETO',5.55,4),(9,'PINCEL PILOT','PINCEL P QUADRO BRANCO AZUL',5.55,4),(8,'SULFITE A3','PACOTE C500',17.67,3),(7,'SULFITE A4','PACOTE C/500 FLS',14.55,2),(6,'MARCADOR TEXO','MARCADOR TEXTO AMARELO',5.55,2),(5,'MARCADOR TEXTO','MARCADOR TEXTO AZUL',5.55,2),(4,'CANETA PRETA','CANETA BIC PRETA',4.50,2),(3,'CANETA VERDE','CANETA BIC VERDE',4.50,1),(2,'CANETA VERMELHA','CANETA BIC VERMELHA',4.50,1),(1,'CANETA AZUL','CANETA BIC AZUL',5.85,2),(62,'RÉGUA DESETEC','RÉGUA DESETEC 30CM',8.50,1),(63,'APAGADOR','APAGADOR PARA QUADRO BRANCO',8.55,2),(50,'RÉGUA DE GABARITO DE FLUXOGRAMA','PARA MONTAR FLUXOGRAMA EM PROGRAMAÇÃO',65.00,2),(64,'CORRETIVO','CORRETIVO LIQUIDO BIC',10.00,3),(301,'TESTE','TESTE FINAL',120.85,10),(300,'PPPPPPPPPPPPPPPPPPPP','DDDDDDDDDDDDDDDDDDDDDDD',125.52,100);
/*!40000 ALTER TABLE `tabprod` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'produtos'
--

--
-- Dumping routines for database 'produtos'
--
/*!50003 DROP PROCEDURE IF EXISTS `Altera_Produto` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `Altera_Produto`(
cod int, 
prod varchar(50),
descr varchar(100),
valor decimal(5,2),
codf int
)
BEGIN
UPDATE TABPROD SET
nomeprod=prod,
descprod=descr,
valor=valor,
codfor=codf
where codprod=cod;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `Exclui_Produto` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `Exclui_Produto`(cod int)
BEGIN
DELETE FROM TABPROD WHERE codprod=cod;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `Inclui_Produto` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `Inclui_Produto`(
cod int, 
prod varchar(50),
descr varchar(100),
valor decimal(5,2),
codf int
)
BEGIN
INSERT INTO TABPROD(
codprod,
nomeprod,
descprod,
valor,
codfor)values(
cod,
prod,
descr,
valor,
codf);
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `Lista_Geral` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `Lista_Geral`()
BEGIN
SELECT * FROM TABPROD;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `Pesq_Produto` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `Pesq_Produto`(cod int)
BEGIN
SELECT 
       NOMEPROD,
       DESCPROD,
       VALOR,
       CODFOR
FROM TABPROD
WHERE CODPROD= cod;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Final view structure for view `lista_fornecedor_1`
--

/*!50001 DROP VIEW IF EXISTS `lista_fornecedor_1`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `lista_fornecedor_1` AS select `tabprod`.`CODPROD` AS `CODPROD`,`tabprod`.`NOMEPROD` AS `NOMEPROD`,`tabprod`.`DESCPROD` AS `DESCPROD`,`tabprod`.`VALOR` AS `VALOR`,`tabprod`.`CODFOR` AS `CODFOR` from `tabprod` where (`tabprod`.`CODFOR` = 1) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `lista_fornecedor_2`
--

/*!50001 DROP VIEW IF EXISTS `lista_fornecedor_2`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `lista_fornecedor_2` AS select `tabprod`.`CODPROD` AS `CODPROD`,`tabprod`.`NOMEPROD` AS `NOMEPROD`,`tabprod`.`DESCPROD` AS `DESCPROD`,`tabprod`.`VALOR` AS `VALOR`,`tabprod`.`CODFOR` AS `CODFOR` from `tabprod` where (`tabprod`.`CODFOR` = 2) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `lista_fornecedor_3`
--

/*!50001 DROP VIEW IF EXISTS `lista_fornecedor_3`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `lista_fornecedor_3` AS select `tabprod`.`CODPROD` AS `CODPROD`,`tabprod`.`NOMEPROD` AS `NOMEPROD`,`tabprod`.`DESCPROD` AS `DESCPROD`,`tabprod`.`VALOR` AS `VALOR`,`tabprod`.`CODFOR` AS `CODFOR` from `tabprod` where (`tabprod`.`CODFOR` = 3) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `lista_fornecedor_4`
--

/*!50001 DROP VIEW IF EXISTS `lista_fornecedor_4`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `lista_fornecedor_4` AS select `tabprod`.`CODPROD` AS `CODPROD`,`tabprod`.`NOMEPROD` AS `NOMEPROD`,`tabprod`.`DESCPROD` AS `DESCPROD`,`tabprod`.`VALOR` AS `VALOR`,`tabprod`.`CODFOR` AS `CODFOR` from `tabprod` where (`tabprod`.`CODFOR` = 4) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `lista_geral`
--

/*!50001 DROP VIEW IF EXISTS `lista_geral`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `lista_geral` AS select `tabprod`.`CODPROD` AS `CODPROD`,`tabprod`.`NOMEPROD` AS `NOMEPROD`,`tabprod`.`DESCPROD` AS `DESCPROD`,`tabprod`.`VALOR` AS `VALOR`,`tabprod`.`CODFOR` AS `CODFOR` from `tabprod` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-10-22 10:24:01
