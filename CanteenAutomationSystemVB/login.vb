Imports System.Data.SqlClient

Public Class login
    Dim con As SqlConnection
    Dim com As SqlCommand
    Dim dr As SqlDataReader
    Dim gen As String
    Dim str As String
    Dim getuser As String
    Dim da As SqlDataAdapter
    Dim dt As DataTable
    Dim dv As DataView
    Dim cant As Object
    Private Sub button2_Click(sender As Object, e As EventArgs) Handles button2.Click
        RegisterUser.ShowDialog()
    End Sub

    Private Sub button1_Click(sender As Object, e As EventArgs) Handles button1.Click
        If comboBox1.SelectedIndex = "0" Then
            If textBox1.Text = "admin" And textBox2.Text = "admin" Then
                MessageBox.Show("Welcome Admin")

                comboBox1.Text = "--Select Type--"
                textBox1.Text = ""
                textBox2.Text = ""
                Home.ShowDialog()
                Hide()
            Else
                MessageBox.Show("login fail")
            End If
        End If

        If comboBox1.SelectedIndex = "1" Then
            con = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bmvis\Downloads\kashipara.com_canteenautomationsystemvb-\CanteenAutomationSystemVB\CanteenAutomationSystemVB\autocanteen.mdf;Integrated Security=True")
            con.Open()
            Try
                getuser = "select id from user1 where name='" & textBox1.Text & "' and pass='" & textBox2.Text & "'"
                com = New SqlCommand(getuser, con)
                dr = com.ExecuteReader()
                If (dr.Read()) Then
                    MsgBox("Welcome User.")

                    comboBox1.Text = "--Select Type--"
                    textBox1.Text = ""
                    textBox2.Text = ""
                    Home2.ShowDialog()
                    Hide()
                Else
                    MsgBox("something Wrong")
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        End If
    End Sub
End Class
