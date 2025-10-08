using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using curso.api;
using curso.api.Models.Usuarios;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;

namespace tests.integrations.Controllers
{
    public class UsuarioControllerTests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly WebApplicationFactory<Startup> _factory;
        private readonly HttpClient _httpClient;
        public UsuarioControllerTests(WebApplicationFactory<Startup> factory)
        {
            _factory = factory;
            _httpClient = _factory.CreateClient();
        }

        //WhenGivenThen
        //Quando_Dado_EntaoResultadoEsperado
        
        [Fact]
        public async Task Logar_InformandoUsuarioESehnhaExistentes_DeveRestornarStatusSucesso()
        {
            //Arrange
            var loginViewModelInput = new LoginViewModelInput
            {
                Login = "Caroline",
                Senha = "123456"
            };
            StringContent content = new StringContent(JsonConvert.SerializeObject(loginViewModelInput), Encoding.UTF8, "application/json");

            //Act
            // 2. Remova .GetAwaiter().GetResult() e use 'await'
            var httpClientRequest = await _httpClient.PostAsync("api/v1/usuario/logar", content);

            //Assert
            Assert.Equal(HttpStatusCode.OK, httpClientRequest.StatusCode);
        }

        [Fact]
        public async Task Registrar_InformandoUsuarioESehnhaExistentes_DeveRestornarStatusSucesso()
        {
            //Arrange
            var registroViewModelInput = new RegistroViewModelInput
            {
                Login = Guid.NewGuid().ToString(), // Usar algo que muda sempre
                Email = Guid.NewGuid().ToString() + "@test.com", // Usar algo que muda sempre
                Senha = "123456"
            };
            StringContent content = new StringContent(JsonConvert.SerializeObject(registroViewModelInput), Encoding.UTF8, "application/json");

            //Act
            var httpClientRequest = await _httpClient.PostAsync("api/v1/usuario/Registrar", content);

            //Assert
            Assert.Equal(HttpStatusCode.Created, httpClientRequest.StatusCode);
        }

    }
}