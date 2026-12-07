Option Strict On

Public Class Form1

    Private ReadOnly rng As New Random()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KeyPreview = True
        VendosNeQender()
    End Sub

    Private Sub Leviz(dx As Integer, dy As Integer)
        Try
            Dim xRi As Integer = lblTopi.Left + dx
            Dim yRi As Integer = lblTopi.Top + dy

            If xRi < 0 OrElse xRi + lblTopi.Width > ClientSize.Width Then
                dx = -dx
            End If

            If yRi < 0 OrElse yRi + lblTopi.Height > ClientSize.Height Then
                dy = -dy
            End If

            Dim xMaksimal As Integer =
                Math.Max(0, ClientSize.Width - lblTopi.Width)

            Dim yMaksimal As Integer =
                Math.Max(0, ClientSize.Height - lblTopi.Height)

            lblTopi.Left =
                Math.Max(0, Math.Min(lblTopi.Left + dx, xMaksimal))

            lblTopi.Top =
                Math.Max(0, Math.Min(lblTopi.Top + dy, yMaksimal))

            PerditesoStatusin()

        Catch ex As OverflowException
            MessageBox.Show(
                "Ndodhi tejkalim gjatë llogaritjes së pozicionit.",
                "Gabim",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PerditesoStatusin()
        lblStatus.Text = $"X: {lblTopi.Left}, Y: {lblTopi.Top}"
    End Sub

    Private Sub VendosNeQender()
        lblTopi.Left =
            Math.Max(0, (ClientSize.Width - lblTopi.Width) \ 2)

        lblTopi.Top =
            Math.Max(0, (ClientSize.Height - lblTopi.Height) \ 2)

        PerditesoStatusin()
    End Sub

    Private Function MerrHapin() As Integer
        Return CInt(nudHapi.Value)
    End Function

    Private Sub btnX_Click(sender As Object, e As EventArgs) Handles btnX.Click
        Leviz(20, 0)
    End Sub

    Private Sub btnY_Click(sender As Object, e As EventArgs) Handles btnY.Click
        Leviz(0, 20)
    End Sub

    Private Sub btnRastesisht_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRastesisht.Click

        Select Case rng.Next(4)
            Case 0
                Leviz(20, 0)
            Case 1
                Leviz(-20, 0)
            Case 2
                Leviz(0, 20)
            Case 3
                Leviz(0, -20)
        End Select

        lblTopi.BackColor = Color.FromArgb(
            rng.Next(256),
            rng.Next(256),
            rng.Next(256))
    End Sub

    Private Sub btnRivendos_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRivendos.Click

        lblTopi.BackColor = SystemColors.Control
        VendosNeQender()
    End Sub

    Private Sub Form1_KeyDown(
        sender As Object,
        e As KeyEventArgs
    ) Handles MyBase.KeyDown

        Dim hapi As Integer = MerrHapin()

        Select Case e.KeyCode
            Case Keys.Left
                Leviz(-hapi, 0)
                e.Handled = True
                e.SuppressKeyPress = True

            Case Keys.Right
                Leviz(hapi, 0)
                e.Handled = True
                e.SuppressKeyPress = True

            Case Keys.Up
                Leviz(0, -hapi)
                e.Handled = True
                e.SuppressKeyPress = True

            Case Keys.Down
                Leviz(0, hapi)
                e.Handled = True
                e.SuppressKeyPress = True
        End Select
    End Sub

    Private Sub Form1_Resize(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Resize

        If lblTopi IsNot Nothing AndAlso lblStatus IsNot Nothing Then
            VendosNeQender()
        End If
    End Sub

End Class