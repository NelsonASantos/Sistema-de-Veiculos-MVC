namespace SistemaDeVeiculosMVC.Models
{
    public class Moto : Veiculo
    {
        public Moto()
        {
            Tipo = "Moto";
        }

        public override double CalcularRevisao() => 300.00;
    }
}
