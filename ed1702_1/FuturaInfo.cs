using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ed1702_1
{
	public class FuturaInfo
	{
		public int Id { get; set; }
		public int IdFutura { get; set; }
		public int IdProduct { get; set; }
		public int Quantity { get; set; }
		public int Price { get; set; }

		public FuturaInfo(int idFutura, int idProduct, int quantity, int price)
		{
			this.Id = -1;
			this.IdFutura = idFutura;
			this.IdProduct = idProduct;
			this.Quantity = quantity;
			this.Price = price;
		}

		public FuturaInfo(DataRow row)
		{
			var cells = row.ItemArray;
			this.Id = Convert.ToInt32(cells[0]);
			this.IdFutura = Convert.ToInt32(cells[1]);
			this.IdProduct = Convert.ToInt32(cells[2]);
			this.Quantity = Convert.ToInt32(cells[3]);
			this.Price = Convert.ToInt32(cells[4]);
		}
	}
}
