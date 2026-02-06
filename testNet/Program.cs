public class Program 
{
    public static void Main(string[] args) 
    {
        // Se deja vacío porque xUnit se encargará de los tests
    }
}

namespace testNet
{

    public class Ascensor
    {
        public int PlantaActual { get; private set; }
        public int MaxPlantas { get; private set; }
        public bool PuertaAbierta { get; private set; }

        public Ascensor(int maxPlantas)
        {
            PlantaActual = 0;
            MaxPlantas = maxPlantas;
            PuertaAbierta = false;
        }

        public void Subir()
        {
            if (PlantaActual < MaxPlantas)
                PlantaActual++;
        }

        public void Bajar()
        {
            if (PlantaActual > 0)
                PlantaActual--;
        }

        public bool IrAPlanta(int planta)
        {
            if (planta >= 0 && planta <= MaxPlantas)
            {
                PlantaActual = planta;
                return true;
            }
            return false;
        }

        public void AbrirPuerta()
        {
            PuertaAbierta = true;
        }

        public void CerrarPuerta()
        {
            PuertaAbierta = false;
        }
    }
}
