-- =============================================================
--  ONE shared database used by BOTH apps:
--    * VBNetStudentApp     (VB.NET Windows Forms)
--    * JavaSwingStudentApp (Java Swing)
--
--  How to run this file (XAMPP):
--    1. Start Apache and MySQL in the XAMPP Control Panel
--    2. Open http://localhost/phpmyadmin > SQL tab > paste this file > Go
--    (or MySQL Workbench: File > Open SQL Script > click the lightning bolt)
-- =============================================================

CREATE DATABASE IF NOT EXISTS vb_tutorial;
USE vb_tutorial;

CREATE TABLE IF NOT EXISTS tbl_sample (
    id         INT AUTO_INCREMENT PRIMARY KEY,  -- auto increment: 1, 2, 3 ...
    fname      VARCHAR(60) NOT NULL,            -- full name
    age        INT,
    gender     VARCHAR(6),                      -- 'Male' or 'Female' (6 characters max)
    birthday   DATE,
    program    VARCHAR(60),                     -- BSIT, BSCS, BSIS
    saved_from VARCHAR(10)                      -- extra: 'VB.NET' or 'Java' (which app saved it)
);

-- Login used by both apps = XAMPP default:  user "root", NO password.

-- Check: see everything saved by both apps
-- SELECT * FROM tbl_sample;
