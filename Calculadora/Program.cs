var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:8000");

var app = builder.Build();


app.MapGet("/", () => {
    return Results.Ok ("API em exercução ...");
});

app.MapGet("/operacoes", () => {
    return Results.Ok (new
     {
        mensagem = "Escolha a operação que deseja:",
        operacoes = new string [] {"soma","subtracao", "multiplicacao", "divisao"}
    });
});

app.MapGet("/calcula/soma/{valor1}/{valor2}", (int valor1, int valor2) => 
{
    int resultado = valor1 + valor2;
    return Results.Ok (new
    {
        operacao = "soma",
        valor1 = valor1,
        valor2 = valor2,
        resultado = resultado
     });  
});

app.MapGet("/calcula/subtracao/{valor1}/{valor2}", (int valor1, int valor2) =>
{
    int resultado = valor1 - valor2;
    return Results.Ok(new
    {
        operacao = "subtracao",
        valor1 = valor1,
        valor2 = valor2,
        resultado = resultado
    });
});

app.MapGet("/calcula/multiplicacao/{valor1}/{valor2}", (int valor1, int valor2) =>
{
    int resultado = valor1 * valor2;
    return Results.Ok(new
    {
        operacao = "multiplicacao",
        valor1 = valor1,
        valor2 = valor2,
        resultado = resultado
    });
});

app.MapGet("/calcula/divisao/{valor1}/{valor2}", (int valor1, int valor2) =>
{
    if (valor2 == 0)
    {
        return Results.BadRequest(new
        {
            erro = "ERRO: Não é possível realizar divisão por zero!"
        });
    }

    int resultado = valor1 / valor2;
    return Results.Ok(new
    {
        operacao = "divisao",
        valor1 = valor1,
        valor2 = valor2,
        resultado = resultado
    });
});

app.Run();