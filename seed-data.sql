-- ============================================================
-- SEED DATA - COLEGIO LA PALMIRA
-- Ejecutar en pgAdmin sobre la base AsistenciaDb
-- Idempotente: se puede ejecutar varias veces sin duplicar
-- ============================================================

-- ============================================================
-- 1. MATERIAS (25)
-- ============================================================
INSERT INTO public."Materias" ("Nombre", "Activo") VALUES
('Lengua y Literatura', true),
('Matemática', true),
('Biología', true),
('Físicoquímica', true),
('Inglés', true),
('Tecnología', true),
('Tecnología Agraria', true),
('Formación Ética y Ciudadanía', true),
('Geografía', true),
('Historia', true),
('Educación Artística', true),
('Taller Artístico', true),
('P.F.T.E.', true),
('Ecología', true),
('Sistemas Agroambientales', true),
('Economía y G.A.', true),
('Química', true),
('Procesos Productivos Agropecuarios', true),
('Física', true),
('Sociología', true),
('Seminario Tecnología de la Energía', true),
('Biotecnología', true),
('Seminario Industria Agraria', true),
('Seminario Probl. Soc.', true)
ON CONFLICT ("Nombre") DO NOTHING;

-- ============================================================
-- 2. USUARIOS + DOCENTES (30 docentes con sus usuarios)
--    Copia el hash del admin para que todos puedan loguearse
-- ============================================================
WITH datos(nombre, apellido, email, rol) AS (
  VALUES
   ('Rector','Colegio','rector@colegio.edu.ar',0),
   ('Secretaria','General','secretaria@colegio.edu.ar',0),
   ('Preceptor','Titular','preceptor@colegio.edu.ar',1),
   ('Jefe','Lengua','jefe.lengua@colegio.edu.ar',0),
   ('Jefe','Matematica','jefe.mate@colegio.edu.ar',0),
   ('Jefe','Ciencias','jefe.ciencias@colegio.edu.ar',0),
   ('Jefe','Tecnologia','jefe.tecno@colegio.edu.ar',0),
   ('Jefe','Humanidades','jefe.humanidades@colegio.edu.ar',0),
   ('Vicedirector','Vicedirector','vicedirector@colegio.edu.ar',0),
   ('Luis','Gonzalez','luis.g@colegio.edu.ar',2),
   ('Betiana','Lopez','betiana.l@colegio.edu.ar',2),
   ('Ratti','Ratti','ratti@colegio.edu.ar',2),
   ('Centurion','Centurion','centurion@colegio.edu.ar',2),
   ('Miriam','Garcia','miriam.g@colegio.edu.ar',2),
   ('Ariel','Rodriguez','ariel.r@colegio.edu.ar',2),
   ('Jonatan','Perez','jonatan.p@colegio.edu.ar',2),
   ('Correa','Alejandra','correa.a@colegio.edu.ar',2),
   ('Zunilda','Sanchez','zunilda.s@colegio.edu.ar',2),
   ('Cosme','Cosme','cosme@colegio.edu.ar',2),
   ('Mabel','Mabel','mabel@colegio.edu.ar',2),
   ('Juan Ramon','Herrera','juanramon.h@colegio.edu.ar',2),
   ('Pedro','Vazquez','pedro.v@colegio.edu.ar',2),
   ('Samuel','Samuel','samuel@colegio.edu.ar',2),
   ('Mariel','Mariel','mariel@colegio.edu.ar',2),
   ('Leidy','Leidy','leidy@colegio.edu.ar',2),
   ('Liset','Liset','liset@colegio.edu.ar',2),
   ('Jesica','Jesica','jesica@colegio.edu.ar',2),
   ('Ojeda','Ojeda','ojeda@colegio.edu.ar',2),
   ('Vivian','Vivian','vivian@colegio.edu.ar',2),
   ('Gayozo','Gayozo','gayozo@colegio.edu.ar',2)
),
nu AS (
  INSERT INTO public."Usuarios" ("Email","PasswordHash","Activo","Rol","Apellido","Nombre")
  SELECT d.email,
         (SELECT "PasswordHash" FROM public."Usuarios" WHERE "Email" = 'admin@asistencia.com'),
         true, d.rol, d.apellido, d.nombre
  FROM datos d
  WHERE NOT EXISTS (SELECT 1 FROM public."Usuarios" u WHERE u."Email" = d.email)
  RETURNING "Id","Email"
)
INSERT INTO public."Docentes" ("Nombre","Apellido","Email","UsuarioId")
SELECT d.nombre, d.apellido, d.email, nu."Id"
FROM datos d
JOIN nu ON nu."Email" = d.email
ON CONFLICT ("Email") DO NOTHING;

