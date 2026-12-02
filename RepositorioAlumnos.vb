Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Microsoft.Data.Sqlite

' Guarda los alumnos en una base de da9tos SQLite:
' BaseDeDatos\escuela.db (dentro de la carpeta del proyecto).
' SQLite no necesita servidor; el archivo se crea solo.
Public Class RepositorioAlumnos

    Private Class Alumno
        Public Id As Integer
        Public Nombre As String
        Public Apellido As String
        Public Edad As Integer
        Public Correo As String
        Public NumeroControl As String
        Public Carrera As String
        Public Universidad As String
        Public Semestre As Integer
        Public Promedio As Double
        Public Reprobadas As Integer
        Public Aprobadas As Integer
    End Class

    ' Carpeta de la versión anterior (ahí quedó alumnos.txt).
    Private ReadOnly carpetaAnterior As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "RegistroEscolar")
    Private ReadOnly carpeta As String
    Private ReadOnly rutaBase As String
    Private ReadOnly archivoAnterior As String
    Private ReadOnly cadenaConexion As String

    Public Sub New()
        carpeta = BuscarCarpetaDatos()
        rutaBase = Path.Combine(carpeta, "escuela.db")
        archivoAnterior = Path.Combine(carpetaAnterior, "alumnos.txt")
        Dim constructor As New SqliteConnectionStringBuilder()
        constructor.DataSource = rutaBase
        cadenaConexion = constructor.ToString()
    End Sub

    Public ReadOnly Property CarpetaDatos As String
        Get
            Return carpeta
        End Get
    End Property

    ' Usa la carpeta BaseDeDatos del proyecto. Si el programa se ejecuta
    ' fuera del proyecto, la crea junto al ejecutable.
    Private Function BuscarCarpetaDatos() As String
        Dim actual As New DirectoryInfo(AppContext.BaseDirectory)
        While actual IsNot Nothing
            If File.Exists(Path.Combine(actual.FullName, "RegistroPersonas.vbproj")) Then
                Return Path.Combine(actual.FullName, "BaseDeDatos")
            End If
            actual = actual.Parent
        End While
        Return Path.Combine(AppContext.BaseDirectory, "BaseDeDatos")
    End Function

    ' Crea la carpeta, la base de datos y la tabla la primera vez.
    Public Sub Preparar()
        Directory.CreateDirectory(carpeta)
        Using conexion As SqliteConnection = Abrir()
            Using comando As SqliteCommand = conexion.CreateCommand()
                comando.CommandText =
                    "CREATE TABLE IF NOT EXISTS alumnos (" &
                    " id_alumno INTEGER PRIMARY KEY AUTOINCREMENT," &
                    " nombre TEXT NOT NULL," &
                    " apellido TEXT NOT NULL," &
                    " edad INTEGER NOT NULL," &
                    " correo TEXT NOT NULL," &
                    " numero_control TEXT NOT NULL DEFAULT ''," &
                    " carrera TEXT NOT NULL DEFAULT ''," &
                    " universidad TEXT NOT NULL DEFAULT ''," &
                    " semestre INTEGER NOT NULL DEFAULT 0," &
                    " promedio REAL NOT NULL DEFAULT 0," &
                    " reprobadas INTEGER NOT NULL DEFAULT 0," &
                    " aprobadas INTEGER NOT NULL DEFAULT 0);" &
                    "CREATE UNIQUE INDEX IF NOT EXISTS ix_alumnos_control" &
                    " ON alumnos(numero_control) WHERE numero_control <> '';"
                comando.ExecuteNonQuery()
            End Using
            MigrarArchivoAnterior(conexion)
        End Using
    End Sub

    Public Function ObtenerTodos() As DataTable
        Dim tabla As New DataTable()
        tabla.Columns.Add("id_alumno", GetType(Integer))
        tabla.Columns.Add("nombre", GetType(String))
        tabla.Columns.Add("apellido", GetType(String))
        tabla.Columns.Add("edad", GetType(Integer))
        tabla.Columns.Add("correo", GetType(String))
        tabla.Columns.Add("numero_control", GetType(String))
        tabla.Columns.Add("carrera", GetType(String))
        tabla.Columns.Add("universidad", GetType(String))
        tabla.Columns.Add("semestre", GetType(Integer))
        tabla.Columns.Add("promedio", GetType(Double))
        tabla.Columns.Add("reprobadas", GetType(Integer))
        tabla.Columns.Add("aprobadas", GetType(Integer))
        tabla.Columns.Add("situacion", GetType(String))

        Using conexion As SqliteConnection = Abrir()
            Using comando As SqliteCommand = conexion.CreateCommand()
                comando.CommandText =
                    "SELECT id_alumno, nombre, apellido, edad, correo, numero_control, carrera," &
                    " universidad, semestre, promedio, reprobadas, aprobadas," &
                    " CASE WHEN reprobadas = 0 THEN 'Regular' ELSE 'Irregular' END" &
                    " FROM alumnos ORDER BY id_alumno"
                Using lector As SqliteDataReader = comando.ExecuteReader()
                    While lector.Read()
                        tabla.Rows.Add(lector.GetInt32(0), lector.GetString(1), lector.GetString(2), lector.GetInt32(3),
                                       lector.GetString(4), lector.GetString(5), lector.GetString(6), lector.GetString(7),
                                       lector.GetInt32(8), lector.GetDouble(9), lector.GetInt32(10), lector.GetInt32(11),
                                       lector.GetString(12))
                    End While
                End Using
            End Using
        End Using
        Return tabla
    End Function

    Public Sub Insertar(nombre As String, apellido As String, edad As Integer, correo As String, numeroControl As String, carrera As String,
                       universidad As String, semestre As Integer, promedio As Double, reprobadas As Integer, aprobadas As Integer)
        Using conexion As SqliteConnection = Abrir()
            Using comando As SqliteCommand = conexion.CreateCommand()
                comando.CommandText =
                    "INSERT INTO alumnos (nombre, apellido, edad, correo, numero_control, carrera," &
                    " universidad, semestre, promedio, reprobadas, aprobadas)" &
                    " VALUES ($nombre, $apellido, $edad, $correo, $control, $carrera," &
                    " $universidad, $semestre, $promedio, $reprobadas, $aprobadas)"
                AgregarParametros(comando, nombre, apellido, edad, correo, numeroControl, carrera,
                                  universidad, semestre, promedio, reprobadas, aprobadas)
                comando.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub Actualizar(id As Integer, nombre As String, apellido As String, edad As Integer, correo As String, numeroControl As String, carrera As String,
                           universidad As String, semestre As Integer, promedio As Double, reprobadas As Integer, aprobadas As Integer)
        Using conexion As SqliteConnection = Abrir()
            Using comando As SqliteCommand = conexion.CreateCommand()
                comando.CommandText =
                    "UPDATE alumnos SET nombre = $nombre, apellido = $apellido, edad = $edad, correo = $correo," &
                    " numero_control = $control, carrera = $carrera, universidad = $universidad," &
                    " semestre = $semestre, promedio = $promedio, reprobadas = $reprobadas, aprobadas = $aprobadas" &
                    " WHERE id_alumno = $id"
                AgregarParametros(comando, nombre, apellido, edad, correo, numeroControl, carrera,
                                  universidad, semestre, promedio, reprobadas, aprobadas)
                comando.Parameters.AddWithValue("$id", id)
                comando.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Revisa si ya existe otro alumno con ese número de control.
    Public Function ExisteNumeroControl(numeroControl As String, idExcluir As Integer) As Boolean
        Using conexion As SqliteConnection = Abrir()
            Using comando As SqliteCommand = conexion.CreateCommand()
                comando.CommandText =
                    "SELECT COUNT(*) FROM alumnos WHERE numero_control = $control AND id_alumno <> $id"
                comando.Parameters.AddWithValue("$control", numeroControl.Trim())
                comando.Parameters.AddWithValue("$id", idExcluir)
                Return Convert.ToInt32(comando.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Public Sub Eliminar(id As Integer)
        Using conexion As SqliteConnection = Abrir()
            Using comando As SqliteCommand = conexion.CreateCommand()
                comando.CommandText = "DELETE FROM alumnos WHERE id_alumno = $id"
                comando.Parameters.AddWithValue("$id", id)
                comando.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Function Abrir() As SqliteConnection
        Dim conexion As New SqliteConnection(cadenaConexion)
        conexion.Open()
        Return conexion
    End Function

    ' Los parámetros evitan errores con comillas e inyección SQL.
    Private Sub AgregarParametros(comando As SqliteCommand, nombre As String, apellido As String, edad As Integer, correo As String,
                                  numeroControl As String, carrera As String, universidad As String, semestre As Integer,
                                  promedio As Double, reprobadas As Integer, aprobadas As Integer)
        comando.Parameters.AddWithValue("$nombre", nombre)
        comando.Parameters.AddWithValue("$apellido", apellido)
        comando.Parameters.AddWithValue("$edad", edad)
        comando.Parameters.AddWithValue("$correo", correo)
        comando.Parameters.AddWithValue("$control", numeroControl)
        comando.Parameters.AddWithValue("$carrera", carrera)
        comando.Parameters.AddWithValue("$universidad", universidad)
        comando.Parameters.AddWithValue("$semestre", semestre)
        comando.Parameters.AddWithValue("$promedio", promedio)
        comando.Parameters.AddWithValue("$reprobadas", reprobadas)
        comando.Parameters.AddWithValue("$aprobadas", aprobadas)
    End Sub

    ' ---------- Copia (una sola vez) los registros del archivo de texto anterior ----------
    Private Sub MigrarArchivoAnterior(conexion As SqliteConnection)
        Using consulta As SqliteCommand = conexion.CreateCommand()
            consulta.CommandText = "PRAGMA user_version"
            If Convert.ToInt32(consulta.ExecuteScalar()) >= 1 Then Return
        End Using

        Using transaccion As SqliteTransaction = conexion.BeginTransaction()
            Dim usados As New HashSet(Of String)()
            For Each a As Alumno In LeerArchivoAnterior()
                ' Si un número de control viene repetido, se deja vacío para no perder el registro.
                Dim control As String = a.NumeroControl.Trim()
                If control <> "" AndAlso Not usados.Add(control) Then control = ""

                Using comando As SqliteCommand = conexion.CreateCommand()
                    comando.Transaction = transaccion
                    comando.CommandText =
                        "INSERT INTO alumnos (nombre, apellido, edad, correo, numero_control, carrera," &
                        " universidad, semestre, promedio, reprobadas, aprobadas)" &
                        " VALUES ($nombre, $apellido, $edad, $correo, $control, $carrera," &
                        " $universidad, $semestre, $promedio, $reprobadas, $aprobadas)"
                    AgregarParametros(comando, a.Nombre, a.Apellido, a.Edad, a.Correo, control, a.Carrera,
                                      a.Universidad, a.Semestre, a.Promedio, a.Reprobadas, a.Aprobadas)
                    comando.ExecuteNonQuery()
                End Using
            Next

            Using marca As SqliteCommand = conexion.CreateCommand()
                marca.Transaction = transaccion
                marca.CommandText = "PRAGMA user_version = 1"
                marca.ExecuteNonQuery()
            End Using
            transaccion.Commit()
        End Using
    End Sub

    Private Function LeerArchivoAnterior() As List(Of Alumno)
        Dim lista As New List(Of Alumno)()
        If Not File.Exists(archivoAnterior) Then Return lista

        For Each linea As String In File.ReadAllLines(archivoAnterior, Encoding.UTF8)
            If String.IsNullOrWhiteSpace(linea) Then Continue For
            Dim partes() As String = linea.Split(ControlChars.Tab)
            If partes.Length < 5 Then Continue For

            Dim a As New Alumno()
            a.Id = Integer.Parse(partes(0))
            a.Nombre = partes(1)
            a.Apellido = partes(2)
            a.Edad = Integer.Parse(partes(3))
            a.Correo = partes(4)
            a.NumeroControl = If(partes.Length > 5, partes(5), "")
            a.Carrera = If(partes.Length > 6, partes(6), "")
            ' Los registros viejos no tienen estos datos; se leen con valores por defecto.
            a.Universidad = If(partes.Length > 7, partes(7), "")
            Dim semestre As Integer
            If partes.Length > 8 Then Integer.TryParse(partes(8), semestre)
            a.Semestre = semestre
            Dim promedio As Double
            If partes.Length > 9 Then Double.TryParse(partes(9), NumberStyles.Float, CultureInfo.InvariantCulture, promedio)
            a.Promedio = promedio
            Dim reprobadas As Integer
            If partes.Length > 10 Then Integer.TryParse(partes(10), reprobadas)
            a.Reprobadas = reprobadas
            Dim aprobadas As Integer
            If partes.Length > 11 Then Integer.TryParse(partes(11), aprobadas)
            a.Aprobadas = aprobadas
            lista.Add(a)
        Next
        Return lista
    End Function

End Class
