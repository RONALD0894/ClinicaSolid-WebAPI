using ClinicaSolid_WebAPI.Core.Dtos;
using ClinicaSolid_WebAPI.Core.Interfaces;
using ClinicaSolid_WebAPI.Core.Models;
using ClinicaSolid_WebAPI.Core.Services;
using Moq;
using System.Timers;
using Xunit;

namespace ClinicaSolid_WebAPI.Tests
{
    public class CitaServiceTests
    {
        // Mockeamos las dos interfaces de tu servicio
        private readonly Mock<ICitaRepository> mockCita = new();
        private readonly Mock<IPacienteRepository> mockPaciente = new();

        // System Under Test
        private readonly CitaService sut;

        private const int PacienteId = 1;
        private const int CitaId = 10;

        // xUnit crea una instancia por prueba
        public CitaServiceTests()
        {
            sut = new CitaService(
                mockCita.Object,
                mockPaciente.Object
            );
        }

        // Helper para crear una cita de prueba
        private Cita CrearCita()
        {
            return new Cita
            {
                Id = CitaId,
                PacienteId = PacienteId,
                MedicoId = 2,
                FechaHora = DateTime.UtcNow.AddDays(2),
                Motivo = "Consulta general",
                Estado = "Programada"
            };
        }

        // ---------------------------------------------------
        // PRUEBA 1: Obtener todas las citas
        // ---------------------------------------------------

        [Fact]
        public async Task ObtenerTodasAsync_ExistenCitas_RetornaDtos()
        {
            // Arrange
            var citas = new List<Cita>
            {
                CrearCita()
            };

            mockCita
                .Setup(r => r.ObtenerTodasAsync())
                .ReturnsAsync(citas);

            // Act
            var resultado = await sut.ObtenerTodasAsync();

            // Assert
            var cita = Assert.Single(resultado);

            Assert.Equal(CitaId, cita.Id);
            Assert.Equal(PacienteId, cita.PacienteId);
            Assert.Equal("Consulta general", cita.Motivo);

            mockCita.Verify(
                r => r.ObtenerTodasAsync(),
                Times.Once
            );
        }

        // ---------------------------------------------------
        // PRUEBA 2: Obtener una cita existente
        // ---------------------------------------------------

        [Fact]
        public async Task ObtenerPorIdAsync_CitaExiste_RetornaCita()
        {
            // Arrange
            var cita = CrearCita();

            mockCita
                .Setup(r => r.ObtenerPorIdAsync(CitaId))
                .ReturnsAsync(cita);

            // Act
            var resultado = await sut.ObtenerPorIdAsync(CitaId);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(CitaId, resultado.Id);
            Assert.Equal("Programada", resultado.Estado);

            mockCita.Verify(
                r => r.ObtenerPorIdAsync(CitaId),
                Times.Once
            );
        }

        // ---------------------------------------------------
        // PRUEBA 3: Obtener una cita inexistente
        // ---------------------------------------------------

        [Fact]
        public async Task ObtenerPorIdAsync_CitaNoExiste_RetornaNull()
        {
            // Arrange
            mockCita
                .Setup(r => r.ObtenerPorIdAsync(999))
                .ReturnsAsync((Cita)null!);

            // Act
            var resultado = await sut.ObtenerPorIdAsync(999);

            // Assert
            Assert.Null(resultado);
        }

        // ---------------------------------------------------
        // PRUEBA 4: Registrar una cita válida
        // ---------------------------------------------------

        [Fact]
        public async Task GuardarAsync_CitaValida_GuardaCorrectamente()
        {
            // Arrange
            var dto = new CrearCitaDto
            {
                PacienteId = PacienteId,
                Fecha = DateTime.UtcNow.AddDays(3),
                Motivo = "Consulta médica"
            };

            mockPaciente
                .Setup(r => r.ObtenerPorIdAsync(PacienteId))
                .ReturnsAsync(new Paciente { Id = PacienteId });

            mockCita
                .Setup(r => r.GuardarAsync(It.IsAny<Cita>()))
                .ReturnsAsync((Cita cita) => cita);

            // Act
            var resultado = await sut.GuardarAsync(dto);

            // Assert
            Assert.Equal(PacienteId, resultado.PacienteId);
            Assert.Equal("Programada", resultado.Estado);
            Assert.Equal("Consulta médica", resultado.Motivo);

            mockCita.Verify(
                r => r.GuardarAsync(It.Is<Cita>(c =>
                    c.PacienteId == PacienteId &&
                    c.Estado == "Programada" &&
                    c.Motivo == "Consulta médica"
                )),
                Times.Once
            );
        }

        // ---------------------------------------------------
        // PRUEBA 5: Registrar cita con fecha pasada
        // ---------------------------------------------------

