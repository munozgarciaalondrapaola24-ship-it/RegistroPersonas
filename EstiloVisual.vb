Imports System.Drawing
Imports System.Windows.Forms

' Este archivo solo cambia la apariencia de la ventana (colores, fuentes y estilo).
' No modifica la lógica del registro ni la base de datos.
Partial Class FormularioPersonas

    ' Paleta: ciruela, rosa palo, rosa viejo, malva, salvia y crema.
    Private ReadOnly ColorOscuro As Color = Color.FromArgb(92, 61, 78)
    Private ReadOnly ColorRosaPalo As Color = Color.FromArgb(232, 196, 201)
    Private ReadOnly ColorRosa As Color = Color.FromArgb(168, 93, 110)
    Private ReadOnly ColorMalva As Color = Color.FromArgb(142, 95, 127)
    Private ReadOnly ColorFondo As Color = Color.FromArgb(255, 247, 246)
    Private ReadOnly ColorSuave As Color = Color.FromArgb(251, 237, 239)

    Private Sub AplicarEstilo()
        BackColor = ColorFondo
        Text = "Registro escolar"

        ' Encabezado rosa palo con franja de acento.
        Dim encabezado As New Panel()
        encabezado.Location = New Point(0, 0)
        encabezado.Size = New Size(ClientSize.Width, 88)
        encabezado.BackColor = ColorRosaPalo

        Dim franja As New Panel()
        franja.Location = New Point(0, 88)
        franja.Size = New Size(ClientSize.Width, 4)
        franja.BackColor = ColorRosa

        Controls.Add(encabezado)
        Controls.Add(franja)
        encabezado.SendToBack()
        franja.SendToBack()

        etiquetaTitulo.Parent = encabezado
        etiquetaTitulo.BackColor = Color.Transparent
        etiquetaTitulo.ForeColor = ColorOscuro
        etiquetaTitulo.Text = "Registro escolar"

        etiquetaIndicacion.Parent = encabezado
        etiquetaIndicacion.BackColor = Color.Transparent
        etiquetaIndicacion.ForeColor = ColorOscuro
        etiquetaIndicacion.Text = "Gestión de alumnos · Datos guardados en base de datos SQLite"

        ' Estado de la conexión.
        botonConectar.Text = "Recargar registros"
        etiquetaLista.Text = "Alumnos registrados"
        etiquetaEstado.BackColor = Color.White
        etiquetaEstado.ForeColor = Color.FromArgb(122, 96, 110)
        etiquetaEstado.Padding = New Padding(8, 0, 0, 0)

        ' Etiquetas de los campos.
        For Each etiqueta As Label In New Label() {etiquetaId, etiquetaNombre, etiquetaApellido, etiquetaEdad, etiquetaCorreo, etiquetaControl, etiquetaCarrera, etiquetaUniversidad, etiquetaSemestre, etiquetaPromedio, etiquetaReprobadas, etiquetaAprobadas}
            etiqueta.ForeColor = ColorOscuro
        Next
        etiquetaLista.ForeColor = ColorOscuro
        etiquetaLista.Font = New Font("Segoe UI Semibold", 10.0F)

        ' Cuadros de texto.
        For Each cuadro As TextBox In New TextBox() {cuadroNombre, cuadroApellido, cuadroEdad, cuadroCorreo, cuadroControl, cuadroCarrera, cuadroUniversidad, cuadroSemestre, cuadroPromedio, cuadroReprobadas, cuadroAprobadas}
            cuadro.BorderStyle = BorderStyle.FixedSingle
            cuadro.BackColor = Color.White
        Next
        cuadroId.BorderStyle = BorderStyle.FixedSingle
        cuadroId.BackColor = ColorSuave

        ' Botones.
        EstilarBoton(botonConectar, ColorMalva, Color.FromArgb(118, 76, 105))
        EstilarBoton(botonCrear, ColorRosa, Color.FromArgb(142, 74, 91))
        EstilarBoton(botonLeer, Color.FromArgb(125, 108, 153), Color.FromArgb(103, 87, 130))
        EstilarBoton(botonActualizar, Color.FromArgb(111, 133, 98), Color.FromArgb(90, 110, 79))
        EstilarBoton(botonEliminar, Color.FromArgb(181, 84, 95), Color.FromArgb(150, 64, 76))
        EstilarBoton(botonReporte, ColorMalva, Color.FromArgb(118, 76, 105))

        ' Tabla de alumnos.
        tablaPersonas.BorderStyle = BorderStyle.None
        tablaPersonas.BackgroundColor = Color.White
        tablaPersonas.EnableHeadersVisualStyles = False
        tablaPersonas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        tablaPersonas.ColumnHeadersDefaultCellStyle.BackColor = ColorMalva
        tablaPersonas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        tablaPersonas.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 9.5F)
        tablaPersonas.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorMalva
        tablaPersonas.ColumnHeadersDefaultCellStyle.Padding = New Padding(4, 6, 4, 6)
        tablaPersonas.DefaultCellStyle.SelectionBackColor = ColorRosa
        tablaPersonas.DefaultCellStyle.SelectionForeColor = Color.White
        tablaPersonas.DefaultCellStyle.ForeColor = ColorOscuro
        tablaPersonas.AlternatingRowsDefaultCellStyle.BackColor = ColorSuave
        tablaPersonas.GridColor = Color.FromArgb(240, 218, 221)
        tablaPersonas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        tablaPersonas.RowTemplate.Height = 26
    End Sub

    Private Sub EstilarBoton(boton As Button, colorNormal As Color, colorHover As Color)
        boton.FlatStyle = FlatStyle.Flat
        boton.FlatAppearance.BorderSize = 0
        boton.FlatAppearance.MouseOverBackColor = colorHover
        boton.FlatAppearance.MouseDownBackColor = ColorOscuro
        boton.BackColor = colorNormal
        boton.ForeColor = Color.White
        boton.Font = New Font("Segoe UI Semibold", 9.5F)
        boton.Cursor = Cursors.Hand
        boton.UseVisualStyleBackColor = False
        ' Cuando el botón está desactivado se ve en rosa apagado.
        AddHandler boton.EnabledChanged,
            Sub(remitente As Object, argumentos As EventArgs)
                boton.BackColor = If(boton.Enabled, colorNormal, Color.FromArgb(201, 173, 180))
            End Sub
    End Sub

End Class
