using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using AutoBogus;
using curso.api;
using curso.api.Models.Cursos;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using Xunit;
using Xunit.Abstractions;

namespace tests.integrations.Controllers
{
    public class CursoControllerTests : UsuarioControllerTests
    {
        public CursoControllerTests(WebApplicationFactory<Startup> factory, ITestOutputHelper output) : base(factory,output){}

        [Fact]
        public async Task Registrar_InformandoDadosDeUmCursoValidoEUmUsuarioAutenticado_DeveRestornarStatusSucesso()
        {
            //Arrange
            CursoViewModelInput CursoViewModelInput = new AutoFaker<CursoViewModelInput>();
            StringContent content = new StringContent(JsonConvert.SerializeObject(CursoViewModelInput), Encoding.UTF8, "application/json");

            //Act
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", LoginViewModelOutput.Token);
            var httpClientRequest = await _httpClient.PostAsync("api/v1/cursos", content);

            //Assert
            _output.WriteLine($"{nameof(CursoControllerTests)}_{nameof(Registrar_InformandoDadosDeUmCursoValidoEUmUsuarioAutenticado_DeveRestornarStatusSucesso)} : {await httpClientRequest.Content.ReadAsStringAsync()}");
            Assert.Equal(HttpStatusCode.Created, httpClientRequest.StatusCode);
        }
        
        [Fact]
        public async Task Registrar_InformandoDadosDeUmCursoValidosEUmUsuarioNaoAutenticado_DeveRestornarNaoAutorizado()
        {
            //Arrange
            CursoViewModelInput CursoViewModelInput = new AutoFaker<CursoViewModelInput>();

            StringContent content = new StringContent(JsonConvert.SerializeObject(CursoViewModelInput), Encoding.UTF8, "application/json");

            //Act
            var httpClientRequest = await _httpClient.PostAsync("api/v1/cursos", content);

            //Assert
            _output.WriteLine($"{nameof(CursoControllerTests)}_{nameof(Registrar_InformandoDadosDeUmCursoValidosEUmUsuarioNaoAutenticado_DeveRestornarNaoAutorizado)} : {await httpClientRequest.Content.ReadAsStringAsync()}");
            Assert.Equal(HttpStatusCode.Unauthorized, httpClientRequest.StatusCode);
        }
        
        [Fact]
        public async Task Obter_InformandoUmUsuarioAutenticado_DeveRestornarStatusSucesso()
        {
            //Arrange
            await Registrar_InformandoDadosDeUmCursoValidoEUmUsuarioAutenticado_DeveRestornarStatusSucesso();
        
            //Act
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", LoginViewModelOutput.Token);
            var httpClientRequest = await _httpClient.GetAsync("api/v1/cursos");

            //Assert
            _output.WriteLine($"{nameof(CursoControllerTests)}_{nameof(Obter_InformandoUmUsuarioAutenticado_DeveRestornarStatusSucesso)} : {await httpClientRequest.Content.ReadAsStringAsync()}");
            var cursos = JsonConvert.DeserializeObject<IList<CursoViewModelOutput>>(await httpClientRequest.Content.ReadAsStringAsync());
            Assert.NotEmpty(cursos);
            Assert.Equal(HttpStatusCode.OK, httpClientRequest.StatusCode);
        }
        
        
        
    }   
}