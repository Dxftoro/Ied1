using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using Microsoft.Office.Core;
using Microsoft.Office.Interop.Excel;
using Npgsql;

namespace ed1702_1
{
	public partial class Form1 : Form
	{
		List<User> users;
		User currentUser;
		NpgsqlConnection connection;

		public Form1()
		{
			InitializeComponent();
            users = new List<User>();
			currentUser = null;
		}

        private Task Connect()
        {
            connection = new NpgsqlConnection("server=26.84.220.160;port=5432;userid=postgres;password=postpass;database=ed1702_1");

            try
            {
                connection.Open();
                Debug.WriteLine("Connected successfuly!");
            }
            catch
            {
				MessageBox.Show("Can't connect to database!");
                Debug.WriteLine("Can't connect to database!");
            }

            return Task.CompletedTask;
        }

        private void Form1_Load(object sender, EventArgs e)
		{
			Connect();
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void textBox2_TextChanged(object sender, EventArgs e)
		{

		}

		private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void insertData(string label, string dataStr, bool wrap = false)
		{
			richTextBox1.AppendText(label + (wrap ? ":\n" : ": ") + dataStr + "\n");
		}

		private void showData(User user)
		{
			richTextBox1.Clear();
			richTextBox1.AppendText(user.ToString());
			currentUser = user;
		}

		private void saveData(User user)
		{
			users.Add(user);
			listBox1.Items.Add(user.Fio);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			PolType polType = PolType.MALE;
			if (radioButton1.Checked) polType = PolType.MALE;
			else if (radioButton2.Checked) polType = PolType.FEMALE;

			string selectedLanguagesStr = checkedListBox1.CheckedItems.Count > 0 ? "" : "Пусто";
			for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
			{
				if (i < checkedListBox1.CheckedItems.Count - 1) {
                    selectedLanguagesStr += checkedListBox1.CheckedItems[i].ToString() + ", ";
                }
				else selectedLanguagesStr += checkedListBox1.CheckedItems[i].ToString();
			}

			User user = new User(textBox1.Text, comboBox1.Text, polType, selectedLanguagesStr);
			saveData(user);
			showData(user);

			MessageBox.Show("Всё шикарно!", "Результат");
		}

		private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			int index = listBox1.SelectedIndex;
			Debug.WriteLine(index.ToString());
			Debug.WriteLine(users.Count());
			if (index >= 0) showData(users[index]);
		}

		private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{

		}

        private void SendUser(User user)
		{
		}

		private void экспортToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void экспортироватьТекущийToolStripMenuItem_Click(object sender, EventArgs e)
		{
			SendUser(currentUser);
		}

        private void button2_Click(object sender, EventArgs e)
        {
			SendUser(currentUser);
        }

        private void добавитьТоварToolStripMenuItem_Click(object sender, EventArgs e)
        {
			FormProduct formProduct = new FormProduct(connection, null);
			formProduct.ShowDialog();
        }

        private void товарыToolStripMenuItem1_Click(object sender, EventArgs e)
        {
			ProductDataAdapter adapter = new ProductDataAdapter();
            FormGrid formGrid = new FormGrid(connection, adapter);
            formGrid.ShowDialog();
        }

        private void клиентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserDataAdapter adapter = new UserDataAdapter();
            FormGrid formGrid = new FormGrid(connection, adapter);
            formGrid.ShowDialog();
        }

        private void футураToolStripMenuItem_Click(object sender, EventArgs e)
        {
			FuturaDataAdapter adapter = new FuturaDataAdapter();
            FormGrid formGrid = new FormGrid(connection, adapter);
            formGrid.ShowDialog();
        }

        private void футураИнфоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FuturaInfoDataAdapter adapter = new FuturaInfoDataAdapter();
            FormGrid formGrid = new FormGrid(connection, adapter);
            formGrid.ShowDialog();
        }

        private void добавитьКлиентаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormClient formClient = new FormClient(connection, null);
            formClient.ShowDialog();
        }

        private void добавитьНакладнуюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormFutura formFutura = new FormFutura(connection, null);
            formFutura.ShowDialog();
        }

        private void отчётПоКлиентуToolStripMenuItem_Click(object sender, EventArgs e)
        {
			FormReport formReport = new FormReport(connection);
			formReport.ShowDialog();
        }
    }
}
