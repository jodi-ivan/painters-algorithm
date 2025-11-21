''' <summary>
''' Represent a matrix
''' </summary>
Public Class Matrix
    ''' <summary>
    ''' Data Storage
    ''' </summary>
    Private storage(3, 3) As Double


    Public Sub New()

    End Sub

    ''' <summary>
    ''' Get or set the content of the matrix
    ''' </summary>
    ''' <param name="row">The row position (zero based)</param>
    ''' <param name="column">The column position (zero based)</param>
    ''' <returns>The position of the cube</returns>
    Default Public Property Item(row As Integer, column As Integer) As Double
        Get
            Return storage(row, column)
        End Get
        Set(value As Double)
            storage(row, column) = value
        End Set
    End Property

    ''' <summary>
    ''' Set a row in the given row index
    ''' </summary>
    ''' <param name="RowIndex">Row position (zero based)</param>
    ''' <param name="a">value of the 1st column</param>
    ''' <param name="b">value of the 2nd column</param>
    ''' <param name="c">value of the 3rd column</param>
    ''' <param name="d">value of the 4th column</param>
    Public Sub SetRow(RowIndex As Integer, a As Double, b As Double, c As Double, d As Double)
        Item(RowIndex, 0) = a
        Item(RowIndex, 1) = b
        Item(RowIndex, 2) = c
        Item(RowIndex, 3) = d
    End Sub

    ''' <summary>
    ''' Multiply this a matrix to a given matrix
    ''' </summary>
    ''' <param name="anotherMatrix">Matrix</param>
    ''' <returns>The result of multipication</returns>
    Public Function Multiply(anotherMatrix As Matrix) As Matrix
        Dim i, j, k As Integer
        Dim result As Matrix = New Matrix()

        For i = 0 To 3
            For j = 0 To 3
                For k = 0 To 3
                    result(k, i) += Item(k, i) * anotherMatrix(i, j)
                Next
            Next
        Next


        Return result
    End Function


End Class
