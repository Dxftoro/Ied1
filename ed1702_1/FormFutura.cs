using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ed1702_1
{
    public partial class FormFutura : Form
    {
        private NpgsqlConnection connection;
        private List<Client> clients;
        private List<Product> products;
        private Futura futura;

        public FormFutura(NpgsqlConnection connection, Futura futura)
        {
            this.connection = connection;
            this.clients = new List<Client>();
            this.products = new List<Product>();
            this.futura = futura;
            LoadClients();
            //LoadProducts();
            InitializeComponent();
        }

        private void LoadClients()
        {
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT * FROM Client", connection);
            System.Data.DataSet dataSet = new System.Data.DataSet();
            adapter.Fill(dataSet);

            System.Data.DataTable dataTable = dataSet.Tables[0];
            foreach (DataRow row in dataTable.Rows)
            {
                var cells = row.ItemArray;
                Client client = new Client(cells[1].ToString(), cells[2].ToString(), cells[3].ToString());
                client.Id = (int)cells[0];
                clients.Add(client);
            }
        }

        private void LoadProducts()
        {
            //NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT * FROM Product", connection);
            //System.Data.DataSet dataSet = new System.Data.DataSet();
            //adapter.Fill(dataSet);

            //System.Data.DataTable dataTable = dataSet.Tables[0];
            //foreach (DataRow row in dataTable.Rows)
            //{
            //    var cells = row.ItemArray;
            //    Product product = new Product(cells[1].ToString(), cells[2].ToString());
            //    product.SetId((int)cells[0]);
            //    products.Add(product);
            //}
        }

        private Client GetSelectedClient()
        {
            int index = clientsBox.SelectedIndex;
            Debug.WriteLine("AA+++++++++++++++++++ INDEX: " + index);

            if (index >= 0) return clients[index];
            return null;
        }

        private void FormFutura_Load(object sender, EventArgs e)
        {
            foreach (Client client in clients)
            {
                clientsBox.Items.Add(client);
                if (futura != null && client.Id == futura.IdClient)
                {
                    clientsBox.SelectedIndex = clientsBox.Items.Count - 1;
                }
            }

            if (futura == null) return;
            dateTimePicker1.Value = DateTime.Parse(futura.RegDate);
        }

        private void InsertFutura(Client client)
        {
            NpgsqlCommand command = new NpgsqlCommand("INSERT INTO Futura (id_client, reg_date) VALUES (:id_client, :reg_date) RETURNING id", connection);
            command.Parameters.AddWithValue("id_client", client.Id);
            command.Parameters.AddWithValue("reg_date", dateTimePicker1.Value);
            command.ExecuteNonQuery();
        }

        private void UpdateFutura(Client client)
        {
            NpgsqlCommand command = new NpgsqlCommand("UPDATE Futura SET id_client = :id_client, reg_date = :reg_date WHERE id = :id", connection);
            command.Parameters.AddWithValue("id", futura.Id);
            command.Parameters.AddWithValue("id_client", client.Id);
            command.Parameters.AddWithValue("reg_date", dateTimePicker1.Value);
            command.ExecuteNonQuery();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            Client client = GetSelectedClient();

            try
            {
                if (futura == null) InsertFutura(client);
                else UpdateFutura(client);
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Close();

        }
    }
}
