<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Home
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.menuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.addFoodItemsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.orderFoodToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.updateFoodDetailsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.orderHistoryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.searchFoodItemsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.logoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'menuStrip1
        '
        Me.menuStrip1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.menuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.addFoodItemsToolStripMenuItem, Me.orderFoodToolStripMenuItem, Me.updateFoodDetailsToolStripMenuItem, Me.orderHistoryToolStripMenuItem, Me.searchFoodItemsToolStripMenuItem, Me.toolStripMenuItem1, Me.toolStripMenuItem2, Me.logoutToolStripMenuItem})
        Me.menuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.menuStrip1.Name = "menuStrip1"
        Me.menuStrip1.Size = New System.Drawing.Size(729, 24)
        Me.menuStrip1.TabIndex = 1
        Me.menuStrip1.Text = "Logout"
        '
        'addFoodItemsToolStripMenuItem
        '
        Me.addFoodItemsToolStripMenuItem.Name = "addFoodItemsToolStripMenuItem"
        Me.addFoodItemsToolStripMenuItem.Size = New System.Drawing.Size(118, 20)
        Me.addFoodItemsToolStripMenuItem.Text = "Add Food Items"
        '
        'orderFoodToolStripMenuItem
        '
        Me.orderFoodToolStripMenuItem.Name = "orderFoodToolStripMenuItem"
        Me.orderFoodToolStripMenuItem.Size = New System.Drawing.Size(91, 20)
        Me.orderFoodToolStripMenuItem.Text = "Order Food"
        '
        'updateFoodDetailsToolStripMenuItem
        '
        Me.updateFoodDetailsToolStripMenuItem.Name = "updateFoodDetailsToolStripMenuItem"
        Me.updateFoodDetailsToolStripMenuItem.Size = New System.Drawing.Size(150, 20)
        Me.updateFoodDetailsToolStripMenuItem.Text = "Update Food Details"
        '
        'orderHistoryToolStripMenuItem
        '
        Me.orderHistoryToolStripMenuItem.Name = "orderHistoryToolStripMenuItem"
        Me.orderHistoryToolStripMenuItem.Size = New System.Drawing.Size(103, 20)
        Me.orderHistoryToolStripMenuItem.Text = "Order History"
        '
        'searchFoodItemsToolStripMenuItem
        '
        Me.searchFoodItemsToolStripMenuItem.Name = "searchFoodItemsToolStripMenuItem"
        Me.searchFoodItemsToolStripMenuItem.Size = New System.Drawing.Size(135, 20)
        Me.searchFoodItemsToolStripMenuItem.Text = "SearchFood Items"
        '
        'toolStripMenuItem1
        '
        Me.toolStripMenuItem1.Name = "toolStripMenuItem1"
        Me.toolStripMenuItem1.Size = New System.Drawing.Size(12, 20)
        '
        'toolStripMenuItem2
        '
        Me.toolStripMenuItem2.Name = "toolStripMenuItem2"
        Me.toolStripMenuItem2.Size = New System.Drawing.Size(12, 20)
        '
        'logoutToolStripMenuItem
        '
        Me.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem"
        Me.logoutToolStripMenuItem.Size = New System.Drawing.Size(63, 20)
        Me.logoutToolStripMenuItem.Text = "Logout"
        '
        'Home
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(729, 445)
        Me.Controls.Add(Me.menuStrip1)
        Me.Name = "Home"
        Me.Text = "Home"
        Me.menuStrip1.ResumeLayout(False)
        Me.menuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents menuStrip1 As MenuStrip
    Private WithEvents addFoodItemsToolStripMenuItem As ToolStripMenuItem
    Private WithEvents orderFoodToolStripMenuItem As ToolStripMenuItem
    Private WithEvents updateFoodDetailsToolStripMenuItem As ToolStripMenuItem
    Private WithEvents orderHistoryToolStripMenuItem As ToolStripMenuItem
    Private WithEvents searchFoodItemsToolStripMenuItem As ToolStripMenuItem
    Private WithEvents toolStripMenuItem1 As ToolStripMenuItem
    Private WithEvents toolStripMenuItem2 As ToolStripMenuItem
    Private WithEvents logoutToolStripMenuItem As ToolStripMenuItem
End Class
