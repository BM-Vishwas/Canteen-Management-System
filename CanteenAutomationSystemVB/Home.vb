Public Class Home
    Private Sub searchFoodItemsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles searchFoodItemsToolStripMenuItem.Click
        SearchFoodA.ShowDialog()
    End Sub

    Private Sub addFoodItemsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles addFoodItemsToolStripMenuItem.Click
        AddFood.ShowDialog()
    End Sub

    Private Sub orderFoodToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles orderFoodToolStripMenuItem.Click
        OrderFood.ShowDialog()
    End Sub

    Private Sub updateFoodDetailsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles updateFoodDetailsToolStripMenuItem.Click
        UpdateFoodItem.ShowDialog()
    End Sub

    Private Sub orderHistoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles orderHistoryToolStripMenuItem.Click
        OrderHistory.ShowDialog()
    End Sub

    Private Sub logoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles logoutToolStripMenuItem.Click
        login.Show()
        Hide()
    End Sub
End Class