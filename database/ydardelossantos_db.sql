CREATE DATABASE IF NOT EXISTS ydardelossantos_db;
USE ydardelossantos_db;

CREATE TABLE IF NOT EXISTS student_tbl (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    fname      VARCHAR(60) NOT NULL,
    age        INT,
    gender     VARCHAR(6),
    birthday   DATE,
    program    VARCHAR(60),
    saved_from VARCHAR(10)
);
