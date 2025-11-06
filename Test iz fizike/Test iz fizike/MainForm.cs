/*
 * Created by SharpDevelop.
 * User: Korisnik
 * Date: 06/11/2025
 * Time: 18:34
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Test_iz_fizike
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			this.MinimizeBox = false;
			this.MaximizeBox = false;
		}
		
		void MainFormLoad(object sender, EventArgs e)
{


}
		
		void RadioButton1CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton2CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton3CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton4CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton8CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton7CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton6CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton5CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton12CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton11CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton10CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton9CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton16CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton15CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton14CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton13CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton20CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton19CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton18CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void RadioButton17CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void CheckBox1CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void CheckBox2CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void CheckBox3CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void CheckBox4CheckedChanged(object sender, EventArgs e)
		{
			
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			button1.BackColor = Color.Aqua;
			this.Hide();
			
			int brojac = 0;
			Form rj = new Form();
			rj.Height = 700;
			rj.Width = 900;
			
			
			if(radioButton1.Checked){
				brojac++;
			}else{
				Label label1 = new Label();
				label1.Text = "1. Formula Omovog zakona glasi I = U / R.";
				label1.AutoSize = true;
				label1.Location = new System.Drawing.Point(10, 20);
				label1.Font = new Font("Arial", 14);
				rj.Controls.Add(label1);
			}
			if(radioButton5.Checked){
				brojac++;
			}else{
				Label label2 = new Label();
				label2.Text = "2. Formula za snagu električne energije je P = U x I.";
				label2.AutoSize = true;
				label2.Location = new System.Drawing.Point(10, 40);
				label2.Font = new Font("Arial", 14);
				rj.Controls.Add(label2);
			}
			if(radioButton10.Checked){
				brojac++;
			}else{
				Label label3 = new Label();
				label3.Text = "3. Ako motor troši 2 A pri naponu od 230 V, njegova električna snaga je 460 W.  P = U X I => 230 V x 2 A = 460W";
				label3.AutoSize = true;
				label3.Location = new System.Drawing.Point(10, 60);
				label3.Font = new Font("Arial", 14);
				rj.Controls.Add(label3);
			}
			if(radioButton14.Checked){
				brojac++;
			}else{
				Label label4 = new Label();
				label4.Text = "4. Struja je 2 000 mA. I = U / R  => 230V / 115 Ω = 2 A => 2 000mA";
				label4.AutoSize = true;
				label4.Location = new System.Drawing.Point(10, 80);
				label4.Font = new Font("Arial", 14);
				rj.Controls.Add(label4);
			}
			if(radioButton19.Checked){
				brojac++;
			}else{
				Label label5 = new Label();
				label5.Text = "5. Struja se prepolovi.";
				label5.AutoSize = true;
				label5.Location = new System.Drawing.Point(10, 100);
				label5.Font = new Font("Arial", 14);
				rj.Controls.Add(label5);
			}
			if(checkBox1.Checked && checkBox4.Checked){
				brojac++;
			}else{
				Label label6 = new Label();
				label6.Text = "6. Tačni odgovori su 300 Wh i 1 080 000 J.  E = P x t  i  u dzulima je E x  3600s (1h)";
				label6.AutoSize = true;
				label6.Location = new System.Drawing.Point(10, 120);
				label6.Font = new Font("Arial", 14);
				rj.Controls.Add(label6);
			}
				Label label7 = new Label();
				label7.Text = "Broj tacnih odgovora je :  " + Convert.ToString(brojac);
				label7.AutoSize = true;
				label7.Location = new System.Drawing.Point(10, 120);
				label7.Font = new Font("Arial", 14);
				rj.Controls.Add(label7);
				
				Button nb = new Button();
				nb.Text = "Izadji";
				nb.Location = new System.Drawing.Point (400, 450);
				rj.Controls.Add(nb);
				nb.Click += (s, ev) => { rj.Close(); };
				rj.ShowDialog();
				
			
		}
	}
}
