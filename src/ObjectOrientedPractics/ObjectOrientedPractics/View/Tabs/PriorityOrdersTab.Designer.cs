using System.ComponentModel;

namespace ObjectOrientedPractics.View.Tabs;

partial class PriorityOrdersTab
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
        PriorityOptionsLabel = new System.Windows.Forms.Label();
        DeliveryTimeLabel = new System.Windows.Forms.Label();
        DeliveryTimeComboBox = new System.Windows.Forms.ComboBox();
        addressControl1 = new ObjectOrientedPractics.View.Controls.AddressControl();
        OrderItemsLabel = new System.Windows.Forms.Label();
        OrderItemsListBox = new System.Windows.Forms.ListBox();
        AmountLabel = new System.Windows.Forms.Label();
        AmountValueLabel = new System.Windows.Forms.Label();
        AddItemButton = new System.Windows.Forms.Button();
        RemoveItemButton = new System.Windows.Forms.Button();
        ClearOrderButton = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // SelectedOrderLabel
        // 
        SelectedOrderLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        SelectedOrderLabel.Location = new System.Drawing.Point(12, 10);
        SelectedOrderLabel.Name = "SelectedOrderLabel";
        SelectedOrderLabel.Size = new System.Drawing.Size(120, 20);
        SelectedOrderLabel.TabIndex = 0;
        SelectedOrderLabel.Text = "Selected Order";
        // 
        // IdLabel
        // 
        IdLabel.Location = new System.Drawing.Point(12, 36);
        IdLabel.Name = "IdLabel";
        IdLabel.Size = new System.Drawing.Size(55, 23);
        IdLabel.TabIndex = 1;
        IdLabel.Text = "ID:";
        IdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // IdTextBox
        // 
        IdTextBox.Location = new System.Drawing.Point(75, 36);
        IdTextBox.Name = "IdTextBox";
        IdTextBox.ReadOnly = true;
        IdTextBox.Size = new System.Drawing.Size(150, 23);
        IdTextBox.TabIndex = 2;
        // 
        // CreatedLabel
        // 
        CreatedLabel.Location = new System.Drawing.Point(12, 65);
        CreatedLabel.Name = "CreatedLabel";
        CreatedLabel.Size = new System.Drawing.Size(55, 23);
        CreatedLabel.TabIndex = 3;
        CreatedLabel.Text = "Created:";
        CreatedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // CreatedTextBox
        // 
        CreatedTextBox.Location = new System.Drawing.Point(75, 65);
        CreatedTextBox.Name = "CreatedTextBox";
        CreatedTextBox.ReadOnly = true;
        CreatedTextBox.Size = new System.Drawing.Size(150, 23);
        CreatedTextBox.TabIndex = 4;
        // 
        // StatusLabel
        // 
        StatusLabel.Location = new System.Drawing.Point(12, 94);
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
        StatusComboBox.Location = new System.Drawing.Point(75, 94);
        StatusComboBox.Name = "StatusComboBox";
        StatusComboBox.Size = new System.Drawing.Size(150, 23);
        StatusComboBox.TabIndex = 6;
        StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;
        // 
        // PriorityOptionsLabel
        // 
        PriorityOptionsLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        PriorityOptionsLabel.Location = new System.Drawing.Point(260, 10);
        PriorityOptionsLabel.Name = "PriorityOptionsLabel";
        PriorityOptionsLabel.Size = new System.Drawing.Size(120, 20);
        PriorityOptionsLabel.TabIndex = 7;
        PriorityOptionsLabel.Text = "Priority Options";
        // 
        // DeliveryTimeLabel
        // 
        DeliveryTimeLabel.Location = new System.Drawing.Point(260, 36);
        DeliveryTimeLabel.Name = "DeliveryTimeLabel";
        DeliveryTimeLabel.Size = new System.Drawing.Size(82, 23);
        DeliveryTimeLabel.TabIndex = 8;
        DeliveryTimeLabel.Text = "Delivery Time:";
        DeliveryTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // DeliveryTimeComboBox
        // 
        DeliveryTimeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        DeliveryTimeComboBox.FormattingEnabled = true;
        DeliveryTimeComboBox.Location = new System.Drawing.Point(345, 36);
        DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
        DeliveryTimeComboBox.Size = new System.Drawing.Size(130, 23);
        DeliveryTimeComboBox.TabIndex = 9;
        DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
        // 
        // addressControl1
        // 
        addressControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        addressControl1.BackColor = System.Drawing.Color.White;
        addressControl1.Location = new System.Drawing.Point(9, 126);
        addressControl1.Name = "addressControl1";
        addressControl1.Size = new System.Drawing.Size(570, 158);
        addressControl1.TabIndex = 10;
        // 
        // OrderItemsLabel
        // 
        OrderItemsLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        OrderItemsLabel.Location = new System.Drawing.Point(12, 290);
        OrderItemsLabel.Name = "OrderItemsLabel";
        OrderItemsLabel.Size = new System.Drawing.Size(100, 20);
        OrderItemsLabel.TabIndex = 11;
        OrderItemsLabel.Text = "Order Items";
        // 
        // OrderItemsListBox
        // 
        OrderItemsListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        OrderItemsListBox.FormattingEnabled = true;
        OrderItemsListBox.Location = new System.Drawing.Point(12, 313);
        OrderItemsListBox.Name = "OrderItemsListBox";
        OrderItemsListBox.Size = new System.Drawing.Size(564, 119);
        OrderItemsListBox.TabIndex = 12;
        // 
        // AmountLabel
        // 
        AmountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
        AmountLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        AmountLabel.Location = new System.Drawing.Point(506, 438);
        AmountLabel.Name = "AmountLabel";
        AmountLabel.Size = new System.Drawing.Size(70, 20);
        AmountLabel.TabIndex = 13;
        AmountLabel.Text = "Amount:";
        AmountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // AmountValueLabel
        // 
        AmountValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
        AmountValueLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        AmountValueLabel.Location = new System.Drawing.Point(416, 456);
        AmountValueLabel.Name = "AmountValueLabel";
        AmountValueLabel.Size = new System.Drawing.Size(160, 32);
        AmountValueLabel.TabIndex = 14;
        AmountValueLabel.Text = "0.00";
        AmountValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // AddItemButton
        // 
        AddItemButton.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
        AddItemButton.Location = new System.Drawing.Point(12, 492);
        AddItemButton.Name = "AddItemButton";
        AddItemButton.Size = new System.Drawing.Size(95, 34);
        AddItemButton.TabIndex = 15;
        AddItemButton.Text = "Add Item";
        AddItemButton.UseVisualStyleBackColor = true;
        AddItemButton.Click += AddItemButton_Click;
        // 
        // RemoveItemButton
        // 
        RemoveItemButton.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
        RemoveItemButton.Location = new System.Drawing.Point(115, 492);
        RemoveItemButton.Name = "RemoveItemButton";
        RemoveItemButton.Size = new System.Drawing.Size(95, 34);
        RemoveItemButton.TabIndex = 16;
        RemoveItemButton.Text = "Remove Item";
        RemoveItemButton.UseVisualStyleBackColor = true;
        RemoveItemButton.Click += RemoveItemButton_Click;
        // 
        // ClearOrderButton
        // 
        ClearOrderButton.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
        ClearOrderButton.Location = new System.Drawing.Point(481, 492);
        ClearOrderButton.Name = "ClearOrderButton";
        ClearOrderButton.Size = new System.Drawing.Size(95, 34);
        ClearOrderButton.TabIndex = 17;
        ClearOrderButton.Text = "Clear Order";
        ClearOrderButton.UseVisualStyleBackColor = true;
        ClearOrderButton.Click += ClearOrderButton_Click;
        // 
        // PriorityOrdersTab
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        Controls.Add(ClearOrderButton);
        Controls.Add(RemoveItemButton);
        Controls.Add(AddItemButton);
        Controls.Add(AmountValueLabel);
        Controls.Add(AmountLabel);
        Controls.Add(OrderItemsListBox);
        Controls.Add(OrderItemsLabel);
        Controls.Add(addressControl1);
        Controls.Add(DeliveryTimeComboBox);
        Controls.Add(DeliveryTimeLabel);
        Controls.Add(PriorityOptionsLabel);
        Controls.Add(StatusComboBox);
        Controls.Add(StatusLabel);
        Controls.Add(CreatedTextBox);
        Controls.Add(CreatedLabel);
        Controls.Add(IdTextBox);
        Controls.Add(IdLabel);
        Controls.Add(SelectedOrderLabel);
        Name = "PriorityOrdersTab";
        Size = new System.Drawing.Size(588, 538);
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label SelectedOrderLabel;
    private System.Windows.Forms.Label IdLabel;
    private System.Windows.Forms.TextBox IdTextBox;
    private System.Windows.Forms.Label CreatedLabel;
    private System.Windows.Forms.TextBox CreatedTextBox;
    private System.Windows.Forms.Label StatusLabel;
    private System.Windows.Forms.ComboBox StatusComboBox;
    private System.Windows.Forms.Label PriorityOptionsLabel;
    private System.Windows.Forms.Label DeliveryTimeLabel;
    private System.Windows.Forms.ComboBox DeliveryTimeComboBox;
    private ObjectOrientedPractics.View.Controls.AddressControl addressControl1;
    private System.Windows.Forms.Label OrderItemsLabel;
    private System.Windows.Forms.ListBox OrderItemsListBox;
    private System.Windows.Forms.Label AmountLabel;
    private System.Windows.Forms.Label AmountValueLabel;
    private System.Windows.Forms.Button AddItemButton;
    private System.Windows.Forms.Button RemoveItemButton;
    private System.Windows.Forms.Button ClearOrderButton;

    #endregion
}