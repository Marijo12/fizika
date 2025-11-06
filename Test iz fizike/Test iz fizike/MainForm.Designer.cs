/*
 * Created by SharpDevelop.
 * User: Korisnik
 * Date: 06/11/2025
 * Time: 18:34
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Test_iz_fizike
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.label2 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.radioButton5 = new System.Windows.Forms.RadioButton();
			this.label3 = new System.Windows.Forms.Label();
			this.radioButton6 = new System.Windows.Forms.RadioButton();
			this.radioButton8 = new System.Windows.Forms.RadioButton();
			this.radioButton7 = new System.Windows.Forms.RadioButton();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.radioButton9 = new System.Windows.Forms.RadioButton();
			this.label4 = new System.Windows.Forms.Label();
			this.radioButton10 = new System.Windows.Forms.RadioButton();
			this.radioButton12 = new System.Windows.Forms.RadioButton();
			this.radioButton11 = new System.Windows.Forms.RadioButton();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.radioButton17 = new System.Windows.Forms.RadioButton();
			this.label6 = new System.Windows.Forms.Label();
			this.radioButton18 = new System.Windows.Forms.RadioButton();
			this.radioButton20 = new System.Windows.Forms.RadioButton();
			this.radioButton19 = new System.Windows.Forms.RadioButton();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.checkBox4 = new System.Windows.Forms.CheckBox();
			this.checkBox3 = new System.Windows.Forms.CheckBox();
			this.checkBox2 = new System.Windows.Forms.CheckBox();
			this.checkBox1 = new System.Windows.Forms.CheckBox();
			this.label7 = new System.Windows.Forms.Label();
			this.groupBox6 = new System.Windows.Forms.GroupBox();
			this.radioButton13 = new System.Windows.Forms.RadioButton();
			this.radioButton14 = new System.Windows.Forms.RadioButton();
			this.radioButton15 = new System.Windows.Forms.RadioButton();
			this.radioButton16 = new System.Windows.Forms.RadioButton();
			this.label5 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.groupBox6.SuspendLayout();
			this.SuspendLayout();
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.groupBox1.Controls.Add(this.radioButton4);
			this.groupBox1.Controls.Add(this.radioButton3);
			this.groupBox1.Controls.Add(this.radioButton2);
			this.groupBox1.Controls.Add(this.radioButton1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox1.Location = new System.Drawing.Point(57, 124);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(335, 327);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;

			// 
			// radioButton4
			// 
			this.radioButton4.Location = new System.Drawing.Point(18, 246);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(301, 24);
			this.radioButton4.TabIndex = 4;
			this.radioButton4.TabStop = true;
			this.radioButton4.Text = "P = I²·R";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.radioButton4.CheckedChanged += new System.EventHandler(this.RadioButton4CheckedChanged);
			// 
			// radioButton3
			// 
			this.radioButton3.Location = new System.Drawing.Point(18, 188);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(265, 24);
			this.radioButton3.TabIndex = 3;
			this.radioButton3.TabStop = true;
			this.radioButton3.Text = "P = U x I";
			this.radioButton3.UseVisualStyleBackColor = true;
			this.radioButton3.CheckedChanged += new System.EventHandler(this.RadioButton3CheckedChanged);
			// 
			// radioButton2
			// 
			this.radioButton2.Location = new System.Drawing.Point(18, 129);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(265, 24);
			this.radioButton2.TabIndex = 2;
			this.radioButton2.TabStop = true;
			this.radioButton2.Text = "E = U x t";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton2.CheckedChanged += new System.EventHandler(this.RadioButton2CheckedChanged);
			// 
			// radioButton1
			// 
			this.radioButton1.Location = new System.Drawing.Point(18, 71);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(265, 24);
			this.radioButton1.TabIndex = 1;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "I = U / R";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.RadioButton1CheckedChanged);
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(18, 22);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(301, 46);
			this.label2.TabIndex = 0;
			this.label2.Text = "1. Formula Omovog zakona glasi: ";

			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.radioButton5);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.radioButton6);
			this.groupBox2.Controls.Add(this.radioButton8);
			this.groupBox2.Controls.Add(this.radioButton7);
			this.groupBox2.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox2.Location = new System.Drawing.Point(455, 124);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(335, 327);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			// 
			// radioButton5
			// 
			this.radioButton5.Location = new System.Drawing.Point(18, 246);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new System.Drawing.Size(301, 24);
			this.radioButton5.TabIndex = 9;
			this.radioButton5.TabStop = true;
			this.radioButton5.Text = "P = U x I";
			this.radioButton5.UseVisualStyleBackColor = true;
			this.radioButton5.CheckedChanged += new System.EventHandler(this.RadioButton5CheckedChanged);
			// 
			// label3
			// 
			this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(18, 22);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(301, 46);
			this.label3.TabIndex = 5;
			this.label3.Text = "2. Koja je formula za snagu električne energije ?";
			// 
			// radioButton6
			// 
			this.radioButton6.Location = new System.Drawing.Point(18, 188);
			this.radioButton6.Name = "radioButton6";
			this.radioButton6.Size = new System.Drawing.Size(265, 24);
			this.radioButton6.TabIndex = 8;
			this.radioButton6.TabStop = true;
			this.radioButton6.Text = "R = U / I";
			this.radioButton6.UseVisualStyleBackColor = true;
			this.radioButton6.CheckedChanged += new System.EventHandler(this.RadioButton6CheckedChanged);
			// 
			// radioButton8
			// 
			this.radioButton8.Location = new System.Drawing.Point(18, 71);
			this.radioButton8.Name = "radioButton8";
			this.radioButton8.Size = new System.Drawing.Size(265, 24);
			this.radioButton8.TabIndex = 6;
			this.radioButton8.TabStop = true;
			this.radioButton8.Text = "U = W / Q";
			this.radioButton8.UseVisualStyleBackColor = true;
			this.radioButton8.CheckedChanged += new System.EventHandler(this.RadioButton8CheckedChanged);
			// 
			// radioButton7
			// 
			this.radioButton7.Location = new System.Drawing.Point(18, 129);
			this.radioButton7.Name = "radioButton7";
			this.radioButton7.Size = new System.Drawing.Size(265, 24);
			this.radioButton7.TabIndex = 7;
			this.radioButton7.TabStop = true;
			this.radioButton7.Text = "cosφ = P / S";
			this.radioButton7.UseVisualStyleBackColor = true;
			this.radioButton7.CheckedChanged += new System.EventHandler(this.RadioButton7CheckedChanged);
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.radioButton9);
			this.groupBox3.Controls.Add(this.label4);
			this.groupBox3.Controls.Add(this.radioButton10);
			this.groupBox3.Controls.Add(this.radioButton12);
			this.groupBox3.Controls.Add(this.radioButton11);
			this.groupBox3.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox3.Location = new System.Drawing.Point(849, 124);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(335, 327);
			this.groupBox3.TabIndex = 1;
			this.groupBox3.TabStop = false;
			// 
			// radioButton9
			// 
			this.radioButton9.Location = new System.Drawing.Point(17, 246);
			this.radioButton9.Name = "radioButton9";
			this.radioButton9.Size = new System.Drawing.Size(301, 24);
			this.radioButton9.TabIndex = 14;
			this.radioButton9.TabStop = true;
			this.radioButton9.Text = "115W(Vati)";
			this.radioButton9.UseVisualStyleBackColor = true;
			this.radioButton9.CheckedChanged += new System.EventHandler(this.RadioButton9CheckedChanged);
			// 
			// label4
			// 
			this.label4.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(17, 22);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(301, 46);
			this.label4.TabIndex = 10;
			this.label4.Text = "3. Ako motor troši 2 A pri naponu 230 V, kolika je njegova električna snaga?";
			// 
			// radioButton10
			// 
			this.radioButton10.Location = new System.Drawing.Point(17, 188);
			this.radioButton10.Name = "radioButton10";
			this.radioButton10.Size = new System.Drawing.Size(265, 24);
			this.radioButton10.TabIndex = 13;
			this.radioButton10.TabStop = true;
			this.radioButton10.Text = "460W(Vati)";
			this.radioButton10.UseVisualStyleBackColor = true;
			this.radioButton10.CheckedChanged += new System.EventHandler(this.RadioButton10CheckedChanged);
			// 
			// radioButton12
			// 
			this.radioButton12.Location = new System.Drawing.Point(17, 71);
			this.radioButton12.Name = "radioButton12";
			this.radioButton12.Size = new System.Drawing.Size(265, 24);
			this.radioButton12.TabIndex = 11;
			this.radioButton12.TabStop = true;
			this.radioButton12.Text = "115A(Ampera)";
			this.radioButton12.UseVisualStyleBackColor = true;
			this.radioButton12.CheckedChanged += new System.EventHandler(this.RadioButton12CheckedChanged);
			// 
			// radioButton11
			// 
			this.radioButton11.Location = new System.Drawing.Point(17, 129);
			this.radioButton11.Name = "radioButton11";
			this.radioButton11.Size = new System.Drawing.Size(265, 24);
			this.radioButton11.TabIndex = 12;
			this.radioButton11.TabStop = true;
			this.radioButton11.Text = "460A(Ampera)";
			this.radioButton11.UseVisualStyleBackColor = true;
			this.radioButton11.CheckedChanged += new System.EventHandler(this.RadioButton11CheckedChanged);
			// 
			// groupBox4
			// 
			this.groupBox4.Controls.Add(this.radioButton17);
			this.groupBox4.Controls.Add(this.label6);
			this.groupBox4.Controls.Add(this.radioButton18);
			this.groupBox4.Controls.Add(this.radioButton20);
			this.groupBox4.Controls.Add(this.radioButton19);
			this.groupBox4.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox4.Location = new System.Drawing.Point(455, 502);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new System.Drawing.Size(335, 327);
			this.groupBox4.TabIndex = 3;
			this.groupBox4.TabStop = false;
			// 
			// radioButton17
			// 
			this.radioButton17.Location = new System.Drawing.Point(18, 247);
			this.radioButton17.Name = "radioButton17";
			this.radioButton17.Size = new System.Drawing.Size(301, 24);
			this.radioButton17.TabIndex = 14;
			this.radioButton17.TabStop = true;
			this.radioButton17.Text = "Struja se poveća ćetiri puta";
			this.radioButton17.UseVisualStyleBackColor = true;
			this.radioButton17.CheckedChanged += new System.EventHandler(this.RadioButton17CheckedChanged);
			// 
			// label6
			// 
			this.label6.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.Location = new System.Drawing.Point(18, 23);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(301, 46);
			this.label6.TabIndex = 10;
			this.label6.Text = "5. U jednosmernom kolu, šta se dešava sa jačinom struje ako se otpor udvostruči, " +
			"a napon ostane isti?";
			// 
			// radioButton18
			// 
			this.radioButton18.Location = new System.Drawing.Point(18, 189);
			this.radioButton18.Name = "radioButton18";
			this.radioButton18.Size = new System.Drawing.Size(265, 24);
			this.radioButton18.TabIndex = 13;
			this.radioButton18.TabStop = true;
			this.radioButton18.Text = "Struja se udvostruči";
			this.radioButton18.UseVisualStyleBackColor = true;
			this.radioButton18.CheckedChanged += new System.EventHandler(this.RadioButton18CheckedChanged);
			// 
			// radioButton20
			// 
			this.radioButton20.Location = new System.Drawing.Point(18, 72);
			this.radioButton20.Name = "radioButton20";
			this.radioButton20.Size = new System.Drawing.Size(265, 24);
			this.radioButton20.TabIndex = 11;
			this.radioButton20.TabStop = true;
			this.radioButton20.Text = "Struja ostane ista";
			this.radioButton20.UseVisualStyleBackColor = true;
			this.radioButton20.CheckedChanged += new System.EventHandler(this.RadioButton20CheckedChanged);
			// 
			// radioButton19
			// 
			this.radioButton19.Location = new System.Drawing.Point(18, 130);
			this.radioButton19.Name = "radioButton19";
			this.radioButton19.Size = new System.Drawing.Size(265, 24);
			this.radioButton19.TabIndex = 12;
			this.radioButton19.TabStop = true;
			this.radioButton19.Text = "Struja se prepolovi";
			this.radioButton19.UseVisualStyleBackColor = true;
			this.radioButton19.CheckedChanged += new System.EventHandler(this.RadioButton19CheckedChanged);
			// 
			// groupBox5
			// 
			this.groupBox5.Controls.Add(this.checkBox4);
			this.groupBox5.Controls.Add(this.checkBox3);
			this.groupBox5.Controls.Add(this.checkBox2);
			this.groupBox5.Controls.Add(this.checkBox1);
			this.groupBox5.Controls.Add(this.label7);
			this.groupBox5.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox5.Location = new System.Drawing.Point(849, 502);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Size = new System.Drawing.Size(335, 327);
			this.groupBox5.TabIndex = 4;
			this.groupBox5.TabStop = false;
			// 
			// checkBox4
			// 
			this.checkBox4.Location = new System.Drawing.Point(17, 258);
			this.checkBox4.Name = "checkBox4";
			this.checkBox4.Size = new System.Drawing.Size(265, 24);
			this.checkBox4.TabIndex = 19;
			this.checkBox4.Text = "1 080 000 J";
			this.checkBox4.UseVisualStyleBackColor = true;
			this.checkBox4.CheckedChanged += new System.EventHandler(this.CheckBox4CheckedChanged);
			// 
			// checkBox3
			// 
			this.checkBox3.Location = new System.Drawing.Point(17, 199);
			this.checkBox3.Name = "checkBox3";
			this.checkBox3.Size = new System.Drawing.Size(265, 24);
			this.checkBox3.TabIndex = 18;
			this.checkBox3.Text = "540 000 J";
			this.checkBox3.UseVisualStyleBackColor = true;
			this.checkBox3.CheckedChanged += new System.EventHandler(this.CheckBox3CheckedChanged);
			// 
			// checkBox2
			// 
			this.checkBox2.Location = new System.Drawing.Point(17, 142);
			this.checkBox2.Name = "checkBox2";
			this.checkBox2.Size = new System.Drawing.Size(265, 24);
			this.checkBox2.TabIndex = 17;
			this.checkBox2.Text = "3 000 J";
			this.checkBox2.UseVisualStyleBackColor = true;
			this.checkBox2.CheckedChanged += new System.EventHandler(this.CheckBox2CheckedChanged);
			// 
			// checkBox1
			// 
			this.checkBox1.Location = new System.Drawing.Point(17, 84);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new System.Drawing.Size(265, 24);
			this.checkBox1.TabIndex = 16;
			this.checkBox1.Text = "300 Wh";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.checkBox1.CheckedChanged += new System.EventHandler(this.CheckBox1CheckedChanged);
			// 
			// label7
			// 
			this.label7.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.Location = new System.Drawing.Point(17, 23);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(312, 46);
			this.label7.TabIndex = 15;
			this.label7.Text = "6. Ako sijalica snage 60 W radi 5 sati, kolika je potrošena energija u Wh i Džuli" +
			"ma?";
			// 
			// groupBox6
			// 
			this.groupBox6.Controls.Add(this.radioButton13);
			this.groupBox6.Controls.Add(this.radioButton14);
			this.groupBox6.Controls.Add(this.radioButton15);
			this.groupBox6.Controls.Add(this.radioButton16);
			this.groupBox6.Controls.Add(this.label5);
			this.groupBox6.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox6.Location = new System.Drawing.Point(57, 502);
			this.groupBox6.Name = "groupBox6";
			this.groupBox6.Size = new System.Drawing.Size(335, 327);
			this.groupBox6.TabIndex = 2;
			this.groupBox6.TabStop = false;
			// 
			// radioButton13
			// 
			this.radioButton13.Location = new System.Drawing.Point(6, 247);
			this.radioButton13.Name = "radioButton13";
			this.radioButton13.Size = new System.Drawing.Size(301, 24);
			this.radioButton13.TabIndex = 9;
			this.radioButton13.TabStop = true;
			this.radioButton13.Text = "20A (Ampera)";
			this.radioButton13.UseVisualStyleBackColor = true;
			this.radioButton13.CheckedChanged += new System.EventHandler(this.RadioButton13CheckedChanged);
			// 
			// radioButton14
			// 
			this.radioButton14.Location = new System.Drawing.Point(6, 189);
			this.radioButton14.Name = "radioButton14";
			this.radioButton14.Size = new System.Drawing.Size(265, 24);
			this.radioButton14.TabIndex = 8;
			this.radioButton14.TabStop = true;
			this.radioButton14.Text = "2 000mA (Miliampera)";
			this.radioButton14.UseVisualStyleBackColor = true;
			this.radioButton14.CheckedChanged += new System.EventHandler(this.RadioButton14CheckedChanged);
			// 
			// radioButton15
			// 
			this.radioButton15.Location = new System.Drawing.Point(6, 130);
			this.radioButton15.Name = "radioButton15";
			this.radioButton15.Size = new System.Drawing.Size(265, 24);
			this.radioButton15.TabIndex = 7;
			this.radioButton15.TabStop = true;
			this.radioButton15.Text = "26,4kV (Kilovolta)";
			this.radioButton15.UseVisualStyleBackColor = true;
			this.radioButton15.CheckedChanged += new System.EventHandler(this.RadioButton15CheckedChanged);
			// 
			// radioButton16
			// 
			this.radioButton16.Location = new System.Drawing.Point(6, 72);
			this.radioButton16.Name = "radioButton16";
			this.radioButton16.Size = new System.Drawing.Size(265, 24);
			this.radioButton16.TabIndex = 6;
			this.radioButton16.TabStop = true;
			this.radioButton16.Text = "2V (Volta)";
			this.radioButton16.UseVisualStyleBackColor = true;
			this.radioButton16.CheckedChanged += new System.EventHandler(this.RadioButton16CheckedChanged);
			// 
			// label5
			// 
			this.label5.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.Location = new System.Drawing.Point(6, 23);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(301, 46);
			this.label5.TabIndex = 5;
			this.label5.Text = "4. Kolika je struja ako je napon 230 V, a otpor potrošača 115 Ω?";
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(238)));
			this.label1.Location = new System.Drawing.Point(493, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(271, 68);
			this.label1.TabIndex = 5;
			this.label1.Text = "TEST IZ FIZIKE";

			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.button1.Font = new System.Drawing.Font("Segoe UI Historic", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button1.Location = new System.Drawing.Point(500, 867);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(264, 64);
			this.button1.TabIndex = 6;
			this.button1.Text = "POTVRDI";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1246, 967);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.groupBox4);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox5);
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.groupBox6);
			this.Controls.Add(this.groupBox1);
			this.Name = "MainForm";
			this.Text = "Test iz fizike";
			this.Load += new System.EventHandler(this.MainFormLoad);
			this.groupBox1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox4.ResumeLayout(false);
			this.groupBox5.ResumeLayout(false);
			this.groupBox6.ResumeLayout(false);
			this.ResumeLayout(false);
		}
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.CheckBox checkBox1;
		private System.Windows.Forms.CheckBox checkBox2;
		private System.Windows.Forms.CheckBox checkBox3;
		private System.Windows.Forms.CheckBox checkBox4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.RadioButton radioButton16;
		private System.Windows.Forms.RadioButton radioButton15;
		private System.Windows.Forms.RadioButton radioButton14;
		private System.Windows.Forms.RadioButton radioButton13;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.RadioButton radioButton19;
		private System.Windows.Forms.RadioButton radioButton20;
		private System.Windows.Forms.RadioButton radioButton18;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.RadioButton radioButton17;
		private System.Windows.Forms.RadioButton radioButton11;
		private System.Windows.Forms.RadioButton radioButton12;
		private System.Windows.Forms.RadioButton radioButton10;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.RadioButton radioButton9;
		private System.Windows.Forms.RadioButton radioButton7;
		private System.Windows.Forms.RadioButton radioButton8;
		private System.Windows.Forms.RadioButton radioButton6;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.RadioButton radioButton5;
		private System.Windows.Forms.RadioButton radioButton1;
		private System.Windows.Forms.RadioButton radioButton2;
		private System.Windows.Forms.RadioButton radioButton3;
		private System.Windows.Forms.RadioButton radioButton4;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.GroupBox groupBox6;
		private System.Windows.Forms.GroupBox groupBox5;
		private System.Windows.Forms.GroupBox groupBox4;
		private System.Windows.Forms.GroupBox groupBox3;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.GroupBox groupBox1;
	}
}
