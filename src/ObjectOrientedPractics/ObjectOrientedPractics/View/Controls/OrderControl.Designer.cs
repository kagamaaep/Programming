using System.ComponentModel;

namespace ObjectOrientedPractics.View.Controls;

partial class OrderControl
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

    #region Component Designer generated code

    private void InitializeComponent()
    {
        SelectedOrderLabel = new System.Windows.Forms.Label();
        IdLabel = new System.Windows.Forms.Label();
        IdTextBox = new System.Windows.Forms.TextBox();
        CreatedLabel = new System.Windows.Forms.Label();
        CreatedTextBox = new System.Windows.Forms.TextBox();
        StatusLabel = new System.Windows.Forms.Label();
        StatusComboBox = new System.Windows.Forms.ComboBox();
        PriorityOptionsPanel = new System.Windows.Forms.Panel();
        PriorityOptionsLabel = new System.Windows.Forms.Label();
        DeliveryTimeLabel = new System.Windows.Forms.Label();
        DeliveryTimeComboBox = new System.Windows.Forms.ComboBox();
        addressControl1 = new ObjectOrientedPractics.View.Controls.AddressControl();
        OrderItemsLabel = new System.Windows.Forms.Label();
        OrderItemsListBox = new System.Windows.Forms.ListBox();
        AmountLabel = new System.Windows.Forms.Label();
        AmountValueLabel = new System.Windows.Forms.Label();
        TotalLabel = new System.Windows.Forms.Label();
        TotalValueLabel = new System.Windows.Forms.Label();
        PriorityOptionsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // SelectedOrderLabel
        // 
        SelectedOrderLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        SelectedOrderLabel.Location = new System.Drawing.Point(6, 6);
        SelectedOrderLabel.Name = "SelectedOrderLabel";
        SelectedOrderLabel.Size = new System.Drawing.Size(120, 20);
        SelectedOrderLabel.TabIndex = 0;
        SelectedOrderLabel.Text = "Selected Order";
        // 
        // IdLabel
        // 
        IdLabel.Location = new System.Drawing.Point(6, 32);
        IdLabel.Name = "IdLabel";
        IdLabel.Size = new System.Drawing.Size(55, 23);
        IdLabel.TabIndex = 1;
        IdLabel.Text = "ID:";
        IdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // IdTextBox
        // 
        IdTextBox.Location = new System.Drawing.Point(67, 32);
        IdTextBox.Name = "IdTextBox";
        IdTextBox.ReadOnly = true;
        IdTextBox.Size = new System.Drawing.Size(148, 23);
        IdTextBox.TabIndex = 2;
        // 
        // CreatedLabel
        // 
        CreatedLabel.Location = new System.Drawing.Point(6, 61);
        CreatedLabel.Name = "CreatedLabel";
        CreatedLabel.Size = new System.Drawing.Size(55, 23);
        CreatedLabel.TabIndex = 3;
        CreatedLabel.Text = "Created:";
        CreatedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // CreatedTextBox
        // 
        CreatedTextBox.Location = new System.Drawing.Point(67, 61);
        CreatedTextBox.Name = "CreatedTextBox";
        CreatedTextBox.ReadOnly = true;
        CreatedTextBox.Size = new System.Drawing.Size(148, 23);
        CreatedTextBox.TabIndex = 4;
        // 
        // StatusLabel
        // 
        StatusLabel.Location = new System.Drawing.Point(6, 90);
        StatusLabel.Name = "StatusLabel";
        StatusLabel.Size = new System.Drawing.Size(55, 23);
        StatusLabel.TabIndex = 5;
        StatusLabel.Text = "Status:";
        StatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // StatusComboBox
        // 
        StatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        StatusComboBox.FormattingEnabled = true;
        StatusComboBox.Location = new System.Drawing.Point(67, 90);
        StatusComboBox.Name = "StatusComboBox";
        StatusComboBox.Size = new System.Drawing.Size(148, 23);
        StatusComboBox.TabIndex = 6;
        StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;
        // 
        // PriorityOptionsPanel
        // 
        PriorityOptionsPanel.Controls.Add(DeliveryTimeComboBox);
        PriorityOptionsPanel.Controls.Add(DeliveryTimeLabel);
        PriorityOptionsPanel.Controls.Add(PriorityOptionsLabel);
        PriorityOptionsPanel.Location = new System.Drawing.Point(228, 6);
        PriorityOptionsPanel.Name = "PriorityOptionsPanel";
        PriorityOptionsPanel.Size = new System.Drawing.Size(150, 82);
        PriorityOptionsPanel.TabIndex = 7;
        PriorityOptionsPanel.Visible = false;
        // 
        // PriorityOptionsLabel
        // 
        PriorityOptionsLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        PriorityOptionsLabel.Location = new System.Drawing.Point(0, 0);
        PriorityOptionsLabel.Name = "PriorityOptionsLabel";
        PriorityOptionsLabel.Size = new System.Drawing.Size(120, 20);
        PriorityOptionsLabel.TabIndex = 0;
        PriorityOptionsLabel.Text = "Priority Options";
        // 
        // DeliveryTimeLabel
        // 
        DeliveryTimeLabel.Location = new System.Drawing.Point(0, 26);
        DeliveryTimeLabel.Name = "DeliveryTimeLabel";
        DeliveryTimeLabel.Size = new System.Drawing.Size(100, 20);
        DeliveryTimeLabel.TabIndex = 1;
        DeliveryTimeLabel.Text = "Delivery Time:";
        DeliveryTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // DeliveryTimeComboBox
        // 
        DeliveryTimeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        DeliveryTimeComboBox.FormattingEnabled = true;
        DeliveryTimeComboBox.Location = new System.Drawing.Point(0, 49);
        DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
        DeliveryTimeComboBox.Size = new System.Drawing.Size(130, 23);
        DeliveryTimeComboBox.TabIndex = 2;
        DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
        // 
        // addressControl1
        // 
        addressControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        addressControl1.BackColor = System.Drawing.Color.White;
        addressControl1.Location = new System.Drawing.Point(3, 122);
        addressControl1.Name = "addressControl1";
        addressControl1.Size = new System.Drawing.Size(378, 158);
        addressControl1.TabIndex = 8;
        // 
        // OrderItemsLabel
        // 
        OrderItemsLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        OrderItemsLabel.Location = new System.Drawing.Point(6, 286);
        OrderItemsLabel.Name = "OrderItemsLabel";
        OrderItemsLabel.Size = new System.Drawing.Size(100, 20);
        OrderItemsLabel.TabIndex = 9;
        OrderItemsLabel.Text = "Order Items";
        // 
        // OrderItemsListBox
        // 
        OrderItemsListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        OrderItemsListBox.FormattingEnabled = true;
        OrderItemsListBox.Location = new System.Drawing.Point(6, 309);
        OrderItemsListBox.Name = "OrderItemsListBox";
        OrderItemsListBox.Size = new System.Drawing.Size(372, 90);
        OrderItemsListBox.TabIndex = 10;
        // 
        // AmountLabel
        // 
        AmountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
        AmountLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        AmountLabel.Location = new System.Drawing.Point(6, 408);
        AmountLabel.Name = "AmountLabel";
        AmountLabel.Size = new System.Drawing.Size(60, 23);
        AmountLabel.TabIndex = 11;
        AmountLabel.Text = "Amount:";
        AmountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // AmountValueLabel
        // 
        AmountValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
        AmountValueLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        AmountValueLabel.Location = new System.Drawing.Point(68, 406);
        AmountValueLabel.Name = "AmountValueLabel";
        AmountValueLabel.Size = new System.Drawing.Size(110, 26);
        AmountValueLabel.TabIndex = 12;
        AmountValueLabel.Text = "0.00";
        AmountValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // TotalLabel
        // 
        TotalLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
        TotalLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        TotalLabel.Location = new System.Drawing.Point(202, 408);
        TotalLabel.Name = "TotalLabel";
        TotalLabel.Size = new System.Drawing.Size(50, 23);
        TotalLabel.TabIndex = 13;
        TotalLabel.Text = "Total:";
        TotalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // TotalValueLabel
        // 
        TotalValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
        TotalValueLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        TotalValueLabel.Location = new System.Drawing.Point(256, 405);
        TotalValueLabel.Name = "TotalValueLabel";
        TotalValueLabel.Size = new System.Drawing.Size(122, 26);
        TotalValueLabel.TabIndex = 14;
        TotalValueLabel.Text = "0.00";
        TotalValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // OrderControl
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        Controls.Add(TotalValueLabel);
        Controls.Add(TotalLabel);
        Controls.Add(AmountValueLabel);
        Controls.Add(AmountLabel);
        Controls.Add(OrderItemsListBox);
        Controls.Add(OrderItemsLabel);
        Controls.Add(addressControl1);
        Controls.Add(PriorityOptionsPanel);
        Controls.Add(StatusComboBox);
        Controls.Add(StatusLabel);
        Controls.Add(CreatedTextBox);
        Controls.Add(CreatedLabel);
        Controls.Add(IdTextBox);
        Controls.Add(IdLabel);
        Controls.Add(SelectedOrderLabel);
        Name = "OrderControl";
        Size = new System.Drawing.Size(384, 444);
        PriorityOptionsPanel.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label TotalValueLabel;
    private System.Windows.Forms.Label TotalLabel;
    private System.Windows.Forms.Label SelectedOrderLabel;
    private System.Windows.Forms.Label IdLabel;
    private System.Windows.Forms.TextBox IdTextBox;
    private System.Windows.Forms.Label CreatedLabel;
    private System.Windows.Forms.TextBox CreatedTextBox;
    private System.Windows.Forms.Label StatusLabel;
    private System.Windows.Forms.ComboBox StatusComboBox;
    private System.Windows.Forms.Panel PriorityOptionsPanel;
    private System.Windows.Forms.Label PriorityOptionsLabel;
    private System.Windows.Forms.Label DeliveryTimeLabel;
    private System.Windows.Forms.ComboBox DeliveryTimeComboBox;
    private ObjectOrientedPractics.View.Controls.AddressControl addressControl1;
    private System.Windows.Forms.Label OrderItemsLabel;
    private System.Windows.Forms.ListBox OrderItemsListBox;
    private System.Windows.Forms.Label AmountLabel;
    private System.Windows.Forms.Label AmountValueLabel;

    #endregion
}
