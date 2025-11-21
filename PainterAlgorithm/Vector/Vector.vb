Imports PainterAlgorithm.Component

Public Class Vector
    Public X As Double
    Public Y As Double
    Public Z As Double

    Public Sub New(xComponent As Double, yComponent As Double, zComponent As Double)
        X = xComponent
        Y = yComponent
        Z = zComponent
    End Sub


    Public Sub New(start As Point3D, finish As Point3D)
        X = finish.X - start.X
        Y = finish.Y - start.Y
        Z = finish.Z - start.Z
    End Sub

    Public Function dotProduct(another As Vector) As Double
        Return (X * another.X) + (Y * another.Y) + (Z * another.Z)
    End Function


    Public Function crossProduct(another As Vector) As Vector
        Return New Vector((Y * another.Z) - (another.Y * Z), (Z * another.X) - (another.Z * X), (X * another.Y) - (another.X * Y))
    End Function

    Public Function multiply(scalar As Double) As Vector
        Return New Vector(X * scalar, Y * scalar, Z * scalar)
    End Function

    Public Overrides Function ToString() As String
        Return "(" & X & "  " & Y & "  " & Z & ")"
    End Function

    Public Function unit() As Vector
        Dim length As Double = Math.Sqrt((X * X) + (Y * Y) + (Z * Z))
        Return New Vector(X / length, Y / length, Z / length)
    End Function

End Class
