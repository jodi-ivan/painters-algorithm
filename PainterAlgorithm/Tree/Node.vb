Imports PainterAlgorithm.Component

Public Class Node

    Public Enum Child
        Left
        Right
    End Enum

    Public surfaces As List(Of Surface) = New List(Of Surface)()
    Public left As Node
    Public right As Node

    Public Sub add(value As Surface)
        surfaces.Add(value)
    End Sub

    Public Sub Optimize()
        For i As Integer = 1 To surfaces.Count - 1
            If surfaces(0).surfacePosition(surfaces(i)) = Surface.SurfaceStatus.Front Then
                If IsNothing(right) Then
                    right = New Node()
                End If
                right.add(surfaces(i))
            ElseIf surfaces(0).surfacePosition(surfaces(i)) = Surface.SurfaceStatus.Back Then
                If IsNothing(left) Then
                    left = New Node()
                End If
                left.add(surfaces(i))
            Else
                clip(i)
            End If
        Next
        Dim temp As List(Of Surface) = New List(Of Surface)()
        If surfaces.Count = 0 Then
            left = Nothing
            right = Nothing
            Return
        End If
        temp.Add(surfaces(0))

        surfaces = temp
    End Sub

    Private Sub clip(surfaceIndex As Integer)
        Dim sRoot = surfaces(0)
        Dim s As Surface = surfaces(surfaceIndex)
        Dim frontPoints As List(Of Point3D) = New List(Of Point3D)()
        Dim backPoints As List(Of Point3D) = New List(Of Point3D)()

        For i As Integer = 0 To 2
            If sRoot.isFront(s.points(i)) Then
                frontPoints.Add(s.points(i))
            Else
                backPoints.Add(s.points(i))
            End If
        Next


        Dim p1, p2 As Point3D
        If IsNothing(left) Then
            left = New Node()
        End If
        If IsNothing(right) Then
            right = New Node()
        End If
        Dim tempS As Surface
        If frontPoints.Count = 1 Then
            p1 = getIntesection(sRoot, backPoints(0), frontPoints(0))
            p2 = getIntesection(sRoot, backPoints(1), frontPoints(0))
            tempS = New Surface(backPoints(0), p1, p2, s.color) With {.MeshIndex = s.MeshIndex}
            If tempS.isAccepted() Then
                left.add(tempS)
            End If

            'left.add(New Surface(backPoints(0), p1, p2, s.color) With {.MeshIndex = s.MeshIndex})
            tempS = New Surface(backPoints(0), backPoints(1), p2, s.color) With {.MeshIndex = s.MeshIndex}
            If tempS.isAccepted() Then
                left.add(tempS)
            End If

            'left.add(New Surface(backPoints(0), backPoints(1), p2, s.color) With {.MeshIndex = s.MeshIndex})

            tempS = New Surface(frontPoints(0), p1, p2, s.color) With {.MeshIndex = s.MeshIndex}
            If tempS.isAccepted() Then
                right.add(tempS)
            End If

            'right.add(New Surface(frontPoints(0), p1, p2, s.color) With {.MeshIndex = s.MeshIndex})
        Else
            p1 = getIntesection(sRoot, backPoints(0), frontPoints(0))
            p2 = getIntesection(sRoot, backPoints(0), frontPoints(1))

            'left.add(New Surface(p1, backPoints(0), p2, s.color) With {.MeshIndex = s.MeshIndex})
            tempS = New Surface(p1, backPoints(0), p2, s.color) With {.MeshIndex = s.MeshIndex}
            If tempS.isAccepted() Then
                left.add(tempS)
            End If

            tempS = New Surface(frontPoints(0), p1, frontPoints(1), s.color) With {.MeshIndex = s.MeshIndex}
            If tempS.isAccepted() Then
                right.add(tempS)
            End If

            tempS = New Surface(p1, p2, frontPoints(1), s.color) With {.MeshIndex = s.MeshIndex}
            If tempS.isAccepted() Then
                right.add(tempS)
            End If
            'right.add(New Surface(frontPoints(0), p1, frontPoints(1), s.color) With {.MeshIndex = s.MeshIndex})
            'right.add(New Surface(p1, p2, frontPoints(1), s.color) With {.MeshIndex = s.MeshIndex})
        End If

    End Sub


    Private Function getIntesection(s As Surface, start As Point3D, finish As Point3D) As Point3D
        Dim t As Double
        t = New Vector(s.points(0), start).dotProduct(s.Normal) / New Vector(finish, start).dotProduct(s.Normal)
        Dim v As Vector = New Vector(start, finish)
        Return start.add(v.multiply(t))
    End Function
End Class
