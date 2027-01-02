namespace BankManagementSoftware
{
    partial class adminForm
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
            components = new System.ComponentModel.Container();
            TreeNode treeNode1 = new TreeNode("Users", 3, 3);
            TreeNode treeNode2 = new TreeNode("Accounts", 0, 0);
            TreeNode treeNode3 = new TreeNode("Cards", 1, 1);
            TreeNode treeNode4 = new TreeNode("Investments", 2, 2);
            TreeNode treeNode5 = new TreeNode("Bank", new TreeNode[] { treeNode1, treeNode2, treeNode3, treeNode4 });
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(adminForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            usersToolStripMenuItem = new ToolStripMenuItem();
            accountsToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            addUserBTN = new ToolStripButton();
            editBTN = new ToolStripButton();
            deleteBTN = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            refreshBTN = new ToolStripButton();
            logOutBTN = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            userInfoLBL = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            panel1 = new Panel();
            splitContainer1 = new SplitContainer();
            treeDatabase = new TreeView();
            imageList1 = new ImageList(components);
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvUsers = new DataGridView();
            panel2 = new Panel();
            selectionLBL = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            userInfoBox = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            investmentsCountLBL = new Label();
            cardsCountLBL = new Label();
            totalBalanceLBL = new Label();
            memberSinceLBL = new Label();
            dateOfBirthLBL = new Label();
            PhoneLBL = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            lockAccountBTN = new Button();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panel2.SuspendLayout();
            userInfoBox.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, usersToolStripMenuItem, accountsToolStripMenuItem, reportsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1109, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // usersToolStripMenuItem
            // 
            usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            usersToolStripMenuItem.Size = new Size(47, 20);
            usersToolStripMenuItem.Text = "&Users";
            // 
            // accountsToolStripMenuItem
            // 
            accountsToolStripMenuItem.Name = "accountsToolStripMenuItem";
            accountsToolStripMenuItem.Size = new Size(69, 20);
            accountsToolStripMenuItem.Text = "&Accounts";
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(59, 20);
            reportsToolStripMenuItem.Text = "&Reports";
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
            toolStrip1.Items.AddRange(new ToolStripItem[] { addUserBTN, editBTN, deleteBTN, toolStripSeparator1, refreshBTN, logOutBTN });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(6, 4, 6, 4);
            toolStrip1.RenderMode = ToolStripRenderMode.System;
            toolStrip1.Size = new Size(1109, 54);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // addUserBTN
            // 
            addUserBTN.Image = Properties.Resources.add_user_24;
            addUserBTN.ImageTransparentColor = Color.Magenta;
            addUserBTN.Name = "addUserBTN";
            addUserBTN.Size = new Size(59, 43);
            addUserBTN.Text = "Add User";
            addUserBTN.TextImageRelation = TextImageRelation.ImageAboveText;
            addUserBTN.Click += addUserBTN_Click;
            // 
            // editBTN
            // 
            editBTN.Image = Properties.Resources.edit_24;
            editBTN.ImageTransparentColor = Color.Magenta;
            editBTN.Name = "editBTN";
            editBTN.Size = new Size(31, 43);
            editBTN.Text = "Edit";
            editBTN.TextImageRelation = TextImageRelation.ImageAboveText;
            editBTN.Click += editBTN_Click;
            // 
            // deleteBTN
            // 
            deleteBTN.Image = Properties.Resources.delete_24;
            deleteBTN.ImageTransparentColor = Color.Magenta;
            deleteBTN.Name = "deleteBTN";
            deleteBTN.Size = new Size(44, 43);
            deleteBTN.Text = "Delete";
            deleteBTN.TextImageRelation = TextImageRelation.ImageAboveText;
            deleteBTN.Click += deleteBTN_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 46);
            // 
            // refreshBTN
            // 
            refreshBTN.Image = Properties.Resources.refresh_24;
            refreshBTN.ImageTransparentColor = Color.Magenta;
            refreshBTN.Name = "refreshBTN";
            refreshBTN.Size = new Size(50, 43);
            refreshBTN.Text = "Refresh";
            refreshBTN.TextImageRelation = TextImageRelation.ImageAboveText;
            refreshBTN.Click += refreshBTN_Click;
            // 
            // logOutBTN
            // 
            logOutBTN.Alignment = ToolStripItemAlignment.Right;
            logOutBTN.Image = Properties.Resources.log_out_24;
            logOutBTN.ImageTransparentColor = Color.Magenta;
            logOutBTN.Name = "logOutBTN";
            logOutBTN.Size = new Size(54, 43);
            logOutBTN.Text = "Log Out";
            logOutBTN.TextImageRelation = TextImageRelation.ImageAboveText;
            logOutBTN.Click += logOutBTN_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { userInfoLBL, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 476);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1109, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // userInfoLBL
            // 
            userInfoLBL.Name = "userInfoLBL";
            userInfoLBL.Size = new Size(830, 17);
            userInfoLBL.Spring = true;
            userInfoLBL.Text = "0 users - 0 locked";
            userInfoLBL.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(264, 17);
            toolStripStatusLabel2.Text = "Bank Management Software 2026 - Logged in as ";
            // 
            // panel1
            // 
            panel1.Controls.Add(splitContainer1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 78);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(1109, 398);
            panel1.TabIndex = 3;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(10, 10);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(treeDatabase);
            splitContainer1.Panel1MinSize = 150;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tableLayoutPanel1);
            splitContainer1.Size = new Size(1089, 378);
            splitContainer1.SplitterDistance = 190;
            splitContainer1.SplitterWidth = 8;
            splitContainer1.TabIndex = 0;
            // 
            // treeDatabase
            // 
            treeDatabase.BorderStyle = BorderStyle.FixedSingle;
            treeDatabase.Dock = DockStyle.Fill;
            treeDatabase.FullRowSelect = true;
            treeDatabase.HideSelection = false;
            treeDatabase.ImageIndex = 4;
            treeDatabase.ImageList = imageList1;
            treeDatabase.ItemHeight = 22;
            treeDatabase.Location = new Point(0, 0);
            treeDatabase.Name = "treeDatabase";
            treeNode1.ImageIndex = 3;
            treeNode1.Name = "nodeUsers";
            treeNode1.SelectedImageIndex = 3;
            treeNode1.Text = "Users";
            treeNode2.ImageIndex = 0;
            treeNode2.Name = "nodeAccounts";
            treeNode2.SelectedImageIndex = 0;
            treeNode2.Text = "Accounts";
            treeNode3.ImageIndex = 1;
            treeNode3.Name = "nodeCards";
            treeNode3.SelectedImageIndex = 1;
            treeNode3.Text = "Cards";
            treeNode4.ImageIndex = 2;
            treeNode4.Name = "nodeInvestments";
            treeNode4.SelectedImageIndex = 2;
            treeNode4.Text = "Investments";
            treeNode5.ImageKey = "neretva_icon_16.png";
            treeNode5.Name = "nodeBank";
            treeNode5.SelectedImageIndex = 4;
            treeNode5.Text = "Bank";
            treeDatabase.Nodes.AddRange(new TreeNode[] { treeNode5 });
            treeDatabase.SelectedImageIndex = 0;
            treeDatabase.ShowLines = false;
            treeDatabase.Size = new Size(190, 378);
            treeDatabase.TabIndex = 0;
            treeDatabase.AfterSelect += treeDatabase_AfterSelect;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "tree_accounts_16.png");
            imageList1.Images.SetKeyName(1, "tree_cards_16.png");
            imageList1.Images.SetKeyName(2, "tree_investments_16.png");
            imageList1.Images.SetKeyName(3, "tree_users_16.png");
            imageList1.Images.SetKeyName(4, "neretva_icon_16.png");
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(dgvUsers, 0, 1);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(userInfoBox, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            tableLayoutPanel1.Size = new Size(891, 378);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvUsers
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(242, 241, 241);
            dgvUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(237, 236, 235);
            dataGridViewCellStyle2.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(237, 236, 235);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvUsers.ColumnHeadersHeight = 26;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle3.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(134, 171, 217);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvUsers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(230, 229, 227);
            dgvUsers.Location = new Point(3, 37);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 24;
            dgvUsers.Size = new Size(885, 208);
            dgvUsers.TabIndex = 3;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // panel2
            // 
            panel2.Controls.Add(selectionLBL);
            panel2.Controls.Add(flowLayoutPanel1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(885, 28);
            panel2.TabIndex = 0;
            // 
            // selectionLBL
            // 
            selectionLBL.AutoSize = true;
            selectionLBL.Dock = DockStyle.Left;
            selectionLBL.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            selectionLBL.Location = new Point(0, 0);
            selectionLBL.Name = "selectionLBL";
            selectionLBL.Padding = new Padding(0, 8, 0, 0);
            selectionLBL.Size = new Size(45, 22);
            selectionLBL.TabIndex = 0;
            selectionLBL.Text = "Users";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.Dock = DockStyle.Right;
            flowLayoutPanel1.Location = new Point(885, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(0, 28);
            flowLayoutPanel1.TabIndex = 1;
            flowLayoutPanel1.WrapContents = false;
            // 
            // userInfoBox
            // 
            userInfoBox.Controls.Add(tableLayoutPanel2);
            userInfoBox.Dock = DockStyle.Fill;
            userInfoBox.Location = new Point(0, 256);
            userInfoBox.Margin = new Padding(0, 8, 0, 0);
            userInfoBox.Name = "userInfoBox";
            userInfoBox.Padding = new Padding(10, 6, 10, 6);
            userInfoBox.Size = new Size(891, 122);
            userInfoBox.TabIndex = 4;
            userInfoBox.TabStop = false;
            userInfoBox.Text = "Selected user: -";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel2.Controls.Add(investmentsCountLBL, 2, 1);
            tableLayoutPanel2.Controls.Add(cardsCountLBL, 1, 1);
            tableLayoutPanel2.Controls.Add(totalBalanceLBL, 0, 1);
            tableLayoutPanel2.Controls.Add(memberSinceLBL, 2, 0);
            tableLayoutPanel2.Controls.Add(dateOfBirthLBL, 1, 0);
            tableLayoutPanel2.Controls.Add(PhoneLBL, 0, 0);
            tableLayoutPanel2.Controls.Add(flowLayoutPanel2, 2, 2);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(10, 21);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            tableLayoutPanel2.Size = new Size(871, 95);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // investmentsCountLBL
            // 
            investmentsCountLBL.AutoSize = true;
            investmentsCountLBL.Location = new Point(583, 24);
            investmentsCountLBL.Name = "investmentsCountLBL";
            investmentsCountLBL.Size = new Size(95, 14);
            investmentsCountLBL.TabIndex = 5;
            investmentsCountLBL.Text = "Investments: ";
            // 
            // cardsCountLBL
            // 
            cardsCountLBL.AutoSize = true;
            cardsCountLBL.Location = new Point(293, 24);
            cardsCountLBL.Name = "cardsCountLBL";
            cardsCountLBL.Size = new Size(53, 14);
            cardsCountLBL.TabIndex = 4;
            cardsCountLBL.Text = "Cards: ";
            // 
            // totalBalanceLBL
            // 
            totalBalanceLBL.AutoSize = true;
            totalBalanceLBL.Location = new Point(3, 24);
            totalBalanceLBL.Name = "totalBalanceLBL";
            totalBalanceLBL.Size = new Size(99, 14);
            totalBalanceLBL.TabIndex = 3;
            totalBalanceLBL.Text = "Total balance: ";
            // 
            // memberSinceLBL
            // 
            memberSinceLBL.AutoSize = true;
            memberSinceLBL.Location = new Point(583, 0);
            memberSinceLBL.Name = "memberSinceLBL";
            memberSinceLBL.Size = new Size(102, 14);
            memberSinceLBL.TabIndex = 2;
            memberSinceLBL.Text = "Member since: ";
            // 
            // dateOfBirthLBL
            // 
            dateOfBirthLBL.AutoSize = true;
            dateOfBirthLBL.Location = new Point(293, 0);
            dateOfBirthLBL.Name = "dateOfBirthLBL";
            dateOfBirthLBL.Size = new Size(95, 14);
            dateOfBirthLBL.TabIndex = 1;
            dateOfBirthLBL.Text = "Date of Birth: ";
            // 
            // PhoneLBL
            // 
            PhoneLBL.AutoSize = true;
            PhoneLBL.Location = new Point(3, 0);
            PhoneLBL.Name = "PhoneLBL";
            PhoneLBL.Size = new Size(56, 14);
            PhoneLBL.TabIndex = 0;
            PhoneLBL.Text = "Phone: ";
            // 
            // flowLayoutPanel2
            // 
            tableLayoutPanel2.SetColumnSpan(flowLayoutPanel2, 3);
            flowLayoutPanel2.Controls.Add(lockAccountBTN);
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel2.Location = new Point(3, 59);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(865, 33);
            flowLayoutPanel2.TabIndex = 6;
            // 
            // lockAccountBTN
            // 
            lockAccountBTN.Location = new Point(728, 3);
            lockAccountBTN.Name = "lockAccountBTN";
            lockAccountBTN.Size = new Size(134, 30);
            lockAccountBTN.TabIndex = 1;
            lockAccountBTN.Text = "Lock Account";
            lockAccountBTN.UseVisualStyleBackColor = true;
            lockAccountBTN.Click += lockAccountBTN_Click;
            // 
            // adminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 236, 235);
            ClientSize = new Size(1109, 498);
            Controls.Add(panel1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(912, 469);
            Name = "adminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Neretva Bank Administration - Bank Management Software 2026";
            Load += adminForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            userInfoBox.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem usersToolStripMenuItem;
        private ToolStripMenuItem accountsToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton addUserBTN;
        private ToolStripButton editBTN;
        private ToolStripButton deleteBTN;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton refreshBTN;
        private ToolStripButton logOutBTN;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel userInfoLBL;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private Panel panel1;
        private SplitContainer splitContainer1;
        private TreeView treeDatabase;
        private ImageList imageList1;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private Label selectionLBL;
        private FlowLayoutPanel flowLayoutPanel1;
        private DataGridView dgvUsers;
        private GroupBox userInfoBox;
        private TableLayoutPanel tableLayoutPanel2;
        private Label cardsCountLBL;
        private Label totalBalanceLBL;
        private Label dateOfBirthLBL;
        private Label PhoneLBL;
        private Label investmentsCountLBL;
        private Label memberSinceLBL;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button lockAccountBTN;
    }
}