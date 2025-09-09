public class Cronometro
{
    private DateTime? inicio;
    private DateTime? fim;
    private bool rodando = false;

    public void Start()
    {
        if (rodando)
            throw new InvalidOperationException("O cronômetro já está em execução.");

        inicio = DateTime.Now;
        fim = null;
        rodando = true;
    }
    public void Stop()
    {
        if (!rodando)
            throw new InvalidOperationException("O cronômetro não está em execução.");

        fim = DateTime.Now;
        rodando = false;
    }

    public TimeSpan Duracao()
    {
        if (inicio == null)
            throw new InvalidOperationException("O cronômetro não foi iniciado.");

        if (rodando)
            return DateTime.Now - inicio.Value;

        return fim.Value - inicio.Value;
    }
}