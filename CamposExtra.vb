Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

' Este archivo agrega los campos Número de control, Carrera, Universidad, Semestre,
' Promedio y Materias reprobadas,
' acomoda todos los campos del formulario y agrega las columnas a la tabla.
Partial Class FormularioPersonas

    Private etiquetaControl As Label
    Private cuadroControl As TextBox
    Private etiquetaCarrera As Label
    Private cuadroCarrera As TextBox
    Private columnaControl As DataGridViewTextBoxColumn
    Private columnaCarrera As DataGridViewTextBoxColumn
    Private etiquetaUniversidad As Label
    Private cuadroUniversidad As TextBox
    Private etiquetaSemestre As Label
    Private cuadroSemestre As TextBox
    Private etiquetaPromedio As Label
    Private cuadroPromedio As TextBox
    Private etiquetaReprobadas As Label
    Private cuadroReprobadas As TextBox
    Private columnaUniversidad As DataGridViewTextBoxColumn
    Private columnaSemestre As DataGridViewTextBoxColumn
    Private columnaPromedio As DataGridViewTextBoxColumn
    Private columnaReprobadas As DataGridViewTextBoxColumn
    Private etiquetaAprobadas As Label
    Private cuadroAprobadas As TextBox
    Private columnaAprobadas As DataGridViewTextBoxColumn
    Private columnaSituacion As DataGridViewTextBoxColumn

    Private Sub AgregarCamposExtra()
        ClientSize = New Size(800, 730)

        etiquetaControl = New Label()
        etiquetaControl.AutoSize = True
        etiquetaControl.Text = "Núm. control:"

        cuadroControl = New TextBox()
        cuadroControl.MaxLength = 12

        etiquetaCarrera = New Label()
        etiquetaCarrera.AutoSize = True
        etiquetaCarrera.Text = "Carrera:"

        cuadroCarrera = New TextBox()
        cuadroCarrera.MaxLength = 100

        etiquetaUniversidad = New Label()
        etiquetaUniversidad.AutoSize = True
        etiquetaUniversidad.Text = "Universidad:"
        cuadroUniversidad = New TextBox()
        cuadroUniversidad.MaxLength = 120
        etiquetaSemestre = New Label()
        etiquetaSemestre.AutoSize = True
        etiquetaSemestre.Text = "Semestre:"
        cuadroSemestre = New TextBox()
        cuadroSemestre.MaxLength = 2
        etiquetaPromedio = New Label()
        etiquetaPromedio.AutoSize = True
        etiquetaPromedio.Text = "Promedio:"
        cuadroPromedio = New TextBox()
        cuadroPromedio.MaxLength = 6
        etiquetaReprobadas = New Label()
        etiquetaReprobadas.AutoSize = True
        etiquetaReprobadas.Text = "Reprobadas:"
        cuadroReprobadas = New TextBox()
        cuadroReprobadas.MaxLength = 2

        etiquetaAprobadas = New Label()
        etiquetaAprobadas.AutoSize = True
        etiquetaAprobadas.Text = "Aprobadas:"
        cuadroAprobadas = New TextBox()
        cuadroAprobadas.MaxLength = 3

        Controls.Add(etiquetaAprobadas)
        Controls.Add(cuadroAprobadas)
        Controls.Add(etiquetaUniversidad)
        Controls.Add(cuadroUniversidad)
        Controls.Add(etiquetaSemestre)
        Controls.Add(cuadroSemestre)
        Controls.Add(etiquetaPromedio)
        Controls.Add(cuadroPromedio)
        Controls.Add(etiquetaReprobadas)
        Controls.Add(cuadroReprobadas)
        Controls.Add(etiquetaControl)
        Controls.Add(cuadroControl)
        Controls.Add(etiquetaCarrera)
        Controls.Add(cuadroCarrera)

        ' Encabezado
        botonConectar.Location = New Point(575, 25)
        etiquetaEstado.Location = New Point(33, 98)
        etiquetaEstado.Size = New Size(734, 32)

        ' Fila 1: ID, Número de control y Edad
        etiquetaId.Location = New Point(45, 161)
        cuadroId.Location = New Point(150, 157)
        cuadroId.Size = New Size(80, 23)
        etiquetaControl.Location = New Point(255, 161)
        cuadroControl.Location = New Point(345, 157)
        cuadroControl.Size = New Size(160, 23)
        etiquetaEdad.Location = New Point(535, 161)
        cuadroEdad.Location = New Point(585, 157)
        cuadroEdad.Size = New Size(70, 23)

        ' Fila 2: Nombre y Apellido
        etiquetaNombre.Location = New Point(45, 201)
        cuadroNombre.Location = New Point(150, 197)
        cuadroNombre.Size = New Size(270, 23)
        etiquetaApellido.Location = New Point(440, 201)
        cuadroApellido.Location = New Point(515, 197)
        cuadroApellido.Size = New Size(235, 23)

        ' Fila 3: Carrera y Correo
        etiquetaCarrera.Location = New Point(45, 241)
        cuadroCarrera.Location = New Point(150, 237)
        cuadroCarrera.Size = New Size(270, 23)
        etiquetaCorreo.Location = New Point(440, 241)
        cuadroCorreo.Location = New Point(515, 237)
        cuadroCorreo.Size = New Size(235, 23)

        ' Fila 4: Universidad y Semestre
        etiquetaUniversidad.Location = New Point(45, 281)
        cuadroUniversidad.Location = New Point(150, 277)
        cuadroUniversidad.Size = New Size(270, 23)
        etiquetaSemestre.Location = New Point(440, 281)
        cuadroSemestre.Location = New Point(515, 277)
        cuadroSemestre.Size = New Size(70, 23)

        ' Fila 5: Promedio, Materias reprobadas y aprobadas
        etiquetaPromedio.Location = New Point(45, 321)
        cuadroPromedio.Location = New Point(150, 317)
        cuadroPromedio.Size = New Size(80, 23)
        etiquetaReprobadas.Location = New Point(255, 321)
        cuadroReprobadas.Location = New Point(345, 317)
        cuadroReprobadas.Size = New Size(70, 23)
        etiquetaAprobadas.Location = New Point(440, 321)
        cuadroAprobadas.Location = New Point(515, 317)
        cuadroAprobadas.Size = New Size(70, 23)

        ' Botones
        botonCrear.Location = New Point(45, 375)
        botonLeer.Location = New Point(165, 375)
        botonActualizar.Location = New Point(285, 375)
        botonEliminar.Location = New Point(405, 375)

        ' Tabla
        etiquetaLista.Location = New Point(45, 440)
        tablaPersonas.Location = New Point(45, 470)
        tablaPersonas.Size = New Size(710, 235)

        columnaId.Width = 40
        columnaNombre.Width = 100
        columnaApellido.Width = 100
        columnaEdad.Width = 45
        columnaCorreo.Width = 175

        columnaControl = New DataGridViewTextBoxColumn()
        columnaControl.DataPropertyName = "numero_control"
        columnaControl.HeaderText = "Núm. control"
        columnaControl.Name = "columnaControl"
        columnaControl.ReadOnly = True
        columnaControl.Width = 100

        columnaCarrera = New DataGridViewTextBoxColumn()
        columnaCarrera.DataPropertyName = "carrera"
        columnaCarrera.HeaderText = "Carrera"
        columnaCarrera.Name = "columnaCarrera"
        columnaCarrera.ReadOnly = True
        columnaCarrera.Width = 130

        columnaUniversidad = CrearColumna("universidad", "Universidad", "columnaUniversidad", 170)
        columnaSemestre = CrearColumna("semestre", "Semestre", "columnaSemestre", 70)
        columnaPromedio = CrearColumna("promedio", "Promedio", "columnaPromedio", 75)
        columnaReprobadas = CrearColumna("reprobadas", "Reprobadas", "columnaReprobadas", 85)
        columnaAprobadas = CrearColumna("aprobadas", "Aprobadas", "columnaAprobadas", 80)
        columnaSituacion = CrearColumna("situacion", "Situación", "columnaSituacion", 90)

        tablaPersonas.Columns.Add(columnaControl)
        tablaPersonas.Columns.Add(columnaCarrera)
        tablaPersonas.Columns.Add(columnaUniversidad)
        tablaPersonas.Columns.Add(columnaSemestre)
        tablaPersonas.Columns.Add(columnaPromedio)
        tablaPersonas.Columns.Add(columnaReprobadas)
        tablaPersonas.Columns.Add(columnaAprobadas)
        tablaPersonas.Columns.Add(columnaSituacion)
        tablaPersonas.ScrollBars = ScrollBars.Both
        columnaControl.DisplayIndex = 1
        columnaCarrera.DisplayIndex = 4
        columnaUniversidad.DisplayIndex = 7
        columnaSemestre.DisplayIndex = 8
        columnaPromedio.DisplayIndex = 9
        columnaAprobadas.DisplayIndex = 10
        columnaReprobadas.DisplayIndex = 11
        columnaSituacion.DisplayIndex = 12

        ' Orden al presionar Tab
        botonConectar.TabIndex = 0
        cuadroId.TabIndex = 1
        cuadroControl.TabIndex = 2
        cuadroEdad.TabIndex = 3
        cuadroNombre.TabIndex = 4
        cuadroApellido.TabIndex = 5
        cuadroCarrera.TabIndex = 6
        cuadroCorreo.TabIndex = 7
        cuadroUniversidad.TabIndex = 8
        cuadroSemestre.TabIndex = 9
        cuadroPromedio.TabIndex = 10
        cuadroAprobadas.TabIndex = 11
        cuadroReprobadas.TabIndex = 12
        botonCrear.TabIndex = 13
        botonLeer.TabIndex = 14
        botonActualizar.TabIndex = 15
        botonEliminar.TabIndex = 16
        tablaPersonas.TabIndex = 17
    End Sub

    Private Function CrearColumna(propiedad As String, encabezado As String, nombre As String, ancho As Integer) As DataGridViewTextBoxColumn
        Dim columna As New DataGridViewTextBoxColumn()
        columna.DataPropertyName = propiedad
        columna.HeaderText = encabezado
        columna.Name = nombre
        columna.ReadOnly = True
        columna.Width = ancho
        Return columna
    End Function

    ' Convierte el texto del promedio a número (acepta punto o coma decimal).
    Private Function TryParsePromedio(texto As String, ByRef promedio As Double) As Boolean
        Dim limpio As String = texto.Trim().Replace(",", ".")
        Return Double.TryParse(limpio, NumberStyles.Float, CultureInfo.InvariantCulture, promedio)
    End Function

    ' Devuelve el ID que está en el cuadro (0 si todavía no hay uno).
    Private Function IdDelCuadro() As Integer
        Dim id As Integer
        If Integer.TryParse(cuadroId.Text, id) Then Return id
        Return 0
    End Function

    Private Function EsSoloDigitos(texto As String) As Boolean
        For Each c As Char In texto
            If Not Char.IsDigit(c) Then Return False
        Next
        Return True
    End Function

End Class
