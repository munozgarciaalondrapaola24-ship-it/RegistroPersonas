' Esta clase representa la ventana principal del registro de personas.
Public Class FormularioPersonas
    ' El repositorio contiene las consultas SQL de la tabla alumnos.
    Private ReadOnly repositorio As New RepositorioAlumnos()
    ' Esta variable nos dice si la aplicación ya pudo conectarse.
    Private conectado As Boolean

    Public Sub New()
        ' Cargamos la ventana; la conexión se hace con el botón de arriba.
        InitializeComponent()
        ' Agregamos los campos Número de control y Carrera.
        AgregarCamposExtra()
        ' Agregamos el botón para generar el reporte.
        AgregarBotonReporte()
        ' Aplicamos los colores y el estilo visual de la ventana.
        AplicarEstilo()
        ' Al inicio no permitimos el CRUD porque todavía no hay conexión.
        HabilitarBotones(False)
        ' El ID lo genera la base de datos, por eso el usuario no lo escribe.
        cuadroId.Text = "(automático)"
        ' Cargamos los registros automáticamente al abrir el programa.
        ConectarBaseDatos(Me, EventArgs.Empty)
    End Sub

    Private Sub ConectarBaseDatos(sender As Object, e As EventArgs) Handles botonConectar.Click
        Try
            ' Crea la base de datos y la tabla si es la primera vez.
            repositorio.Preparar()
            conectado = True
            HabilitarBotones(True)
            ' Mostramos los registros que ya existen.
            CargarPersonas()
            etiquetaEstado.Text = "Estado: listo. Base de datos: BaseDeDatos\escuela.db"
            etiquetaEstado.ForeColor = System.Drawing.Color.FromArgb(95, 117, 84)
        Catch errorGeneral As Exception
            conectado = False
            HabilitarBotones(False)
            etiquetaEstado.Text = "Estado: ocurrió un error."
            etiquetaEstado.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28)
            MostrarError("No se pudo preparar la base de datos:" & Environment.NewLine & errorGeneral.Message)
        End Try
    End Sub

    Private Sub CrearPersona(sender As Object, e As EventArgs) Handles botonCrear.Click
        ' Primero validamos la conexión y que los campos tengan información.
        If Not PuedeUsarLaBase() OrElse Not DatosCorrectos(0) Then
            Return
        End If

        Try
            ' Trim quita espacios al principio y al final antes de guardar.
            ' Convertimos la edad a número porque la columna Edad es de tipo INT.
            Dim edad As Integer = Convert.ToInt32(cuadroEdad.Text.Trim())
            ' El repositorio recibe todos los datos que se escribieron en el formulario.
            repositorio.Insertar(cuadroNombre.Text.Trim(), cuadroApellido.Text.Trim(), edad, cuadroCorreo.Text.Trim(), cuadroControl.Text.Trim(), cuadroCarrera.Text.Trim(),
                                 cuadroUniversidad.Text.Trim(), SemestreDelCuadro(), PromedioDelCuadro(), ReprobadasDelCuadro(), AprobadasDelCuadro())
            ' Actualizamos la tabla para que se vea el nuevo registro.
            CargarPersonas()
            LimpiarCampos()
        Catch errorBase As Exception
            MostrarError("No se pudo crear la persona:" & Environment.NewLine & errorBase.Message)
        End Try
    End Sub

    Private Sub LeerPersona(sender As Object, e As EventArgs) Handles botonLeer.Click
        If Not PuedeUsarLaBase() Then
            Return
        End If

        ' Tomamos la fila que el usuario seleccionó en el DataGridView.
        Dim fila As DataGridViewRow = FilaSeleccionada()
        If fila Is Nothing Then
            MostrarAviso("Selecciona una persona de la tabla para leer sus datos.")
            Return
        End If

        ' Leer carga la fila seleccionada en los campos del formulario.
        cuadroId.Text = Convert.ToString(fila.Cells("columnaId").Value)
        cuadroNombre.Text = Convert.ToString(fila.Cells("columnaNombre").Value)
        cuadroApellido.Text = Convert.ToString(fila.Cells("columnaApellido").Value)
        ' Los dos campos nuevos también se cargan desde la fila seleccionada.
        cuadroEdad.Text = Convert.ToString(fila.Cells("columnaEdad").Value)
        cuadroCorreo.Text = Convert.ToString(fila.Cells("columnaCorreo").Value)
        cuadroControl.Text = Convert.ToString(fila.Cells("columnaControl").Value)
        cuadroCarrera.Text = Convert.ToString(fila.Cells("columnaCarrera").Value)
        cuadroUniversidad.Text = Convert.ToString(fila.Cells("columnaUniversidad").Value)
        cuadroSemestre.Text = Convert.ToString(fila.Cells("columnaSemestre").Value)
        cuadroPromedio.Text = Convert.ToString(fila.Cells("columnaPromedio").Value)
        cuadroReprobadas.Text = Convert.ToString(fila.Cells("columnaReprobadas").Value)
        cuadroAprobadas.Text = Convert.ToString(fila.Cells("columnaAprobadas").Value)
    End Sub

    Private Sub ActualizarPersona(sender As Object, e As EventArgs) Handles botonActualizar.Click
        ' Para actualizar necesitamos una conexión y datos nuevos válidos.
        If Not PuedeUsarLaBase() OrElse Not DatosCorrectos(IdDelCuadro()) Then
            Return
        End If

        Dim id As Integer
        ' TryParse convierte el texto del ID a número sin cerrar el programa si está mal escrito.
        If Not Integer.TryParse(cuadroId.Text, id) Then
            MostrarAviso("Primero selecciona una persona y presiona Leer.")
            Return
        End If

        Try
            ' El ID permanece igual; se actualizan los datos escritos en los campos.
            ' La edad se convierte otra vez a entero antes de enviarla a la base de datos.
            Dim edad As Integer = Convert.ToInt32(cuadroEdad.Text.Trim())
            repositorio.Actualizar(id, cuadroNombre.Text.Trim(), cuadroApellido.Text.Trim(), edad, cuadroCorreo.Text.Trim(), cuadroControl.Text.Trim(), cuadroCarrera.Text.Trim(),
                                    cuadroUniversidad.Text.Trim(), SemestreDelCuadro(), PromedioDelCuadro(), ReprobadasDelCuadro(), AprobadasDelCuadro())
            CargarPersonas()
            LimpiarCampos()
        Catch errorBase As Exception
            MostrarError("No se pudo actualizar la persona:" & Environment.NewLine & errorBase.Message)
        End Try
    End Sub

    Private Sub EliminarPersona(sender As Object, e As EventArgs) Handles botonEliminar.Click
        If Not PuedeUsarLaBase() Then
            Return
        End If

        ' Para eliminar usamos la fila seleccionada, porque de ahí obtenemos su ID.
        Dim fila As DataGridViewRow = FilaSeleccionada()
        If fila Is Nothing Then
            MostrarAviso("Selecciona una persona de la tabla para eliminarla.")
            Return
        End If

        Dim id As Integer
        If Not Integer.TryParse(Convert.ToString(fila.Cells("columnaId").Value), id) Then
            MostrarAviso("No se pudo leer el ID de la persona.")
            Return
        End If

        Dim nombre As String = Convert.ToString(fila.Cells("columnaNombre").Value)
        Dim apellido As String = Convert.ToString(fila.Cells("columnaApellido").Value)
        ' Pedimos confirmación para no borrar un registro por accidente.
        Dim respuesta As DialogResult = MessageBox.Show(
            Me,
            $"¿Quieres eliminar a {nombre} {apellido}?",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If respuesta <> DialogResult.Yes Then
            Return
        End If

        Try
            repositorio.Eliminar(id)
            CargarPersonas()
            LimpiarCampos()
        Catch errorBase As Exception
            MostrarError("No se pudo eliminar la persona:" & Environment.NewLine & errorBase.Message)
        End Try
    End Sub

    Private Sub CargarPersonas()
        ' Si todavía no hay conexión, no intentamos consultar la base.
        If Not conectado Then
            Return
        End If

        Try
            ' DataSource enlaza la lista que devuelve el repositorio con la tabla visual.
            tablaPersonas.DataSource = repositorio.ObtenerTodos()
            ' Quitamos la selección para que el usuario elija una fila conscientemente.
            tablaPersonas.ClearSelection()
        Catch errorBase As Exception
            MostrarError("No se pudo leer la tabla de alumnos:" & Environment.NewLine & errorBase.Message)
        End Try
    End Sub

    Private Function FilaSeleccionada() As DataGridViewRow
        ' CurrentRow es la fila que está marcada en el control.
        ' La fila nueva vacía no cuenta como una persona registrada.
        If tablaPersonas.CurrentRow Is Nothing OrElse tablaPersonas.CurrentRow.IsNewRow Then
            Return Nothing
        End If

        Return tablaPersonas.CurrentRow
    End Function

    Private Function DatosCorrectos(idExcluir As Integer) As Boolean
        ' No dejamos guardar una persona sin nombre.
        If String.IsNullOrWhiteSpace(cuadroNombre.Text) Then
            MostrarAviso("Escribe el nombre de la persona.")
            cuadroNombre.Focus()
            Return False
        End If

        ' Tampoco dejamos guardar una persona sin apellido.
        If String.IsNullOrWhiteSpace(cuadroApellido.Text) Then
            MostrarAviso("Escribe el apellido de la persona.")
            cuadroApellido.Focus()
            Return False
        End If

        ' La edad se guarda como número entero y debe ser mayor que cero.
        Dim edad As Integer
        If Not Integer.TryParse(cuadroEdad.Text.Trim(), edad) OrElse edad <= 0 Then
            MostrarAviso("Escribe una edad válida.")
            cuadroEdad.Focus()
            Return False
        End If

        ' Para este ejercicio basta con comprobar que el correo no quede vacío.
        If String.IsNullOrWhiteSpace(cuadroCorreo.Text) Then
            MostrarAviso("Escribe el correo de la persona.")
            cuadroCorreo.Focus()
            Return False
        End If

        ' El número de control debe tener solo dígitos y no repetirse.
        Dim control As String = cuadroControl.Text.Trim()
        If control.Length < 6 OrElse control.Length > 12 OrElse Not EsSoloDigitos(control) Then
            MostrarAviso("Escribe un número de control válido (solo números, de 6 a 12 dígitos).")
            cuadroControl.Focus()
            Return False
        End If
        Try
            If repositorio.ExisteNumeroControl(control, idExcluir) Then
                MostrarAviso("Ya existe un alumno con ese número de control.")
                cuadroControl.Focus()
                Return False
            End If
        Catch errorBase As Exception
            MostrarError("No se pudo consultar la base de datos:" & Environment.NewLine & errorBase.Message)
            Return False
        End Try

        ' La carrera es obligatoria.
        If String.IsNullOrWhiteSpace(cuadroCarrera.Text) Then
            MostrarAviso("Escribe la carrera del alumno.")
            cuadroCarrera.Focus()
            Return False
        End If

        ' La universidad es obligatoria.
        If String.IsNullOrWhiteSpace(cuadroUniversidad.Text) Then
            MostrarAviso("Escribe el nombre de la universidad.")
            cuadroUniversidad.Focus()
            Return False
        End If

        ' El semestre va de 1 a 15.
        Dim semestre As Integer
        If Not Integer.TryParse(cuadroSemestre.Text.Trim(), semestre) OrElse semestre < 1 OrElse semestre > 15 Then
            MostrarAviso("Escribe un semestre válido (de 1 a 15).")
            cuadroSemestre.Focus()
            Return False
        End If

        ' El promedio general va de 0 a 100.
        Dim promedio As Double
        If Not TryParsePromedio(cuadroPromedio.Text, promedio) OrElse promedio < 0 OrElse promedio > 100 Then
            MostrarAviso("Escribe un promedio válido (de 0 a 100).")
            cuadroPromedio.Focus()
            Return False
        End If

        ' Las materias reprobadas son un número entero (0 si no tiene).
        Dim reprobadas As Integer
        If Not Integer.TryParse(cuadroReprobadas.Text.Trim(), reprobadas) OrElse reprobadas < 0 OrElse reprobadas > 99 Then
            MostrarAviso("Escribe cuántas materias ha reprobado (0 si ninguna).")
            cuadroReprobadas.Focus()
            Return False
        End If

        ' Las materias aprobadas también son un entero (0 si no tiene).
        Dim aprobadas As Integer
        If Not Integer.TryParse(cuadroAprobadas.Text.Trim(), aprobadas) OrElse aprobadas < 0 OrElse aprobadas > 200 Then
            MostrarAviso("Escribe cuántas materias ha aprobado (0 si ninguna).")
            cuadroAprobadas.Focus()
            Return False
        End If

        Return True
    End Function

    ' Estas funciones leen los valores ya validados de los cuadros.
    Private Function SemestreDelCuadro() As Integer
        Return Convert.ToInt32(cuadroSemestre.Text.Trim())
    End Function

    Private Function PromedioDelCuadro() As Double
        Dim promedio As Double
        TryParsePromedio(cuadroPromedio.Text, promedio)
        Return promedio
    End Function

    Private Function ReprobadasDelCuadro() As Integer
        Return Convert.ToInt32(cuadroReprobadas.Text.Trim())
    End Function

    Private Function AprobadasDelCuadro() As Integer
        Return Convert.ToInt32(cuadroAprobadas.Text.Trim())
    End Function

    Private Function PuedeUsarLaBase() As Boolean
        ' Esta función se usa antes de cada operación para revisar el estado de la conexión.
        If conectado Then
            Return True
        End If

        MostrarAviso("Primero presiona Conectar / crear tablas.")
        Return False
    End Function

    Private Sub HabilitarBotones(habilitar As Boolean)
        ' Los botones dependen de que los registros estén listos.
        botonCrear.Enabled = habilitar
        botonLeer.Enabled = habilitar
        botonActualizar.Enabled = habilitar
        botonEliminar.Enabled = habilitar
        botonReporte.Enabled = habilitar
    End Sub

    Private Sub MostrarAviso(mensaje As String)
        ' Método pequeño para mostrar mensajes de validación al usuario.
        MessageBox.Show(Me, mensaje, "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub MostrarError(mensaje As String)
        ' Método reutilizable para mostrar errores de conexión o de consultas.
        MessageBox.Show(Me, mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub LimpiarCampos()
        ' Después de guardar, editar o eliminar dejamos el formulario listo para otra operación.
        cuadroId.Text = "(automático)"
        cuadroNombre.Clear()
        cuadroApellido.Clear()
        cuadroEdad.Clear()
        cuadroCorreo.Clear()
        cuadroControl.Clear()
        cuadroCarrera.Clear()
        cuadroUniversidad.Clear()
        cuadroSemestre.Clear()
        cuadroPromedio.Clear()
        cuadroReprobadas.Clear()
        cuadroAprobadas.Clear()
        tablaPersonas.ClearSelection()
        cuadroControl.Focus()
    End Sub
End Class
