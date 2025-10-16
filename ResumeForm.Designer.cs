namespace WF_HomeWork_1
{
    partial class ResumeForm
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
            pictureBoxResume = new PictureBox();
            buttonResume = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResume).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxResume
            // 
            pictureBoxResume.Anchor = AnchorStyles.None;
            pictureBoxResume.Image = Properties.Resources.user_resume;
            pictureBoxResume.Location = new Point(42, 73);
            pictureBoxResume.Name = "pictureBoxResume";
            pictureBoxResume.Size = new Size(200, 200);
            pictureBoxResume.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxResume.TabIndex = 0;
            pictureBoxResume.TabStop = false;
            // 
            // buttonResume
            // 
            buttonResume.Anchor = AnchorStyles.None;
            buttonResume.Location = new Point(42, 301);
            buttonResume.Name = "buttonResume";
            buttonResume.Size = new Size(200, 35);
            buttonResume.TabIndex = 1;
            buttonResume.Text = "Показать резюме";
            buttonResume.UseVisualStyleBackColor = true;
            buttonResume.Click += buttonResume_Click;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Bottom;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.Location = new Point(0, 425);
            label1.Name = "label1";
            label1.Size = new Size(316, 36);
            label1.TabIndex = 2;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ResumeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(316, 461);
            Controls.Add(label1);
            Controls.Add(buttonResume);
            Controls.Add(pictureBoxResume);
            KeyPreview = true;
            Name = "ResumeForm";
            Text = "ResumeForm";
            Load += ResumeForm_Load;
            KeyDown += ResumeForm_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBoxResume).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxResume;
        private Button buttonResume;
        private Label label1;
    }
}