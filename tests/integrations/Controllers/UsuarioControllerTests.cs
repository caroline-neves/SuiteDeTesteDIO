using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using AutoBogus;
using Bogus;
using curso.api;
using curso.api.Models.Usuarios;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using Xunit.Abstractions;

namespace tests.integrations.Controllers
{
    public class UsuarioControllerTests : IClassFixture<WebApplicationFactory<Startup>>, IAsyncLifetime
    {
        private readonly WebApplicationFactory<Startup> _factory;
        protected readonly HttpClient _httpClient;
        protected readonly ITestOutputHelper _output;
        protected RegistroViewModelInput RegistroViewModelInput;
        protected LoginViewModelOutput LoginViewModelOutput;

        public UsuarioControllerTests(WebApplicationFactory<Startup> factory, ITestOutputHelper output)
        {
            _factory = factory;
            _output = output;
            _httpClient = _factory.CreateClient();
        }

        public async Task InitializeAsync()
        {
            await Registrar_InformandoUsuarioESehnhaExistentes_DeveRestornarStatusSucesso();
            await Logar_InformandoUsuarioESehnhaExistentes_DeveRestornarStatusSucesso();
        }
        public async Task DisposeAsync()
        {
            _httpClient.Dispose();
        }

        //WhenGivenThen
        //Quando_Dado_EntaoResultadoEsperado

        [Fact]
        public async Task Registrar_InformandoUsuarioESehnhaExistentes_DeveRestornarStatusSucesso()
        {
            //Arrange
            RegistroViewModelInput = new AutoFaker<RegistroViewModelInput>()
            .RuleFor(p => p.Email, faker => faker.Person.Email);

            // RegistroViewModelInput = new AutoFaker<RegistroViewModelInput>
            // {
            //     Login = Guid.NewGuid().ToString(), // Usar algo que muda sempre
            //     Email = Guid.NewGuid().ToString() + "@test.com", // Usar algo que muda sempre
            //     Senha = "123456"
            // };
            StringContent content = new StringContent(JsonConvert.SerializeObject(RegistroViewModelInput), Encoding.UTF8, "application/json");

            //Act
            var httpClientRequest = await _httpClient.PostAsync("api/v1/usuario/Registrar", content);

            //Assert
            _output.WriteLine($"{nameof(UsuarioControllerTests)}_{nameof(Registrar_InformandoUsuarioESehnhaExistentes_DeveRestornarStatusSucesso)} : {await httpClientRequest.Content.ReadAsStringAsync()}");
            Assert.Equal(HttpStatusCode.Created, httpClientRequest.StatusCode);
        }
        
        [Fact]
        public async Task Logar_InformandoUsuarioESehnhaExistentes_DeveRestornarStatusSucesso()
        {
            //Arrange
            var loginViewModelInput = new LoginViewModelInput
            {
                Login = RegistroViewModelInput.Login,
                Senha = RegistroViewModelInput.Senha
            };
            StringContent content = new StringContent(JsonConvert.SerializeObject(loginViewModelInput), Encoding.UTF8, "application/json");

            //Act
            // 2. Remova .GetAwaiter().GetResult() e use 'await'
            var httpClientRequest = await _httpClient.PostAsync("api/v1/usuario/logar", content);
            LoginViewModelOutput = JsonConvert.DeserializeObject<LoginViewModelOutput>(await httpClientRequest.Content.ReadAsStringAsync());


            //Assert
            Assert.Equal(HttpStatusCode.OK, httpClientRequest.StatusCode);
            Assert.NotNull(LoginViewModelOutput.Token);
            Assert.Equal(loginViewModelInput.Login, LoginViewModelOutput.Usuario.Login);

            _output.WriteLine($"{nameof(UsuarioControllerTests)}_{nameof(Logar_InformandoUsuarioESehnhaExistentes_DeveRestornarStatusSucesso)} : {await httpClientRequest.Content.ReadAsStringAsync()}_{LoginViewModelOutput.Token}");

            
        }

    
    }
}