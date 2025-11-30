using App.Core.Model;
using System.Text.RegularExpressions;

string path = string.Empty;

while (path.Length == 0)
{
    Console.WriteLine("Digite o caminho completo do arquivo .csv:");
    path = Console.ReadLine() ?? string.Empty;

    if (path.Length == 0)
    {
        Console.WriteLine("É preciso fornecer o caminho completo do arquivo para prosseguir...");
        continue;
    }

    try
    {
        if (File.Exists(path) == false)
        {
            Console.WriteLine("Arquivo não existe ou você não tem permissão para acessá-lo");
            path = string.Empty;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

string directoryPath = string.Empty;

while (directoryPath.Length == 0)
{
    Console.WriteLine("Digite o caminho completo da pasta aonde os arquivos serão gravados:");
    directoryPath = Console.ReadLine() ?? string.Empty;

    if (directoryPath.Length == 0)
    {
        Console.WriteLine("É preciso fornecer o caminho completo da pasta aonde os arquivos serão gravados...");
        continue;
    }

    if (Directory.Exists(directoryPath) == false)
    {
        Console.WriteLine("Pasta não existe ou você não tem permissão para acessá-la");
        directoryPath = string.Empty;
    }
}

List<ProdutoModel> produtoList = new();
try
{
    StreamReader streamReader = new StreamReader(path);
    string? line = streamReader.ReadLine();
    while (line != null)
    {
        line = streamReader.ReadLine();
        ProdutoModel? produtoModel = ProdutoModel.ConvertCsvTextLineToModel(line);
        if (produtoModel != null)
        {
            produtoList.Add(produtoModel);
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine("Encerrando o programa devido ao erro acima!");
    Environment.Exit(0);
}

Dictionary<string, MercadoModel> mercadoDictionary = new();

foreach (ProdutoModel produto in produtoList)
{
    if (mercadoDictionary.ContainsKey(produto.MercadoNome) == false)
    {
        mercadoDictionary.Add(produto.MercadoNome, new MercadoModel());
        string nome = produto.MercadoNome;
    }

    MercadoModel mercadoModel = mercadoDictionary[produto.MercadoNome];
    try
    {
        ProdutoModel produtoSelecionado = ComparadorProdutoMercadoModel.ProdutoComMenorPreco(produtoList, produto.Ean);

        if (produtoSelecionado.MercadoNome.Equals(mercadoModel.Nome))
        {
            mercadoModel.ProdutoList.Add(produtoSelecionado);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

foreach (MercadoModel mercadoModel in mercadoDictionary.Values)
{
    string filePath = $"{directoryPath}\\{Regex.Replace(mercadoModel.Nome, "[^A-Za-z0-9]", "_")}.txt";

    if (File.Exists(filePath))
    {
        File.Delete(filePath);
    }

    StreamWriter streamWriter = new StreamWriter(filePath);

    foreach (ProdutoModel produto in mercadoModel.ProdutoList)
    {
        streamWriter.WriteLine($"Produto: {produto.Nome} custa R$ {produto.Preco} ({produto.UnidadeDeVendas})");
        streamWriter.Flush();
    }

    streamWriter.Close();
}