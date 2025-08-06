Imports System.Data.SqlClient

Public Class RegisterUser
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
    Private Sub button1_Click(sender As Object, e As EventArgs) Handles button1.Click
        con = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bmvis\Downloads\kashipara.com_canteenautomationsystemvb-\CanteenAutomationSystemVB\CanteenAutomationSystemVB\autocanteen.mdf;Integrated Security=True")
        con.Open()
        If radioButton1.Checked Then
            gen = "Male"
        ElseIf radioButton2.Checked Then
            gen = "Female"
        End If
        str = "insert into user1(name,gen,conta,email,addr,pass) values('" + textBox2.Text + "','" + gen + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + TextBox6.Text + "')"
        com = New SqlCommand(str, con)
        com.ExecuteNonQuery()
        MsgBox("New User Details Inserted Successfully..")
        textBox2.Text = ""
        textBox3.Text = ""
        textBox4.Text = ""
        textBox5.Text = ""
        TextBox6.Text = ""
        radioButton1.Checked = True
        con.Close()
    End Sub

    Private Sub button2_Click(sender As Object, e As EventArgs) Handles button2.Click
        textBox2.Text = ""
        textBox3.Text = ""
        textBox4.Text = ""
        textBox5.Text = ""
        TextBox6.Text = ""
        radioButton1.Checked = True
    End Sub

    Private Sub RegisterUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        con = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bmvis\Downloads\kashipara.com_canteenautomationsystemvb-\CanteenAutomationSystemVB\CanteenAutomationSystemVB\autocanteen.mdf;Integrated Security=True")
        con.Open()
        Try
            str = "select nextID=MAX(Id)+1 from user1"
            com = New SqlCommand(str, con)
            dr = com.ExecuteReader()
            If dr.Read() Then
                textBox1.Text = dr.GetValue(0).ToString()
            End If
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub
End Class