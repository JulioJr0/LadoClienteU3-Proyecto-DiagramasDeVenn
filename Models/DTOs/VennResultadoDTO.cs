namespace Lado_ClienteU3_Proyecto_DiagramasDeVenn.Models.DTOs
{
    public class VennResultadoDTO
    {
        public List<string> Interseccion { get; set; } = new List<string>();
        public List<string> Union { get; set; } = new List<string>();
        public List<string> DiferenciaA_B { get; set; } = new List<string>();
        public List<string> DiferenciaB_A { get; set; } = new List<string>(); 
    }
}
