namespace _160723027_SistemKontrakKOS
{
    partial class FormInputFasilitasKamar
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
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelFasilitas = new System.Windows.Forms.Label();
            this.labelNoKamar = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonBack = new System.Windows.Forms.Button();
            this.comboBoxNoKamar = new System.Windows.Forms.ComboBox();
            this.comboBoxFasilitas = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonSimpan
            // 
            this.buttonSimpan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.buttonSimpan.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSimpan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.buttonSimpan.Location = new System.Drawing.Point(248, 214);
            this.buttonSimpan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonSimpan.Name = "buttonSimpan";
            this.buttonSimpan.Size = new System.Drawing.Size(141, 52);
            this.buttonSimpan.TabIndex = 54;
            this.buttonSimpan.Text = "SIMPAN";
            this.buttonSimpan.UseVisualStyleBackColor = true;
            this.buttonSimpan.Click += new System.EventHandler(this.buttonSimpan_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel1.Controls.Add(this.comboBoxFasilitas);
            this.panel1.Controls.Add(this.comboBoxNoKamar);
            this.panel1.Controls.Add(this.labelFasilitas);
            this.panel1.Controls.Add(this.labelNoKamar);
            this.panel1.Location = new System.Drawing.Point(33, 97);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(356, 102);
            this.panel1.TabIndex = 52;
            
            // 
            // labelFasilitas
            // 
            this.labelFasilitas.AutoSize = true;
            this.labelFasilitas.BackColor = System.Drawing.Color.GreenYellow;
            this.labelFasilitas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFasilitas.ForeColor = System.Drawing.Color.Navy;
            this.labelFasilitas.Location = new System.Drawing.Point(22, 56);
            this.labelFasilitas.Name = "labelFasilitas";
            this.labelFasilitas.Size = new System.Drawing.Size(97, 22);
            this.labelFasilitas.TabIndex = 6;
            this.labelFasilitas.Text = "Fasilitas :";
            // 
            // labelNoKamar
            // 
            this.labelNoKamar.AutoSize = true;
            this.labelNoKamar.BackColor = System.Drawing.Color.GreenYellow;
            this.labelNoKamar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNoKamar.ForeColor = System.Drawing.Color.Navy;
            this.labelNoKamar.Location = new System.Drawing.Point(23, 18);
            this.labelNoKamar.Name = "labelNoKamar";
            this.labelNoKamar.Size = new System.Drawing.Size(110, 22);
            this.labelNoKamar.TabIndex = 5;
            this.labelNoKamar.Text = "No Kamar :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(65, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(301, 76);
            this.label4.TabIndex = 51;
            this.label4.Text = "INPUT FASILITAS\r\n KAMAR";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            
            // 
            // buttonBack
            // 
            this.buttonBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.buttonBack.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.buttonBack.Location = new System.Drawing.Point(33, 214);
            this.buttonBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(128, 52);
            this.buttonBack.TabIndex = 53;
            this.buttonBack.Text = "BACK";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // comboBoxNoKamar
            // 
            this.comboBoxNoKamar.FormattingEnabled = true;
            this.comboBoxNoKamar.Location = new System.Drawing.Point(159, 20);
            this.comboBoxNoKamar.Name = "comboBoxNoKamar";
            this.comboBoxNoKamar.Size = new System.Drawing.Size(79, 24);
            this.comboBoxNoKamar.TabIndex = 12;
            // 
            // comboBoxFasilitas
            // 
            this.comboBoxFasilitas.FormattingEnabled = true;
            this.comboBoxFasilitas.Location = new System.Drawing.Point(159, 58);
            this.comboBoxFasilitas.Name = "comboBoxFasilitas";
            this.comboBoxFasilitas.Size = new System.Drawing.Size(171, 24);
            this.comboBoxFasilitas.TabIndex = 13;
           
            // 
            // FormInputFasilitasKamar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(425, 293);
            this.Controls.Add(this.buttonSimpan);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.buttonBack);
            this.Name = "FormInputFasilitasKamar";
            this.Text = "Form Input Fasilitas Kamar";
            this.Load += new System.EventHandler(this.FormInputFasilitasKamar_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonSimpan;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelFasilitas;
        private System.Windows.Forms.Label labelNoKamar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.ComboBox comboBoxNoKamar;
        private System.Windows.Forms.ComboBox comboBoxFasilitas;
    }
}