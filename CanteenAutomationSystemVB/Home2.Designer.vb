<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Home2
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
        Me.orderFoodToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.searchFoodItemsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.logoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'menuStrip1
        '
        Me.menuStrip1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.menuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.orderFoodToolStripMenuItem, Me.searchFoodItemsToolStripMenuItem, Me.logoutToolStripMenuItem})
        Me.menuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.menuStrip1.Name = "menuStrip1"
        Me.menuStrip1.Size = New System.Drawing.Size(626, 24)
        Me.menuStrip1.TabIndex = 2
        Me.menuStrip1.Text = "menuStrip1"
        '
        'orderFoodToolStripMenuItem
        '
        Me.orderFoodToolStripMenuItem.Name = "orderFoodToolStripMenuItem"
        Me.orderFoodToolStripMenuItem.Size = New System.Drawing.Size(91, 20)
        Me.orderFoodToolStripMenuItem.Text = "Order Food"
        '
        'searchFoodItemsToolStripMenuItem
        '
        Me.searchFoodItemsToolStripMenuItem.Name = "searchFoodItemsToolStripMenuItem"
        Me.searchFoodItemsToolStripMenuItem.Size = New System.Drawing.Size(139, 20)
        Me.searchFoodItemsToolStripMenuItem.Text = "Search Food Items"
        '
        'logoutToolStripMenuItem
        '
        Me.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem"
        Me.logoutToolStripMenuItem.Size = New System.Drawing.Size(63, 20)
        Me.logoutToolStripMenuItem.Text = "Logout"
        '
        'Home2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(626, 464)
        Me.Controls.Add(Me.menuStrip1)
        Me.Name = "Home2"
        Me.Text = "Home2"
        Me.menuStrip1.ResumeLayout(False)
        Me.menuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents menuStrip1 As MenuStrip
    Private WithEvents orderFoodToolStripMenuItem As ToolStripMenuItem
    Private WithEvents searchFoodItemsToolStripMenuItem As ToolStripMenuItem
    Private WithEvents logoutToolStripMenuItem As ToolStripMenuItem
End Class
