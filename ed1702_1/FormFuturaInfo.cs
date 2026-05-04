using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace ed1702_1
{
    public partial class FormFuturaInfo : Form
    {
        private NpgsqlConnection connection;
        private List<Product> products;
        private List<Futura> futuras;
        private FuturaInfo futuraInfo;

        public FormFuturaInfo(NpgsqlConnection connection, FuturaInfo futuraInfo)
        {
            this.connection = connection;
            this.products = new List<Product>();
            this.futuras = new List<Futura>();
            this.futuraInfo = futuraInfo;
            LoadFuturas();
            LoadProducts();
            InitializeComponent();
        }

        private void LoadProducts()
        {
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT * FROM Product", connection);
            System.Data.DataSet dataSet = new System.Data.DataSet();
            adapter.Fill(dataSet);

            System.Data.DataTable dataTable = dataSet.Tables[0];
            foreach (DataRow row in dataTable.Rows)
            {
                products.Add(new Product(row));
            }
        }

        private void LoadFuturas()
        {
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter("SELECT * FROM Futura", connection);
            System.Data.DataSet dataSet = new System.Data.DataSet();
            adapter.Fill(dataSet);

            System.Data.DataTable dataTable = dataSet.Tables[0];
            foreach (DataRow row in dataTable.Rows)
            {
                futuras.Add(new Futura(row));
            }
        }

        private Product GetSelectedProduct()
        {
            int index = productsBox.SelectedIndex;
            if (index >= 0) return products[index];
            return null;
        }

        private Futura GetSelectedFutura()
        {
            int index = futurasBox.SelectedIndex;
            if (index >= 0) return futuras[index];
            return null;
        }

        private void FormFuturaInfo_Load(object sender, EventArgs e)
        {
            foreach (Product product in products)
            {
                productsBox.Items.Add(product);
                if (futuraInfo != null && product.Id == futuraInfo.IdProduct)
                {
                    productsBox.SelectedIndex = productsBox.Items.Count - 1;
                }
            }

            foreach (Futura futura in futuras)
            {
                futurasBox.Items.Add(futura);
                if (futuraInfo != null && futura.Id == futuraInfo.IdFutura)
                {
                    futurasBox.SelectedIndex = futurasBox.Items.Count - 1;
                }
            }

            if (futuraInfo == null) return;
            quantityNumeric.Value = futuraInfo.Quantity;
            priceNumeric.Value = futuraInfo.Price;
        }

        private void InsertFuturaInfo(Product product, Futura futura)
        {
            NpgsqlCommand command = new NpgsqlCommand("INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES (:id_futura, :id_product, :quantity, :price)", connection);
            command.Parameters.AddWithValue("id_futura", futura.Id);
            command.Parameters.AddWithValue("id_product", product.Id);
            command.Parameters.AddWithValue("quantity", quantityNumeric.Value);
            command.Parameters.AddWithValue("price", priceNumeric.Value);
            command.ExecuteNonQuery();
        }

        private void UpdateFuturaInfo(Product product, Futura futura)
        {
            NpgsqlCommand command = new NpgsqlCommand("UPDATE FuturaInfo SET id_futura = :id_futura, id_product = :id_product, quantity = :quantity, price = :price WHERE id = :id", connection);
            command.Parameters.AddWithValue("id", futuraInfo.Id);
            command.Parameters.AddWithValue("id_futura", futura.Id);
            command.Parameters.AddWithValue("id_product", product.Id);
            command.Parameters.AddWithValue("quantity", quantityNumeric.Value);
            command.Parameters.AddWithValue("price", priceNumeric.Value);
            command.ExecuteNonQuery();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            Product product = GetSelectedProduct();
            Futura futura = GetSelectedFutura();

            try
            {
                if (futuraInfo == null) InsertFuturaInfo(product, futura);
                else UpdateFuturaInfo(product, futura);
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Close();
        }
    }
}
