namespace AgenciaTurismo.Services;

public delegate decimal CalculateDelegate(decimal preco);

public static class DescontoService
{
    public static readonly CalculateDelegate AplicarDesconto10Porcento =
        preco => preco - (preco * 0.10m);

    public static readonly CalculateDelegate AplicarDesconto20Porcento =
        preco => preco - (preco * 0.20m);

    public static readonly CalculateDelegate AplicarDesconto5Porcento =
        preco => preco - (preco * 0.05m);
}
