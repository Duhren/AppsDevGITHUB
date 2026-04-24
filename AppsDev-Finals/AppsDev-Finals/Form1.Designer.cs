using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AppsDev_Finals
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));
            heroPanel = new Panel();
            button2 = new Button();
            button1 = new Button();
            btnSignUp = new Button();
            label3 = new Label();
            btnLogin = new Button();
            pictureBoxLogo = new PictureBox();
            labelSubtitle = new Label();
            labelTitle = new Label();
            heroPanel.SuspendLayout();
            ((ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // heroPanel
            // 
            heroPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            heroPanel.BackColor = Color.FromArgb(250, 250, 250);
            heroPanel.BackgroundImageLayout = ImageLayout.Stretch;
            heroPanel.Controls.Add(button2);
            heroPanel.Controls.Add(button1);
            heroPanel.Controls.Add(btnSignUp);
            heroPanel.Controls.Add(label3);
            heroPanel.Controls.Add(btnLogin);
            heroPanel.Controls.Add(pictureBoxLogo);
            heroPanel.Controls.Add(labelSubtitle);
            heroPanel.Controls.Add(labelTitle);
            heroPanel.Location = new Point(104, 89);
            heroPanel.Name = "heroPanel";
            heroPanel.Padding = new Padding(24);
            heroPanel.Size = new Size(813, 475);
            heroPanel.TabIndex = 0;
            heroPanel.Paint += heroPanel_Paint;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F);
            button2.ForeColor = Color.FromArgb(45, 45, 48);
            button2.Location = new Point(180, 419);
            button2.Name = "button2";
            button2.Size = new Size(113, 38);
            button2.TabIndex = 7;
            button2.Text = "ABOUT\r\n";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.BackgroundImageLayout = ImageLayout.Center;
            button1.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F);
            button1.ForeColor = Color.FromArgb(45, 45, 48);
            button1.Location = new Point(41, 419);
            button1.Name = "button1";
            button1.Size = new Size(113, 38);
            button1.TabIndex = 6;
            button1.Text = "CONTACT";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.White;
            btnSignUp.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnSignUp.FlatStyle = FlatStyle.Flat;
            btnSignUp.Font = new Font("Segoe UI", 10F);
            btnSignUp.ForeColor = Color.FromArgb(45, 45, 48);
            btnSignUp.Location = new Point(561, 363);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(160, 48);
            btnSignUp.TabIndex = 4;
            btnSignUp.Text = "Sign up";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += button2_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(626, 323);
            label3.Name = "label3";
            label3.Size = new Size(31, 23);
            label3.TabIndex = 5;
            label3.Text = "or";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            label3.Click += label3_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(255, 140, 0);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(561, 256);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(160, 48);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += button1_Click;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackgroundImage = (Image)resources.GetObject("pictureBoxLogo.BackgroundImage");
            pictureBoxLogo.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxLogo.Location = new Point(547, 44);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(188, 201);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            pictureBoxLogo.Click += pictureBoxLogo_Click;
            // 
            // labelSubtitle
            // 
            labelSubtitle.BackColor = Color.Transparent;
            labelSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(80, 80, 80);
            labelSubtitle.Location = new Point(94, 190);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(383, 124);
            labelSubtitle.TabIndex = 2;
            labelSubtitle.Text = "Order from local restaurants, track deliveries in real time, and pay securely. Fast delivery, clear pricing, and friendly support.";
            labelSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("Showcard Gothic", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(45, 45, 48);
            labelTitle.Location = new Point(50, 44);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(359, 118);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "Food Trip at \r\nHome";
            labelTitle.Click += labelTitle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1022, 671);
            Controls.Add(heroPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "Food Trip at Home";
            Load += Form1_Load;
            heroPanel.ResumeLayout(false);
            heroPanel.PerformLayout();
            ((ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel heroPanel;
        private Label labelTitle;
        private Label labelSubtitle;
        private Button btnLogin;
        private Button btnSignUp;
        private PictureBox pictureBoxLogo;
        private Label label3;
        private Button button2;
        private Button button1;
    }
}
