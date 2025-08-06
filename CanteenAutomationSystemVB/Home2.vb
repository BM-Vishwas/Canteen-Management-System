Public Class Home2
    Private Sub orderFoodToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles orderFoodToolStripMenuItem.Click
        OrderFood.ShowDialog()
    End Sub

    Private Sub searchFoodItemsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles searchFoodItemsToolStripMenuItem.Click
        SearchFood.ShowDialog()
    End Sub

    Private Sub logoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles logoutToolStripMenuItem.Click
        login.Show()
        Hide()
    End Sub
End Class