-- ============================================================
-- 3. ALUMNOS (98 alumnos, 1° a 6° año)
-- ============================================================
INSERT INTO public."Alumnos" ("Dni","Nombre","Apellido","FechaNacimiento","ModalidadTraslado","Curso","Activo") VALUES
-- 1° AÑO (16)
(45111001,'Mateo','González','2013-03-15',NULL,1,true),
(45111002,'Sofía','Rodríguez','2013-05-22',NULL,1,true),
(45111003,'Benjamín','Martínez','2013-07-10',NULL,1,true),
(45111004,'Valentina','López','2013-02-28',NULL,1,true),
(45111005,'Thiago','García','2013-09-05',NULL,1,true),
(45111006,'Catalina','Fernández','2013-11-18',NULL,1,true),
(45111007,'Santiago','Pérez','2013-04-12',NULL,1,true),
(45111008,'Isabella','Sánchez','2013-06-30',NULL,1,true),
(45111009,'Lucas','Ramírez','2013-08-25',NULL,1,true),
(45111010,'Martina','Torres','2013-01-14',NULL,1,true),
(45111011,'Emilio','Flores','2013-10-08',NULL,1,true),
(45111012,'Renata','Rivera','2013-12-03',NULL,1,true),
(45111013,'Joaquín','Gómez','2013-03-27',NULL,1,true),
(45111014,'Florencia','Díaz','2013-07-19',NULL,1,true),
(45111015,'Nicolás','Cruz','2013-09-11',NULL,1,true),
(45111016,'Antonella','Morales','2013-05-06',NULL,1,true),
-- 2° AÑO (16)
(44111001,'Agustín','Ortiz','2012-04-15',NULL,2,true),
(44111002,'Mía','Romero','2012-06-22',NULL,2,true),
(44111003,'Felipe','Álvarez','2012-08-10',NULL,2,true),
(44111004,'Delfina','Ruiz','2012-02-28',NULL,2,true),
(44111005,'Maximiliano','Mendoza','2012-10-05',NULL,2,true),
(44111006,'Julieta','Silva','2012-12-18',NULL,2,true),
(44111007,'Tomás','Castro','2012-05-12',NULL,2,true),
(44111008,'Camila','Vargas','2012-07-30',NULL,2,true),
(44111009,'Facundo','Herrera','2012-09-25',NULL,2,true),
(44111010,'Victoria','Medina','2012-01-14',NULL,2,true),
(44111011,'Gael','Aguilar','2012-11-08',NULL,2,true),
(44111012,'Emma','Pascual','2012-03-03',NULL,2,true),
(44111013,'Dylan','Santos','2012-06-27',NULL,2,true),
(44111014,'Amanda','Rojas','2012-08-19',NULL,2,true),
(44111015,'Lautaro','Vega','2012-10-11',NULL,2,true),
(44111016,'Candela','Acosta','2012-04-06',NULL,2,true),
-- 3° AÑO (16)
(43111001,'Julián','Navarro','2011-05-15',NULL,3,true),
(43111002,'Luciana','Domínguez','2011-07-22',NULL,3,true),
(43111003,'Bruno','Reyes','2011-09-10',NULL,3,true),
(43111004,'Morena','Guerrero','2011-03-28',NULL,3,true),
(43111005,'Ciro','Castillo','2011-11-05',NULL,3,true),
(43111006,'Ailen','Molina','2011-01-18',NULL,3,true),
(43111007,'Lisandro','Ortega','2011-06-12',NULL,3,true),
(43111008,'Brisa','Delgado','2011-08-30',NULL,3,true),
(43111009,'Bautista','Ramos','2011-10-25',NULL,3,true),
(43111010,'Alma','Vázquez','2011-02-14',NULL,3,true),
(43111011,'Rocco','Serrano','2011-12-08',NULL,3,true),
(43111012,'Jazmín','Blanco','2011-04-03',NULL,3,true),
(43111013,'Dante','Suárez','2011-07-27',NULL,3,true),
(43111014,'Milagros','Contreras','2011-09-19',NULL,3,true),
(43111015,'Cristóbal','Lara','2011-11-11',NULL,3,true),
(43111016,'Trinidad','Cabrera','2011-05-06',NULL,3,true),
-- 4° AÑO (17)
(42111001,'Santino','Mora','2010-06-15',NULL,4,true),
(42111002,'Guadalupe','Fuentes','2010-08-22',NULL,4,true),
(42111003,'Dante','Ibarra','2010-10-10',NULL,4,true),
(42111004,'Rocío','Cortez','2010-04-28',NULL,4,true),
(42111005,'Lorenzo','Molina','2010-12-05',NULL,4,true),
(42111006,'Pilar','Herrera','2010-02-18',NULL,4,true),
(42111007,'Bautista','Vargas','2010-07-12',NULL,4,true),
(42111008,'Salomé','Castro','2010-09-30',NULL,4,true),
(42111009,'Dante','Medina','2010-11-25',NULL,4,true),
(42111010,'Carmen','Aguilar','2010-03-14',NULL,4,true),
(42111011,'Lautaro','Pascual','2010-01-08',NULL,4,true),
(42111012,'Florencia','Santos','2010-05-03',NULL,4,true),
(42111013,'Emilio','Rojas','2010-08-27',NULL,4,true),
(42111014,'Valentina','Vega','2010-10-19',NULL,4,true),
(42111015,'Joaquín','Acosta','2010-12-11',NULL,4,true),
(42111016,'Martina','Navarro','2010-06-06',NULL,4,true),
(42111017,'Thiago','Domínguez','2010-09-14',NULL,4,true),
-- 5° AÑO (17, incluye Juan Perez)
(41111001,'Agustín','Reyes','2009-07-15',NULL,5,true),
(41111002,'Mía','Guerrero','2009-09-22',NULL,5,true),
(41111003,'Felipe','Castillo','2009-11-10',NULL,5,true),
(41111004,'Delfina','Molina','2009-05-28',NULL,5,true),
(41111005,'Maximiliano','Ortega','2009-01-05',NULL,5,true),
(41111006,'Julieta','Delgado','2009-03-18',NULL,5,true),
(41111007,'Tomás','Ramos','2009-08-12',NULL,5,true),
(41111008,'Camila','Vázquez','2009-10-30',NULL,5,true),
(41111009,'Facundo','Serrano','2009-12-25',NULL,5,true),
(41111010,'Victoria','Blanco','2009-04-14',NULL,5,true),
(41111011,'Gael','Suárez','2009-02-08',NULL,5,true),
(41111012,'Emma','Contreras','2009-06-03',NULL,5,true),
(41111013,'Dylan','Lara','2009-09-27',NULL,5,true),
(41111014,'Amanda','Cabrera','2009-11-19',NULL,5,true),
(41111015,'Lautaro','Mora','2009-01-11',NULL,5,true),
(41111016,'Candela','Fuentes','2009-07-06',NULL,5,true),
(40111222,'Juan','Perez','2008-05-15',NULL,5,true),
-- 6° AÑO (16)
(40111001,'Julián','Ibarra','2008-08-15',NULL,6,true),
(40111002,'Luciana','Cortez','2008-10-22',NULL,6,true),
(40111003,'Bruno','Molina','2008-12-10',NULL,6,true),
(40111004,'Morena','Herrera','2008-06-28',NULL,6,true),
(40111005,'Ciro','Vargas','2008-02-05',NULL,6,true),
(40111006,'Ailen','Castro','2008-04-18',NULL,6,true),
(40111007,'Lisandro','Medina','2008-09-12',NULL,6,true),
(40111008,'Brisa','Aguilar','2008-11-30',NULL,6,true),
(40111009,'Bautista','Pascual','2008-01-25',NULL,6,true),
(40111010,'Alma','Santos','2008-05-14',NULL,6,true),
(40111011,'Rocco','Rojas','2008-07-08',NULL,6,true),
(40111012,'Jazmín','Vega','2008-09-03',NULL,6,true),
(40111013,'Dante','Acosta','2008-11-27',NULL,6,true),
(40111014,'Milagros','Navarro','2008-01-19',NULL,6,true),
(40111015,'Cristóbal','Domínguez','2008-03-11',NULL,6,true),
(40111016,'Trinidad','Reyes','2008-07-06',NULL,6,true)
ON CONFLICT ("Dni") DO NOTHING;

