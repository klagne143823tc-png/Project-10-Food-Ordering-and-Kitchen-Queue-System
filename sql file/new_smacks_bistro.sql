/*
SQLyog Community v13.3.0 (64 bit)
MySQL - 10.4.32-MariaDB : Database - new_smacks_bistro
*********************************************************************
*/

/*!40101 SET NAMES utf8 */;

/*!40101 SET SQL_MODE=''*/;

/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
CREATE DATABASE /*!32312 IF NOT EXISTS*/`new_smacks_bistro` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci */;

USE `new_smacks_bistro`;

/*Table structure for table `app_settings` */

DROP TABLE IF EXISTS `app_settings`;

CREATE TABLE `app_settings` (
  `setting_key` varchar(100) NOT NULL,
  `setting_value` text NOT NULL,
  PRIMARY KEY (`setting_key`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Data for the table `app_settings` */

insert  into `app_settings`(`setting_key`,`setting_value`) values 
('legacy_xml_import_v1','2026-12-10T06:42:44.7559391Z');

/*Table structure for table `menu_items` */

DROP TABLE IF EXISTS `menu_items`;

CREATE TABLE `menu_items` (
  `item_id` varchar(64) NOT NULL,
  `name` varchar(191) NOT NULL,
  `category` varchar(80) NOT NULL,
  `price` decimal(10,2) NOT NULL DEFAULT 0.00,
  `is_available` tinyint(1) NOT NULL DEFAULT 1,
  `thumbnail_file` varchar(255) DEFAULT NULL,
  `description` text DEFAULT NULL,
  PRIMARY KEY (`item_id`),
  UNIQUE KEY `uq_menu_items_name` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Data for the table `menu_items` */

insert  into `menu_items`(`item_id`,`name`,`category`,`price`,`is_available`,`thumbnail_file`,`description`) values 
('45360d27f57842ec9517857d45dc99f8','Water','Drinks',0.00,1,'','Free Water'),
('55d75f6f67b14a6087d5833fe5b7f207','Tinolang Manok','Soups',235.00,1,'tinolang-manok-recipe-card.jpg','Tinolang Manok is a traditional Filipino comfort soup made with chicken simmered in a clear, savory ginger broth alongside vegetables and leafy greens.'),
('beef-tapa-silog.png','Beef Tapa Silog','Mains',195.00,1,'beef-tapa-silog.png','Beef tapa served with garlic rice and egg.'),
('c62a0c58d06344c298a1e48ff0a2c7e6','Burger','Sides',128.00,1,'burger.png','A burger is a savory sandwich built around a cooked patty'),
('calamansi-juice.png','Calamansi Juice','Drinks',70.00,1,'calamansi-juice.png','Fresh calamansi juice.'),
('chicken-adobo-rice.png','Chicken Adobo Rice','Mains',180.00,1,'chicken-adobo-rice.png','Chicken adobo served with steamed rice.'),
('garlic-rice.png','Rice','Sides',20.00,1,'garlic-rice.png','Steamed rice.'),
('halo-halo.png','Halo-halo','Desserts',50.00,1,'halo-halo.png','Shaved ice dessert with sweet toppings.'),
('leche-flan.png','Leche Flan','Desserts',95.00,1,'leche-flan.png','Caramel custard dessert.'),
('lumpia-shanghai.png','Lumpia Shanghai','Snacks',120.00,1,'lumpia-shanghai.png','Crispy Filipino spring rolls.'),
('pork-sisig.png','Pork Sisig','Mains',100.00,1,'pork-sisig.png','Chopped pork with onions and chili, served on a sizzling plate.'),
('sinigang-na-baboy.png','Sinigang na Baboy','Soups',200.00,1,'sinigang-na-baboy.png','Pork and vegetables in a sour tamarind broth.');

/*Table structure for table `order_lines` */

DROP TABLE IF EXISTS `order_lines`;

CREATE TABLE `order_lines` (
  `order_number` int(11) NOT NULL,
  `line_number` int(11) NOT NULL,
  `item_name` varchar(191) NOT NULL,
  `unit_price` decimal(10,2) NOT NULL,
  `quantity` int(11) NOT NULL,
  PRIMARY KEY (`order_number`,`line_number`),
  CONSTRAINT `fk_new_order_lines_order` FOREIGN KEY (`order_number`) REFERENCES `orders` (`order_number`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Data for the table `order_lines` */

insert  into `order_lines`(`order_number`,`line_number`,`item_name`,`unit_price`,`quantity`) values 
(1001,0,'Pork Sisig',220.00,2),
(1002,0,'Leche Flan',95.00,1),
(1002,1,'Iced Tea',60.00,1),
(1003,0,'Lumpia Shanghai',120.00,1),
(1003,1,'Garlic Rice',45.00,1),
(1004,0,'Sinigang na Baboy',260.00,1),
(1004,1,'Lumpia Shanghai',120.00,1),
(1005,0,'Pork Sisig',220.00,1),
(1005,1,'Lumpia Shanghai',120.00,1),
(1005,2,'Garlic Rice',45.00,2),
(1006,0,'Calamansi Juice (Small)',56.00,1),
(1007,0,'Pork Sisig',220.00,1),
(1007,1,'Rice',20.00,1),
(1007,2,'Calamansi Juice (Small)',56.00,1),
(1008,0,'Chicken Adobo Rice',180.00,1),
(1008,1,'Rice',20.00,2),
(1008,2,'Halo-halo',130.00,1),
(1009,0,'Halo-halo',130.00,1),
(1009,1,'Calamansi Juice (Large)',84.00,1),
(1010,0,'Chicken Adobo Rice',180.00,1),
(1010,1,'Beef Tapa Silog',195.00,1),
(1011,0,'Sinigang na Baboy',260.00,1),
(1011,1,'Lumpia Shanghai',120.00,1),
(1011,2,'Rice',20.00,1),
(1012,0,'Halo-halo',130.00,1),
(1012,1,'Leche Flan',95.00,1),
(1013,0,'Chicken Adobo Rice',180.00,1),
(1013,1,'Rice',20.00,3),
(1013,2,'Calamansi Juice (Medium)',70.00,1),
(1014,0,'Leche Flan',95.00,1),
(1014,1,'Calamansi Juice (Large)',84.00,1),
(1015,0,'Pork Sisig',220.00,1),
(1016,0,'Chicken Adobo Rice',180.00,1),
(1016,1,'Sinigang na Baboy',260.00,1),
(1016,2,'Rice',20.00,1),
(1017,0,'Halo-halo',130.00,4),
(1018,0,'Pork Sisig',220.00,1),
(1018,1,'Rice',20.00,1),
(1019,0,'Pork Sisig',220.00,1),
(1020,0,'Pork Sisig',220.00,1),
(1021,0,'Lumpia Shanghai',120.00,1),
(1022,0,'Pork Sisig',220.00,1),
(1022,1,'Rice',20.00,1),
(1023,0,'Pork Sisig',220.00,1),
(1023,1,'Chicken Adobo Rice',180.00,1),
(1024,0,'Pork Sisig',220.00,1),
(1024,1,'Chicken Adobo Rice',180.00,1),
(1025,0,'Chicken Adobo Rice',180.00,1),
(1025,1,'Beef Tapa Silog',195.00,1),
(1026,0,'Pork Sisig',220.00,1),
(1027,0,'Beef Tapa Silog',195.00,2),
(1027,1,'Burger',128.00,1),
(1027,2,'Calamansi Juice (Medium)',70.00,1),
(1027,3,'Chicken Adobo Rice',180.00,1),
(1027,4,'Halo-halo (Special)',75.00,2),
(1028,0,'Halo-halo (Regular)',50.00,1),
(1029,0,'Beef Tapa Silog',195.00,1),
(1029,1,'Calamansi Juice (Medium)',70.00,1),
(1030,0,'Beef Tapa Silog',195.00,1),
(1031,0,'Beef Tapa Silog',195.00,1);

/*Table structure for table `orders` */

DROP TABLE IF EXISTS `orders`;

CREATE TABLE `orders` (
  `order_number` int(11) NOT NULL,
  `created_at` datetime NOT NULL,
  `order_type` varchar(32) NOT NULL,
  `destination` varchar(191) NOT NULL DEFAULT '',
  `customer_name` varchar(191) NOT NULL DEFAULT '',
  `started_by` varchar(160) NOT NULL,
  `special_instructions` text DEFAULT NULL,
  `status` varchar(24) NOT NULL,
  `discount_rate` decimal(6,5) NOT NULL DEFAULT 0.10000,
  `payment_channel` varchar(32) DEFAULT NULL,
  `payment_method` varchar(32) DEFAULT NULL,
  `paid_by` varchar(160) DEFAULT NULL,
  `paid_at` datetime DEFAULT NULL,
  PRIMARY KEY (`order_number`),
  KEY `ix_orders_created_at` (`created_at`),
  KEY `ix_orders_status` (`status`),
  KEY `ix_orders_paid_at` (`paid_at`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Data for the table `orders` */

insert  into `orders`(`order_number`,`created_at`,`order_type`,`destination`,`customer_name`,`started_by`,`special_instructions`,`status`,`discount_rate`,`payment_channel`,`payment_method`,`paid_by`,`paid_at`) values 
(1001,'2026-11-30 21:28:48','Dine-in','Table 4','','Cashier','','Served',0.00000,'Walk-in','Cash','Cashier','2026-11-30 21:29:25'),
(1002,'2026-11-30 21:30:01','Takeout','Catana','Catana','Cashier','','Served',0.00000,'Online','GCash','Cashier','2026-11-30 21:30:17'),
(1003,'2026-11-30 21:31:00','Pickup','Jeo','Jeo','Cashier','','Served',0.00000,'Walk-in','Cash','Cashier','2026-11-30 21:55:25'),
(1004,'2026-12-01 13:39:46','Takeout','Zamora','Zamora','Cashier','balitiibay','Served',0.00000,'Walk-in','Cash','Cashier','2026-12-01 13:40:27'),
(1005,'2026-12-08 15:41:50','Dine-in','Table 1','','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 15:41:57'),
(1006,'2026-12-08 21:00:44','Pickup','Nickos','Nickos','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:41:11'),
(1007,'2026-12-08 21:17:25','Dine-in','Table 4','','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:18:13'),
(1008,'2026-12-08 21:20:22','Takeout','Kennent','Kennent','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:20:28'),
(1009,'2026-12-08 21:23:12','Dine-in','Table 1','','Collen','','Draft',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:23:16'),
(1010,'2026-12-08 21:23:56','Dine-in','Table 2','','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:24:02'),
(1011,'2026-12-08 21:24:49','Pickup','Ghe','Ghe','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:26:11'),
(1012,'2026-12-08 21:38:47','Dine-in','Table 2','','Collen','','Served',0.00000,'Online','GCash','Collen','2026-12-08 21:39:00'),
(1013,'2026-12-08 21:39:36','Dine-in','Table 3','','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:39:50'),
(1014,'2026-12-08 21:40:12','Dine-in','Table 3','','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:40:21'),
(1015,'2026-12-08 21:40:45','Dine-in','Table 4','','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:40:49'),
(1016,'2026-12-08 21:43:51','Takeout','hanna','hanna','Collen','','Served',0.00000,'Online','Maya','Collen','2026-12-08 21:44:04'),
(1017,'2026-12-08 21:45:54','Takeout','Daniel','Daniel','Collen','','Served',0.00000,'Walk-in','Cash','Collen','2026-12-08 21:46:02'),
(1018,'2026-12-09 12:42:30','Dine-in','Table 2','','Collen','','Cancelled',0.00000,NULL,NULL,NULL,NULL),
(1019,'2026-12-09 12:46:56','Dine-in','Table 2','','Collen','','Cancelled',0.00000,NULL,NULL,NULL,NULL),
(1020,'2026-12-09 12:49:28','Dine-in','Table 2','','Collen','','Cancelled',0.00000,NULL,NULL,NULL,NULL),
(1021,'2026-12-09 12:52:32','Dine-in','Table 2','','Collen','','Cancelled',0.00000,NULL,NULL,NULL,NULL),
(1022,'2026-12-09 14:14:11','Dine-in','Table 2','','Collen','','Cancelled',0.00000,NULL,NULL,NULL,NULL),
(1023,'2026-12-09 14:38:23','Dine-in','Table 2','','Collen','','Cancelled',0.00000,NULL,NULL,NULL,NULL),
(1024,'2026-12-09 14:38:43','Dine-in','Table 2','','Collen','','New',0.00000,'Walk-in','Cash','Collen','2026-12-09 14:38:46'),
(1025,'2026-12-09 15:12:46','Dine-in','Table 3','','Collen','','Cancelled',0.00000,NULL,NULL,NULL,NULL),
(1026,'2026-12-09 15:15:55','Dine-in','Table 3','','Collen','','Cancelled',0.00000,NULL,NULL,NULL,NULL),
(1027,'2026-12-10 15:33:34','Dine-in','Table 3','','Collen','','Served',0.10000,'Walk-in','Cash','Collen','2026-12-10 15:33:50'),
(1028,'2026-12-10 15:36:00','Takeout','Ken','Ken','Collen','','Draft',0.10000,'Walk-in','Cash','Collen','2026-12-10 15:36:34'),
(1029,'2026-12-10 15:37:20','Takeout','Ken','Ken','Collen','','Cancelled',0.10000,NULL,NULL,NULL,NULL),
(1030,'2026-12-10 15:37:33','Dine-in','Table 3','','Collen','','Ready',0.10000,NULL,NULL,NULL,NULL),
(1031,'2026-12-10 15:38:07','Dine-in','Table 4','','Collen','','New',0.10000,'Walk-in','Cash','Collen','2026-12-10 15:38:20');

/*Table structure for table `staff_accounts` */

DROP TABLE IF EXISTS `staff_accounts`;

CREATE TABLE `staff_accounts` (
  `username` varchar(191) NOT NULL,
  `full_name` varchar(160) NOT NULL,
  `role` varchar(32) NOT NULL,
  `password_salt` varbinary(64) NOT NULL,
  `password_hash` varbinary(64) NOT NULL,
  `password_iterations` int(11) NOT NULL,
  PRIMARY KEY (`username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Data for the table `staff_accounts` */

insert  into `staff_accounts`(`username`,`full_name`,`role`,`password_salt`,`password_hash`,`password_iterations`) values 
('Catana','Collen','AdminManager','æ2í\rŒh≠ÿÇ\0í™Wiì‘','íÃ¸%1}íŸ€ .âqS®kΩ5r+Fb7ˆ¨ˆR$É',120000),
('Collen','Catana','Cashier','Ó~¶ÓJg0?ÚwèÄ[≠','$PáÛW£ó†)eßË±°Ü)Ö^:%¯ò¢üô\0≥Ç{ß',120000),
('Kennu','Ken','KitchenStaff','∫ÛÔMpí•kèJ=Üü\n∏l','e¨fDãÉdQ#ö≈;?≤)ywW8xÜm-ø8l–',120000);

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;