        [Fact]
        public async Task GuardarAsync_FechaPasada_LanzaExcepcion()
        {
            // Arrange
            var dto = new CrearCitaDto
            {
                PacienteId = PacienteId,
                Fecha = DateTime.UtcNow.AddDays(-2),
                Motivo = "Control médico"
            };

            // Act + Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => sut.GuardarAsync(dto)
            );

            Assert.Equal(
                "La fecha de la cita debe ser futura.",
                ex.Message
            );

            mockCita.Verify(
                r => r.GuardarAsync(It.IsAny<Cita>()),
                Times.Never
            );
        }

        // ---------------------------------------------------
        // PRUEBA 6: Paciente inexistente
        // ---------------------------------------------------

        [Fact]
        public async Task GuardarAsync_PacienteNoExiste_LanzaExcepcion()
        {
            // Arrange
            var dto = new CrearCitaDto
            {
                PacienteId = 999,
                Fecha = DateTime.UtcNow.AddDays(2),
                Motivo = "Consulta general"
            };

            mockPaciente
                .Setup(r => r.ObtenerPorIdAsync(999))
                .ReturnsAsync((Paciente)null!);

            // Act + Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => sut.GuardarAsync(dto)
            );

            Assert.Equal(
                "Paciente no encontrado.",
                ex.Message
            );

            mockCita.Verify(
                r => r.GuardarAsync(It.IsAny<Cita>()),
                Times.Never
            );
        }

        // ---------------------------------------------------
        // PRUEBA 7: Cancelar una cita existente
        // ---------------------------------------------------

        [Fact]
        public async Task CancelarAsync_CitaExiste_CambiaEstado()
        {
            // Arrange
            var cita = CrearCita();

            mockCita
                .Setup(r => r.ObtenerPorIdAsync(CitaId))
                .ReturnsAsync(cita);

            // Act
            var resultado = await sut.CancelarAsync(CitaId);

            // Assert
            Assert.True(resultado);
            Assert.Equal("Cancelada", cita.Estado);

            mockCita.Verify(
                r => r.GuardarAsync(It.Is<Cita>(c =>
                    c.Id == CitaId &&
                    c.Estado == "Cancelada"
                )),
                Times.Once
            );
        }

        // ---------------------------------------------------
        // PRUEBA 8: Cancelar una cita inexistente
        // ---------------------------------------------------

        [Fact]
        public async Task CancelarAsync_CitaNoExiste_RetornaFalse()
        {
            // Arrange
            mockCita
                .Setup(r => r.ObtenerPorIdAsync(999))
                .ReturnsAsync((Cita)null!);

            // Act
            var resultado = await sut.CancelarAsync(999);

            // Assert
            Assert.False(resultado);

            mockCita.Verify(
                r => r.GuardarAsync(It.IsAny<Cita>()),
                Times.Never
            );
        }

        // ---------------------------------------------------
        // PRUEBA 9: Actualizar una cita existente
        // ---------------------------------------------------

        [Fact]
        public async Task ActualizarAsync_CitaExiste_ActualizaDatos()
        {
            // Arrange
            var cita = CrearCita();
            var nuevaFecha = DateTime.UtcNow.AddDays(5);

            var dto = new ActualizarCitaDto
            {
                FechaHora = nuevaFecha,
                Estado = "Reprogramada",
                Motivo = "Control de resultados"
            };

            mockCita
                .Setup(r => r.ObtenerPorIdAsync(CitaId))
                .ReturnsAsync(cita);

            // Act
            var resultado = await sut.ActualizarAsync(CitaId, dto);

            // Assert
            Assert.Equal(nuevaFecha, resultado.Fecha);
            Assert.Equal("Reprogramada", resultado.Estado);
            Assert.Equal("Control de resultados", resultado.Motivo);

            mockCita.Verify(
                r => r.GuardarAsync(It.Is<Cita>(c =>
                    c.Id == CitaId &&
                    c.Estado == "Reprogramada" &&
                    c.Motivo == "Control de resultados"
                )),
                Times.Once
            );
        }

        // ---------------------------------------------------
        // PRUEBA 10: Eliminar una cita existente
        // ---------------------------------------------------

        [Fact]
        public async Task EliminarAsync_CitaExiste_EliminaCorrectamente()
        {
            // Arrange
            var cita = CrearCita();

            mockCita
                .Setup(r => r.ObtenerPorIdAsync(CitaId))
                .ReturnsAsync(cita);

            // Act
            var resultado = await sut.EliminarAsync(CitaId);

            // Assert
            Assert.True(resultado);

            mockCita.Verify(
                r => r.EliminarAsync(CitaId),
                Times.Once
            );
        }
    }
}