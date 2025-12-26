namespace Tyuiu.EgorovAD.Sprint7.Project.V9
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panelUp_EAD = new Panel();
            buttonAbout = new Button();
            buttonReset_EAD = new Button();
            buttonSave_EAD = new Button();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            buttonLoad_EAD = new Button();
            panelDown_EAD = new Panel();
            buttonRight_EAD = new Button();
            buttonLeft_EAD = new Button();
            textBoxSearch_EAD = new TextBox();
            buttonSearch_EAD = new Button();
            panelCenter_EAD = new Panel();
            groupBoxTex_EAD = new GroupBox();
            dataGridViewBase_EAD = new DataGridView();
            openFileDialogMain_EAD = new OpenFileDialog();
            saveFileDialogMain_EAD = new SaveFileDialog();
            panelUp_EAD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelDown_EAD.SuspendLayout();
            panelCenter_EAD.SuspendLayout();
            groupBoxTex_EAD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBase_EAD).BeginInit();
            SuspendLayout();
            // 
            // panelUp_EAD
            // 
            panelUp_EAD.BackColor = SystemColors.ActiveCaption;
            panelUp_EAD.Controls.Add(buttonAbout);
            panelUp_EAD.Controls.Add(buttonReset_EAD);
            panelUp_EAD.Controls.Add(buttonSave_EAD);
            panelUp_EAD.Controls.Add(pictureBox2);
            panelUp_EAD.Controls.Add(pictureBox1);
            panelUp_EAD.Controls.Add(buttonLoad_EAD);
            panelUp_EAD.Dock = DockStyle.Top;
            panelUp_EAD.Location = new Point(0, 0);
            panelUp_EAD.Name = "panelUp_EAD";
            panelUp_EAD.Size = new Size(800, 77);
            panelUp_EAD.TabIndex = 0;
            // 
            // buttonAbout
            // 
            buttonAbout.Anchor = AnchorStyles.Right;
            buttonAbout.Image = (Image)resources.GetObject("buttonAbout.Image");
            buttonAbout.Location = new Point(719, 3);
            buttonAbout.Name = "buttonAbout";
            buttonAbout.Size = new Size(75, 70);
            buttonAbout.TabIndex = 5;
            buttonAbout.UseVisualStyleBackColor = true;
            buttonAbout.Click += buttonAbout_Click;
            // 
            // buttonReset_EAD
            // 
            buttonReset_EAD.Enabled = false;
            buttonReset_EAD.Image = (Image)resources.GetObject("buttonReset_EAD.Image");
            buttonReset_EAD.Location = new Point(176, 12);
            buttonReset_EAD.Name = "buttonReset_EAD";
            buttonReset_EAD.Size = new Size(50, 45);
            buttonReset_EAD.TabIndex = 4;
            buttonReset_EAD.UseVisualStyleBackColor = true;
            buttonReset_EAD.Click += buttonReset_EAD_Click;
            // 
            // buttonSave_EAD
            // 
            buttonSave_EAD.Location = new Point(44, 39);
            buttonSave_EAD.Name = "buttonSave_EAD";
            buttonSave_EAD.Size = new Size(112, 35);
            buttonSave_EAD.TabIndex = 3;
            buttonSave_EAD.Text = "Сохранить файл";
            buttonSave_EAD.UseVisualStyleBackColor = true;
            buttonSave_EAD.Click += buttonSave_EAD_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 39);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 35);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = Properties.Resources.result_i;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 35);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // buttonLoad_EAD
            // 
            buttonLoad_EAD.ForeColor = SystemColors.ActiveCaptionText;
            buttonLoad_EAD.Location = new Point(44, 3);
            buttonLoad_EAD.Name = "buttonLoad_EAD";
            buttonLoad_EAD.Size = new Size(112, 35);
            buttonLoad_EAD.TabIndex = 0;
            buttonLoad_EAD.Text = "Выбрать файл";
            buttonLoad_EAD.UseVisualStyleBackColor = true;
            buttonLoad_EAD.Click += buttonLoad_EAD_Click;
            // 
            // panelDown_EAD
            // 
            panelDown_EAD.BackColor = SystemColors.ActiveCaption;
            panelDown_EAD.Controls.Add(buttonRight_EAD);
            panelDown_EAD.Controls.Add(buttonLeft_EAD);
            panelDown_EAD.Controls.Add(textBoxSearch_EAD);
            panelDown_EAD.Controls.Add(buttonSearch_EAD);
            panelDown_EAD.Dock = DockStyle.Bottom;
            panelDown_EAD.Location = new Point(0, 382);
            panelDown_EAD.Name = "panelDown_EAD";
            panelDown_EAD.Size = new Size(800, 68);
            panelDown_EAD.TabIndex = 1;
            // 
            // buttonRight_EAD
            // 
            buttonRight_EAD.Anchor = AnchorStyles.Right;
            buttonRight_EAD.Image = (Image)resources.GetObject("buttonRight_EAD.Image");
            buttonRight_EAD.Location = new Point(719, 6);
            buttonRight_EAD.Name = "buttonRight_EAD";
            buttonRight_EAD.Size = new Size(55, 50);
            buttonRight_EAD.TabIndex = 3;
            buttonRight_EAD.UseVisualStyleBackColor = true;
            buttonRight_EAD.Click += buttonRight_EAD_Click;
            // 
            // buttonLeft_EAD
            // 
            buttonLeft_EAD.Anchor = AnchorStyles.Right;
            buttonLeft_EAD.Image = (Image)resources.GetObject("buttonLeft_EAD.Image");
            buttonLeft_EAD.Location = new Point(658, 6);
            buttonLeft_EAD.Name = "buttonLeft_EAD";
            buttonLeft_EAD.Size = new Size(55, 50);
            buttonLeft_EAD.TabIndex = 2;
            buttonLeft_EAD.UseVisualStyleBackColor = true;
            buttonLeft_EAD.Click += buttonLeft_EAD_Click;
            // 
            // textBoxSearch_EAD
            // 
            textBoxSearch_EAD.Location = new Point(108, 19);
            textBoxSearch_EAD.Multiline = true;
            textBoxSearch_EAD.Name = "textBoxSearch_EAD";
            textBoxSearch_EAD.Size = new Size(118, 37);
            textBoxSearch_EAD.TabIndex = 1;
            // 
            // buttonSearch_EAD
            // 
            buttonSearch_EAD.Location = new Point(3, 19);
            buttonSearch_EAD.Name = "buttonSearch_EAD";
            buttonSearch_EAD.Size = new Size(99, 37);
            buttonSearch_EAD.TabIndex = 0;
            buttonSearch_EAD.Text = "Поиск";
            buttonSearch_EAD.UseVisualStyleBackColor = true;
            buttonSearch_EAD.Click += buttonSearch_EAD_Click;
            // 
            // panelCenter_EAD
            // 
            panelCenter_EAD.BackColor = SystemColors.HighlightText;
            panelCenter_EAD.Controls.Add(groupBoxTex_EAD);
            panelCenter_EAD.Dock = DockStyle.Fill;
            panelCenter_EAD.Location = new Point(0, 77);
            panelCenter_EAD.Name = "panelCenter_EAD";
            panelCenter_EAD.Size = new Size(800, 305);
            panelCenter_EAD.TabIndex = 2;
            // 
            // groupBoxTex_EAD
            // 
            groupBoxTex_EAD.Controls.Add(dataGridViewBase_EAD);
            groupBoxTex_EAD.Dock = DockStyle.Fill;
            groupBoxTex_EAD.Location = new Point(0, 0);
            groupBoxTex_EAD.Name = "groupBoxTex_EAD";
            groupBoxTex_EAD.Size = new Size(800, 305);
            groupBoxTex_EAD.TabIndex = 0;
            groupBoxTex_EAD.TabStop = false;
            groupBoxTex_EAD.Text = "Данные";
            // 
            // dataGridViewBase_EAD
            // 
            dataGridViewBase_EAD.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridViewBase_EAD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBase_EAD.Dock = DockStyle.Fill;
            dataGridViewBase_EAD.Location = new Point(3, 19);
            dataGridViewBase_EAD.Name = "dataGridViewBase_EAD";
            dataGridViewBase_EAD.Size = new Size(794, 283);
            dataGridViewBase_EAD.TabIndex = 0;
            dataGridViewBase_EAD.CellContentClick += dataGridViewBase_EAD_CellContentClick;
            // 
            // openFileDialogMain_EAD
            // 
            openFileDialogMain_EAD.FileName = "openFileDialog1";
            openFileDialogMain_EAD.FileOk += openFileDialogMain_EAD_FileOk;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelCenter_EAD);
            Controls.Add(panelDown_EAD);
            Controls.Add(panelUp_EAD);
            Name = "FormMain";
            Text = "Видеотека";
            Load += FormMain_Load;
            panelUp_EAD.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelDown_EAD.ResumeLayout(false);
            panelDown_EAD.PerformLayout();
            panelCenter_EAD.ResumeLayout(false);
            groupBoxTex_EAD.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBase_EAD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUp_EAD;
        private Panel panelDown_EAD;
        private Panel panelCenter_EAD;
        private GroupBox groupBoxTex_EAD;
        private DataGridView dataGridViewBase_EAD;
        private Button buttonLoad_EAD;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button buttonSave_EAD;
        private OpenFileDialog openFileDialogMain_EAD;
        private Button buttonReset_EAD;
        private SaveFileDialog saveFileDialogMain_EAD;
        private Button buttonAbout;
        private Button buttonSearch_EAD;
        private TextBox textBoxSearch_EAD;
        private Button buttonRight_EAD;
        private Button buttonLeft_EAD;
    }
}