-- ============================================================
-- 4. ASIGNACIONES MATERIA-DOCENTE-CURSO (59)
-- ============================================================
INSERT INTO public."AsignacionesMateria" ("Activo","Curso","MateriaId","DocenteId")
SELECT true, c.curso, m."Id", d."Id"
FROM (VALUES
  (1,'Lengua y Literatura','Luis'),(1,'Matemática','Luis'),(1,'Biología','Ratti'),(1,'Inglés','Jonatan'),(1,'Tecnología','Ariel'),(1,'Geografía','Zunilda'),(1,'Historia','Zunilda'),(1,'Educación Artística','Cosme'),(1,'P.F.T.E.','Mabel'),
  (2,'Lengua y Literatura','Betiana'),(2,'Matemática','Centurion'),(2,'Biología','Ratti'),(2,'Inglés','Jonatan'),(2,'Tecnología','Ariel'),(2,'Físicoquímica','Gayozo'),(2,'Geografía','Correa'),(2,'Historia','Correa'),(2,'Formación Ética y Ciudadanía','Correa'),(2,'Educación Artística','Mabel'),
  (3,'Lengua y Literatura','Vivian'),(3,'Matemática','Centurion'),(3,'Biología','Ratti'),(3,'Inglés','Jonatan'),(3,'Tecnología','Ariel'),(3,'Físicoquímica','Miriam'),(3,'Geografía','Zunilda'),(3,'Historia','Correa'),(3,'Formación Ética y Ciudadanía','Correa'),(3,'Educación Artística','Cosme'),
  (4,'Lengua y Literatura','Luis'),(4,'Matemática','Miriam'),(4,'Biología','Ratti'),(4,'Inglés','Jonatan'),(4,'Tecnología Agraria','Ariel'),(4,'Física','Centurion'),(4,'Geografía','Zunilda'),(4,'Formación Ética y Ciudadanía','Liset'),(4,'Taller Artístico','Cosme'),
  (5,'Lengua y Literatura','Betiana'),(5,'Matemática','Miriam'),(5,'Biología','Ratti'),(5,'Inglés','Jonatan'),(5,'Tecnología Agraria','Ariel'),(5,'Economía y G.A.','Juan Ramon'),(5,'Ecología','Ratti'),(5,'Sistemas Agroambientales','Pedro'),(5,'Química','Ratti'),(5,'Historia','Samuel'),(5,'Procesos Productivos Agropecuarios','Mariel'),
  (6,'Lengua y Literatura','Vivian'),(6,'Matemática','Ariel'),(6,'Inglés','Jonatan'),(6,'Tecnología','Ariel'),(6,'Sociología','Mariel'),(6,'Biotecnología','Pedro'),(6,'Seminario Industria Agraria','Pedro'),(6,'Seminario Probl. Soc.','Ojeda'),(6,'Formación Ética y Ciudadanía','Correa'),(6,'Geografía','Correa')
) AS c(curso,materia,docente)
JOIN public."Materias" m ON m."Nombre" = c.materia
JOIN public."Docentes" d ON d."Nombre" = c.docente
ON CONFLICT DO NOTHING;

