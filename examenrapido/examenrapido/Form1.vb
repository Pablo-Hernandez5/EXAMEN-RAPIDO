Public Class Form1

    Dim cronometro As New Stopwatch()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTiempo.Text = "00:00:00"
        Timer1.Interval = 10
    End Sub

    Private Sub btnIniciar_Click(sender As Object, e As EventArgs) Handles btnIniciar.Click
        cronometro.Start()
        Timer1.Start()
    End Sub

    Private Sub btnDetener_Click(sender As Object, e As EventArgs) Handles btnDetener.Click
        cronometro.Stop()
        Timer1.Stop()
    End Sub

    Private Sub btnReiniciar_Click(sender As Object, e As EventArgs) Handles btnReiniciar.Click
        cronometro.Reset()
        lblTiempo.Text = "00:00:00"
        Timer1.Stop()
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        Dim ts As TimeSpan = cronometro.Elapsed


        lblTiempo.Text = String.Format("{0:00}:{1:00}:{2:00}",
                                       Math.Floor(ts.TotalMinutes),
                                       ts.Seconds,
                                       Math.Floor(ts.Milliseconds / 10))
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class