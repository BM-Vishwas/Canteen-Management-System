Imports System.Data.SqlClient

Public Class OrderHistory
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
    Private Sub OrderHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AutocanteenDataSet.order1' table. You can move, or remove it, as needed.
        Me.Order1TableAdapter.Fill(Me.AutocanteenDataSet.order1)
        Using con = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bmvis\Downloads\kashipara.com_canteenautomationsystemvb-\CanteenAutomationSystemVB\CanteenAutomationSystemVB\autocanteen.mdf;Integrated Security=True")
            str = "select * from order1"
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
            str = "select * from order1 where id='" + textBox1.Text + "'"
            com = New SqlCommand(str, con)
            da = New SqlDataAdapter(com)
            dt = New DataTable()
            dv = New DataView()
            da.Fill(dt)
            dataGridView1.DataSource = New BindingSource(dt, cant)
        End Using
    End Sub
End Class