-- Run this in SQLyog after database-schema.sql.
-- Replace the sample password with a strong password of your choice before running.
-- Do not commit your real password or send it in chat.
CREATE USER IF NOT EXISTS 'smacks_app'@'127.0.0.1'
  IDENTIFIED BY 'REPLACE_WITH_A_STRONG_PASSWORD';
GRANT SELECT, INSERT, UPDATE, DELETE ON new_smacks_bistro.* TO 'smacks_app'@'127.0.0.1';
FLUSH PRIVILEGES;
