namespace WF_HomeWork_1
{
    partial class LoginForm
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
            panel1 = new Panel();
            exitButton = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            loginField = new TextBox();
            passwordField = new TextBox();
            pictureBox2 = new PictureBox();
            entranceButton = new Button();
            timerLabel = new Label();
            lockedTimer = new System.Windows.Forms.Timer(components);
            clearButton = new Button();
            pictureBox3 = new PictureBox();
            labelShowPassword = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gold;
            panel1.Controls.Add(exitButton);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(367, 100);
            panel1.TabIndex = 0;
            // 
            // exitButton
            // 
            exitButton.Cursor = Cursors.Hand;
            exitButton.FlatAppearance.BorderSize = 0;
            exitButton.FlatStyle = FlatStyle.Flat;
            exitButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            exitButton.Location = new Point(343, 0);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(24, 23);
            exitButton.TabIndex = 1;
            exitButton.Text = "X";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Sitka Subheading", 24F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(367, 100);
            label1.TabIndex = 0;
            label1.Text = "Авторизация";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.MouseDown += label1_MouseDown;
            label1.MouseMove += label1_MouseMove;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.user;
            pictureBox1.Location = new Point(12, 155);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(41, 41);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // loginField
            // 
            loginField.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            loginField.Font = new Font("Times New Roman", 22F, FontStyle.Regular, GraphicsUnit.Point, 204);
            loginField.Location = new Point(74, 155);
            loginField.Name = "loginField";
            loginField.Size = new Size(219, 41);
            loginField.TabIndex = 2;
            // 
            // passwordField
            // 
            passwordField.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            passwordField.Font = new Font("Times New Roman", 22F, FontStyle.Regular, GraphicsUnit.Point, 204);
            passwordField.Location = new Point(74, 217);
            passwordField.Name = "passwordField";
            passwordField.PasswordChar = '*';
            passwordField.Size = new Size(219, 41);
            passwordField.TabIndex = 4;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources._lock;
            pictureBox2.Location = new Point(12, 217);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(41, 41);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // entranceButton
            // 
            entranceButton.BackColor = Color.DarkGray;
            entranceButton.Cursor = Cursors.Hand;
            entranceButton.FlatAppearance.BorderSize = 0;
            entranceButton.FlatAppearance.MouseDownBackColor = SystemColors.Info;
            entranceButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            entranceButton.FlatStyle = FlatStyle.Flat;
            entranceButton.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            entranceButton.ImageAlign = ContentAlignment.TopCenter;
            entranceButton.Location = new Point(74, 335);
            entranceButton.Name = "entranceButton";
            entranceButton.RightToLeft = RightToLeft.No;
            entranceButton.Size = new Size(219, 35);
            entranceButton.TabIndex = 5;
            entranceButton.Text = "Войти";
            entranceButton.UseVisualStyleBackColor = false;
            entranceButton.Click += entranceButton_Click;
            // 
            // timerLabel
            // 
            timerLabel.Font = new Font("Arial Narrow", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            timerLabel.Location = new Point(74, 114);
            timerLabel.Name = "timerLabel";
            timerLabel.Size = new Size(219, 22);
            timerLabel.TabIndex = 6;
            // 
            // lockedTimer
            // 
            lockedTimer.Interval = 1000;
            lockedTimer.Tick += lockedTimer_Tick;
            // 
            // clearButton
            // 
            clearButton.BackColor = Color.DarkGray;
            clearButton.Cursor = Cursors.Hand;
            clearButton.FlatAppearance.BorderSize = 0;
            clearButton.FlatAppearance.MouseDownBackColor = SystemColors.Info;
            clearButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            clearButton.ImageAlign = ContentAlignment.TopCenter;
            clearButton.Location = new Point(74, 276);
            clearButton.Name = "clearButton";
            clearButton.RightToLeft = RightToLeft.No;
            clearButton.Size = new Size(219, 35);
            clearButton.TabIndex = 7;
            clearButton.Text = "Очистить поля";
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Click += clearButton_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.password_show;
            pictureBox3.Location = new Point(299, 226);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(32, 22);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            pictureBox3.MouseDown += pictureBox3_MouseDown;
            pictureBox3.MouseEnter += pictureBox3_MouseEnter;
            pictureBox3.MouseLeave += pictureBox3_MouseLeave;
            pictureBox3.MouseUp += pictureBox3_MouseUp;
            // 
            // labelShowPassword
            // 
            labelShowPassword.Font = new Font("Times New Roman", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 204);
            labelShowPassword.Location = new Point(310, 181);
            labelShowPassword.Name = "labelShowPassword";
            labelShowPassword.Size = new Size(57, 42);
            labelShowPassword.TabIndex = 9;
            labelShowPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(367, 395);
            Controls.Add(labelShowPassword);
            Controls.Add(pictureBox3);
            Controls.Add(clearButton);
            Controls.Add(timerLabel);
            Controls.Add(entranceButton);
            Controls.Add(passwordField);
            Controls.Add(pictureBox2);
            Controls.Add(loginField);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            Name = "LoginForm";
            RightToLeftLayout = true;
            Text = "LoginForm";
            Shown += LoginForm_Shown;
            KeyDown += LoginForm_KeyDown;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private TextBox loginField;
        private TextBox passwordField;
        private PictureBox pictureBox2;
        private Button entranceButton;
        private Button exitButton;
        private Label timerLabel;
        private System.Windows.Forms.Timer lockedTimer;
        private Button clearButton;
        private PictureBox pictureBox3;
        private Label labelShowPassword;
    }
}