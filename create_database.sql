-- Script SQL pour créer la base de données BibliothequeDB
-- Exécutez ce script dans MySQL Workbench

-- Créer la base de données si elle n'existe pas
CREATE DATABASE IF NOT EXISTS BibliothequeDB 
CHARACTER SET utf8mb4 
COLLATE utf8mb4_unicode_ci;

-- Utiliser la base de données
USE BibliothequeDB;

-- Afficher un message de confirmation
SELECT 'Base de données BibliothequeDB créée avec succès!' AS Message;