-- ============================================================
-- 5. ASISTENCIAS DIARIAS (34 registros de hoy)
-- ============================================================
INSERT INTO public."AsistenciasDiarias" ("Tardanza","HoraIngreso","HoraRetiro","MotivoRetiro","AlumnoId","Fecha","Estado","Observacion","CargadoPorUsuarioId","CreadoEn")
SELECT 
  a.tardanza, 
  a.hora_ingreso::time, 
  a.hora_retiro::time, 
  a.motivo, 
  a.alumno_id, 
  CURRENT_DATE, 
  0, 
  a.obs,
  1,
  NOW()
FROM (VALUES
  (true,  '08:45:00', '11:00:00', 'Cita médica',     1,  'Tardanza + retiro'),
  (false, '08:00:00', NULL,       NULL,              2,  'Presente normal'),
  (true,  '08:30:00', NULL,       NULL,              3,  'Solo tardanza'),
  (false, '08:00:00', '10:00:00', 'Turno médico',    4,  'Solo retiro'),
  (false, '08:00:00', NULL,       NULL,              5,  'Presente'),
  (false, '08:00:00', NULL,       NULL,              6,  'Presente'),
  (true,  '08:50:00', '12:00:00', 'Trámite familiar',7,  'Tardanza + retiro'),
  (false, '08:00:00', NULL,       NULL,              8,  'Presente'),
  (false, '08:00:00', NULL,       NULL,              9,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             10,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             11,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             12,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             13,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             14,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             15,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             16,  'Presente'),
  (true,  '08:45:00', '11:00:00', 'Cita médica',    17,  'Tardanza + retiro (Juan Perez)'),
  (false, '08:00:00', NULL,       NULL,             18,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             19,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             20,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             21,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             22,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             23,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             24,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             25,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             26,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             27,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             28,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             29,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             30,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             31,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             32,  'Presente'),
  (false, '08:00:00', NULL,       NULL,             33,  'Presente')
) AS a(tardanza, hora_ingreso, hora_retiro, motivo, alumno_id, obs)
ON CONFLICT ("AlumnoId","Fecha") DO NOTHING;

-- ============================================================
-- FIN - Resumen
-- ============================================================
-- 25 materias
-- 30 usuarios + 30 docentes
-- 98 alumnos
-- 59 asignaciones
-- 34 asistencias de hoy
-- ============================================================