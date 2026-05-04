using Microsoft.Office.Interop.Excel;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ed1702_1
{
	public partial class FormGrid : Form
	{
		private NpgsqlConnection connection;
		private TableDataAdapter adapter;

		public FormGrid(NpgsqlConnection connection, TableDataAdapter adapter)
		{
			InitializeComponent();
			this.connection = connection;
			this.adapter = adapter;
		}

		private void FormGrid_Load(object sender, EventArgs e)
		{
			buttonEdit.Enabled = false;
            UpdateDataGrid();
		}

        private void UpdateDataGrid()
		{
			adapter.Setup(connection, dataGridView1);
			this.Text = "Обзор данных (" + adapter.GetTableName() + ")";
			this.StartPosition = FormStartPosition.CenterScreen;
		}

		private void buttonClients_Click(object sender, EventArgs e)
		{
			adapter = new UserDataAdapter();
			UpdateDataGrid();
		}

		private void buttonProducts_Click(object sender, EventArgs e)
		{
			adapter = new ProductDataAdapter();
			UpdateDataGrid();
		}

		private void buttonFuturas_Click(object sender, EventArgs e)
		{
			adapter = new FuturaDataAdapter();
			UpdateDataGrid();
		}

		private void buttonFuturaInfo_Click(object sender, EventArgs e)
		{
			adapter = new FuturaInfoDataAdapter();
			UpdateDataGrid();
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void buttonAdd_Click(object sender, EventArgs e)
		{
			Form additionForm = adapter.CreateInstanceForm(connection, null);
			DialogResult result = additionForm.ShowDialog();
            if (result == DialogResult.OK) UpdateDataGrid();
        }

        private void buttonEdit_Click(object sender, EventArgs e)
		{
			Form additionForm = adapter.CreateInstanceForm(connection,
				dataGridView1.SelectedRows.Count > 0 ? dataGridView1.SelectedRows[0] : null);
			DialogResult result = additionForm.ShowDialog();
			if (result == DialogResult.OK) UpdateDataGrid();
        }

		private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
		{
		}

        private void dataGridView1_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            buttonEdit.Enabled = dataGridView1.SelectedRows.Count == 1;
			buttonDelete.Enabled = dataGridView1.SelectedRows.Count > 0;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
			try
			{
				foreach (DataGridViewRow row in dataGridView1.SelectedRows)
				{
					DataRowView rowView = row.DataBoundItem as DataRowView;
					adapter.DeleteByDataRow(connection, rowView.Row);
				}
				UpdateDataGrid();
			}
			catch (Exception exc)
			{
                MessageBox.Show(exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
