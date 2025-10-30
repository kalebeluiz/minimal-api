using minimal_api.Dominio.Entidades;

namespace Test.Domain.Entidades;

[TestClass]
public class VeiculoTest
{
    [TestMethod]
    public void TestarGetSetPropriedades()
    {
        // Arrange
        var veiculo = new Veiculo();

        // Act
        veiculo.Id = 1;
        veiculo.Nome = "Golf";
        veiculo.Marca = "Volkswagen";
        veiculo.Ano = 2004;

        // Assert
        Assert.AreEqual(1, veiculo.Id);
        Assert.AreEqual("Golf", veiculo.Nome);
        Assert.AreEqual("Volkswagen", veiculo.Marca);
        Assert.AreEqual(2004, veiculo.Ano);
    }
}
