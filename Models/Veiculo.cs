namespace SistemaDeVeiculosMVC.Models
{
    public abstract class Veiculo

    {
        public string Tipo { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Ano { get; set; }

        public abstract double CalcularRevisao();

        public virtual string ExibirResumo()
        {
            return $"[{Tipo}]Modelo: {Modelo} - Ano: {Ano} - Revisão: R$ {CalcularRevisao():F2}";
        }
    }
}
