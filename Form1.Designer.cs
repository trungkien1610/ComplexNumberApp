namespace ComplexNumberApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.realTextBox = new System.Windows.Forms.TextBox();
            this.imaginaryTextBox = new System.Windows.Forms.TextBox();
            this.firstButton = new System.Windows.Forms.Button();
            this.secondButton = new System.Windows.Forms.Button();
            this.subtractButton = new System.Windows.Forms.Button();
            this.multiplyButton = new System.Windows.Forms.Button();
            this.imaginaryLabel = new System.Windows.Forms.Label();
            this.realLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.addButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // realTextBox
            // 
            this.realTextBox.Location = new System.Drawing.Point(398, 59);
            this.realTextBox.Name = "realTextBox";
            this.realTextBox.Size = new System.Drawing.Size(100, 22);
            this.realTextBox.TabIndex = 0;
            // 
            // imaginaryTextBox
            // 
            this.imaginaryTextBox.Location = new System.Drawing.Point(398, 165);
            this.imaginaryTextBox.Name = "imaginaryTextBox";
            this.imaginaryTextBox.Size = new System.Drawing.Size(100, 22);
            this.imaginaryTextBox.TabIndex = 1;
            // 
            // firstButton
            // 
            this.firstButton.Location = new System.Drawing.Point(652, 58);
            this.firstButton.Name = "firstButton";
            this.firstButton.Size = new System.Drawing.Size(101, 42);
            this.firstButton.TabIndex = 2;
            this.firstButton.Text = "Set No 1";
            this.firstButton.UseVisualStyleBackColor = true;
            this.firstButton.Click += new System.EventHandler(this.firstButton_Click_1);
            // 
            // secondButton
            // 
            this.secondButton.Location = new System.Drawing.Point(652, 164);
            this.secondButton.Name = "secondButton";
            this.secondButton.Size = new System.Drawing.Size(112, 37);
            this.secondButton.TabIndex = 3;
            this.secondButton.Text = "Set No 2";
            this.secondButton.UseVisualStyleBackColor = true;
            this.secondButton.Click += new System.EventHandler(this.secondButton_Click_1);
            // 
            // subtractButton
            // 
            this.subtractButton.Location = new System.Drawing.Point(436, 242);
            this.subtractButton.Name = "subtractButton";
            this.subtractButton.Size = new System.Drawing.Size(95, 41);
            this.subtractButton.TabIndex = 5;
            this.subtractButton.Text = "Subtract";
            this.subtractButton.UseVisualStyleBackColor = true;
            this.subtractButton.Click += new System.EventHandler(this.subtractButton_Click_1);
            // 
            // multiplyButton
            // 
            this.multiplyButton.Location = new System.Drawing.Point(202, 242);
            this.multiplyButton.Name = "multiplyButton";
            this.multiplyButton.Size = new System.Drawing.Size(93, 41);
            this.multiplyButton.TabIndex = 6;
            this.multiplyButton.Text = "Multiply";
            this.multiplyButton.UseVisualStyleBackColor = true;
            this.multiplyButton.Click += new System.EventHandler(this.multiplyButton_Click_1);
            // 
            // imaginaryLabel
            // 
            this.imaginaryLabel.AutoSize = true;
            this.imaginaryLabel.Location = new System.Drawing.Point(214, 171);
            this.imaginaryLabel.Name = "imaginaryLabel";
            this.imaginaryLabel.Size = new System.Drawing.Size(66, 16);
            this.imaginaryLabel.TabIndex = 7;
            this.imaginaryLabel.Text = "imaginary";
            // 
            // realLabel
            // 
            this.realLabel.AutoSize = true;
            this.realLabel.Location = new System.Drawing.Point(224, 71);
            this.realLabel.Name = "realLabel";
            this.realLabel.Size = new System.Drawing.Size(36, 16);
            this.realLabel.TabIndex = 8;
            this.realLabel.Text = "Real";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(224, 384);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(46, 16);
            this.statusLabel.TabIndex = 9;
            this.statusLabel.Text = "Notice";
            this.statusLabel.Click += new System.EventHandler(this.statusLabel_Click);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(652, 242);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(112, 41);
            this.addButton.TabIndex = 10;
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 554);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.realLabel);
            this.Controls.Add(this.imaginaryLabel);
            this.Controls.Add(this.multiplyButton);
            this.Controls.Add(this.subtractButton);
            this.Controls.Add(this.secondButton);
            this.Controls.Add(this.firstButton);
            this.Controls.Add(this.imaginaryTextBox);
            this.Controls.Add(this.realTextBox);
            this.Name = "Form1";
            this.Text = "Complex Number";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox realTextBox;
        private System.Windows.Forms.TextBox imaginaryTextBox;
        private System.Windows.Forms.Button firstButton;
        private System.Windows.Forms.Button secondButton;
        private System.Windows.Forms.Button subtractButton;
        private System.Windows.Forms.Button multiplyButton;
        private System.Windows.Forms.Label imaginaryLabel;
        private System.Windows.Forms.Label realLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button addButton;
    }
}

