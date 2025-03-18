namespace TrybeHotel.Test;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using TrybeHotel.Models;
using TrybeHotel.Repository;
using TrybeHotel.Services;
using TrybeHotel.Dto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Xml;
using System.IO;
using System.Text;
using System.Net;
using RichardSzalay.MockHttp;

public class TestDockerfile
{
    
}

/*
docker build --tag trybehotel:teste1 ../TrybeHotel/

docker images

docker run --name trybehotel_teste1 -d trybehotel:teste1

docker logs trybehotel_teste1

docker rm -f trybehotel_teste1

docker image rm --force trybehotel:teste1
*/

public class CityJson
{
    public int CityId { get; set; }
    public string? Name { get; set; }
    public string? State { get; set; }
}

public class LoginJson
{
    public string? token { get; set; }
}

public class HotelPostJson
{
    public int HotelId { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public int CityId { get; set; }
    public string? CityName { get; set; }
    public string? State { get; set; }
}

public class RoomJson
{
    public int RoomId { get; set; }
    public string? Name { get; set; }
    public int Capacity { get; set; }
    public string? Image { get; set; }
    public HotelPostJson? Hotel { get; set; }
}

public class UserPostJson
{
    public int UserId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? UserType { get; set; }
}

public class BookingPostJson
{
    public int BookingId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int GuestQuant { get; set; }
    public RoomJson? Room { get; set; }
}

public class GeoStatusResponse
{
    public string? Message { get; set; }
}


public class IntegrationTest : IClassFixture<WebApplicationFactory<Program>>
{
    public HttpClient _clientTest;

