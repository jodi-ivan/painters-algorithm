
Namespace Component

    Public Class Mesh

        Public Structure Transform
            Public rotateX, rotateY, rotateZ As Double
            Public position As Point3D

            Public Sub New(thetaX As Double, thetaY As Double, thetaZ As Double, p As Point3D)
                rotateX = thetaX
                rotateY = thetaY
                rotateZ = thetaZ
                position = p
            End Sub
        End Structure

        Public _transformation As Transform
        Public points As List(Of Point3D) = New List(Of Point3D)()
        Private _position As Point3D = New Point3D(0, 0, 0)
        Private _thetaX As Double = 0
        Private _thetaY As Double = 0
        Private _thetaZ As Double = 0
        Public surfaceStorage As List(Of Surface) = New List(Of Surface)()
        Public projected As List(Of Point3D) = New List(Of Point3D)

        Public WriteOnly Property Transformation As Transform
            Set(value As Transform)
                _transformation = value
            End Set
        End Property

        Public ReadOnly Property Position As Point3D
            Get
                Return _position
            End Get
        End Property

        Public ReadOnly Property RotateX As Double
            Get
                Return _thetaX
            End Get
        End Property

        Public ReadOnly Property RotateY As Double
            Get
                Return _thetaY
            End Get
        End Property

        Public ReadOnly Property RotateZ As Double
            Get
                Return _thetaZ
            End Get
        End Property

        Public ReadOnly Property Surfaces As List(Of Surface)
            Get
                projected.Clear()
                For i As Integer = 0 To points.Count - 1

                    projected.Add(New Point3D(points(i).X, points(i).Y, points(i).Z))
                    projected(i) = projected(i).Multiply(Matrices.Translate(_transformation.position.X, _transformation.position.Y, _transformation.position.Z))
                    projected(i) = projected(i).Multiply(Matrices.RotateX(_transformation.rotateX))
                    projected(i) = projected(i).Multiply(Matrices.RotateY(_transformation.rotateY))
                    projected(i) = projected(i).Multiply(Matrices.RotateZ(_transformation.rotateZ))

                Next

                _thetaX = _transformation.rotateX
                _thetaY = _transformation.rotateY
                _thetaZ = _transformation.rotateZ
                _position = _transformation.position
                Dim res As List(Of Surface) = New List(Of Surface)()
                Dim s As Surface
                For i As Integer = 0 To surfaceStorage.Count - 1
                    s = surfaceStorage(i)
                    s.points.Clear()
                    For j As Integer = 0 To 2
                        s.points.Add(projected(s.indices(j)))
                    Next
                    res.Add(s)
                Next
                Return res
            End Get
        End Property

        Public Sub New(filename As String, index As Integer)

            Dim x As FileLoader = New FileLoader(filename)
            points = x.getPoints()
            _position = x.getPosition()
            Dim rotate As Point3D = x.getRotation()
            _thetaX = rotate.X
            _thetaY = rotate.Y
            _thetaZ = rotate.Z
            surfaceStorage = x.getSurfaces(index)
        End Sub

        Public Sub New()

        End Sub


        Public Sub reset()
            projected.Clear()
            For i As Integer = 0 To surfaceStorage.Count - 1
                surfaceStorage(i).points.Clear()
            Next
        End Sub

        Public Function getProjectedIndex(p As Point3D) As Integer
            Dim i As Integer = 0
            Dim flag As Boolean = True

            While i < projected.Count And flag
                If projected(i).isEquals(p) Then
                    flag = False
                Else
                    i += 1
                End If
            End While

            If flag Then
                projected.Add(p)
            End If

            Return If(flag, projected.Count - 1, i)
        End Function

        Public Function getPointsSurface(s As Surface) As Surface
            s.points.Clear()
            For i As Integer = 0 To 2
                s.points.Add(projected(s.indices(i)))
            Next
            Return s
        End Function

        Public Sub finalizePoints()
            For i As Integer = 0 To projected.Count - 1
                projected(i) = projected(i).Multiply(Matrices.Perspective(0, 0, Double.NegativeInfinity))
                projected(i).Normalize()
                projected(i) = projected(i).Multiply(Matrices.Scale(50, -50, 50))
                projected(i) = projected(i).Multiply(Matrices.Translate(326, 313.5, 0))
            Next


        End Sub
    End Class

End Namespace
