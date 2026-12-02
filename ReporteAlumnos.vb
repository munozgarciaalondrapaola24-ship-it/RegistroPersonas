Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Net
Imports System.Text
Imports System.Windows.Forms

' Este archivo agrega el botón "Generar reporte". El reporte es una página HTML
' que se abre en el navegador y se puede imprimir o guardar como PDF.
Partial Class FormularioPersonas

    Private botonReporte As Button

    Private Sub AgregarBotonReporte()
        botonReporte = New Button()
        botonReporte.Text = "Generar reporte"
        botonReporte.Location = New Point(605, 375)
        botonReporte.Size = New Size(150, 38)
        botonReporte.TabIndex = 17
        tablaPersonas.TabIndex = 18
        AddHandler botonReporte.Click, AddressOf GenerarReporte
        Controls.Add(botonReporte)
    End Sub

    Private Sub GenerarReporte(sender As Object, e As EventArgs)
        If Not PuedeUsarLaBase() Then Return

        Try
            Dim datos As DataTable = repositorio.ObtenerTodos()
            If datos.Rows.Count = 0 Then
                MostrarAviso("Todavía no hay alumnos registrados.")
                Return
            End If

            Dim nombreArchivo As String = "reporte_" & Date.Now.ToString("yyyyMMdd_HHmmss") & ".html"
            Dim ruta As String = Path.Combine(repositorio.CarpetaDatos, nombreArchivo)
            File.WriteAllText(ruta, CrearHtml(datos), Encoding.UTF8)

            ' Abre el reporte con el navegador predeterminado.
            Process.Start(New ProcessStartInfo(ruta) With {.UseShellExecute = True})
        Catch errorReporte As Exception
            MostrarError("No se pudo generar el reporte:" & Environment.NewLine & errorReporte.Message)
        End Try
    End Sub

    Private Function CrearHtml(datos As DataTable) As String
        Dim filas As List(Of DataRow) = datos.Rows.Cast(Of DataRow)().ToList()
        Dim regulares As Integer = filas.Where(Function(f) CStr(f("situacion")) = "Regular").Count()
        Dim promedio As Double = filas.Average(Function(f) CDbl(f("promedio")))
        Dim fecha As String = Date.Now.ToString("d 'de' MMMM 'de' yyyy, HH:mm", New CultureInfo("es-MX"))

        Dim html As New StringBuilder()
        html.AppendLine("<!DOCTYPE html><html lang='es'><head><meta charset='utf-8'><title>Reporte de alumnos</title><style>")
        html.AppendLine("@page{size:landscape;margin:12mm}")
        html.AppendLine("*{-webkit-print-color-adjust:exact;print-color-adjust:exact}")
        html.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;background:#FFF7F6;color:#5C3D4E;margin:30px}")
        html.AppendLine("header{background:#E8C4C9;border-bottom:5px solid #A85D6E;border-radius:12px;padding:18px 24px}")
        html.AppendLine("h1{margin:0}h2{color:#8E5F7F;margin-top:28px}")
        html.AppendLine(".tarjetas{display:flex;gap:12px;margin-top:18px}")
        html.AppendLine(".tarjeta{flex:1;background:#fff;border:1px solid #E8C4C9;border-radius:12px;padding:12px 16px}")
        html.AppendLine(".tarjeta b{display:block;font-size:26px;color:#A85D6E}")
        html.AppendLine("table{width:100%;border-collapse:collapse;background:#fff;font-size:13px}")
        html.AppendLine("th{background:#8E5F7F;color:#fff;text-align:left;padding:8px}")
        html.AppendLine("td{padding:7px 8px;border-bottom:1px solid #F0DADD}tr:nth-child(even) td{background:#FBEDEF}")
        html.AppendLine("button{margin-top:20px;background:#A85D6E;color:#fff;border:0;border-radius:8px;padding:10px 18px;cursor:pointer}")
        html.AppendLine("@media print{button{display:none}body{margin:0}}")
        html.AppendLine("</style></head><body>")
        html.AppendLine("<header><h1>Reporte de alumnos</h1><div>Generado el " & Texto(fecha) & "</div></header>")

        html.AppendLine("<div class='tarjetas'>")
        html.AppendLine("<div class='tarjeta'>Alumnos<b>" & filas.Count.ToString() & "</b></div>")
        html.AppendLine("<div class='tarjeta'>Promedio general<b>" & promedio.ToString("0.00", CultureInfo.InvariantCulture) & "</b></div>")
        html.AppendLine("<div class='tarjeta'>Regulares<b>" & regulares.ToString() & "</b></div>")
        html.AppendLine("<div class='tarjeta'>Irregulares<b>" & (filas.Count - regulares).ToString() & "</b></div>")
        html.AppendLine("</div>")

        ' Resumen agrupado por carrera.
        html.AppendLine("<h2>Resumen por carrera</h2><table><tr><th>Carrera</th><th>Alumnos</th><th>Promedio</th><th>Irregulares</th></tr>")
        For Each grupo In filas.GroupBy(Function(f) CStr(f("carrera")), StringComparer.CurrentCultureIgnoreCase).OrderBy(Function(g) g.Key)
            Dim media As Double = grupo.Average(Function(f) CDbl(f("promedio")))
            Dim irregulares As Integer = grupo.Where(Function(f) CStr(f("situacion")) = "Irregular").Count()
            html.AppendLine("<tr><td>" & Texto(grupo.Key) & "</td><td>" & grupo.Count().ToString() & "</td><td>" &
                            media.ToString("0.00", CultureInfo.InvariantCulture) & "</td><td>" & irregulares.ToString() & "</td></tr>")
        Next
        html.AppendLine("</table>")

        ' Lista completa.
        Dim columnas() As String = {"numero_control", "nombre", "apellido", "edad", "correo", "carrera", "universidad", "semestre", "promedio", "aprobadas", "reprobadas", "situacion"}
        Dim titulos() As String = {"Núm. control", "Nombre", "Apellido", "Edad", "Correo", "Carrera", "Universidad", "Semestre", "Promedio", "Aprobadas", "Reprobadas", "Situación"}
        html.AppendLine("<h2>Lista de alumnos</h2><table><tr>")
        For Each titulo As String In titulos
            html.Append("<th>" & titulo & "</th>")
        Next
        html.AppendLine("</tr>")
        For Each fila As DataRow In filas
            html.Append("<tr>")
            For Each columna As String In columnas
                html.Append("<td>" & Texto(Convert.ToString(fila(columna), CultureInfo.InvariantCulture)) & "</td>")
            Next
            html.AppendLine("</tr>")
        Next
        html.AppendLine("</table><button onclick='window.print()'>Imprimir / Guardar como PDF</button></body></html>")
        Return html.ToString()
    End Function

    ' Protege el HTML de caracteres especiales escritos por el usuario.
    Private Function Texto(valor As String) As String
        Return WebUtility.HtmlEncode(valor)
    End Function

End Class
