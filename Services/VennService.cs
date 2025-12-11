using Lado_ClienteU3_Proyecto_DiagramasDeVenn.Models.DTOs;

namespace Lado_ClienteU3_Proyecto_DiagramasDeVenn.Services
{
    public class VennService
    {
        public VennResultadoDTO CalcularDiagrama(VennInputDTO dto)
        {
            var A = dto.ConjuntoA;
            var B = dto.ConjuntoB;

            //UNIÓN (AB)
            var union = new List<string>();

            // Agregamos todos los de A
            foreach (var itemA in A)
            {
                if (!union.Contains(itemA))
                    union.Add(itemA);
            }

            //Agregamos todos los de B, evitando duplicados
            foreach (var itemB in B)
            {
                if (!union.Contains(itemB))
                    union.Add(itemB);
            }

            //INTERSECCIÓN (AB)
            var interseccion = new List<string>();

            foreach (var itemA in A)
            {
                if (B.Contains(itemA) && !interseccion.Contains(itemA))
                    interseccion.Add(itemA);
            }

            //DIFERENCIA A-B
            var diferenciaA_B = new List<string>();

            foreach (var itemA in A)
            {
                if (!B.Contains(itemA) && !diferenciaA_B.Contains(itemA))
                    diferenciaA_B.Add(itemA);
            }

            //DIFERENCIA B-A
            var diferenciaB_A = new List<string>();

            foreach (var itemB in B)
            {
                if (!A.Contains(itemB) && !diferenciaB_A.Contains(itemB))
                    diferenciaB_A.Add(itemB);
            }

            return new VennResultadoDTO
            {
                Union = union,
                Interseccion = interseccion,
                DiferenciaA_B = diferenciaA_B,
                DiferenciaB_A = diferenciaB_A
            };
        }
    }
}
