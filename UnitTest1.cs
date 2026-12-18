using System;
using System.Net;
using System.Text.Json;
using RestSharp;
using RestSharp.Authenticators;
using ExamSoftUni.Models;


namespace ExamSoftUni

{
    [TestFixture]
    public class Tests
    {
        private RestClient client;
        private static string? lastCreatedRevueID;

        private const string Baseurl = "http://144.91.123.158:91";
        private const string StaticToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJKd3RTZXJ2aWNlQWNjZXNzVG9rZW4iLCJqdGkiOiI4NzFiMzI4ZS1iZGU0LTQ0MTItOWYwOS0yMmFlNjA1NWE4OWMiLCJpYXQiOiIxMi8xOC8yMDI2IDA4OjE4OjA5IiwiVXNlcklkIjoiZGU3MWMzNmItZDZiMS00NzhiLTNmNGYtMDhkZjVjZDUyZjAxIiwiRW1haWwiOiJzZEBleGFtcGxlLmNvbSIsIlVzZXJOYW1lIjoiU0QiLCJleHAiOjE3OTc2MDM0ODksImlzcyI6IlJldnVlTWFrZXJfQXBwX1NvZnRVbmkiLCJhdWQiOiJSZXZ1ZU1ha2VyX1dlYkFQSV9Tb2Z0VW5pIn0.pxzj1HkLlYejuSkh2mL6cVsqNDCmk0tzHJ572zQqew4";
        private const string email = "sd@example.com";
        private const string password = "sdasda";

        [OneTimeSetUp]
        public void Setup()
        {
            string jwtToken;

            if (!string.IsNullOrWhiteSpace(StaticToken))
            {

                jwtToken = StaticToken;
            }
            else
            {
                jwtToken = GetJwtToken(email, password);
            }

            var options = new RestClientOptions(Baseurl)

            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };

            this.client = new RestClient(options);

        }
        private string GetJwtToken(string mail, string pass)

        {
            var tempClient = new RestClient(Baseurl);
            var requést = new RestRequest("api/User/Authentication", Method.Post);
            requést.AddJsonBody(new { mail, pass });
            var response = tempClient.Execute(requést);


            if (response.StatusCode == HttpStatusCode.OK)

            {

                var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
                var token = content.GetProperty("token").GetString();

                return token;

            }
            else
            {
                throw new InvalidOperationException($"Failed to authenticate.Status code: {response.StatusCode}");
            }

        }

        [Order(1)]
        [Test]
        public void CreateNewRevuewithRequiredFields_ShouldReturnSuccess()
        {

            var ideaData = new RevueDTO
            {

                title = "Test revue",
                url = "",
                description = "This is a test revue."
                
            };

            var request = new RestRequest("/api/Revue/Create", Method.Post);
            request.AddJsonBody(ideaData);

            var response = this.client.Execute(request);
            var createResponse = JsonSerializer.Deserialize<APIResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code 200 OK.");
            Assert.That(createResponse.msg, Is.EqualTo("Successfully created!"));


        }

        [Order(2)]
        [Test]
        public void GetAllRevues_ShouldReturnSuccess()
        {

            var request = new RestRequest("/api/Revue/All", Method.Get);

            var response = this.client.Execute(request);
            var responseItems = JsonSerializer.Deserialize<List<APIResponseDTO>>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code 200 OK.");
            Assert.That(responseItems, Is.Not.Empty);
            Assert.That(responseItems, Is.Not.Null);

            lastCreatedRevueID = responseItems.LastOrDefault()?.revueid;

        }


        [Order(3)]
        [Test]
        public void EditLastRevueCreated_ShouldReturnSuccess()

        {
            var editRequestData = new RevueDTO
            {

                title = "Edited revue item",
                url = "",
                description = "This is a edited revue item."
            };

            var request = new RestRequest("/api/Revue/Edit", Method.Put);

            request.AddQueryParameter("revueId", lastCreatedRevueID);
            request.AddJsonBody(editRequestData);

            var response = this.client.Execute(request);
            var editResponse = JsonSerializer.Deserialize<APIResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code 200 OK.");
            Assert.That(response.Content, Is.EqualTo("Edited successfully"));

        }


        [Order(4)]
        [Test]
        public void DeleteRevue_ShouldReturnSuccess()

        {
            var request = new RestRequest("/api/Revue/Delete", Method.Delete);

            request.AddQueryParameter("revueId", lastCreatedRevueID);
            var response = this.client.Execute(request);


            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code 200 OK.");
            Assert.That(response.Content, Is.EqualTo("The revue is deleted!"));


        }


        [Order(5)]
        [Test]

        public void CreateRevue_WithMissingRequieredFields_ShouldReturnBadRequest()

        {
            var ideaData = new RevueDTO

            {
                title = "",
                url = "",
                description = "This is a test revue decription."
                

            };

            var request = new RestRequest("/api/Revue/Create", Method.Post);
            request.AddJsonBody(ideaData);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Expected status code 400 Bad Request.");


        }



        [Order(6)]
        [Test]

        public void EditNonExistingRevue_ShouldReturnNotFound()
        {

            string nonExisting = "3444";
            var editRequestData = new RevueDTO

            {
                title = "Edited Revue",
                url = "",
                description = "This is a edited revue description."
               
            };


            var request = new RestRequest("/api/Revue/Edit", Method.Put);
            request.AddQueryParameter("RevueId", nonExisting);
            request.AddJsonBody(editRequestData);

            var response = this.client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Expected status code 404 Bad Request.");


        }

        [Order(7)]
        [Test]

        public void DeleteNonExistingRevue_ShouldReturnNotFound()

        {
            string nonExisting = "3444";


            var request = new RestRequest("/api/Revue/Delete", Method.Delete);

            request.AddQueryParameter("RevueID", nonExisting);
            var response = this.client.Execute(request);


            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Expected status code 400 Bad Request.");
            Assert.That(response.Content, Is.EqualTo("There is no such revue!"));


        }



        [OneTimeTearDown]
        public void TearDown()
        {
            this.client?.Dispose();

        }

    }
}