Imports PainterAlgorithm.Component

Public Class FileLoader

    Dim doc As XDocument

    Public Sub New(filename As String)
        doc = XDocument.Load(filename)
        If Not doc.Root.Name.LocalName = "mesh" Then
            Throw New Exception("File Error")
        End If
    End Sub

    Public Function getPoints() As List(Of Point3D)
        Dim res As List(Of Point3D) = New List(Of Point3D)()
        Dim p As IEnumerable(Of XElement)
        p = doc.Descendants("point")

        For Each obj As XElement In p
            res.Add(New Point3D(Double.Parse(obj.Attribute("x").Value), Double.Parse(obj.Attribute("y").Value), Double.Parse(obj.Attribute("z").Value)))
        Next

        Return res
    End Function

    Public Function getPosition() As Point3D
        Dim res As Point3D

        Dim p As IEnumerable(Of XElement)
        p = doc.Descendants("position")

        For Each obj As XElement In p
            res = New Point3D(Double.Parse(obj.Attribute("x").Value), Double.Parse(obj.Attribute("y").Value), Double.Parse(obj.Attribute("z").Value))
        Next

        Return res
    End Function

    Public Function getRotation() As Point3D
        Dim res As Point3D

        Dim p As IEnumerable(Of XElement)
        p = doc.Descendants("rotation")

        For Each obj As XElement In p
            res = New Point3D(Double.Parse(obj.Attribute("x").Value), Double.Parse(obj.Attribute("y").Value), Double.Parse(obj.Attribute("z").Value))
        Next

        Return res
    End Function

    Public Function getSurfaces(index As Integer) As List(Of Surface)
        Dim res As List(Of Surface) = New List(Of Surface)()
        Dim p As IEnumerable(Of XElement)
        p = doc.Descendants("surface")

        Dim converter As BrushConverter = New BrushConverter()
        For Each obj As XElement In p
            Dim s As Surface = New Surface()
            s.indices = New List(Of Integer)()
            s.color = New BrushConverter().ConvertFrom(obj.Attribute("color").Value)
            Dim temp As IEnumerable(Of XElement) = obj.Descendants("vertex")
            For Each v As XElement In temp
                s.indices.Add(Integer.Parse(v.Value))
            Next
            s.MeshIndex = index
            res.Add(s)
        Next
        Return res
    End Function

End Class
