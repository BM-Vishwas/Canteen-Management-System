Imports System.Data.SqlClient

Public Class UpdateFoodItem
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
        Try
            str = "Select name,cate,amnt from food where id='" + textBox1.Text + "'"
            com = New SqlCommand(str, con)
            dr = com.ExecuteReader()
            If dr.Read() Then
                textBox2.Text = dr.GetValue(0).ToString()
                comboBox1.Text = dr.GetValue(1).ToString()
                textBox3.Text = dr.GetValue(2).ToString()
            End If
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub

    Private Sub button2_Click(sender As Object, e As EventArgs) Handles button2.Click
        con = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bmvis\Downloads\kashipara.com_canteenautomationsystemvb-\CanteenAutomationSystemVB\CanteenAutomationSystemVB\autocanteen.mdf;Integrated Security=True")
        con.Open()
        str = "update food set name='" + textBox2.Text + "',cate='" + comboBox1.Text + "',amnt='" + textBox3.Text + "' where id='" + textBox1.Text + "'"
        com = New SqlCommand(str, con)
        com.ExecuteNonQuery()
        MsgBox("Food Data Updated Successfully..")
        textBox2.Text = ""
        textBox3.Text = ""
        comboBox1.Text = "--Select--"
        con.Close()
    End Sub
End Class