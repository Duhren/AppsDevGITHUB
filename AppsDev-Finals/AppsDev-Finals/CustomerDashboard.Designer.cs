using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AppsDev_Finals
{
    partial class CustomerDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(CustomerDashboard));
            panelSidebar = new Panel();
            btnLogout = new Button();
            btnOrders = new Button();
            btnMenu = new Button();
            btnProfile = new Button();
            panelHeader = new Panel();
            labelTitle = new Label();
            labelWelcome = new Label();
            panelMain = new Panel();
            panelTopControls = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            flowMenu = new FlowLayoutPanel();
            profileGroup = new GroupBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            label1 = new Label();
            button1 = new Button();
            button3 = new Button();
            button2 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            label2 = new Label();
            label3 = new Label();
            groupBox4 = new GroupBox();
            pictureBox4 = new PictureBox();
            button7 = new Button();
            button8 = new Button();
            label4 = new Label();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            panelMain.SuspendLayout();
            panelTopControls.SuspendLayout();
            flowMenu.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((ISupportInitialize)pictureBox1).BeginInit();
            ((ISupportInitialize)pictureBox2).BeginInit();
            ((ISupportInitialize)pictureBox3).BeginInit();
            groupBox4.SuspendLayout();
            ((ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(45, 45, 48);
            panelSidebar.BackgroundImage = (Image)resources.GetObject("panelSidebar.BackgroundImage");
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(btnOrders);
            panelSidebar.Controls.Add(btnMenu);
            panelSidebar.Controls.Add(btnProfile);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(180, 680);
            panelSidebar.TabIndex = 2;
            // 
            // btnLogout
            // 
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 185);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(180, 45);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.Click += btnLogout_Click;
            // 
            // btnOrders
            // 
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.ForeColor = Color.White;
            btnOrders.Location = new Point(0, 130);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(180, 45);
            btnOrders.TabIndex = 1;
            btnOrders.Text = "Orders";
            btnOrders.Click += btnOrders_Click;
            // 
            // btnMenu
            // 
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(0, 75);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(180, 45);
            btnMenu.TabIndex = 2;
            btnMenu.Text = "Menu";
            btnMenu.Click += btnMenu_Click;
            // 
            // btnProfile
            // 
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.ForeColor = Color.White;
            btnProfile.Location = new Point(0, 20);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(180, 45);
            btnProfile.TabIndex = 3;
            btnProfile.Text = "Profile";
            btnProfile.Click += btnProfile_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Orange;
            panelHeader.BackgroundImage = Properties.Resources.food_and_drink_pattern_background_vector;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Controls.Add(labelWelcome);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(180, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(920, 80);
            panelHeader.TabIndex = 1;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.BorderStyle = BorderStyle.Fixed3D;
            labelTitle.Font = new Font("Tempus Sans ITC", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(264, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(316, 47);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Food Trip at Home";
            labelTitle.Click += labelTitle_Click;
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.BorderStyle = BorderStyle.Fixed3D;
            labelWelcome.Font = new Font("Segoe UI Historic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelWelcome.ForeColor = Color.White;
            labelWelcome.Location = new Point(12, 9);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(179, 27);
            labelWelcome.TabIndex = 1;
            labelWelcome.Text = "Welcome, Customer!";
            labelWelcome.Click += labelWelcome_Click;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(panelTopControls);
            panelMain.Controls.Add(flowMenu);
            panelMain.Controls.Add(profileGroup);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(180, 80);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(12);
            panelMain.Size = new Size(920, 600);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // panelTopControls
            // 
            panelTopControls.Controls.Add(txtSearch);
            panelTopControls.Controls.Add(btnSearch);
            panelTopControls.Dock = DockStyle.Top;
            panelTopControls.Location = new Point(12, 12);
            panelTopControls.Name = "panelTopControls";
            panelTopControls.Padding = new Padding(0, 8, 0, 0);
            panelTopControls.Size = new Size(637, 50);
            panelTopControls.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(4, 11);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search menu (e.g., pizza, burger)";
            txtSearch.Size = new Size(350, 27);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(360, 11);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 28);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            // 
            // flowMenu
            // 
            flowMenu.AutoScroll = true;
            flowMenu.Controls.Add(groupBox1);
            flowMenu.Controls.Add(groupBox2);
            flowMenu.Controls.Add(groupBox3);
            flowMenu.Controls.Add(groupBox4);
            flowMenu.Location = new Point(12, 45);
            flowMenu.Name = "flowMenu";
            flowMenu.Padding = new Padding(6);
            flowMenu.Size = new Size(631, 543);
            flowMenu.TabIndex = 1;
            flowMenu.Paint += flowMenu_Paint;
            // 
            // profileGroup
            // 
            profileGroup.Dock = DockStyle.Right;
            profileGroup.Location = new Point(649, 12);
            profileGroup.Name = "profileGroup";
            profileGroup.Padding = new Padding(8);
            profileGroup.Size = new Size(259, 576);
            profileGroup.TabIndex = 3;
            profileGroup.TabStop = false;
            profileGroup.Text = "Added to Cart";
            profileGroup.Visible = false;
            profileGroup.Enter += profileGroup_Enter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Location = new Point(9, 9);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(195, 233);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(210, 9);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 233);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Enter += groupBox2_Enter;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(pictureBox3);
            groupBox3.Controls.Add(button5);
            groupBox3.Controls.Add(button6);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(416, 9);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(204, 233);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(6, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(183, 138);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(6, 16);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(188, 138);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click_1;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(6, 16);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(188, 138);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 157);
            label1.Name = "label1";
            label1.Size = new Size(174, 60);
            label1.TabIndex = 3;
            label1.Text = "Desuyo's Special Burger\r\nPrice: 269$\r\n\r\n";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 255, 128);
            button1.Location = new Point(6, 198);
            button1.Name = "button1";
            button1.Size = new Size(83, 29);
            button1.TabIndex = 4;
            button1.Text = "Buy";
            button1.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 192, 128);
            button3.Location = new Point(95, 198);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 5;
            button3.Text = "Add to cart";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 255, 128);
            button2.Location = new Point(11, 198);
            button2.Name = "button2";
            button2.Size = new Size(83, 29);
            button2.TabIndex = 5;
            button2.Text = "Buy";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 192, 128);
            button4.Location = new Point(100, 198);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 6;
            button4.Text = "Add to cart";
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(128, 255, 128);
            button5.Location = new Point(6, 198);
            button5.Name = "button5";
            button5.Size = new Size(92, 29);
            button5.TabIndex = 6;
            button5.Text = "Buy";
            button5.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(255, 192, 128);
            button6.Location = new Point(104, 198);
            button6.Name = "button6";
            button6.Size = new Size(94, 29);
            button6.TabIndex = 7;
            button6.Text = "Add to cart";
            button6.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 157);
            label2.Name = "label2";
            label2.Size = new Size(174, 60);
            label2.TabIndex = 4;
            label2.Text = "Desuyo's Special Burger\r\nPrice: 269$\r\n\r\n";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 157);
            label3.Name = "label3";
            label3.Size = new Size(174, 60);
            label3.TabIndex = 5;
            label3.Text = "Desuyo's Special Burger\r\nPrice: 269$\r\n\r\n";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(pictureBox4);
            groupBox4.Controls.Add(button7);
            groupBox4.Controls.Add(button8);
            groupBox4.Controls.Add(label4);
            groupBox4.Location = new Point(9, 248);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(200, 233);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = (Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(6, 16);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(188, 138);
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(128, 255, 128);
            button7.Location = new Point(11, 198);
            button7.Name = "button7";
            button7.Size = new Size(83, 29);
            button7.TabIndex = 5;
            button7.Text = "Buy";
            button7.UseVisualStyleBackColor = false;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(255, 192, 128);
            button8.Location = new Point(100, 198);
            button8.Name = "button8";
            button8.Size = new Size(94, 29);
            button8.TabIndex = 6;
            button8.Text = "Add to cart";
            button8.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(0, 157);
            label4.Name = "label4";
            label4.Size = new Size(174, 60);
            label4.TabIndex = 4;
            label4.Text = "Desuyo's Special Burger\r\nPrice: 269$\r\n\r\n";
            // 
            // CustomerDashboard
            // 
            ClientSize = new Size(1100, 680);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Name = "CustomerDashboard";
            Text = "Customer Dashboard";
            Load += CustomerDashboard_Load_1;
            panelSidebar.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelMain.ResumeLayout(false);
            panelTopControls.ResumeLayout(false);
            panelTopControls.PerformLayout();
            flowMenu.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((ISupportInitialize)pictureBox1).EndInit();
            ((ISupportInitialize)pictureBox2).EndInit();
            ((ISupportInitialize)pictureBox3).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Button btnProfile;
        private Button btnMenu;
        private Button btnOrders;
        private Button btnLogout;

        private Panel panelHeader;
        private Label labelTitle;
        private Label labelWelcome;

        private Panel panelMain;
        private Panel panelTopControls;
        private TextBox txtSearch;
        private Button btnSearch;

        private FlowLayoutPanel flowMenu;
        private GroupBox profileGroup;
        private GroupBox groupBox1;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private PictureBox pictureBox2;
        private GroupBox groupBox3;
        private PictureBox pictureBox3;
        private Label label1;
        private Button button3;
        private Button button1;
        private Button button2;
        private Button button4;
        private Label label2;
        private Button button5;
        private Button button6;
        private Label label3;
        private GroupBox groupBox4;
        private PictureBox pictureBox4;
        private Button button7;
        private Button button8;
        private Label label4;
    }
}