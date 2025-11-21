Public Class Matrices

    ''' <summary>
    ''' Generates the Translation Matrix
    ''' </summary>
    ''' <param name="X">X value</param>
    ''' <param name="Y">Y value</param>
    ''' <param name="Z">Z value</param>
    ''' <returns>The Translation Matrix</returns>
    Public Shared Function Translate(X As Double, Y As Double, Z As Double) As Matrix
        Dim res As Matrix = New Matrix()
        res.SetRow(0, 1, 0, 0, 0)
        res.SetRow(1, 0, 1, 0, 0)
        res.SetRow(2, 0, 0, 1, 0)
        res.SetRow(3, X, Y, Z, 1)
        Return res
    End Function

    ''' <summary>
    ''' Converts to Degree from given radian value
    ''' </summary>
    ''' <param name="radian">The radian</param>
    ''' <returns>Degree that equvalent to the given radian</returns>
    Public Shared Function Degree(radian As Double) As Double
        Return radian * (Math.PI / 180)
    End Function

    ''' <summary>
    ''' Generates the Rotation Tranformation Matrix at X axis
    ''' </summary>
    ''' <param name="theta">The theta that want to rotate (degree)</param>
    ''' <returns>Rotation Tranformation Matrix</returns>
    Public Shared Function RotateX(theta As Double) As Matrix
        theta = Degree(theta)
        Dim res As Matrix = New Matrix()
        res.SetRow(0, 1, 0, 0, 0)
        res.SetRow(1, 0, Math.Cos(theta), Math.Sin(theta), 0)
        res.SetRow(2, 0, -1 * Math.Sin(theta), Math.Cos(theta), 0)
        res.SetRow(3, 0, 0, 0, 1)
        Return res
    End Function

    ''' <summary>
    ''' Generates the Rotation Tranformation Matrix at Y axis
    ''' </summary>
    ''' <param name="theta">The theta that want to rotate (degree)</param>
    ''' <returns>Rotation Tranformation Matrix</returns>
    Public Shared Function RotateY(theta As Double) As Matrix
        theta = Degree(theta)
        Dim res As Matrix = New Matrix()
        res.SetRow(0, Math.Cos(theta), 0, -1 * Math.Sin(theta), 0)
        res.SetRow(1, 0, 1, 0, 0)
        res.SetRow(2, Math.Sin(theta), 0, Math.Cos(theta), 0)
        res.SetRow(3, 0, 0, 0, 1)
        Return res
    End Function

    ''' <summary>
    ''' Generates the Rotation Tranformation Matrix at Z axis
    ''' </summary>
    ''' <param name="theta">The theta that want to rotate (degree)</param>
    ''' <returns>Rotation Tranformation Matrix</returns>
    Public Shared Function RotateZ(theta As Double) As Matrix
        theta = Degree(theta)
        Dim res As Matrix = New Matrix()
        res.SetRow(0, Math.Cos(theta), Math.Sin(theta), 0, 0)
        res.SetRow(1, -1 * Math.Sin(theta), Math.Cos(theta), 0, 0)
        res.SetRow(2, 0, 0, 1, 0)
        res.SetRow(3, 0, 0, 0, 1)
        Return res
    End Function

    ''' <summary>
    ''' Generates the perspective projection
    ''' </summary>
    ''' <param name="X">Vanishing point at X axis</param>
    ''' <param name="Y">Vanishing point at Y axis</param>
    ''' <param name="Z">Vanishing point at Z axis</param>
    ''' <remarks>To deactivate axis, set value to zero</remarks>
    ''' <example>on Z = -5 axis only:  Perspective(0, 0, -5)</example>
    ''' <returns>The Perspective Projection Matrix</returns>
    Public Shared Function Perspective(X As Double, Y As Double, Z As Double) As Matrix
        Dim res As Matrix = New Matrix()
        Dim x1, y1, z1 As Double

        'checks the active axis
        x1 = If(X = 0, 0, (1 / X))
        y1 = If(Y = 0, 0, (1 / Y))
        z1 = If(Z = 0, 0, (1 / Z))

        'genarate the matrix
        res.SetRow(0, 1, 0, 0, x1)
        res.SetRow(1, 0, 1, 0, y1)
        res.SetRow(2, 0, 0, 0, z1)
        res.SetRow(3, 0, 0, 0, 1)
        Return res
    End Function

    ''' <summary>
    ''' Generates the projection on XY plane (Z = 0)
    ''' </summary>
    ''' <returns>The Projection Matrix</returns>
    Public Shared Function Projection() As Matrix
        Dim res As Matrix = New Matrix()
        res.SetRow(0, 1, 0, 0, 0)
        res.SetRow(1, 0, 1, 0, 0)
        res.SetRow(2, 0, 0, 0, 0)
        res.SetRow(3, 0, 0, 0, 1)
        Return res
    End Function

    ''' <summary>
    ''' Generates the Scaling Matrix
    ''' </summary>
    ''' <param name="X">X Ratio</param>
    ''' <param name="Y"></param>
    ''' <param name="Z"></param>
    ''' <returns></returns>
    Public Shared Function Scale(X As Double, Y As Double, Z As Double) As Matrix
        Dim res As Matrix = New Matrix()
        res.SetRow(0, X, 0, 0, 0)
        res.SetRow(1, 0, Y, 0, 0)
        res.SetRow(2, 0, 0, Z, 0)
        res.SetRow(3, 0, 0, 0, 1)
        Return res
    End Function

End Class
