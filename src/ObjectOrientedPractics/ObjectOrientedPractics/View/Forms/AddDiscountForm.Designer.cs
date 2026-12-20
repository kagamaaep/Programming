using System.ComponentModel;

namespace ObjectOrientedPractics.View.Forms;

partial class AddDiscountForm
{
    private IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        PercentDiscountLabel = new System.Windows.Forms.Label();
        CategoryLabel = new System.Windows.Forms.Label();
        CategoryComboBox = new System.Windows.Forms.ComboBox();
        OkButton = new System.Windows.Forms.Button();
        CancelDialogButton = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // PercentDiscountLabel
        // 
        PercentDiscountLabel.AutoSize = true;
        PercentDiscountLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        PercentDiscountLabel.Location = new System.Drawing.Point(16, 16);
        PercentDiscountLabel.Name = "PercentDiscountLabel";
        PercentDiscountLabel.Size = new System.Drawing.Size(102, 15);
        PercentDiscountLabel.TabIndex = 0;
        PercentDiscountLabel.Text = "Percent Discount:";
        // 
        // CategoryLabel
        // 
        CategoryLabel.Location = new System.Drawing.Point(16, 44);
        CategoryLabel.Name = "CategoryLabel";
        CategoryLabel.Size = new System.Drawing.Size(64, 23);
        CategoryLabel.TabIndex = 1;
        CategoryLabel.Text = "Category:";
        CategoryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // CategoryComboBox
        // 
        CategoryComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        CategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        CategoryComboBox.FormattingEnabled = true;
        CategoryComboBox.Location = new System.Drawing.Point(86, 44);
        CategoryComboBox.Name = "CategoryComboBox";
        CategoryComboBox.Size = new System.Drawing.Size(216, 23);
        CategoryComboBox.TabIndex = 2;
        // 
        // OkButton
        // 
        OkButton.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
        OkButton.Location = new System.Drawing.Point(116, 88);
        OkButton.Name = "OkButton";
        OkButton.Size = new System.Drawing.Size(88, 30);
        OkButton.TabIndex = 3;
        OkButton.Text = "Ok";
        OkButton.UseVisualStyleBackColor = true;
        OkButton.Click += OkButton_Click;
        // 
        // CancelDialogButton
        // 
        CancelDialogButton.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
        CancelDialogButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        CancelDialogButton.Location = new System.Drawing.Point(214, 88);
        CancelDialogButton.Name = "CancelDialogButton";
        CancelDialogButton.Size = new System.Drawing.Size(88, 30);
        CancelDialogButton.TabIndex = 4;
        CancelDialogButton.Text = "Cancel";
        CancelDialogButton.UseVisualStyleBackColor = true;
        CancelDialogButton.Click += CancelButton_Click;
        // 
        // AddDiscountForm
        // 
        AcceptButton = OkButton;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = CancelDialogButton;
        ClientSize = new System.Drawing.Size(318, 134);
        Controls.Add(CancelDialogButton);
        Controls.Add(OkButton);
        Controls.Add(CategoryComboBox);
        Controls.Add(CategoryLabel);
        Controls.Add(PercentDiscountLabel);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AddDiscountForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Add Discount";
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label PercentDiscountLabel;
    private System.Windows.Forms.Label CategoryLabel;
    private System.Windows.Forms.ComboBox CategoryComboBox;
    private System.Windows.Forms.Button OkButton;
    private System.Windows.Forms.Button CancelDialogButton;

    #endregion
}
