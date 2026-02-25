namespace FileManageApp;

public class UI
{
    private Service _file = new();


    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("======= Gerenciador de Arquivos =======");
            Console.WriteLine("1 - Criar");
            Console.WriteLine("2 - Ler");
            Console.WriteLine("3 - Editar");
            Console.WriteLine("4 - Apagar");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("=================================");
            Console.Write("Entrada: ");

            var options = Console.ReadLine();

            if (options == "0")
                break;

            switch (options)
            {
                case "1":
                    CriarArquivo();
                    break;

                case "2":
                    LerArquivo();
                    break;

                case "3":
                    EidtarArquivo();
                    break;

                case "4":
                    ApagarArquivo();
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;

            }

        }

    }

    public void CriarArquivo()
    {
        Console.Clear();
        Console.WriteLine("===== Criar Arquivo =====");
        try
        {
            string fileName = LerString("Digite o nome do arquivo: ");

            if (!File.Exists(fileName))
            {

                _file.Criar(fileName);
                Console.WriteLine("Arquivo criado com sucesso!");
                Console.WriteLine();
                Continuar();
            }
            else
            {
                Console.WriteLine("Arquivo já existe!");
                Console.WriteLine();
                Continuar();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Finalizado.");
        }

    }

    public void EidtarArquivo()
    {
        Console.Clear();
        Console.WriteLine("===== Editar Arquivo ======");
        try
        {
            string fileName = LerString("Digite o nome do arquivo: ");
            if (File.Exists(fileName))
            {
                string conteudo = LerString("Entre com o conteudo do arquivo: ");
                _file.Editar(fileName, conteudo);
                Console.WriteLine();
                Console.WriteLine("Arquivo editado com sucesso!");
            }
            else
            {
                Console.WriteLine("Arquivo não encontrado");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Finalizado.");
        }
    }

    public void LerArquivo()
    {
        Console.Clear();
        Console.WriteLine("===== Abrindo Arquivo =====");
        try
        {
            string fileName = LerString("Digite o nome do arquivo: ");
            Console.WriteLine();
            
            if (File.Exists(fileName))
            {
                _file.Ler(fileName);
                Console.WriteLine();
                Continuar();

            }
            else
            {
                Console.WriteLine("Arquivo não encontrado!");
                Continuar();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Finalizado.");
        }
    }

    public void ApagarArquivo()
    {
        Console.Clear();
        Console.WriteLine("====== Excluir Arquivo ======");
        try
        {
            string fileName = LerString("Digite o nome do arquivo:");
            if (File.Exists(fileName))
            {
                _file.Apagar(fileName);
                Console.WriteLine("Arquivo apagado com sucesso!");
                Console.WriteLine();
                Continuar();
            }
            else
            {
                Console.WriteLine("Arquivo não encontrado!");
                Continuar();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Finalizado.");
        }

    }

    public string LerString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string entrada = Console.ReadLine().Trim();
            if (!string.IsNullOrWhiteSpace(entrada))
            {
                return entrada;
            }
            else
            {
                Console.WriteLine("Não pode conter espaço em branco");
                Thread.Sleep(1500);
            }
        }
    }

    public void Continuar()
    {

        Console.WriteLine("Aperte qualquer tecla para continuar...");
        Console.ReadKey();
    }
}