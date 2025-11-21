
Namespace Component
    ''' <summary>
    ''' Represent the point of 3D mode
    ''' </summary>
    Public Structure Point3D

        ''' <summary>
        ''' Position at X axis
        ''' </summary>
        Public X As Double

        ''' <summary>
        ''' Position at Y axis
        ''' </summary>
        Public Y As Double

        ''' <summary>
        ''' Position at Z axis
        ''' </summary>
        Public Z As Double

        ''' <summary>
        ''' Position at W axis
        ''' </summary>
        Public W As Double

        ''' <summary>
        ''' Create a new Point
        ''' </summary>
        ''' <param name="positionX">Position on X axis</param>
        ''' <param name="positionY">Position on Y axis</param>  
        ''' <param name="positionZ">Position on Z axis</param>
        Sub New(positionX As Double, positionY As Double, positionZ As Double)
            X = positionX
            Y = positionY
            Z = positionZ
            W = 1
        End Sub

        ''' <summary>
        ''' Multiply a matrix to point
        ''' </summary>
        ''' <param name="m">A Matrix</param>
        ''' <returns>A point that has been multiplied</returns>
        Public Function Multiply(m As Matrix) As Point3D
            Dim res As Point3D
            res.X = (m(0, 0) * X) + (m(1, 0) * Y) + (m(2, 0) * Z) + (m(3, 0) * W)
            res.Y = (m(0, 1) * X) + (m(1, 1) * Y) + (m(2, 1) * Z) + (m(3, 1) * W)
            res.Z = (m(0, 2) * X) + (m(1, 2) * Y) + (m(2, 2) * Z) + (m(3, 2) * W)
            res.W = (m(0, 3) * X) + (m(1, 3) * Y) + (m(2, 3) * Z) + (m(3, 3) * W)

            Return res
        End Function

        ''' <summary>
        ''' Normalizes a Point
        ''' </summary>
        Public Sub Normalize()
            X = X / W
            Y = Y / W
            Z = Z / W
            W = 1
        End Sub

        Public Function isEquals(another As Point3D) As Boolean
            Return X = another.X And Y = another.Y And Z = another.Z
        End Function


        Public Overrides Function toString() As String
            Return "(" & X & ", " & Y & ", " & Z & ")"
        End Function

        Public Function add(another As Vector) As Point3D
            Return New Point3D(X + another.X, Y + another.Y, Z + another.Z)
        End Function

        Public Function toPoint() As Point
            Return New Point(X, Y)
        End Function
    End Structure



End Namespace
