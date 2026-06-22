namespace _160723027_SistemKontrakKOS
{
    partial class FormInputKontrak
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBoxAnakKos = new System.Windows.Forms.ComboBox();
            this.dateTimePickerTglSelesai = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerTglMulai = new System.Windows.Forms.DateTimePicker();
            this.comboBoxKamar = new System.Windows.Forms.ComboBox();
            this.labelLamaSewa = new System.Windows.Forms.Label();
            this.labelTglSelesai = new System.Windows.Forms.Label();
            this.labelTglMulai = new System.Windows.Forms.Label();
            this.labelAnakKos = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonBack = new System.Windows.Forms.Button();
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel1.Controls.Add(this.comboBoxAnakKos);
            this.panel1.Controls.Add(this.dateTimePickerTglSelesai);
            this.panel1.Controls.Add(this.dateTimePickerTglMulai);
            this.panel1.Controls.Add(this.comboBoxKamar);
            this.panel1.Controls.Add(this.labelLamaSewa);
            this.panel1.Controls.Add(this.labelTglSelesai);
            this.panel1.Controls.Add(this.labelTglMulai);
            this.panel1.Controls.Add(this.labelAnakKos);
            this.panel1.Location = new System.Drawing.Point(33, 71);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(453, 179);
            this.panel1.TabIndex = 44;
            
            // 
            // comboBoxAnakKos
            // 
            this.comboBoxAnakKos.FormattingEnabled = true;
            this.comboBoxAnakKos.Location = new System.Drawing.Point(206, 16);
            this.comboBoxAnakKos.Name = "comboBoxAnakKos";
            this.comboBoxAnakKos.Size = new System.Drawing.Size(224, 24);
            this.comboBoxAnakKos.TabIndex = 14;
            // 
            // dateTimePickerTglSelesai
            // 
            this.dateTimePickerTglSelesai.Location = new System.Drawing.Point(206, 131);
            this.dateTimePickerTglSelesai.Name = "dateTimePickerTglSelesai";
            this.dateTimePickerTglSelesai.Size = new System.Drawing.Size(224, 22);
            this.dateTimePickerTglSelesai.TabIndex = 13;
            // 
            // dateTimePickerTglMulai
            // 
            this.dateTimePickerTglMulai.Location = new System.Drawing.Point(206, 93);
            this.dateTimePickerTglMulai.Name = "dateTimePickerTglMulai";
            this.dateTimePickerTglMulai.Size = new System.Drawing.Size(224, 22);
            this.dateTimePickerTglMulai.TabIndex = 12;
            this.dateTimePickerTglMulai.Value = new System.DateTime(2025, 6, 23, 12, 56, 32, 0);
            // 
            // comboBoxKamar
            // 
            this.comboBoxKamar.FormattingEnabled = true;
            this.comboBoxKamar.Location = new System.Drawing.Point(206, 56);
            this.comboBoxKamar.Name = "comboBoxKamar";
            this.comboBoxKamar.Size = new System.Drawing.Size(224, 24);
            this.comboBoxKamar.TabIndex = 11;
            // 
            // labelLamaSewa
            // 
            this.labelLamaSewa.AutoSize = true;
            this.labelLamaSewa.BackColor = System.Drawing.Color.GreenYellow;
            this.labelLamaSewa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLamaSewa.ForeColor = System.Drawing.Color.Navy;
            this.labelLamaSewa.Location = new System.Drawing.Point(22, 131);
            this.labelLamaSewa.Name = "labelLamaSewa";
            this.labelLamaSewa.Size = new System.Drawing.Size(156, 22);
            this.labelLamaSewa.TabIndex = 9;
            this.labelLamaSewa.Text = "Tangal Selesai :";
            // 
            // labelTglSelesai
            // 
            this.labelTglSelesai.AutoSize = true;
            this.labelTglSelesai.BackColor = System.Drawing.Color.GreenYellow;
            this.labelTglSelesai.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTglSelesai.ForeColor = System.Drawing.Color.Navy;
            this.labelTglSelesai.Location = new System.Drawing.Point(22, 93);
            this.labelTglSelesai.Name = "labelTglSelesai";
            this.labelTglSelesai.Size = new System.Drawing.Size(148, 22);
            this.labelTglSelesai.TabIndex = 8;
            this.labelTglSelesai.Text = "Tanggal Mulai :";
            // 
            // labelTglMulai
            // 
            this.labelTglMulai.AutoSize = true;
            this.labelTglMulai.BackColor = System.Drawing.Color.GreenYellow;
            this.labelTglMulai.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTglMulai.ForeColor = System.Drawing.Color.Navy;
            this.labelTglMulai.Location = new System.Drawing.Point(22, 56);
            this.labelTglMulai.Name = "labelTglMulai";
            this.labelTglMulai.Size = new System.Drawing.Size(85, 22);
            this.labelTglMulai.TabIndex = 6;
            this.labelTglMulai.Text = "Kamar  :";
            // 
            // labelAnakKos
            // 
            this.labelAnakKos.AutoSize = true;
            this.labelAnakKos.BackColor = System.Drawing.Color.GreenYellow;
            this.labelAnakKos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAnakKos.ForeColor = System.Drawing.Color.Navy;
            this.labelAnakKos.Location = new System.Drawing.Point(23, 18);
            this.labelAnakKos.Name = "labelAnakKos";
            this.labelAnakKos.Size = new System.Drawing.Size(113, 22);
            this.labelAnakKos.TabIndex = 5;
            this.labelAnakKos.Text = "Anak Kos  :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(115, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(296, 38);
            this.label4.TabIndex = 43;
            this.label4.Text = "INPUT KONTRAK";
           
            // 
            // buttonBack
            // 
            this.buttonBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.buttonBack.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.buttonBack.Location = new System.Drawing.Point(33, 264);
            this.buttonBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(128, 52);
            this.buttonBack.TabIndex = 45;
            this.buttonBack.Text = "BACK";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // buttonSimpan
            // 
            this.buttonSimpan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.buttonSimpan.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSimpan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.buttonSimpan.Location = new System.Drawing.Point(345, 264);
            this.buttonSimpan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonSimpan.Name = "buttonSimpan";
            this.buttonSimpan.Size = new System.Drawing.Size(141, 52);
            this.buttonSimpan.TabIndex = 46;
            this.buttonSimpan.Text = "SIMPAN";
            this.buttonSimpan.UseVisualStyleBackColor = true;
            this.buttonSimpan.Click += new System.EventHandler(this.buttonSimpan_Click);
            // 
            // FormInputKontrak
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(514, 342);
            this.Controls.Add(this.buttonSimpan);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.buttonBack);
            this.Name = "FormInputKontrak";
            this.Text = "Form Input Kontrak";
            this.Load += new System.EventHandler(this.FormInputKontrak_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelLamaSewa;
        private System.Windows.Forms.Label labelTglSelesai;
        private System.Windows.Forms.Label labelTglMulai;
        private System.Windows.Forms.Label labelAnakKos;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Button buttonSimpan;
        private System.Windows.Forms.DateTimePicker dateTimePickerTglSelesai;
        private System.Windows.Forms.DateTimePicker dateTimePickerTglMulai;
        private System.Windows.Forms.ComboBox comboBoxKamar;
        private System.Windows.Forms.ComboBox comboBoxAnakKos;
    }
}