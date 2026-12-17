using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using StorySpoiler.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace StorySpoil.Tests
{
    [TestFixture]
    
    public class StoryTests
    {
        private RestClient client;

        private static string CreatedStoryId;

     

        private const string BaseUrl = "http://144.91.123.158:100/";

        private const string UserName = "Desi123";

        private const string Password = "1234512345";

    

        [OneTimeSetUp]
        public async Task Setup()
        {
            using var loginClient = new RestClient(BaseUrl);

            var loginRequest = new RestRequest("api/User/Authentication", Method.Post);

            loginRequest.AddJsonBody(new
            {
                userName = UserName,
                password = Password
            });

            var loginResponse =
                await loginClient.ExecuteAsync(loginRequest);

            Assert.That(loginResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Login failed: {loginResponse.Content}");

            Assert.That(loginResponse.Content,
                Is.Not.Null.And.Not.Empty);


            using var json = JsonDocument.Parse(
                loginResponse.Content);

            string token = json.RootElement
                .GetProperty("accessToken")
                .GetString();

            Assert.That(token,
                Is.Not.Null.And.Not.Empty);

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }

 

        [Test, Order(1)]
        public async Task CreateStory()
        {
            var request = new RestRequest(
                "/api/Story/Create", Method.Post);

            request.AddJsonBody(new StoryDTO
            {
                Title = "Once upon a time",
                Description = "This is an amazing story."
            });

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.StoryId,
                Is.Not.Null.And.Not.Empty);

            Assert.That(response.Data.Msg,
                Is.EqualTo("Successfully created!"));

            CreatedStoryId = response.Data.StoryId;
        }


        [Test, Order(2)]
        public async Task EditStory()
        {
            Assert.That(CreatedStoryId,
                Is.Not.Null.And.Not.Empty);

            var request = new RestRequest(
                $"/api/Story/Edit/{CreatedStoryId}",
                Method.Put);

            request.AddJsonBody(new StoryDTO
            {
                Title = "Updated Story",
                Description = "Updated story description."
            });

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Is.EqualTo("Successfully edited"));
        }

       

        [Test, Order(3)]
        public async Task GetAllStories()
        {
            var request = new RestRequest(
                "/api/Story/All", Method.Get);

            var response =
                await client.ExecuteAsync<List<StoryDTO>>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data, Is.Not.Empty);
        }

     

        [Test, Order(4)]
        public async Task DeleteStory()
        {
            Assert.That(CreatedStoryId,
                Is.Not.Null.And.Not.Empty);

            var request = new RestRequest(
                $"/api/Story/Delete/{CreatedStoryId}",
                Method.Delete);

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Is.EqualTo("Deleted successfully!"));

            CreatedStoryId = null;
        }

     

        [Test, Order(5)]
        public async Task CreateStoryWithoutRequiredFields()
        {
            var request = new RestRequest(
                "/api/Story/Create", Method.Post);

            request.AddJsonBody(new
            {
                url = ""
            });

            var response =
                await client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }


        [Test, Order(6)]
        public async Task EditNonExistingStory()
        {
            string invalidId = Guid.NewGuid().ToString();

            var request = new RestRequest(
                $"/api/Story/Edit/{invalidId}",
                Method.Put);

            request.AddJsonBody(new StoryDTO
            {
                Title = "Non Existing Story",
                Description = "This story does not exist."
            });

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Does.Contain("No spoilers"));
        }


        [Test, Order(7)]
        public async Task DeleteNonExistingStory()
        {
            string invalidId = Guid.NewGuid().ToString();

            var request = new RestRequest(
                $"/api/Story/Delete/{invalidId}",
                Method.Delete);

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Is.EqualTo(
                    "Unable to delete this story spoiler!"));
        }


        [OneTimeTearDown]
        public void TearDown()
        {
            client?.Dispose();
        }
    }
}
