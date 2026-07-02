using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Config
{
    public class Pedido
    {
        public List<Produto> produtos { get; set; } = new();
        public decimal valorTotal { get; set; }
        public string nomeCliente { get; set; }
        public string contatoCliente { get; set; }
        public string enderecoCliente { get; set; }
    }

    public class Produto
    {
        public string produtoId { get; set; }
        public string nome { get; set; }
        public int quantidade { get; set; }
        public decimal valorUnitario { get; set; }
        public decimal subtotal { get; set; }
    }


}


