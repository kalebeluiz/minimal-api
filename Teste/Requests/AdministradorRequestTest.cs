using Microsoft.VisualStudio.TestTools.UnitTesting;
using minimal_api.Infraestrutura.Db;
using minimal_api.Infraestrutura.Servicos;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Test.Helpers;
using minimal_api.DTOs;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using minimal_api;
using minimal_api.Dominio.ModelViews;
using System.Net;

namespace Test.Requests;

[TestClass]
public class AdministradorRequestTest
{
    [ClassInitialize]

    public static void ClassInit(TestContext testContext)
    {
        Setup.ClassInit(testContext);
    }

    [ClassCleanup]

    public static void ClassCleanup() 
    {
        Setup.ClassCleanup();
    }
    
    [TestMethod]
    public async Task TestarGetSetPropriedades()
    {
        // Arrange
        var loginDTO = new LoginDTO
        {
            Email = "adm@teste.com",
            Senha = "123456"
        };

        var content = new StringContent(JsonSerializer.Serialize(loginDTO), Encoding.UTF8, "Application/json");




        // Act
        var response = await Setup.client.PostAsync("administradores/login", content);



        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadAsStringAsync();
        var admLogado = JsonSerializer.Deserialize<AdministradorLogado>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(admLogado?.Email ?? "");
        Assert.IsNotNull(admLogado?.Perfil ?? "");
        Assert.IsNotNull(admLogado?.Token ?? "");

        Console.WriteLine(admLogado?.Token);

        

    }
}