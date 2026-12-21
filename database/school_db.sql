-- =============================================================
--  ONE shared database used by BOTH apps:
--    * VBNetStudentApp     (VB.NET Windows Forms)
--    * JavaSwingStudentApp (Java Swing)
--
--  How to run this file:
--    MySQL Workbench : File > Open SQL Script > click the lightning bolt
--    Command line    : mysql -u root -p < school_db.sql
-- =============================================================

-- 1) Create the database (only once)
CREATE DATABASE IF NOT EXISTS school_db;
USE school_db;

-- 2) Create the table that both apps save into
CREATE TABLE IF NOT EXISTS students (
    id          INT AUTO_INCREMENT PRIMARY KEY,   -- number given automatically
    full_name   VARCHAR(100) NOT NULL,
    course      VARCHAR(50)  NOT NULL,
    year_level  INT          NOT NULL,
    email       VARCHAR(100),
    source_app  VARCHAR(20)  NOT NULL,            -- 'VB.NET' or 'Java' (which app saved it)
    date_added  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 3) Create ONE user account that both apps use to log in to MySQL
--    (You may also just use "root" - then change the user/password in both apps.)
CREATE USER IF NOT EXISTS 'student_user'@'localhost' IDENTIFIED BY 'student123';
GRANT ALL PRIVILEGES ON school_db.* TO 'student_user'@'localhost';
FLUSH PRIVILEGES;

-- 4) Check: see everything that was saved by both apps
-- SELECT * FROM students;
