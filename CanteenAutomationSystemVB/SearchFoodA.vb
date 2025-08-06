Imports System.Data.SqlClient

Public Class SearchFoodA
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
    Private Sub SearchFoodA_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AutocanteenDataSet2.food' table. You can move, or remove it, as needed.
        Me.FoodTableAdapter.Fill(Me.AutocanteenDataSet2.food)
        Using con = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bmvis\Downloads\kashipara.com_canteenautomationsystemvb-\CanteenAutomationSystemVB\CanteenAutomationSystemVB\autocanteen.mdf;Integrated Security=True")
            str = "select * from food"
            com = New SqlCommand(str, con)
            da = New SqlDataAdapter(com)
            dt = New DataTable()
            dv = New DataView()
            da.Fill(dt)
            dataGridView1.DataSource = New BindingSource(dt, cant)
        End Using
    End Sub

    Private Sub button1_Click(sender As Object, e As EventArgs) Handles button1.Click
        Using con = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bmvis\Downloads\kashipara.com_canteenautomationsystemvb-\CanteenAutomationSystemVB\CanteenAutomationSystemVB\autocanteen.mdf;Integrated Security=True")
            str = "select * from food where id='" + textBox1.Text + "'"
            com = New SqlCommand(str, con)
            da = New SqlDataAdapter(com)
            dt = New DataTable()
            dv = New DataView()
            da.Fill(dt)
            dataGridView1.DataSource = New BindingSource(dt, cant)
        End Using
    End Sub

    Private Sub button2_Click(sender As Object, e As EventArgs) Handles button2.Click
        Try
            con = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bmvis\Downloads\kashipara.com_canteenautomationsystemvb-\CanteenAutomationSystemVB\CanteenAutomationSystemVB\autocanteen.mdf;Integrated Security=True")
            con.Open()
            str = "Delete from food where id='" + textBox1.Text + "'"
            com = New SqlCommand(str, con)
            com.ExecuteNonQuery()
            con.Close()
            MsgBox("Delete Food Record Successfully..")
            Using con
                str = "select * from food"
                com = New SqlCommand(str, con)
                da = New SqlDataAdapter(com)
                dt = New DataTable()
                dv = New DataView()
                da.Fill(dt)
                dataGridView1.DataSource = New BindingSource(dt, cant)
            End Using
            textBox1.Text = ""

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class