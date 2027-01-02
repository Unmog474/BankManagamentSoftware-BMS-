namespace BankManagementSoftware
{
    partial class userForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(userForm));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            accouToolStripMenuItem = new ToolStripMenuItem();
            cardsToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            toolStripButton4 = new ToolStripButton();
            toolStripButton6 = new ToolStripButton();
            toolStripButton7 = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButton3 = new ToolStripButton();
            toolStripButton5 = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            accountCountLabel = new ToolStripStatusLabel();
            LogInStatusLBL = new ToolStripStatusLabel();
            panel1 = new Panel();
            tabControl1 = new TabControl();
            accountsAndCardsPage = new TabPage();
            tableLayoutPanel = new TableLayoutPanel();
            panel2 = new Panel();
            label2 = new Label();
            balanceLBL = new Label();
            label1 = new Label();
            label3 = new Label();
            DGVaccounts = new DataGridView();
            DGVcards = new DataGridView();
            investmentsPage = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            DGVinvestments = new DataGridView();
            panel3 = new Panel();
            label5 = new Label();
            label4 = new Label();
            panel4 = new Panel();
            TotalGainLbl = new Label();
            CurentValueLbl = new Label();
            investedLbl = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            accountsAndCardsPage.SuspendLayout();
            tableLayoutPanel.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGVaccounts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DGVcards).BeginInit();
            investmentsPage.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGVinvestments).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, accouToolStripMenuItem, cardsToolStripMenuItem, viewToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.RenderMode = ToolStripRenderMode.System;
            menuStrip1.Size = new Size(1125, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // accouToolStripMenuItem
            // 
            accouToolStripMenuItem.Name = "accouToolStripMenuItem";
            accouToolStripMenuItem.Size = new Size(69, 20);
            accouToolStripMenuItem.Text = "&Accounts";
            // 
            // cardsToolStripMenuItem
            // 
            cardsToolStripMenuItem.Name = "cardsToolStripMenuItem";
            cardsToolStripMenuItem.Size = new Size(49, 20);
            cardsToolStripMenuItem.Text = "&Cards";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "&View";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // toolStrip1
            // 
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripButton2, toolStripButton4, toolStripButton6, toolStripButton7, toolStripSeparator1, toolStripButton3, toolStripButton5 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(6, 4, 6, 4);
            toolStrip1.RenderMode = ToolStripRenderMode.System;
            toolStrip1.Size = new Size(1125, 54);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.Image = Properties.Resources.new_card_24;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(63, 43);
            toolStripButton1.Text = "New Card";
            toolStripButton1.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // toolStripButton2
            // 
            toolStripButton2.Image = Properties.Resources.transfer_24;
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(52, 43);
            toolStripButton2.Text = "Transfer";
            toolStripButton2.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripButton2.Click += toolStripButton2_Click;
            // 
            // toolStripButton4
            // 
            toolStripButton4.Image = Properties.Resources.freeze_card_24;
            toolStripButton4.ImageTransparentColor = Color.Magenta;
            toolStripButton4.Name = "toolStripButton4";
            toolStripButton4.Size = new Size(72, 43);
            toolStripButton4.Text = "Freeze Card";
            toolStripButton4.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripButton4.Click += toolStripButton4_Click;
            // 
            // toolStripButton6
            // 
            toolStripButton6.Image = Properties.Resources.buy_32;
            toolStripButton6.ImageTransparentColor = Color.Magenta;
            toolStripButton6.Name = "toolStripButton6";
            toolStripButton6.Size = new Size(31, 43);
            toolStripButton6.Text = "Buy";
            toolStripButton6.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripButton6.Visible = false;
            toolStripButton6.Click += toolStripButton6_Click;
            // 
            // toolStripButton7
            // 
            toolStripButton7.Image = Properties.Resources.sell_24;
            toolStripButton7.ImageTransparentColor = Color.Magenta;
            toolStripButton7.Name = "toolStripButton7";
            toolStripButton7.Size = new Size(29, 43);
            toolStripButton7.Text = "Sell";
            toolStripButton7.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripButton7.Visible = false;
            toolStripButton7.Click += toolStripButton7_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 46);
            // 
            // toolStripButton3
            // 
            toolStripButton3.Image = Properties.Resources.refresh_24;
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(50, 43);
            toolStripButton3.Text = "Refresh";
            toolStripButton3.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripButton3.Click += toolStripButton3_Click;
            // 
            // toolStripButton5
            // 
            toolStripButton5.Alignment = ToolStripItemAlignment.Right;
            toolStripButton5.Image = Properties.Resources.log_out_24;
            toolStripButton5.ImageTransparentColor = Color.Magenta;
            toolStripButton5.Name = "toolStripButton5";
            toolStripButton5.Size = new Size(54, 43);
            toolStripButton5.Text = "Log Out";
            toolStripButton5.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripButton5.Click += toolStripButton5_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { accountCountLabel, LogInStatusLBL });
            statusStrip1.Location = new Point(0, 515);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1125, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // accountCountLabel
            // 
            accountCountLabel.Name = "accountCountLabel";
            accountCountLabel.Size = new Size(791, 17);
            accountCountLabel.Spring = true;
            accountCountLabel.Text = "accounts:";
            accountCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LogInStatusLBL
            // 
            LogInStatusLBL.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LogInStatusLBL.Name = "LogInStatusLBL";
            LogInStatusLBL.Size = new Size(319, 17);
            LogInStatusLBL.Text = "Bank Management Software 2026 - Logged in as ";
            // 
            // panel1
            // 
            panel1.Controls.Add(tabControl1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 78);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(1125, 437);
            panel1.TabIndex = 3;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(accountsAndCardsPage);
            tabControl1.Controls.Add(investmentsPage);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(10, 10);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1105, 417);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // accountsAndCardsPage
            // 
            accountsAndCardsPage.BackColor = Color.FromArgb(237, 236, 235);
            accountsAndCardsPage.Controls.Add(tableLayoutPanel);
            accountsAndCardsPage.Location = new Point(4, 23);
            accountsAndCardsPage.Name = "accountsAndCardsPage";
            accountsAndCardsPage.Padding = new Padding(12);
            accountsAndCardsPage.Size = new Size(1097, 390);
            accountsAndCardsPage.TabIndex = 0;
            accountsAndCardsPage.Text = "Accounts & Cards";
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.AllowDrop = true;
            tableLayoutPanel.ColumnCount = 1;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel.Controls.Add(panel2, 0, 0);
            tableLayoutPanel.Controls.Add(label3, 0, 2);
            tableLayoutPanel.Controls.Add(DGVaccounts, 0, 1);
            tableLayoutPanel.Controls.Add(DGVcards, 0, 3);
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Location = new Point(12, 12);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 4;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tableLayoutPanel.Size = new Size(1073, 366);
            tableLayoutPanel.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(balanceLBL);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1067, 22);
            panel2.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Right;
            label2.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(896, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 14);
            label2.TabIndex = 1;
            label2.Text = "Total balance:";
            // 
            // balanceLBL
            // 
            balanceLBL.AutoSize = true;
            balanceLBL.Dock = DockStyle.Right;
            balanceLBL.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            balanceLBL.Location = new Point(996, 0);
            balanceLBL.Name = "balanceLBL";
            balanceLBL.Size = new Size(71, 14);
            balanceLBL.TabIndex = 2;
            balanceLBL.Text = "0,00 BAM";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Left;
            label1.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(101, 14);
            label1.TabIndex = 0;
            label1.Text = "Your accounts";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Left;
            label3.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 196);
            label3.Name = "label3";
            label3.Size = new Size(179, 32);
            label3.TabIndex = 1;
            label3.Text = "Cards on selected account";
            // 
            // DGVaccounts
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(242, 241, 241);
            DGVaccounts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DGVaccounts.BackgroundColor = Color.White;
            DGVaccounts.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            DGVaccounts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(237, 236, 235);
            dataGridViewCellStyle2.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(237, 236, 235);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DGVaccounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DGVaccounts.ColumnHeadersHeight = 26;
            DGVaccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle3.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(134, 171, 217);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            DGVaccounts.DefaultCellStyle = dataGridViewCellStyle3;
            DGVaccounts.Dock = DockStyle.Fill;
            DGVaccounts.EnableHeadersVisualStyles = false;
            DGVaccounts.GridColor = Color.FromArgb(230, 229, 227);
            DGVaccounts.Location = new Point(3, 31);
            DGVaccounts.Name = "DGVaccounts";
            DGVaccounts.RowHeadersVisible = false;
            DGVaccounts.RowTemplate.Height = 24;
            DGVaccounts.Size = new Size(1067, 162);
            DGVaccounts.TabIndex = 2;
            // 
            // DGVcards
            // 
            DGVcards.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DGVcards.BackgroundColor = Color.White;
            DGVcards.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            DGVcards.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            DGVcards.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DGVcards.ColumnHeadersHeight = 26;
            DGVcards.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            DGVcards.DefaultCellStyle = dataGridViewCellStyle3;
            DGVcards.Dock = DockStyle.Fill;
            DGVcards.EnableHeadersVisualStyles = false;
            DGVcards.GridColor = Color.FromArgb(230, 229, 227);
            DGVcards.Location = new Point(3, 231);
            DGVcards.Name = "DGVcards";
            DGVcards.RowHeadersVisible = false;
            DGVcards.RowTemplate.Height = 24;
            DGVcards.Size = new Size(1067, 132);
            DGVcards.TabIndex = 3;
            // 
            // investmentsPage
            // 
            investmentsPage.BackColor = Color.FromArgb(237, 236, 235);
            investmentsPage.Controls.Add(tableLayoutPanel1);
            investmentsPage.Location = new Point(4, 23);
            investmentsPage.Name = "investmentsPage";
            investmentsPage.Padding = new Padding(12);
            investmentsPage.Size = new Size(1097, 390);
            investmentsPage.TabIndex = 1;
            investmentsPage.Text = "Investments";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(DGVinvestments, 0, 1);
            tableLayoutPanel1.Controls.Add(panel3, 0, 0);
            tableLayoutPanel1.Controls.Add(panel4, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.Size = new Size(1073, 366);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // DGVinvestments
            // 
            dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 241, 241);
            DGVinvestments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            DGVinvestments.BackgroundColor = Color.White;
            DGVinvestments.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            DGVinvestments.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(237, 236, 235);
            dataGridViewCellStyle5.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle5.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(237, 236, 235);
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            DGVinvestments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            DGVinvestments.ColumnHeadersHeight = 26;
            DGVinvestments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle6.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(134, 171, 217);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            DGVinvestments.DefaultCellStyle = dataGridViewCellStyle6;
            DGVinvestments.Dock = DockStyle.Fill;
            DGVinvestments.EnableHeadersVisualStyles = false;
            DGVinvestments.GridColor = Color.FromArgb(230, 229, 227);
            DGVinvestments.Location = new Point(3, 29);
            DGVinvestments.Name = "DGVinvestments";
            DGVinvestments.RowHeadersVisible = false;
            DGVinvestments.RowTemplate.Height = 24;
            DGVinvestments.Size = new Size(1067, 198);
            DGVinvestments.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(1067, 20);
            panel3.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Right;
            label5.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(970, 0);
            label5.Name = "label5";
            label5.Size = new Size(97, 14);
            label5.TabIndex = 1;
            label5.Text = "Prices in USD";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Left;
            label4.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(99, 14);
            label4.TabIndex = 0;
            label4.Text = "Your portfolio";
            // 
            // panel4
            // 
            panel4.Controls.Add(TotalGainLbl);
            panel4.Controls.Add(CurentValueLbl);
            panel4.Controls.Add(investedLbl);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label6);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 233);
            panel4.Name = "panel4";
            panel4.Size = new Size(1067, 130);
            panel4.TabIndex = 5;
            // 
            // TotalGainLbl
            // 
            TotalGainLbl.AutoSize = true;
            TotalGainLbl.Location = new Point(123, 77);
            TotalGainLbl.Name = "TotalGainLbl";
            TotalGainLbl.Size = new Size(0, 14);
            TotalGainLbl.TabIndex = 5;
            // 
            // CurentValueLbl
            // 
            CurentValueLbl.AutoSize = true;
            CurentValueLbl.Location = new Point(123, 43);
            CurentValueLbl.Name = "CurentValueLbl";
            CurentValueLbl.Size = new Size(0, 14);
            CurentValueLbl.TabIndex = 4;
            // 
            // investedLbl
            // 
            investedLbl.AutoSize = true;
            investedLbl.Location = new Point(123, 12);
            investedLbl.Name = "investedLbl";
            investedLbl.Size = new Size(0, 14);
            investedLbl.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 77);
            label8.Name = "label8";
            label8.Size = new Size(77, 14);
            label8.TabIndex = 2;
            label8.Text = "Total gain: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 43);
            label7.Name = "label7";
            label7.Size = new Size(102, 14);
            label7.TabIndex = 1;
            label7.Text = "Current value: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 12);
            label6.Name = "label6";
            label6.Size = new Size(72, 14);
            label6.TabIndex = 0;
            label6.Text = "Invested: ";
            // 
            // userForm
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 236, 235);
            ClientSize = new Size(1125, 537);
            Controls.Add(panel1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(912, 469);
            Name = "userForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Neretva Bank - Bank Management Software 2026";
            Load += userForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            accountsAndCardsPage.ResumeLayout(false);
            tableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGVaccounts).EndInit();
            ((System.ComponentModel.ISupportInitialize)DGVcards).EndInit();
            investmentsPage.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DGVinvestments).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem accouToolStripMenuItem;
        private ToolStripMenuItem cardsToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton2;
        private ToolStripButton toolStripButton4;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButton3;
        private ToolStripButton toolStripButton5;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel accountCountLabel;
        private ToolStripStatusLabel LogInStatusLBL;
        private Panel panel1;
        private TabControl tabControl1;
        private TabPage accountsAndCardsPage;
        private TabPage investmentsPage;
        private TableLayoutPanel tableLayoutPanel;
        private Panel panel2;
        private Label label2;
        private Label balanceLBL;
        private Label label1;
        private Label label3;
        private DataGridView DGVaccounts;
        private DataGridView DGVcards;
        private DataGridView DGVinvestments;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel3;
        private Label label5;
        private Label label4;
        private Panel panel4;
        private Label label8;
        private Label label7;
        private Label label6;
        private ToolStripButton toolStripButton6;
        private ToolStripButton toolStripButton7;
        private Label investedLbl;
        private Label TotalGainLbl;
        private Label CurentValueLbl;
    }
}
