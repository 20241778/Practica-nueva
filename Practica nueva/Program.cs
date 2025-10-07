using System;
using Practica_nueva.clases;

Miembro[] miembros = {
                new Estudiante("Ana"),
                new ExAlumno("Pedro"),
                new Empleado("Luis"),
                new Docente("Carla"),
                new Maestro("José"),
                new Administrador("María")
 };

foreach (var m in miembros) { 
                m.Presentarse();
            }

