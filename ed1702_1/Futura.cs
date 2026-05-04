using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace ed1702_1
{
    public class Futura
    {
        public int Id { get; set; }
        public int IdClient { get; set; }
        public string RegDate { get; set; }
        public int TotalSum { get; set; }

        public Futura(int idClient, string regDate, int totalSum)
        {
            this.Id = -1;
            this.IdClient = idClient;
            this.RegDate = regDate;
            this.TotalSum = totalSum;
        }

        public Futura(DataRow row)
        {
            var cells = row.ItemArray;
            this.Id = ((int)cells[0]);
            this.IdClient = Convert.ToInt32(cells[1]);
            this.RegDate = cells[2].ToString();
            this.TotalSum = Convert.ToInt32(cells[3]);
        }

        public override string ToString()
        {
            return "Futura [" + Id + "]: " + IdClient + " " + RegDate + " " + TotalSum;
        }
    }
}
