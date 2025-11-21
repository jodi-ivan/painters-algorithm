Namespace Component
    Public Class Surface

        Public Enum SurfaceStatus
            Front
            Back
            Partially
        End Enum

        Public Enum PointStatus
            Front
            Back
        End Enum

        Public indices As List(Of Integer) = New List(Of Integer)()
        Public points As List(Of Point3D) = New List(Of Point3D)() '
        Public color As Brush
        Private _normal As Vector
        Private _meshIndex As Integer

        Public Sub New()

        End Sub

        Public Property MeshIndex As Integer
            Get
                Return _meshIndex
            End Get
            Set(value As Integer)
                _meshIndex = value
            End Set
        End Property

        Public Sub New(p1 As Point3D, p2 As Point3D, p3 As Point3D, c As Brush)
            points.Add(p1)
            points.Add(p2)
            points.Add(p3)
            color = c
        End Sub

        Public Sub New(one As Integer, two As Integer, three As Integer, c As Brush)
            indices.Add(one)
            indices.Add(two)
            indices.Add(three)
            color = c
        End Sub

        Public ReadOnly Property Normal As Vector
            Get
                If IsNothing(_normal) Then
                    _normal = normalVector().unit()
                End If
                Return _normal
            End Get
        End Property

        Public Function normalVector() As Vector
            Dim p1 As Point3D = points(0)
            Dim p2 As Point3D = points(1)
            Dim p3 As Point3D = points(2)

            If isClockwise(p1, p2, p3) Then
                p3 = points(0)
                p1 = points(2)
            End If

            Dim v1 As Vector = New Vector(p2, p3)
            Dim v2 As Vector = New Vector(p2, p1)
            Return v1.crossProduct(v2)
        End Function

        Public Function isClockwise(p1 As Point3D, p2 As Point3D, p3 As Point3D) As Boolean
            Dim p() As Point3D = {p1, p2, p3}
            Dim area As Double
            Dim i, j As Integer
            For i = 0 To p.Length - 1
                j = (i + 1) Mod p.Length
                area += (p(i).X * p(j).Y)
                area -= (p(j).X * p(i).Y)
            Next
            Return (area > 0)
        End Function


        Public Function isFront(p As Point3D) As Boolean
            Dim v As Vector = New Vector(points(0), p)
            Return Normal.dotProduct(v) > 0
        End Function

        Public Function surfacePosition(target As Surface) As SurfaceStatus
            Dim stat1, stat2, stat3 As PointStatus
            stat1 = If(isFront(target.points(0)), PointStatus.Front, PointStatus.Back)
            stat2 = If(isFront(target.points(1)), PointStatus.Front, PointStatus.Back)
            stat3 = If(isFront(target.points(2)), PointStatus.Front, PointStatus.Back)

            If (stat1 = PointStatus.Front) And (stat2 = PointStatus.Front) And (stat3 = PointStatus.Front) Then
                Return SurfaceStatus.Front
            ElseIf (stat1 = PointStatus.Back) And (stat2 = PointStatus.Back) And (stat3 = PointStatus.Back) Then
                Return SurfaceStatus.Back
            Else
                Return SurfaceStatus.Partially
            End If
        End Function

        Public Function isAccepted() As Boolean
            Dim i As Integer = 0
            Dim flag As Boolean = True
            Dim j As Integer
            While i < 3 And flag
                j = (i + 1) Mod 3
                If points(i).isEquals(points(j)) Then
                    flag = False
                Else
                    i += 1
                End If
            End While

            Return flag
        End Function


        Public Function getIntesection(start As Point3D, finish As Point3D) As Point3D
            Dim t As Double
            t = New Vector(points(0), start).dotProduct(Normal) / New Vector(finish, start).dotProduct(Normal)
            Dim v As Vector = New Vector(start, finish)
            Return start.add(v.multiply(t))
        End Function
    End Class

End Namespace
