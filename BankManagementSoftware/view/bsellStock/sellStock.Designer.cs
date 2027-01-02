namespace BankManagementSoftware.view.bsellStock
{
    partial class sellStock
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sellStock));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            label4 = new Label();
            monyLbl = new Label();
            CancelBtn = new Button();
            SellBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.sell_32;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 48);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(66, 12);
            label1.Name = "label1";
            label1.Size = new Size(140, 18);
            label1.TabIndex = 1;
            label1.Text = "Sell investment";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(66, 30);
            label2.Name = "label2";
            label2.Size = new Size(359, 14);
            label2.TabIndex = 2;
            label2.Text = "All shares are sold and the money goes to your account";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 95);
            label3.Name = "label3";
            label3.Size = new Size(81, 14);
            label3.TabIndex = 3;
            label3.Text = "Deposit to: ";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(99, 92);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(326, 22);
            comboBox1.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(99, 117);
            label4.Name = "label4";
            label4.Size = new Size(91, 14);
            label4.TabIndex = 5;
            label4.Text = "You receive:  ";
            // 
            // monyLbl
            // 
            monyLbl.AutoSize = true;
            monyLbl.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            monyLbl.Location = new Point(186, 117);
            monyLbl.Name = "monyLbl";
            monyLbl.Size = new Size(40, 14);
            monyLbl.TabIndex = 6;
            monyLbl.Text = "Mony";
            // 
            // CancelBtn
            // 
            CancelBtn.Image = Properties.Resources.cancel_16;
            CancelBtn.Location = new Point(255, 180);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(106, 33);
            CancelBtn.TabIndex = 8;
            CancelBtn.Text = "Cancel";
            CancelBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // SellBtn
            // 
            SellBtn.Image = Properties.Resources.ok_16;
            SellBtn.Location = new Point(367, 180);
            SellBtn.Name = "SellBtn";
            SellBtn.Size = new Size(106, 33);
            SellBtn.TabIndex = 7;
            SellBtn.Text = "Sell";
            SellBtn.TextAlign = ContentAlignment.MiddleRight;
            SellBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            SellBtn.UseVisualStyleBackColor = true;
            SellBtn.Click += SellBtn_Click;
            // 
            // sellStock
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 236, 235);
            ClientSize = new Size(485, 225);
            Controls.Add(CancelBtn);
            Controls.Add(SellBtn);
            Controls.Add(monyLbl);
            Controls.Add(label4);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(60, 60, 60);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(501, 264);
            MinimumSize = new Size(501, 264);
            Name = "sellStock";
            Text = "Neretva Bank - Sell";
            Load += sellStock_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox1;
        private Label label4;
        private Label monyLbl;
        private Button CancelBtn;
        private Button SellBtn;
    }
}