namespace Domain.Models.Results;

public class Result
{
    public bool Sucesso { get; }
    public int Codigo { get; }
    public string Mensagem { get; }
    public string? Detalhes { get; }

    protected Result(bool sucesso, int codigo, string mensagem, string? detalhes)
    {
        Sucesso = sucesso;
        Codigo = codigo;
        Mensagem = mensagem;
        Detalhes = detalhes;
    }

    public static Result Ok(string mensagem = "Operação realizada com sucesso.")
        => new(true, 200, mensagem, null);

    public static Result Erro(string mensagem, string detalhes, int codigoErro = 500)
        => new(false, codigoErro, mensagem, detalhes);
}

public class Result<T> : Result
{
    public T? Dados { get; }

    private Result(bool sucesso, int codigo, string mensagem, string? detalhes, T? dados)
    : base(sucesso, codigo, mensagem, detalhes)
    {
        Dados = dados;
    }

    public static Result<T> Ok(T dados, string mensagem = "Operação realizada com sucesso.")
        => new(true, 200, mensagem, null, dados);

    public static new Result<T> Erro(string mensagem, string detalhes, int codigoErro = 500)
        => new(false, codigoErro, mensagem, detalhes, default);
}