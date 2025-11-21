Imports Microsoft
Imports PainterAlgorithm.Component

Class MainWindow

    'Dim root As Node
    Dim meshes As List(Of Mesh) = New List(Of Mesh)()
    Dim printOrder As List(Of Surface)
    Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs)
        Dim triangular As Mesh = New Mesh()

        Dim rectangular As Mesh = New Mesh()
        rectangular.points.Add(New Point3D(0, 0, 0))
        rectangular.points.Add(New Point3D(0, 0, -2))
        rectangular.points.Add(New Point3D(2, 0, -2))
        rectangular.points.Add(New Point3D(2, 0, 0))
        rectangular.points.Add(New Point3D(1, Math.Sqrt(3), -1))
        rectangular.surfaceStorage.Add(New Surface(0, 1, 4, Brushes.Blue) With {.MeshIndex = 0})
        rectangular.surfaceStorage.Add(New Surface(0, 3, 4, Brushes.Yellow) With {.MeshIndex = 0})
        rectangular.surfaceStorage.Add(New Surface(1, 4, 2, Brushes.Red) With {.MeshIndex = 0})
        rectangular.surfaceStorage.Add(New Surface(2, 3, 4, Brushes.Green) With {.MeshIndex = 0})
        rectangular.surfaceStorage.Add(New Surface(0, 1, 3, Brushes.Aqua) With {.MeshIndex = 0})
        rectangular.surfaceStorage.Add(New Surface(1, 2, 3, Brushes.Aqua) With {.MeshIndex = 0})
        rectangular.Transformation = New Mesh.Transform(30, 0, 0, New Point3D(1, 0, 0))
        meshes.Add(rectangular)

        triangular.points.Add(New Point3D(0, 0, 0))
        triangular.points.Add(New Point3D(1, 0, -1 * Math.Sqrt(3)))
        triangular.points.Add(New Point3D(2, 0, 0))
        triangular.points.Add(New Point3D(1, Math.Sqrt(3), -1 * (Math.Sqrt(3) / 3)))
        triangular.surfaceStorage.Add(New Surface() With {.color = Brushes.Yellow, .indices = New List(Of Integer)() From {0, 1, 3}, .MeshIndex = 1})
        triangular.surfaceStorage.Add(New Surface() With {.color = Brushes.Red, .indices = New List(Of Integer)() From {1, 3, 2}, .MeshIndex = 1})
        triangular.surfaceStorage.Add(New Surface() With {.color = Brushes.Green, .indices = New List(Of Integer)() From {0, 1, 2}, .MeshIndex = 1})
        triangular.surfaceStorage.Add(New Surface() With {.color = Brushes.Blue, .indices = New List(Of Integer)() From {0, 3, 2}, .MeshIndex = 1})
        triangular.Transformation = New Mesh.Transform(-10, 0, 0, New Point3D(0, 0, 0))
        meshes.Add(triangular)


        project()



    End Sub

    Public Function setTransformation(m As Mesh, transform As Mesh.Transform) As Mesh
        Dim rectangular As Mesh = New Mesh()

        For Each p As Point3D In m.points
            rectangular.points.Add(p)
        Next

        For Each s As Surface In m.surfaceStorage
            rectangular.surfaceStorage.Add(New Surface() With {.color = s.color, .MeshIndex = s.MeshIndex, .indices = New List(Of Integer) From {s.indices(0), s.indices(1), s.indices(2)}})
        Next
        rectangular.Transformation = transform
        Return rectangular
    End Function

    Private Sub Optimize(n As Node)
        If Not IsNothing(n) Then
            OptimizeNode(n)
            'n.Optimize()
            Optimize(n.left)
            Optimize(n.right)
        End If
    End Sub

    Private Sub InOrder(n As Node)
        If Not IsNothing(n) Then
            InOrder(n.left)
            If n.surfaces.Count = 0 Then
                Return
            End If
            printOrder.Add(n.surfaces(0))
            InOrder(n.right)
        End If

    End Sub

    Private Sub project()
        Dim root As Node = New Node()
        printOrder = New List(Of Surface)()
        canvas1.Children.Clear()

        root.surfaces = getAllSurface()
        Optimize(root)
        InOrder(root)

        For i As Integer = 0 To meshes.Count - 1
            meshes(i).finalizePoints()
        Next

        Dim poly As Polygon
        Dim m As Mesh
        For Each s As Surface In printOrder
            m = meshes(s.MeshIndex)
            poly = New Polygon()
            poly.Fill = s.color
            poly.Stroke = s.color
            poly.StrokeThickness = 0.3
            Dim position As Point3D = meshes(s.MeshIndex).Position
            For i As Integer = 0 To 2
                poly.Points.Add(m.projected(s.indices(i)).toPoint())
            Next
            If s.isAccepted() Then
                poly.Name = "M" & s.MeshIndex
                AddHandler poly.MouseDown, AddressOf poly_clicked
            End If
            canvas1.Children.Add(poly)
        Next

    End Sub

    Private Sub button_add_mesh_Click(sender As Object, e As RoutedEventArgs) Handles button_add_mesh.Click
        'Try

        Dim dialog As New System.Windows.Forms.OpenFileDialog()

        dialog.Filter = "XML file (*.xml) |*.xml| All files (*.*) |*.*" 'get only xml file
        If dialog.ShowDialog() = Forms.DialogResult.OK Then
            meshes.Add(New Mesh(dialog.FileName, meshes.Count))
            project()
        End If

        'Catch ex As Exception
        '    MessageBox.Show(ex.Message, "Load Error", MessageBoxButton.OK, MessageBoxImage.Error)
        'End Try
    End Sub

    Private Function getAllSurface() As List(Of Surface)
        'meshes.Sort(n1, n2 )

        Dim res As List(Of Surface) = New List(Of Surface)()
        Dim surfaces As List(Of Surface)
        listBox.Items.Clear()
        For i As Integer = 0 To meshes.Count - 1
            listBox.Items.Add("Mesh " & i)
            meshes(i).projected.Clear()
            surfaces = meshes(i).Surfaces
            For Each s As Surface In surfaces
                res.Add(s)
            Next
        Next
        Return res
    End Function

    Private Sub poly_clicked(sender As Object, e As RoutedEventArgs)
        Dim p As Polygon = DirectCast(sender, Polygon)
        Dim index As Integer = Integer.Parse(p.Name.Replace("M", ""))
        listBox.SelectedIndex = index
        selectMesh(index)
    End Sub

    Private Sub listBox_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles listBox.SelectionChanged
        Dim list As ListBox = DirectCast(sender, ListBox)
        If e.AddedItems.Count > 0 Then
            selectMesh(list.SelectedIndex)
        End If
    End Sub

    Private Sub selectMesh(index As Integer)
        Dim m As Mesh = meshes(index)
        input_position_x.IsEnabled = True
        input_position_y.IsEnabled = True
        input_position_z.IsEnabled = True
        input_position_x.Text = m.Position.X.ToString()
        input_position_y.Text = m.Position.Y.ToString()
        input_position_z.Text = m.Position.Z.ToString()


        input_rotation_x.IsEnabled = True
        input_rotation_y.IsEnabled = True
        input_rotation_z.IsEnabled = True
        input_rotation_x.Text = m.RotateX.ToString()
        input_rotation_y.Text = m.RotateY.ToString()
        input_rotation_z.Text = m.RotateZ.ToString()
    End Sub

    Private Sub input_position_KeyUp(sender As Object, e As KeyEventArgs) Handles input_position_x.KeyUp, input_position_y.KeyUp, input_position_z.KeyUp
        Dim tb As TextBox = TryCast(sender, TextBox)
        If Not e.Key = Key.Enter Then
            If IsNumeric(tb.Text) Then
                tb.Background = Brushes.White
            Else
                tb.Background = Brushes.LightPink
            End If
        Else
            If IsNumeric(tb.Text) Then
                Dim index As Integer = listBox.SelectedIndex
                Dim p As Point3D = New Point3D(Double.Parse(input_position_x.Text), Double.Parse(input_position_y.Text), Double.Parse(input_position_z.Text))
                meshes(index) = setTransformation(meshes(index), New Mesh.Transform(Double.Parse(input_rotation_x.Text), Double.Parse(input_rotation_y.Text), Double.Parse(input_rotation_z.Text), p))
                project()
                listBox.SelectedIndex = index
                Keyboard.ClearFocus()
            Else
                System.Media.SystemSounds.Beep.Play()
            End If
        End If
    End Sub

    Private Sub input_rotation_KeyUp(sender As Object, e As KeyEventArgs) Handles input_rotation_x.KeyUp, input_rotation_y.KeyUp, input_rotation_z.KeyUp
        Dim tb As TextBox = DirectCast(sender, TextBox)
        If Not e.Key = Key.Enter Then
            If IsNumeric(tb.Text) Then
                tb.Background = Brushes.White
            Else
                tb.Background = Brushes.LightPink
            End If
        Else
            If IsNumeric(tb.Text) Then
                Dim index As Integer = listBox.SelectedIndex
                Dim p As Point3D = New Point3D(Double.Parse(input_position_x.Text), Double.Parse(input_position_y.Text), Double.Parse(input_position_z.Text))
                meshes(index) = setTransformation(meshes(index), New Mesh.Transform(Double.Parse(input_rotation_x.Text), Double.Parse(input_rotation_y.Text), Double.Parse(input_rotation_z.Text), p))

                project()
                listBox.SelectedIndex = index
                Keyboard.ClearFocus()
            Else
                System.Media.SystemSounds.Beep.Play()
            End If
        End If

    End Sub

    Public Sub OptimizeNode(ByRef n As Node)
        Dim stat As Surface.SurfaceStatus
        For i As Integer = 1 To n.surfaces.Count - 1
            stat = n.surfaces(0).surfacePosition(n.surfaces(i))
            If stat = Surface.SurfaceStatus.Front Then
                If IsNothing(n.right) Then
                    n.right = New Node()
                End If
                n.right.add(n.surfaces(i))
            ElseIf stat = Surface.SurfaceStatus.Back Then
                If IsNothing(n.left) Then
                    n.left = New Node()
                End If
                n.left.add(n.surfaces(i))
            Else
                clipSurface(n, i)
            End If
        Next
        Dim temp As List(Of Surface) = New List(Of Surface)()
        If n.surfaces.Count = 0 Then
            n.left = Nothing
            n.right = Nothing
            Return
        End If
        temp.Add(n.surfaces(0))

        n.surfaces = temp
    End Sub

    Private Sub clipSurface(n As Node, surfaceIndex As Integer)
        Dim sRoot = n.surfaces(0)
        Dim s As Surface = n.surfaces(surfaceIndex)
        Dim m As Mesh = meshes(s.MeshIndex)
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
        If IsNothing(n.left) Then
            n.left = New Node() ' bl1212
        End If
        If IsNothing(n.right) Then
            n.right = New Node()
        End If

        If frontPoints.Count = 1 Then
            Dim p1Index, p2Index, frontIndex, backIndex1, backIndex2 As Integer

            p1 = sRoot.getIntesection(backPoints(0), frontPoints(0))
            p2 = sRoot.getIntesection(backPoints(1), frontPoints(0))

            p1Index = m.getProjectedIndex(p1)
            p2Index = m.getProjectedIndex(p2)
            frontIndex = m.getProjectedIndex(frontPoints(0))
            backIndex1 = m.getProjectedIndex(backPoints(0))
            backIndex2 = m.getProjectedIndex(backPoints(1))

            addSurface(n, New Surface(backIndex1, p1Index, p2Index, s.color) With {.MeshIndex = s.MeshIndex}, Node.Child.Left)
            addSurface(n, New Surface(backIndex1, backIndex2, p2Index, s.color) With {.MeshIndex = s.MeshIndex}, Node.Child.Left)
            addSurface(n, New Surface(frontIndex, p1Index, p2Index, s.color) With {.MeshIndex = s.MeshIndex}, Node.Child.Right)
        Else
            Dim p1Index, p2Index, frontIndex1, frontIndex2, backIndex As Integer
            p1 = sRoot.getIntesection(backPoints(0), frontPoints(0))
            p2 = sRoot.getIntesection(backPoints(0), frontPoints(1))

            p1Index = m.getProjectedIndex(p1)
            p2Index = m.getProjectedIndex(p2)
            frontIndex1 = m.getProjectedIndex(frontPoints(0))
            frontIndex2 = m.getProjectedIndex(frontPoints(1))
            backIndex = m.getProjectedIndex(backPoints(0))

            addSurface(n, New Surface(p1Index, backIndex, p2Index, s.color) With {.MeshIndex = s.MeshIndex}, Node.Child.Left)
            addSurface(n, New Surface(frontIndex1, p1Index, frontIndex2, s.color) With {.MeshIndex = s.MeshIndex}, Node.Child.Right)
            addSurface(n, New Surface(p1Index, p2Index, frontIndex2, s.color) With {.MeshIndex = s.MeshIndex}, Node.Child.Right)
        End If

    End Sub

    Public Sub addSurface(n As Node, s As Surface, child As Node.Child)
        Dim m As Mesh = meshes(s.MeshIndex)
        s = m.getPointsSurface(s)
        If s.isAccepted() Then
            If child = Node.Child.Left Then
                n.left.add(s)
            Else
                n.right.add(s)
            End If
        End If
    End Sub

    Private Function Validate(sender As Object) As Boolean

        Dim tb As TextBox = TryCast(sender, TextBox) 'change to the textbox

        If IsNumeric(tb.Text) Then 'checks the numeric 
            Return True 'is numeric
        Else
            MessageBox.Show("It's only accepts numbers", "Cannot Continue", MessageBoxButton.OK, MessageBoxImage.Error) 'show the error
            tb.Background = Brushes.LightPink 'set background color to red

            'set the textbox to focues
            tb.Dispatcher.BeginInvoke(New Action(Sub()
                                                     'to prevent invinity loop, set to focus in aother thread
                                                     tb.Focus()
                                                 End Sub))
            Return False
        End If
    End Function

    Private Sub input_LostFocus(sender As Object, e As RoutedEventArgs) Handles input_position_x.LostFocus, input_position_y.LostFocus, input_position_z.LostFocus, input_rotation_x.LostFocus, input_rotation_y.LostFocus, input_rotation_z.LostFocus
        If Validate(sender) Then
            Dim index As Integer = listBox.SelectedIndex
            Dim p As Point3D = New Point3D(Double.Parse(input_position_x.Text), Double.Parse(input_position_y.Text), Double.Parse(input_position_z.Text))
            meshes(index) = setTransformation(meshes(index), New Mesh.Transform(Double.Parse(input_rotation_x.Text), Double.Parse(input_rotation_y.Text), Double.Parse(input_rotation_z.Text), p))
            project()
            listBox.SelectedIndex = index
        End If
    End Sub
End Class
