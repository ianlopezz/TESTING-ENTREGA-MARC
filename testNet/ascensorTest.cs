using Xunit; 
using System;

namespace testNet
{
 
    public class AscensorTests
    {
    

        [Fact] 
        public void Test_EstadoInicial()
        {
            var ascensor = new Ascensor(10);
            // Aserciones
            Assert.Equal(0, ascensor.PlantaActual);
            Assert.Equal(10, ascensor.MaxPlantas);
            Assert.False(ascensor.PuertaAbierta);
        }

        [Fact] 
        public void Test_MovimientoManual()
        {
            var ascensor = new Ascensor(5);
            ascensor.Subir();
            ascensor.Subir();
            
            Assert.Equal(2, ascensor.PlantaActual);
            Assert.True(ascensor.PlantaActual > 0);
            Assert.InRange(ascensor.PlantaActual, 0, 5);
        }

        [Theory] 
        [InlineData(5, true)]
        [InlineData(15, false)]
        [InlineData(-1, false)]
        public void Test_IrAPlanta_Limites(int destino, bool esperado)
        {
            var ascensor = new Ascensor(10);
            bool resultado = ascensor.IrAPlanta(destino);

            Assert.Equal(esperado, resultado);
            Assert.NotNull(ascensor);
            if (esperado) Assert.Equal(destino, ascensor.PlantaActual);
            else Assert.NotEqual(destino, ascensor.PlantaActual);
        }

        [Fact]
        public void Test_Seguridad_NoBajarDeCero()
        {
            var ascensor = new Ascensor(10);
            ascensor.Bajar(); 

            Assert.Equal(0, ascensor.PlantaActual);
            Assert.IsType<int>(ascensor.PlantaActual);
            Assert.True(ascensor.PlantaActual >= 0);
        }

        [Fact]
        public void Test_GestionPuertas()
        {
            var ascensor = new Ascensor(3);
            ascensor.AbrirPuerta();
            bool abierta = ascensor.PuertaAbierta;
            ascensor.CerrarPuerta();
            bool cerrada = !ascensor.PuertaAbierta;

            Assert.True(abierta);
            Assert.True(cerrada);
            Assert.False(ascensor.PuertaAbierta);
        }
    }
}