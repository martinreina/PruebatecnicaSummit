
namespace NachamFileManager
{
	partial class Form1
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
			openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			txtPath = new System.Windows.Forms.TextBox();
			label1 = new System.Windows.Forms.Label();
			uploadBtn = new System.Windows.Forms.Button();
			txtLog = new System.Windows.Forms.TextBox();
			label5 = new System.Windows.Forms.Label();
			groupBox1 = new System.Windows.Forms.GroupBox();
			label6 = new System.Windows.Forms.Label();
			txtpublic = new System.Windows.Forms.TextBox();
			label3 = new System.Windows.Forms.Label();
			label2 = new System.Windows.Forms.Label();
			txtAchPublic = new System.Windows.Forms.TextBox();
			txtPrivate = new System.Windows.Forms.TextBox();
			groupBox2 = new System.Windows.Forms.GroupBox();
			validateBtn = new System.Windows.Forms.Button();
			decryptBtn = new System.Windows.Forms.Button();
			encryptBtn = new System.Windows.Forms.Button();
			txtFileName = new System.Windows.Forms.TextBox();
			label4 = new System.Windows.Forms.Label();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			SuspendLayout();
			// 
			// openFileDialog1
			// 
			openFileDialog1.FileName = "openFileDialog1";
			// 
			// txtPath
			// 
			txtPath.Location = new System.Drawing.Point(26, 30);
			txtPath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			txtPath.Name = "txtPath";
			txtPath.Size = new System.Drawing.Size(581, 23);
			txtPath.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new System.Drawing.Point(26, 9);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(99, 15);
			label1.TabIndex = 1;
			label1.Text = "Archivo Nacham:";
			// 
			// uploadBtn
			// 
			uploadBtn.Location = new System.Drawing.Point(626, 24);
			uploadBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			uploadBtn.Name = "uploadBtn";
			uploadBtn.Size = new System.Drawing.Size(94, 33);
			uploadBtn.TabIndex = 2;
			uploadBtn.Text = "Cargar...";
			uploadBtn.UseVisualStyleBackColor = true;
			uploadBtn.Click += uploadBtn_Click;
			// 
			// txtLog
			// 
			txtLog.Location = new System.Drawing.Point(26, 395);
			txtLog.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			txtLog.Multiline = true;
			txtLog.Name = "txtLog";
			txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			txtLog.Size = new System.Drawing.Size(707, 114);
			txtLog.TabIndex = 11;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new System.Drawing.Point(16, 378);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(30, 15);
			label5.TabIndex = 12;
			label5.Text = "Log:";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(txtpublic);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(txtAchPublic);
			groupBox1.Controls.Add(txtPrivate);
			groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			groupBox1.Location = new System.Drawing.Point(18, 87);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new System.Drawing.Size(704, 288);
			groupBox1.TabIndex = 15;
			groupBox1.TabStop = false;
			groupBox1.Text = "Certificados:";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new System.Drawing.Point(8, 19);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(86, 15);
			label6.TabIndex = 20;
			label6.Text = "Banco Público:";
			// 
			// txtpublic
			// 
			txtpublic.Location = new System.Drawing.Point(10, 41);
			txtpublic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			txtpublic.Multiline = true;
			txtpublic.Name = "txtpublic";
			txtpublic.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			txtpublic.Size = new System.Drawing.Size(681, 62);
			txtpublic.TabIndex = 19;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new System.Drawing.Point(10, 188);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(78, 15);
			label3.TabIndex = 18;
			label3.Text = "ACH Público:";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new System.Drawing.Point(8, 110);
			label2.Name = "label2";
			label2.Size = new System.Drawing.Size(86, 15);
			label2.TabIndex = 17;
			label2.Text = "Banco Privado:";
			// 
			// txtAchPublic
			// 
			txtAchPublic.Location = new System.Drawing.Point(10, 212);
			txtAchPublic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			txtAchPublic.Multiline = true;
			txtAchPublic.Name = "txtAchPublic";
			txtAchPublic.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			txtAchPublic.Size = new System.Drawing.Size(681, 57);
			txtAchPublic.TabIndex = 16;
			// 
			// txtPrivate
			// 
			txtPrivate.Location = new System.Drawing.Point(10, 127);
			txtPrivate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			txtPrivate.Multiline = true;
			txtPrivate.Name = "txtPrivate";
			txtPrivate.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			txtPrivate.Size = new System.Drawing.Size(681, 53);
			txtPrivate.TabIndex = 15;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(validateBtn);
			groupBox2.Controls.Add(decryptBtn);
			groupBox2.Controls.Add(encryptBtn);
			groupBox2.Location = new System.Drawing.Point(728, 87);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new System.Drawing.Size(145, 239);
			groupBox2.TabIndex = 16;
			groupBox2.TabStop = false;
			// 
			// validateBtn
			// 
			validateBtn.Location = new System.Drawing.Point(11, 95);
			validateBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			validateBtn.Name = "validateBtn";
			validateBtn.Size = new System.Drawing.Size(116, 50);
			validateBtn.TabIndex = 7;
			validateBtn.Text = "Validar certificados";
			validateBtn.UseVisualStyleBackColor = true;
			validateBtn.Click += validateBtn_Click;
			// 
			// decryptBtn
			// 
			decryptBtn.Location = new System.Drawing.Point(11, 57);
			decryptBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			decryptBtn.Name = "decryptBtn";
			decryptBtn.Size = new System.Drawing.Size(116, 34);
			decryptBtn.TabIndex = 6;
			decryptBtn.Text = "Descifrar";
			decryptBtn.UseVisualStyleBackColor = true;
			decryptBtn.Click += decryptBtn_Click;
			// 
			// encryptBtn
			// 
			encryptBtn.Location = new System.Drawing.Point(11, 19);
			encryptBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			encryptBtn.Name = "encryptBtn";
			encryptBtn.Size = new System.Drawing.Size(116, 34);
			encryptBtn.TabIndex = 5;
			encryptBtn.Text = "Cifrar";
			encryptBtn.UseVisualStyleBackColor = true;
			encryptBtn.Click += encryptBtn_Click;
			// 
			// txtFileName
			// 
			txtFileName.Location = new System.Drawing.Point(201, 58);
			txtFileName.Name = "txtFileName";
			txtFileName.Size = new System.Drawing.Size(287, 23);
			txtFileName.TabIndex = 17;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new System.Drawing.Point(26, 61);
			label4.Name = "label4";
			label4.Size = new System.Drawing.Size(147, 15);
			label4.TabIndex = 18;
			label4.Text = "Nombre Archivo de salida:";
			// 
			// Form1
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			ClientSize = new System.Drawing.Size(883, 516);
			Controls.Add(label4);
			Controls.Add(txtFileName);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Controls.Add(label5);
			Controls.Add(txtLog);
			Controls.Add(uploadBtn);
			Controls.Add(label1);
			Controls.Add(txtPath);
			Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			Name = "Form1";
			Text = "Administrar archivos Nacham";
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private System.Windows.Forms.OpenFileDialog openFileDialog1;
		private System.Windows.Forms.TextBox txtPath;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button uploadBtn;
		private System.Windows.Forms.TextBox txtLog;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.TextBox txtpublic;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtAchPublic;
		private System.Windows.Forms.TextBox txtPrivate;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.Button validateBtn;
		private System.Windows.Forms.Button decryptBtn;
		private System.Windows.Forms.Button encryptBtn;
		private System.Windows.Forms.TextBox txtFileName;
		private System.Windows.Forms.Label label4;
	}
}

