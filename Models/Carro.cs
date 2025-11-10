namespace SistemaDeVeiculosMVC.Models
{
    public class Carro : Veiculo
    {
        public Carro()
        {
            Tipo = "Carro";
        }

        public override double CalcularRevisao() => 500.00;
    }
}
