using Microsoft.Office.Interop.Excel;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ed1702_1
{

	public abstract class BaseDataAdapter {
		protected string tableName;
		protected System.Data.DataTable dataTable;
		protected System.Data.DataSet dataSet;

		public BaseDataAdapter() {
            this.dataTable = new System.Data.DataTable();
            this.dataSet = new System.Data.DataSet();
        }

        public abstract void Setup(NpgsqlConnection connection, DataGridView view);
	}

	public abstract class TableDataAdapter : BaseDataAdapter
	{
		public TableDataAdapter(string tableName)
		{
			this.tableName = tableName;
		}

		public string GetTableName() { return tableName; }

		public override void Setup(NpgsqlConnection connection, DataGridView view)
		{
			NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT * FROM " + tableName, connection);
			dataSet.Reset();
			adapter.Fill(dataSet);
			dataTable = dataSet.Tables[0];

			OnSetup(adapter, connection, view);
		}

		public void DeleteByDataRow(NpgsqlConnection connection, DataRow row)
		{
			NpgsqlCommand command = new NpgsqlCommand("DELETE FROM " + tableName + " WHERE id = :id", connection);
			command.Parameters.AddWithValue("id", Convert.ToInt32(row.ItemArray[0]));
			command.ExecuteNonQuery();
		}

		public abstract void OnSetup(NpgsqlDataAdapter adapter, NpgsqlConnection connection, DataGridView view);
		public abstract Form CreateInstanceForm(NpgsqlConnection connection, DataGridViewRow row);
	}

	public class UserDataAdapter : TableDataAdapter {
		public UserDataAdapter() : base("Client")
		{
		}

		public override void OnSetup(NpgsqlDataAdapter adapter, NpgsqlConnection connection, DataGridView view)
		{
			view.DataSource = dataTable;
			view.Columns[0].HeaderText = "ID";
			view.Columns[1].HeaderText = "Name";
			view.Columns[2].HeaderText = "Address";
			view.Columns[3].HeaderText = "Phone";
		}

		public override Form CreateInstanceForm(NpgsqlConnection connection, DataGridViewRow row)
		{
			if (row == null) return new FormClient(connection, null);

			Client client = new Client(
				row.Cells[1].Value.ToString(),
				row.Cells[2].Value.ToString(),
				row.Cells[3].Value.ToString()
			);
			client.Id = Convert.ToInt32(row.Cells[0].Value);

			return new FormClient(connection, client);
		}
	}

	public class ProductDataAdapter : TableDataAdapter {
		public ProductDataAdapter() : base("Product")
		{
		}

		public override void OnSetup(NpgsqlDataAdapter adapter, NpgsqlConnection connection, DataGridView view)
		{
			view.DataSource = dataTable;
			view.Columns[0].HeaderText = "ID";
			view.Columns[1].HeaderText = "Name";
			view.Columns[2].HeaderText = "M/U";
		}

		public override Form CreateInstanceForm(NpgsqlConnection connection, DataGridViewRow row)
		{
			if (row == null) return new FormProduct(connection, null);
			Product product = new Product(
				row.Cells[1].Value.ToString(),
				row.Cells[2].Value.ToString()
			);
			product.SetId(Convert.ToInt32(row.Cells[0].Value));

			return new FormProduct(connection, product);
		}
	}
	public class FuturaDataAdapter : TableDataAdapter
	{
		public FuturaDataAdapter() : base("Futura")
		{
		}

		public override void OnSetup(NpgsqlDataAdapter adapter, NpgsqlConnection connection, DataGridView view)
		{
			view.DataSource = dataTable;
			view.Columns[0].HeaderText = "ID";
			view.Columns[1].HeaderText = "ID Client";
			view.Columns[2].HeaderText = "Registration date";
			view.Columns[3].HeaderText = "Total sum";
		}
		public override Form CreateInstanceForm(NpgsqlConnection connection, DataGridViewRow row)
		{
			if (row == null) return new FormFutura(connection, null);

			DataRowView rowView = row.DataBoundItem as DataRowView;
			Futura futura = new Futura(rowView.Row);

			return new FormFutura(connection, futura);
		}
	}
	public class FuturaInfoDataAdapter : TableDataAdapter
	{
		public FuturaInfoDataAdapter() : base("Futurainfo")
		{
		}

		public override void OnSetup(NpgsqlDataAdapter adapter, NpgsqlConnection connection, DataGridView view)
		{
			view.DataSource = dataTable;
			view.Columns[0].HeaderText = "ID";
			view.Columns[1].HeaderText = "ID Futura";
			view.Columns[2].HeaderText = "ID Product";
			view.Columns[3].HeaderText = "Quantity";
			view.Columns[4].HeaderText = "Price";
		}

		public override Form CreateInstanceForm(NpgsqlConnection connection, DataGridViewRow row)
		{
			if (row == null) return new FormFuturaInfo(connection, null);

			DataRowView rowView = row.DataBoundItem as DataRowView;
			FuturaInfo futuraInfo = new FuturaInfo(rowView.Row);

			return new FormFuturaInfo(connection, futuraInfo);
		}
	}

	public class ClientReportView : BaseDataAdapter {
		private int idClient;

		public override void Setup(NpgsqlConnection connection, DataGridView view)
		{
			string query = @"
select
	Futura.id,
	Product.name,
	quantity * price as cost
from Futura
left join FuturaInfo
	on Futura.id_client = :id_client
	and FuturaInfo.id_futura = Futura.id
join Product
	on Product.id = FuturaInfo.id_product";

			NpgsqlCommand command = new NpgsqlCommand(query, connection);
			command.Parameters.AddWithValue("id_client", idClient);

			NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command);
			dataSet.Reset();
			adapter.Fill(dataSet);
			dataTable = dataSet.Tables[0];

			view.DataSource = dataTable;
        }

        public void SetIdClient(int idClient) { this.idClient = idClient; }

    }

}
