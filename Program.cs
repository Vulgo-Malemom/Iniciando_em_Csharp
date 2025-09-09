class Program
{
    static void Main()
    {
        Cronometro cron = new Cronometro();

        Console.WriteLine("Iniciando cronômetro...");
        cron.Start();

        // Simula uma tarefa que dura 3 segundos
        Thread.Sleep(15000);

        cron.Stop();
        Console.WriteLine($"Duração medida: {cron.Duracao().TotalSeconds} segundos");

        // Exemplo de chamada com erro
        try
        {
            cron.Start();
            cron.Start(); // isso vai dar exceção
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
    }
}