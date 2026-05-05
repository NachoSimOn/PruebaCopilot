CREATE TABLE Productos (
  ProductoId INTEGER PRIMARY KEY AUTOINCREMENT,
  Nombre TEXT NOT NULL,
  Descripcion TEXT,
  Perecedero INTEGER,
  FechaCaducidad TEXT,
  Cantidad INTEGER DEFAULT 0
);

CREATE TABLE ProductosCodigos (
  CodigoId INTEGER PRIMARY KEY AUTOINCREMENT,
  ProductoId INTEGER,
  CodigoBarras TEXT
);

CREATE TABLE Movimientos (
  MovimientoId INTEGER PRIMARY KEY AUTOINCREMENT,
  ProductoId INTEGER,
  Fecha TEXT,
  Tipo TEXT,
  Cantidad INTEGER,
  CodigoBarras TEXT
);

CREATE TABLE Usuarios (
  UsuarioId INTEGER PRIMARY KEY AUTOINCREMENT,
  Nombre TEXT NOT NULL
);