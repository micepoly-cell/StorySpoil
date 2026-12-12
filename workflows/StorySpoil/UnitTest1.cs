using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StorySpoilTests
{
    public class StorySpoilTests
    {
        private RestClient? client;
        private static string createdStoryId;
        private const string baseUrl = "http://144.91.123.158:100";

        [OneTimeSetUp]
        public void Setup()

        {

            string token = GetJwtToken("Poly111", "parola");


            var options = new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }
        private string GetJwtToken(string username, string password)
        {
            var loginClient = new RestClient(baseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { userName = username, password = password });

            var response = loginClient.Execute(request);


            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);
            return json.GetProperty("accessToken").GetString() ?? string.Empty;
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            client?.Dispose();
        }




        [Test, Order(2)]
        public void EditStory_CreatedStory_ShouldReturnOk()
        {
            // 1. Подготвяме обновените данни чрез StoryDTO
            var updatedStory = new StoryDTO
            {
                Title = "Edited Test Story Spoiler",
                Description = "This is the updated description of the story spoiler.",
                Url = ""
            };

            // 2. Създаваме PUT заявката с createdStoryId в пътя (path variable)
            var request = new RestRequest($"/api/Story/Edit/{createdStoryId}", Method.Put);
            request.AddJsonBody(updatedStory);

            // 3. Изпълняваме заявката
            var response = client.Execute(request);

            // 4. Проверяваме статус кода (200 OK)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            // 5. Десериализираме отговора и проверяваме съобщението
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(responseData, Is.Not.Null);
            Assert.That(responseData!.Msg, Is.EqualTo("Successfully edited"));
        }
        [Test, Order(3)]
        public void GetAllStories_ShouldReturnNonEmptyArray()
        {
            // 1. Създаваме GET заявка за извличане на всички спойлери
            var request = new RestRequest("/api/Story/All", Method.Get);

            // 2. Изпълняваме заявката
            var response = client.Execute(request);

            // 3. Проверяваме статус кода (200 OK)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            // 4. Десериализираме отговора в списък (масив) и проверяваме, че не е празен
            var stories = JsonSerializer.Deserialize<List<StoryDTO>>(response.Content!);

            Assert.That(stories, Is.Not.Null);
            Assert.That(stories, Is.Not.Empty);
        }

        [Test, Order(4)]
        public void DeleteStory_CreatedStory_ShouldReturnOk()
        {
            // 1. Създаваме DELETE заявка с createdStoryId в пътя
            var request = new RestRequest($"/api/Story/Delete/{createdStoryId}", Method.Delete);

            // 2. Изпълняваме заявката
            var response = client.Execute(request);

            // 3. Проверяваме статус кода (200 OK)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            // 4. Десериализираме отговора в ApiResponseDTO и проверяваме съобщението
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(responseData, Is.Not.Null);
            Assert.That(responseData!.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public void CreateStory_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            // 1. Подготвяме обект с липсващи задължителни полета (празни или null)
            var incompleteStory = new StoryDTO
            {
                Title = "",
                Description = ""
            };

            // 2. Изпращаме POST заявка
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(incompleteStory);

            var response = client.Execute(request);

            // 3. Проверяваме дали статус кодът е 400 BadRequest
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void EditStory_NonExistingId_ShouldReturnNotFound()
        {
            // 1. Използваме несъществуващо ID и валидно тяло за редакция
            string nonExistingId = "non-existing-story-id-12345";
            var updatedStory = new StoryDTO
            {
                Title = "Updated Title",
                Description = "Updated Description",
                Url = ""
            };

            // 2. Изпращаме PUT заявка
            var request = new RestRequest($"/api/Story/Edit/{nonExistingId}", Method.Put);
            request.AddJsonBody(updatedStory);

            var response = client.Execute(request);

            // 3. Проверяваме статус кода (404 NotFound) и съобщението
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);
            Assert.That(responseData, Is.Not.Null);
            Assert.That(responseData!.Msg, Is.EqualTo("No spoilers..."));
        }

        [Test, Order(7)]
        public void DeleteStory_NonExistingId_ShouldReturnBadRequest()
        {
            // 1. Използваме несъществуващо ID
            string nonExistingId = "non-existing-story-id-12345";

            // 2. Изпращаме DELETE заявка
            var request = new RestRequest($"/api/Story/Delete/{nonExistingId}", Method.Delete);

            var response = client.Execute(request);

            // 3. Проверяваме статус кода (400 BadRequest) и съобщението
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);
            Assert.That(responseData, Is.Not.Null);
            Assert.That(responseData!.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
        }



        [Test, Order(1)]
        public void CreateStory_WithRequiredFields_ShouldReturnCreated()
        {

            var newStory = new StoryDTO
            {
                Title = "New Test Story Spoiler",
                Description = "This is a detailed description of the story spoiler.",
                Url = ""
            };


            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(newStory);


            var response = client.Execute(request);


            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));


            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);


            Assert.That(responseData, Is.Not.Null);
            Assert.That(responseData!.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(responseData.Msg, Is.EqualTo("Successfully created!"));


            createdStoryId = responseData.StoryId;
        }
    }
}
