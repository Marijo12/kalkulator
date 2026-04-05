using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace kalkulator
{	
	public partial class MainForm : Form
	{
		string operacija = "";
		double prviBroj = 0;
		bool novaVrijednost = false;
		double rezultat;
		
		public MainForm()
		{
			InitializeComponent();
			
		}
		void DodajBroj(string broj)
		{
			if (novaVrijednost)
			{
				textBox1.Text = "";
				novaVrijednost = false;
			}
			textBox1.Text += broj;
		}
		void NulaClick(object sender, EventArgs e) 
		{
			DodajBroj("0"); 
		}
		void JedanClick(object sender, EventArgs e) 
		{
			DodajBroj("1");
		}
		void DvaClick(object sender, EventArgs e) 
		{
			DodajBroj("2"); 
		}
		void TriClick(object sender, EventArgs e) 
		{ 
			DodajBroj("3"); 
		}
		void CetiriClick(object sender, EventArgs e) 
		{ 
			DodajBroj("4"); 
		}
		void PetClick(object sender, EventArgs e) 
		{ 
			DodajBroj("5");
		}
		void SestClick(object sender, EventArgs e) 
		{
			DodajBroj("6"); 
		}
		void SedamClick(object sender, EventArgs e)
		{
			DodajBroj("7"); 
		}
		void OsamClick(object sender, EventArgs e) 
		{ 
			DodajBroj("8"); 
		}
		void DevetClick(object sender, EventArgs e) 
		{ 
			DodajBroj("9"); 
		}
		
		void ZarezClick(object sender, EventArgs e)
		{
			if (!textBox1.Text.Contains(","))
				textBox1.Text += ",";
		}
		
		void PostaviOperaciju(string op)
		{
			prviBroj = double.Parse(textBox1.Text);
			operacija = op;
			novaVrijednost = true;
		}
		
		void PlusClick(object sender, EventArgs e)
		{
			PostaviOperaciju("+");
			textBox2.Text = prviBroj.ToString() + "+";
		}

		void MinusClick(object sender, EventArgs e)
		{
			PostaviOperaciju("-");
			textBox2.Text = prviBroj.ToString() + "-";
		}

		void PutaClick(object sender, EventArgs e)
		{
			PostaviOperaciju("*");
			textBox2.Text = prviBroj.ToString() + "x";
		}

		void PodijeljenjeClick(object sender, EventArgs e)
		{
			PostaviOperaciju("/");
			textBox2.Text = prviBroj.ToString() + "/";
		}
		
		void KvadratClick(object sender, EventArgs e)
		{
			double broj = double.Parse(textBox1.Text);
			textBox1.Text = (broj * broj).ToString();
			textBox2.Text = "(" + broj.ToString() + ")" + "^2";
		}
		void DuplanulaClick(object sender, EventArgs e)
		{
			textBox1.Text += "00";
		}
		void PostotakClick(object sender, EventArgs e)
		{
			double broj = double.Parse(textBox1.Text);
			textBox1.Text = (broj / 100).ToString();
		}
		void SvebrisiClick(object sender, EventArgs e)
		{
			textBox1.Text = "";
			textBox2.Text = "";
			prviBroj = 0;
			operacija = "";
		}
		void BrisiClick(object sender, EventArgs e)
		{
			textBox1.Text = "";
			textBox2.Text = "";
		}
		void PostepenobrisanjeClick(object sender, EventArgs e)
		{
			if (textBox1.Text.Length > 0)
			{
				textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
			}
		}
		void KorijenClick(object sender, EventArgs e)
		{
			double broj = double.Parse(textBox1.Text);
			textBox1.Text = Math.Sqrt(broj).ToString();
			textBox2.Text = "sqrt" + "(" + broj.ToString() + ")";
		}
		
		void JednakoClick(object sender, EventArgs e){
			double drugiBroj = double.Parse(textBox1.Text);
			double rezultat = 0;

			switch (operacija)
			{
				case "+": rezultat = prviBroj + drugiBroj; 
				textBox2.Text = prviBroj.ToString() + "+" + drugiBroj.ToString() + "=" + rezultat;
				break;
				case "-": rezultat = prviBroj - drugiBroj;
				textBox2.Text = prviBroj.ToString() + "-" + drugiBroj.ToString() + "=" + rezultat;
				break;
				case "*": rezultat = prviBroj * drugiBroj; 
				textBox2.Text = prviBroj.ToString() + "x" + drugiBroj.ToString() + "=" + rezultat;
				break;

				case "/":
					if (drugiBroj == 0)
					{
						MessageBox.Show("Ne može se dijeliti sa nulom!");
						return;
					}
					textBox2.Text = prviBroj.ToString() + "/" + drugiBroj.ToString() + "=" + rezultat;
					rezultat = prviBroj / drugiBroj;
					break;
			}

			textBox1.Text = rezultat.ToString("F4");
			
			novaVrijednost = true;
			rezultat = prviBroj;
			
		}
		void TextBox1TextChanged(object sender, EventArgs e)
		{
	
		}
		void TextBox2TextChanged(object sender, EventArgs e)
		{
	
		}
		void Izracunaj()
		{
    		double drugiBroj = double.Parse(textBox1.Text);

		    switch (operacija)
		    {
		        case "sabiranje":
		            rezultat += drugiBroj;
		            break;
		
		        case "oduzimanje":
		            rezultat -= drugiBroj;
		            break;
		
		        case "mnozenje":
		            rezultat *= drugiBroj;
		            break;
		
		        case "dijeljenje":
		            rezultat /= drugiBroj;
		            break;
		    }
		}
		
		
		
	}
}
