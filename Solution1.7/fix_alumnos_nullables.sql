-- Script para corregir la tabla alumnos y permitir NULL en las FK opcionales
-- Ejecutar en MySQL Workbench o tu cliente MySQL

USE db_orquesta;

-- Permitir NULL en idTelefonos (es opcional, no siempre se tiene teléfono)
ALTER TABLE alumnos 
    MODIFY COLUMN idTelefonos INT NULL,
    MODIFY COLUMN idCorreos   INT NULL,
    MODIFY COLUMN idUbicacion INT NULL,
    MODIFY COLUMN idParentesco INT NULL,
    MODIFY COLUMN idInstrumento INT NULL;

-- Verificar el resultado
DESCRIBE alumnos;
