using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using System.Xml.Serialization;
using Config;
using HttpClient client = new HttpClient();

string? token = null;
bool pedidoSession = true;

string httpPayment = "https://dotnet-webapi-base-production.up.railway.app/api/payment";
string httpLogin = "https://dotnet-webapi-base-production.up.railway.app/login";

string login;
string senha;


Console.WriteLine("=== BEM VINDO AO PAYMENT GENERATOR CLI ===\n");

Console.WriteLine("Utilize os ID'S para testar um pedido:\n6a10d5b7ae6f124854579c0e\n6a10d5a2ae6f124854579c0d\n6a336ac6ed7b6b3f3340249b\n");

do  //AUTH
{
    try
    {
        Console.Write("Informe seu login: ");
        login = Console.ReadLine();

        Console.Write("Informe sua senha: ");
        senha = Console.ReadLine();

        var res = await client.PostAsJsonAsync(httpLogin, new { cpf = login, password = senha });
        string data = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
        {
            throw new Exception(data);
        }

        token = data;
        Console.WriteLine("\nLogin bem sucedido!");
        break;
        //Se bem sucedido finaliza o loop
    }
    catch(Exception er)
    {
        Console.WriteLine("\n" + er.ToString()+"\n");
        continue;
        //Caso gere um erro, reinicia o loop
    }

}while(true);

do  //SESSION
{
    try
    {    /////////////////////////// INSERÇÃO DE DADOS \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\

        Console.WriteLine("\nInsira os dados do cliente abaixo:\n");

        var pedido = new Pedido();

        Console.Write("Nome: ");
        pedido.nomeCliente = Console.ReadLine();

        Console.Write("Contato: ");
        pedido.contatoCliente = Console.ReadLine();

        Console.Write("Endereço: ");
        pedido.enderecoCliente = Console.ReadLine();

        ///////////////////////////////////////////////////

        do //INSERÇÃO DE PRODUTOS
        {
            Console.WriteLine("\nInsira os dados do produto abaixo:\n");

            var produto = new Produto();

            Console.Write("Produto ID: ");
            produto.produtoId = Console.ReadLine();

            Console.Write("Nome do produto: ");
            produto.nome = Console.ReadLine();

            Console.Write("Quantidade: ");
            produto.quantidade = int.Parse(Console.ReadLine());

            Console.Write("Valor unitário: ");
            produto.valorUnitario = decimal.Parse(Console.ReadLine());

            produto.subtotal = produto.quantidade * produto.valorUnitario;

            pedido.produtos.Add(produto);

            Console.Write("Adicionar outro produto? (s/n): ");
            var resp = Console.ReadLine();

            if (resp?.ToLower() != "s")
                break;

        }while(true);

        pedido.valorTotal = pedido.produtos.Sum(p => p.subtotal);

        Console.WriteLine("\nRevise os dados preenchidos:\n");
        Console.WriteLine(JsonSerializer.Serialize(pedido, new JsonSerializerOptions { WriteIndented = true }));

        Console.Write("\nDeseja confirmar o pedido? (s/n): ");
        var confirmacao = Console.ReadLine();

        if (confirmacao?.ToLower() == "s")
        {
            var response = await client.PostAsJsonAsync(httpPayment, pedido);

            if (!response.IsSuccessStatusCode)
            {
                var erro = await response.Content.ReadAsStringAsync();
                throw new Exception(erro);

            }

            var data = await response.Content.ReadFromJsonAsync<Response>();

            Console.WriteLine("\nLink de pagamento gerado com sucesso!");
            Console.WriteLine($"{data?.url}");

            Process.Start(new ProcessStartInfo
            {
                FileName = $"{data?.url}",
                UseShellExecute = true
            });
        }
        else
        {
            Console.WriteLine("Pedido cancelado");
        }
    }
    catch(Exception er)
    {   //Executa ao gerar um erro em pedidos
        Console.WriteLine("\nErro:");
        Console.WriteLine(er.Message);
    }

    do  //FINALIZAR SESSION
    {
        Console.WriteLine("\nPressione Enter para realizar um novo pedido");
        Console.WriteLine("Pressione Esc para sair");
        ConsoleKeyInfo tecla = Console.ReadKey();

        if (tecla.Key == ConsoleKey.Escape)
        {
            Console.WriteLine("\nObrigado por utilizar nosso sistema, o sistema será encerrado.");
            pedidoSession = false;
            break;
        }
        else if (tecla.Key == ConsoleKey.Enter)
        {
            break;
        }
        else
        {
            Console.WriteLine("\n Tecla inválida, por favor tente novamente.");
            continue;
        }
    } while(true);

} while (pedidoSession);

class Response
{
    public string url { get; set; }
}
