using System.IO;

namespace FileManageApp;

public class Service
{
    public void Criar(string path)
    {
        File.Create(path).Close();
    }


    public void Ler(string path)
    {
        string conteudo = File.ReadAllText(path);
        Console.WriteLine(conteudo);

    }

    public void Editar(string path, string conteudo)
    {
            File.WriteAllText(path, conteudo);
    }

    public void Apagar(string path)
    {
        File.Delete(path);
    }
}