    public IntegrationTest(WebApplicationFactory<Program> factory)
    {
        //_factory = factory;
        _clientTest = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<TrybeHotelContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<ContextTest>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryTestDatabase");
                });
                services.AddScoped<ITrybeHotelContext, ContextTest>();
                services.AddScoped<ICityRepository, CityRepository>();
                services.AddScoped<IHotelRepository, HotelRepository>();
                services.AddScoped<IRoomRepository, RoomRepository>();
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                using (var appContext = scope.ServiceProvider.GetRequiredService<ContextTest>())
                {
                    appContext.Database.EnsureCreated();
                    appContext.Database.EnsureDeleted();
                    appContext.Database.EnsureCreated();
                    appContext.Cities.Add(new City { CityId = 1, Name = "Manaus", State = "AM" });
                    appContext.Cities.Add(new City { CityId = 2, Name = "Palmas", State = "TO" });
                    appContext.SaveChanges();
                    appContext.Hotels.Add(new Hotel { HotelId = 1, Name = "Trybe Hotel Manaus", Address = "Address 1", CityId = 1 });
                    appContext.Hotels.Add(new Hotel { HotelId = 2, Name = "Trybe Hotel Palmas", Address = "Address 2", CityId = 2 });
                    appContext.Hotels.Add(new Hotel { HotelId = 3, Name = "Trybe Hotel Ponta Negra", Address = "Address 3", CityId = 1 });
                    appContext.SaveChanges();
                    appContext.Rooms.Add(new Room { RoomId = 1, Name = "Room 1", Capacity = 2, Image = "Image 1", HotelId = 1 });
                    appContext.Rooms.Add(new Room { RoomId = 2, Name = "Room 2", Capacity = 3, Image = "Image 2", HotelId = 1 });
                    appContext.Rooms.Add(new Room { RoomId = 3, Name = "Room 3", Capacity = 4, Image = "Image 3", HotelId = 1 });
                    appContext.Rooms.Add(new Room { RoomId = 4, Name = "Room 4", Capacity = 2, Image = "Image 4", HotelId = 2 });
                    appContext.Rooms.Add(new Room { RoomId = 5, Name = "Room 5", Capacity = 3, Image = "Image 5", HotelId = 2 });
                    appContext.Rooms.Add(new Room { RoomId = 6, Name = "Room 6", Capacity = 4, Image = "Image 6", HotelId = 2 });
                    appContext.Rooms.Add(new Room { RoomId = 7, Name = "Room 7", Capacity = 2, Image = "Image 7", HotelId = 3 });
                    appContext.Rooms.Add(new Room { RoomId = 8, Name = "Room 8", Capacity = 3, Image = "Image 8", HotelId = 3 });
                    appContext.Rooms.Add(new Room { RoomId = 9, Name = "Room 9", Capacity = 4, Image = "Image 9", HotelId = 3 });
                    appContext.SaveChanges();
                    appContext.Users.Add(new User { UserId = 1, Name = "Ana", Email = "ana@trybehotel.com", Password = "Senha1", UserType = "admin" });
                    appContext.Users.Add(new User { UserId = 2, Name = "Beatriz", Email = "beatriz@trybehotel.com", Password = "Senha2", UserType = "client" });
                    appContext.Users.Add(new User { UserId = 3, Name = "Laura", Email = "laura@trybehotel.com", Password = "Senha3", UserType = "client" });
                    appContext.SaveChanges();
                    appContext.Bookings.Add(new Booking { BookingId = 1, CheckIn = new DateTime(2023, 07, 02), CheckOut = new DateTime(2023, 07, 03), GuestQuant = 1, UserId = 2, RoomId = 1 });
                    appContext.Bookings.Add(new Booking { BookingId = 2, CheckIn = new DateTime(2023, 07, 02), CheckOut = new DateTime(2023, 07, 03), GuestQuant = 1, UserId = 3, RoomId = 4 });
                    appContext.SaveChanges();
                }
            });
        }).CreateClient();
    }

    [Fact]
    [Trait("Category", "Testandoo Dockerfile")]
    public static void Testes()
    {
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = Environment.CurrentDirectory.ToString().Replace("bin/Debug/net6.0","") + "dockertest.sh",
            WorkingDirectory = Environment.CurrentDirectory.ToString().Replace("bin/Debug/net6.0",""),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        Process proc = new Process
        {
            StartInfo = startInfo
        };
        proc.Start();
        proc.WaitForExit();

        StreamReader sr = new StreamReader("../../../dockerlog.txt");
        string saidaConsole = "";
        string line = sr.ReadLine();
        while (line != null)
        {        
            line = sr.ReadLine();
            saidaConsole += line;
        }
        sr.Close();

        Assert.Contains("listening on", saidaConsole);
    }

    [Trait("Category", "Testando endpoint GET /city")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 200")]
    [InlineData("/city")]
    public async Task TestCityControllerGet(string url)
    {
        var response = await _clientTest.GetAsync(url);
        response.EnsureSuccessStatusCode();
    }

    [Trait("Category", "Testando endpoint GET /city")]
    [Theory(DisplayName = "Será validado que é possível listar todos as cidades")]
    [InlineData("/city")]
    public async Task TestCityControllerGetResponse(string url)
    {
        var response = await _clientTest.GetAsync(url);
        var responseString = await response.Content.ReadAsStringAsync();
        List<CityJson> jsonResponse = JsonConvert.DeserializeObject<List<CityJson>>(responseString);
        Assert.Contains("Manaus", jsonResponse[0].Name);
        Assert.Contains("Palmas", jsonResponse[1].Name);
        Assert.Contains("AM", jsonResponse[0].State);
        Assert.Contains("TO", jsonResponse[1].State);
    }

    [Trait("Category", "Testando endpoint POST /city")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 201")]
    [InlineData("/city")]
    public async Task TestCityControllerPost(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "Salvador",
            State = "BA"
        }), Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.Created, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint POST /city")]
    [Theory(DisplayName = "Será validado que é possível retornar a cidade criada")]
    [InlineData("/city")]
    public async Task TestCityControllerPostResponse(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "Rio de Janeiro",
            State = "RJ"
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        CityJson jsonResponse = JsonConvert.DeserializeObject<CityJson>(responseString);
        Assert.Equal(3, jsonResponse.CityId);
        Assert.Equal("Rio de Janeiro", jsonResponse.Name);
        Assert.Equal("RJ", jsonResponse.State);
    }

    [Trait("Category", "Testando endpoint PUT /city")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 200")]
    [InlineData("/city")]
    public async Task TestCityControllerPut(string url)
    {
        var response = await _clientTest.PutAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            CityId = 1,
            Name = "Salvador",
            State = "BA"
        }), Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.OK, response?.StatusCode);
    }

    [Trait("Category", "Desenvolva o endpoint PUT /city")]
    [Theory(DisplayName = "Será validado que é possível retornar a cidade atualiza")]
    [InlineData("/city")]
    public async Task TestCityControllerPutResponse(string url)
    {
        var response = await _clientTest.PutAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            CityId = 1,
            Name = "Rio de Janeiro",
            State = "RJ"
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        CityJson jsonResponse = JsonConvert.DeserializeObject<CityJson>(responseString);
        Assert.Equal(1, jsonResponse.CityId);
        Assert.Equal("Rio de Janeiro", jsonResponse.Name);
        Assert.Equal("RJ", jsonResponse.State);
    }

    [Trait("Category", "Testando endpoint GET /hotel")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 200")]
    [InlineData("/hotel")]
    public async Task TestHotelController(string url)
    {
        var response = await _clientTest.GetAsync(url);
        response.EnsureSuccessStatusCode();
    }

    [Trait("Category", "Testando endpoint GET /hotel")]
    [Theory(DisplayName = "Será validado que é possível listar todos os hotéis")]
    [InlineData("/hotel")]
    public async Task TestHotelControllerResponse(string url)
    {
        var response = await _clientTest.GetAsync(url);
        var responseString = await response.Content.ReadAsStringAsync();
        List<HotelPostJson> jsonResponseNotOrder = JsonConvert.DeserializeObject<List<HotelPostJson>>(responseString);
        List<HotelPostJson> jsonResponse = jsonResponseNotOrder.OrderBy(item => item.HotelId).ToList();
        Assert.Contains("Trybe Hotel Manaus", jsonResponse[0].Name);
        Assert.Contains("Trybe Hotel Palmas", jsonResponse[1].Name);
        Assert.Contains("Trybe Hotel Ponta Negra", jsonResponse[2].Name);
        Assert.Contains("Address 1", jsonResponse[0].Address);
        Assert.Contains("Address 2", jsonResponse[1].Address);
        Assert.Contains("Address 3", jsonResponse[2].Address);
        Assert.Equal(1, jsonResponse[0].CityId);
        Assert.Equal(2, jsonResponse[1].CityId);
        Assert.Equal(1, jsonResponse[2].CityId);
        Assert.Contains("AM", jsonResponse[0].State);
        Assert.Contains("TO", jsonResponse[1].State);
        Assert.Contains("AM", jsonResponse[2].State);
    }

    [Trait("Category", "Testando endpoint POST /hotel")]
    [Theory(DisplayName = "Será validado se a resposta do status code é 201 e o JSON de resposta está correto")]
    [InlineData("/hotel")]
    public async Task TestHotelControllerPostResponse(string url)
    {
        var login = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "ana@trybehotel.com",
            Password = "Senha1"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await login.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);

        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "New Trybe Hotel Palmas",
            Address = "Address 4",
            Cityid = 2
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        HotelPostJson jsonResponse = JsonConvert.DeserializeObject<HotelPostJson>(responseString);
        Assert.Equal(HttpStatusCode.Created, response?.StatusCode);
        Assert.Equal(4, jsonResponse.HotelId);
        Assert.Equal("New Trybe Hotel Palmas", jsonResponse.Name);
        Assert.Equal("Address 4", jsonResponse.Address);
        Assert.Equal(2, jsonResponse.CityId);
        Assert.Equal("Palmas", jsonResponse.CityName);
        Assert.Equal("TO", jsonResponse.State);
    }

    [Trait("Category", "Testando endpoint /POST hotel")]
    [Theory(DisplayName = "Será validado que o status será não autorizado caso o acesso não exista")]
    [InlineData("/hotel")]
    public async Task TestHotelControllerPostResponseUnathorized(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "New Trybe Hotel Palmas",
            Address = "Address 4",
            Cityid = 2
        }), Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.Unauthorized, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint GET /room")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 200")]
    [InlineData("/room/1")]
    public async Task TestRoomController(string url)
    {
        var response = await _clientTest.GetAsync(url);
        response.EnsureSuccessStatusCode();
    }

    [Trait("Category", "Testando endpoint GET /room")]
    [Theory(DisplayName = "Será validado que é possível listar todos os quartos de um hotel")]
    [InlineData("/room/1")]
    public async Task TestRoomControllerResponse(string url)
    {
        var response = await _clientTest.GetAsync(url);
        var responseString = await response.Content.ReadAsStringAsync();
        List<RoomJson> jsonResponseNotOrder = JsonConvert.DeserializeObject<List<RoomJson>>(responseString);
        List<RoomJson> jsonResponse = jsonResponseNotOrder.OrderBy(item => item.RoomId).ToList();
        Assert.Equal(1, jsonResponse[0].RoomId);
        Assert.Contains("Room 1", jsonResponse[0].Name);
        Assert.Equal(2, jsonResponse[0].Capacity);
        Assert.Contains("Image 1", jsonResponse[0].Image);
        Assert.Contains("Trybe Hotel Manaus", jsonResponse[0].Hotel.Name);
        Assert.Contains("Manaus", jsonResponse[0].Hotel.CityName);
        Assert.Contains("AM", jsonResponse[0].Hotel.State);
        Assert.Equal(2, jsonResponse[1].RoomId);
        Assert.Contains("Room 2", jsonResponse[1].Name);
        Assert.Equal(3, jsonResponse[1].Capacity);
        Assert.Contains("Image 2", jsonResponse[1].Image);
        Assert.Contains("Trybe Hotel Manaus", jsonResponse[1].Hotel.Name);
        Assert.Contains("Manaus", jsonResponse[1].Hotel.CityName);
        Assert.Contains("AM", jsonResponse[1].Hotel.State);
    }

    [Trait("Category", "Testando endpoint POST /room")]
    [Theory(DisplayName = "Será validado que é possível realizar a operação com sucesso")]
    [InlineData("/room")]
    public async Task TestRoomControllerPostResponse(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "ana@trybehotel.com",
            Password = "Senha1"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);

        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "Suite básica",
            Capacity = 8,
            Image = "Image suite",
            HotelId = 3
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        RoomJson jsonResponse = JsonConvert.DeserializeObject<RoomJson>(responseString);
        Assert.Equal(HttpStatusCode.Created, response?.StatusCode);
        Assert.Equal(10, jsonResponse.RoomId);
        Assert.Contains("Suite básica", jsonResponse.Name);
        Assert.Equal(8, jsonResponse.Capacity);
        Assert.Contains("Image suite", jsonResponse.Image);
        Assert.Contains("Trybe Hotel Ponta Negra", jsonResponse.Hotel.Name);
        Assert.Contains("Manaus", jsonResponse.Hotel.CityName);
        Assert.Contains("AM", jsonResponse.Hotel.State);
    }

    [Trait("Category", "Testando endpoint POST /room")]
    [Theory(DisplayName = "Será validado que o status será proibido caso o acesso não seja admin")]
    [InlineData("/room")]
    public async Task TestRoomControllerPostResponseForbidden(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "beatriz@trybehotel.com",
            Password = "Senha2"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);

        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "Suite básica",
            Capacity = 8,
            Image = "Image suite",
            HotelId = 3
        }), Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.Forbidden, response?.StatusCode);
    }

    [Trait("Category", "Testandoo endpoint POST /room")]
    [Theory(DisplayName = "Será validado que o status será não autorizado caso o acesso não exista")]
    [InlineData("/room")]
    public async Task TestRoomControllerPostResponseUnathorized(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "Suite básica",
            Capacity = 8,
            Image = "Image suite",
            HotelId = 3
        }), Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.Unauthorized, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint DELETE /room")]
    [Theory(DisplayName = "Será validado que é possível realizar as operações do endpoint com a autorização de admin")]
    [InlineData("/room/9")]
    public async Task TestRoomControllerDeleteResponse(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "ana@trybehotel.com",
            Password = "Senha1"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);

        var response = await _clientTest.DeleteAsync(url);
        Assert.Equal(HttpStatusCode.NoContent, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint DELETE /room")]
    [Theory(DisplayName = "Será validado que o status será proibido caso o acesso não seja admin")]
    [InlineData("/room/8")]
    public async Task TestRoomControllerDeleteResponseForbidden(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "beatriz@trybehotel.com",
            Password = "Senha2"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);

        var response = await _clientTest.DeleteAsync(url);
        Assert.Equal(HttpStatusCode.Forbidden, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint DELETE /room")]
    [Theory(DisplayName = "Será validado que o status será não autorizado caso o acesso não exista")]
    [InlineData("/room/7")]
    public async Task TestRoomControllerDeleteResponseUnathorized(string url)
    {
        var response = await _clientTest.DeleteAsync(url);
        Assert.Equal(HttpStatusCode.Unauthorized, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint POST /user")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 201")]
    [InlineData("/user")]
    public async Task TestUserControllerPost(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "Maria",
            Email = "maria@trybehotel.com",
            Password = "123456"
        }), Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.Created, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint POST /user")]
    [Theory(DisplayName = "Será validado que é possível retornar a pessoa cliente criada")]
    [InlineData("/user")]
    public async Task TestUserControllerPostResponse(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "Maria",
            Email = "mariab@trybehotel.com",
            Password = "123456"
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        UserPostJson jsonResponse = JsonConvert.DeserializeObject<UserPostJson>(responseString);
        Assert.Equal(4, jsonResponse.UserId);
        Assert.Equal("Maria", jsonResponse.Name);
        Assert.Equal("mariab@trybehotel.com", jsonResponse.Email);
        Assert.Equal("client", jsonResponse.UserType);
    }

    [Trait("Category", "Testando endpoint POST /user")]
    [Theory(DisplayName = "Será validado que não é possível cadastrar um e-mail já cadastrado")]
    [InlineData("/user")]
    public async Task TestUserControllerPostResponseConflict(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Name = "Ana",
            Email = "ana@trybehotel.com",
            Password = "123456"
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.Conflict, response?.StatusCode);
        GeoStatusResponse jsonResponse = JsonConvert.DeserializeObject<GeoStatusResponse>(responseString);
        Assert.Equal("User email already exists", jsonResponse.Message);
    }

    [Trait("Category", "Testando endpoint GET /user")]
    [Theory(DisplayName = "Será validado que é possível filtrar as pessoas usuárias")]
    [InlineData("/user")]
    public async Task TestUserControllerGetResponse(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "ana@trybehotel.com",
            Password = "Senha1"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);

        var response = await _clientTest.GetAsync(url);
        var responseString = await response.Content.ReadAsStringAsync();
        List<UserPostJson> jsonResponse = JsonConvert.DeserializeObject<List<UserPostJson>>(responseString);
        jsonResponse = jsonResponse.OrderBy(u => u.UserId).ToList();

        Assert.Equal(HttpStatusCode.OK, response?.StatusCode);
        Assert.Contains("ana@trybehotel.com", jsonResponse[0].Email);
        Assert.Contains("beatriz@trybehotel.com", jsonResponse[1].Email);
        Assert.Contains("laura@trybehotel.com", jsonResponse[2].Email);
        Assert.Contains("admin", jsonResponse[0].UserType);
        Assert.Contains("client", jsonResponse[1].UserType);
        Assert.Contains("client", jsonResponse[2].UserType);
    }

    [Trait("Category", "Testando endpoint GET /user")]
    [Theory(DisplayName = "Será validado que não é possível acessar a rota sem a autorização de admin")]
    [InlineData("/user")]
    public async Task TestUserControllerGetResponseUnathorized(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "beatriz@trybehotel.com",
            Password = "Senha2"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);

        var response = await _clientTest.GetAsync(url);
        Assert.Equal(HttpStatusCode.Forbidden, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint POST /login")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 200 e um token")]
    [InlineData("/login")]
    public async Task TestLoginControllerPost(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "ana@trybehotel.com",
            Password = "Senha1"
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        LoginJson jsonResponse = JsonConvert.DeserializeObject<LoginJson>(responseString);

        Assert.Equal(HttpStatusCode.OK, response?.StatusCode);
        Assert.NotEmpty(jsonResponse.token);
    }

    [Trait("Category", "Testando endpoint POST /login")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 401 e uma mensagem de erro caso a credencial esteja errada")]
    [InlineData("/login")]
    public async Task TestLoginControllerPosErrort(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "ana@trybehotel.com",
            Password = "Senha16"
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        GeoStatusResponse jsonResponse = JsonConvert.DeserializeObject<GeoStatusResponse>(responseString);

        Assert.Equal(HttpStatusCode.Unauthorized, response?.StatusCode);
        Assert.Equal("Incorrect e-mail or password", jsonResponse.Message);
    }

    [Trait("Category", "Testando endpoint POST /booking")]
    [Theory(DisplayName = "Será validado que é possível cadastrar uma nova reserva com sucesso")]
    [InlineData("/booking")]
    public async Task TestBookingControllerPostResponse(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "beatriz@trybehotel.com",
            Password = "Senha2"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);

        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            CheckIn = "2030-08-27",
            CheckOut = "2030-08-28",
            GuestQuant = 1,
            RoomId = 1
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        BookingPostJson jsonResponse = JsonConvert.DeserializeObject<BookingPostJson>(responseString);
        Assert.Equal(HttpStatusCode.Created, response?.StatusCode);
        Assert.Equal(3, jsonResponse.BookingId);
        Assert.Equal(1, jsonResponse.GuestQuant);
        Assert.Equal(1, jsonResponse.Room.RoomId);
        Assert.Equal("Room 1", jsonResponse.Room.Name);
        Assert.Equal(1, jsonResponse.Room.Hotel.HotelId);
        Assert.Equal("Trybe Hotel Manaus", jsonResponse.Room.Hotel.Name);
        Assert.Equal("AM", jsonResponse.Room.Hotel.State);
    }

    [Trait("Category", "Testando endpoint POST /booking")]
    [Theory(DisplayName = "Será validado que não é possível cadastrar uma nova reserva caso não tenha autenticação")]
    [InlineData("/booking")]
    public async Task TestBookingControllerPostResponseUnathorized(string url)
    {
        var response = await _clientTest.PostAsync(url, new StringContent(JsonConvert.SerializeObject(new
        {
            CheckIn = "2030-08-27",
            CheckOut = "2030-08-28",
            GuestQuant = 1,
            RoomId = 1
        }), Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        BookingPostJson jsonResponse = JsonConvert.DeserializeObject<BookingPostJson>(responseString);
        Assert.Equal(HttpStatusCode.Unauthorized, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint GET /booking")]
    [Theory(DisplayName = "Será validado que é possível filtrar uma reserva com sucesso")]
    [InlineData("/booking/1")]
    public async Task TestBookingControllerGetResponse(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "beatriz@trybehotel.com",
            Password = "Senha2"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);
        var response = await _clientTest.GetAsync(url);
        var responseString = await response.Content.ReadAsStringAsync();
        BookingPostJson jsonResponse = JsonConvert.DeserializeObject<BookingPostJson>(responseString);
        Assert.Equal(HttpStatusCode.OK, response?.StatusCode);
        Assert.Equal(1, jsonResponse.BookingId);
        Assert.Equal(1, jsonResponse.GuestQuant);
        Assert.Equal(1, jsonResponse.Room.RoomId);
        Assert.Equal("Room 1", jsonResponse.Room.Name);
        Assert.Equal(1, jsonResponse.Room.Hotel.HotelId);
        Assert.Equal("Trybe Hotel Manaus", jsonResponse.Room.Hotel.Name);
        Assert.Equal("AM", jsonResponse.Room.Hotel.State);
    }

    [Trait("Category", "Testando endpoint GET /booking")]
    [Theory(DisplayName = "Será validado que não é possível buscar uma reserva sem um login correto")]
    [InlineData("/booking/1")]
    public async Task TestBookingControllerGetResponseUnauthorized(string url)
    {
        var responseLogin = await _clientTest.PostAsync("/login", new StringContent(JsonConvert.SerializeObject(new
        {
            Email = "laura@trybehotel.com",
            Password = "Senha3"
        }), Encoding.UTF8, "application/json"));
        var responseLoginString = await responseLogin.Content.ReadAsStringAsync();
        LoginJson jsonLogin = JsonConvert.DeserializeObject<LoginJson>(responseLoginString);

        _clientTest.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jsonLogin.token);
        var response = await _clientTest.GetAsync(url);
        var responseString = await response.Content.ReadAsStringAsync();
        BookingPostJson jsonResponse = JsonConvert.DeserializeObject<BookingPostJson>(responseString);
        Assert.Equal(HttpStatusCode.Unauthorized, response?.StatusCode);
    }

    [Trait("Category", "Testando endpoint GET /geo/status")]
    [Theory(DisplayName = "Será validado que é obter o status da API")]
    [InlineData("/geo/status")]
    public async Task TestGeoControllerGetResponse(string url)
    {
        var client = new MockHttpMessageHandler();
        client.When($"https://nominatim.openstreetmap.org/*").Respond("application/json", "{\"status\" : \"0\", \"message\":\"OK\"}");
        var result = await new GeoService(new HttpClient(client)).GetGeoStatus();
        GeoStatusResponse jsonResponse = JsonConvert.DeserializeObject<GeoStatusResponse>(result.ToString());
        Assert.Equal("OK", jsonResponse.Message);
    }

    [Trait("Category", "Testando endpoint GET /geo/address")]
    [Theory(DisplayName = "Será validado que é possível filtrar os hotéis pela localidade")]
    [InlineData("/geo/address")]
    public async Task TestGeoLocation(string url)
    {
        var contextOptions = new DbContextOptionsBuilder<ContextTest>()
            .UseInMemoryDatabase("TrybeHotelContextGeo")
            .Options;
        ContextTest appContext = new(contextOptions);
        appContext.Database.EnsureCreated();
        appContext.Database.EnsureDeleted();
        appContext.Database.EnsureCreated();
        appContext.Cities.Add(new City { CityId = 1, Name = "Manaus", State = "AM" });
        appContext.SaveChanges();
        appContext.Hotels.Add(new Hotel { HotelId = 1, Name = "Trybe Hotel Manaus", Address = "Address 1", CityId = 1 });
        appContext.SaveChanges();
        appContext.Rooms.Add(new Room { RoomId = 1, Name = "Room 1", Capacity = 2, Image = "Image 1", HotelId = 1 });
        appContext.SaveChanges();
        var mockRepository = new HotelRepository(appContext);

        var json = "[{\"lat\" : \"-3\", \"lon\":\"-60\"}]";
        var jsonb = "[{\"lat\" : \"-3\", \"lon\":\"-40\"}]";
        var mockClient = new MockHttpMessageHandler();
        mockClient.When($"https://nominatim.openstreetmap.org/*").WithQueryString("street", "Address 1").Respond("application/json", json);
        mockClient.When($"https://nominatim.openstreetmap.org/*").WithQueryString("street", "endereco").Respond("application/json", jsonb);

        var geoService = new GeoService(new HttpClient(mockClient));
        List<GeoDtoHotelResponse> result = await geoService.GetHotelsByGeo(new GeoDto
        {
            Address = "endereco",
            City = "Manaus",
            State = "AM"
        }, mockRepository);
        Assert.Contains("Manaus", result[0].CityName);
        Assert.Equal(1, result[0].HotelId);
        Assert.Equal(2221, result[0].Distance);
    }

    [Trait("Category", "Testando endpoint GET /status")]
    [Theory(DisplayName = "Será validado que a resposta será um status http 200")]
    [InlineData("/")]
    public async Task TestStatusController(string url)
    {
        var response = await _clientTest.GetAsync(url);
        var responseString = await response.Content.ReadAsStringAsync();
        GeoStatusResponse jsonResponse = JsonConvert.DeserializeObject<GeoStatusResponse>(responseString);
        response.EnsureSuccessStatusCode();
        Assert.Contains("online", jsonResponse.Message);
    }

    
}
