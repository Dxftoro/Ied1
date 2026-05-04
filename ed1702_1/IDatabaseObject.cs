using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ed1702_1
{
    internal interface IDatabaseObject
    {
        void Insert(NpgsqlConnection connection); 
    }
}
