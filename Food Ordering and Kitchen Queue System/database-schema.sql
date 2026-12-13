-- Smacks Bistro ordering system schema for MySQL / MariaDB.
-- Import this script into the local server using SQLyog.
CREATE DATABASE IF NOT EXISTS new_smacks_bistro
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE new_smacks_bistro;

CREATE TABLE IF NOT EXISTS app_settings (
  setting_key VARCHAR(100) NOT NULL,
  setting_value TEXT NOT NULL,
  PRIMARY KEY (setting_key)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS staff_accounts (
  username VARCHAR(191) NOT NULL,
  full_name VARCHAR(160) NOT NULL,
  role VARCHAR(32) NOT NULL,
  password_salt VARBINARY(64) NOT NULL,
  password_hash VARBINARY(64) NOT NULL,
  password_iterations INT NOT NULL,
  PRIMARY KEY (username)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS menu_items (
  item_id VARCHAR(64) NOT NULL,
  name VARCHAR(191) NOT NULL,
  category VARCHAR(80) NOT NULL,
  price DECIMAL(10,2) NOT NULL DEFAULT 0.00,
  is_available BOOLEAN NOT NULL DEFAULT TRUE,
  thumbnail_file VARCHAR(255) NULL,
  description TEXT NULL,
  PRIMARY KEY (item_id),
  UNIQUE KEY uq_menu_items_name (name)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS orders (
  order_number INT NOT NULL,
  created_at DATETIME NOT NULL,
  order_type VARCHAR(32) NOT NULL,
  destination VARCHAR(191) NOT NULL DEFAULT '',
  customer_name VARCHAR(191) NOT NULL DEFAULT '',
  started_by VARCHAR(160) NOT NULL,
  special_instructions TEXT NULL,
  status VARCHAR(24) NOT NULL,
  discount_rate DECIMAL(6,5) NOT NULL DEFAULT 0.10000,
  payment_channel VARCHAR(32) NULL,
  payment_method VARCHAR(32) NULL,
  paid_by VARCHAR(160) NULL,
  paid_at DATETIME NULL,
  PRIMARY KEY (order_number),
  KEY ix_orders_created_at (created_at),
  KEY ix_orders_status (status),
  KEY ix_orders_paid_at (paid_at)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS order_lines (
  order_number INT NOT NULL,
  line_number INT NOT NULL,
  item_name VARCHAR(191) NOT NULL,
  unit_price DECIMAL(10,2) NOT NULL,
  quantity INT NOT NULL,
  PRIMARY KEY (order_number, line_number),
  CONSTRAINT fk_order_lines_order
    FOREIGN KEY (order_number) REFERENCES orders (order_number)
    ON DELETE CASCADE
) ENGINE=InnoDB;
