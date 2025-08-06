Imports System.Data.SqlClient

Public Class AddFood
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
        str = "insert into food(name,cate,amnt) values('" + textBox2.Text + "','" + comboBox1.Text + "','" + textBox3.Text + "')"
        com = New SqlCommand(str, con)
        com.ExecuteNonQuery()
        MsgBox("Add Food Details SuccessFully...")
        textBox2.Text = ""
        textBox3.Text = ""
        comboBox1.Text = "--Select--"
        con.Close()
    End Sub

    Private Sub button2_Click(sender As Object, e As EventArgs) Handles button2.Click
        textBox1.Text = ""
        textBox3.Text = ""
        comboBox1.Text = "--Select--"
    End Sub
End Class