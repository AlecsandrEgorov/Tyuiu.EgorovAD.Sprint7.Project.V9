namespace Tyuiu.EgorovAD.Sprint7.Project.V9
{
    partial class FormName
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormName));
            pictureI_EAD = new PictureBox();
            labelInfo = new Label();
            buttoOK_EAD = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureI_EAD).BeginInit();
            SuspendLayout();
            // 
            // pictureI_EAD
            // 
            pictureI_EAD.Image = Properties.Resources.result_photo_5348536724222578489_y;
            pictureI_EAD.Location = new Point(1, 1);
            pictureI_EAD.Name = "pictureI_EAD";
            pictureI_EAD.Size = new Size(126, 165);
            pictureI_EAD.TabIndex = 0;
            pictureI_EAD.TabStop = false;
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(133, 9);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(284, 120);
            labelInfo.TabIndex = 1;
            labelInfo.Text = resources.GetString("labelInfo.Text");
            // 
            // buttoOK_EAD
            // 
            buttoOK_EAD.Location = new Point(315, 139);
            buttoOK_EAD.Name = "buttoOK_EAD";
            buttoOK_EAD.Size = new Size(75, 23);
            buttoOK_EAD.TabIndex = 2;
            buttoOK_EAD.Text = "OK";
            buttoOK_EAD.UseVisualStyleBackColor = true;
            buttoOK_EAD.Click += buttoOK_EAD_Click;
            // 
            // FormName
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 171);
            Controls.Add(buttoOK_EAD);
            Controls.Add(labelInfo);
            Controls.Add(pictureI_EAD);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "FormName";
            Text = "Создатель";
            Load += FormName_Load;
            ((System.ComponentModel.ISupportInitialize)pictureI_EAD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureI_EAD;
        private Label labelInfo;
        private Button buttoOK_EAD;
    }
}