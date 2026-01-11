Public Class Form2


    Public Shared result As MsgBoxResult

    Private firstClicked As Label = Nothing
    Private secondClicked As Label = Nothing
    Private random As New Random




    ' CHOOSES A RANDOM ICON

    Private icons1 =
      New List(Of String) From {"!", "!", "N", "N"}
    Private Sub AssignIconsToSquares()

        ' ASSIGNS A RANDOM ICON TO EACH SQUARE
        For Each control In TableLayoutPanel1.Controls
            Dim iconLabel = TryCast(control, Label)
            If iconLabel IsNot Nothing Then
                Dim randomNumber = random.Next(icons1.Count)
                iconLabel.Text = icons1(randomNumber)
                iconLabel.ForeColor = iconLabel.BackColor
                icons1.RemoveAt(randomNumber)
            End If
        Next

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'ASSIGNS A RANDOM ICON TO EACH SQUARE
        AssignIconsToSquares()
    End Sub
    Private Sub Form1_Show(sender As Object, e As EventArgs) Handles MyBase.Shown
        MsgBox("Hello")
        MsgBox("Welcome to Matching game")
        MsgBox("Click 2 tiles try and find all the pairs on the map")
        MsgBox("Every level will get much harder")

    End Sub

    Private Sub label_Click(ByVal sender As Object,
                        ByVal e As EventArgs) Handles Label6.Click, Label5.Click,
     Label2.Click, Label1.Click

        'ALL LABELS HAVE BEEN TIED IN TO THIS COMMAND
        If Timer1.Enabled Then Exit Sub

        Dim clickedLabel = TryCast(sender, Label)

        If clickedLabel IsNot Nothing Then

            If clickedLabel.ForeColor = Color.Black Then Exit Sub


            If firstClicked Is Nothing Then
                firstClicked = clickedLabel
                firstClicked.ForeColor = Color.Black
                Exit Sub
            End If

            secondClicked = clickedLabel
            secondClicked.ForeColor = Color.Black

            CheckForWinner()
            'CHECKS FOR WINNER
            If firstClicked.Text = secondClicked.Text Then
                firstClicked = Nothing
                secondClicked = Nothing
                Exit Sub
            End If
            secondClicked = clickedLabel
            secondClicked.ForeColor = Color.Black
            'CHECKS FOR MATCH AND IF NONE STARTS THE TIMER
            Timer1.Start()
        End If

    End Sub

    Private Sub Timer1_Tick() Handles Timer1.Tick
        'HANDLES TIMER
        Timer1.Stop()
        firstClicked.ForeColor = firstClicked.BackColor
        secondClicked.ForeColor = secondClicked.BackColor

        firstClicked = Nothing
        secondClicked = Nothing
    End Sub

    Private Sub CheckForWinner()
        'CHECKS IF PLAYER HAS WON

        For Each control In TableLayoutPanel1.Controls
            Dim iconLabel = TryCast(control, Label)

            If iconLabel IsNot Nothing AndAlso
               iconLabel.ForeColor = iconLabel.BackColor Then Exit Sub
        Next


        MessageBox.Show("You matched all the icons! LEVEL 1 COMPLETED", "Congratulations")
        Close()
        result = MsgBox("Do you want to continue", 4, "Congratulations")
        If result = MsgBoxResult.Yes Then
            ' 

        Else
            ' 
            Application.Exit()
        End If





    End Sub

End Class