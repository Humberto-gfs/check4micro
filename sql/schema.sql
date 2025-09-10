-- sql/schema.sql — executar no MySQL Workbench
CREATE DATABASE IF NOT EXISTS ecommerce CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE ecommerce;

CREATE TABLE IF NOT EXISTS usuarios (
  id VARCHAR(64) PRIMARY KEY,
  nome VARCHAR(200) NOT NULL,
  email VARCHAR(255) NOT NULL UNIQUE,
  ultimo_acesso DATETIME NOT NULL
);

INSERT INTO usuarios (id, nome, email, ultimo_acesso)
VALUES ('u1', 'Felipe Marino', 'felipe@example.com', UTC_TIMESTAMP())
ON DUPLICATE KEY UPDATE nome = VALUES(nome);
