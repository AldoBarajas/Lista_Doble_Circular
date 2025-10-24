using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_Doble_Circular
{
	public partial class Form1 : Form
	{
		private list MyList;
		public Form1()
		{
			InitializeComponent();
			MyList = new list();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (txtData.Text == "")
			{
				MessageBox.Show("Enter data");
				return;
			}

			if (!int.TryParse(txtData.Text, out int data))
			{
				MessageBox.Show("Please enter a valid number");
				txtData.Clear();
				txtData.Focus();
				return;
			}

			if (MyList.Exists(data))
			{
				MessageBox.Show("The data already exists in the list");
				return;
			}

			Node n = new Node(data);
			MyList.Add(n);

			txtList.Text = MyList.ToString();
			txtData.Clear();
			txtData.Focus();
		}

		private void btnRemove_Click_1(object sender, EventArgs e)
		{
			if (txtData.Text == "")
			{
				MessageBox.Show("Enter data");
				return;
			}

			if (!int.TryParse(txtData.Text, out int data))
			{
				MessageBox.Show("Please enter a valid number");
				txtData.Clear();
				txtData.Focus();
				return;
			}

			if (!MyList.Exists(data))
			{
				MessageBox.Show("The data doesn’t exist in the list");
				return;
			}

			MyList.Remove(data);
			txtList.Text = MyList.ToString();

			txtData.Clear();
			txtData.Focus();
		}

		private void btnClear_Click_1(object sender, EventArgs e)
		{
			MyList.Clear();
			txtList.Text = MyList.ToString();
		}

		private void bntShow_Click_1(object sender, EventArgs e)
		{
			string datas = MyList.Show();
			MessageBox.Show(datas, "List Content");
		}

		private void btnReverseShow_Click_1(object sender, EventArgs e)
		{
			string datas = MyList.ReverseShow();
			MessageBox.Show(datas, "List (Reverse)");
		}
	}
}
