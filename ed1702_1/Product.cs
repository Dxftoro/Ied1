using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ed1702_1
{
    public class Product
    {
        private int id;
        private string name;
        private string ed;

        public Product(string name, string ed)
        {
            this.id = -1;
            this.name = name;
            this.ed = ed;
        }

        public Product(DataRow row)
        {
            var cells = row.ItemArray;
            this.id = (int)cells[0];
            this.name = cells[1].ToString();
            this.ed = cells[2].ToString();
        }

        public string Name { get { return name; } }
        public string Ed { get { return ed; } }
        public int Id { get { return id; } }

        public void SetId(int id) { this.id = id; }
        public override string ToString() { return "Product[" + id + "]: " + name + " " + ed; }
    }
}
