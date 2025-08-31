using NUnit.Framework;
using PetstoreApiTests.Clients;
using PetstoreApiTests.Models;
using PetstoreApiTests.TestData;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace PetstoreApiTests.Tests
{
    [TestFixture]
    public class StoreTests
    {
        private ApiClient _apiClient;

        [SetUp]
        public void Setup()
        {
            _apiClient = new ApiClient();
        }

        [Test]
        public async Task FullOrderLifecycle_PlaceGetDelete()
        {
            var pet = TestDataGenerator.CreateUniquePet();
            var petCreateResponse = await _apiClient.PostAsync("pet", pet);
            petCreateResponse.EnsureSuccessStatusCode(); 

            var order = TestDataGenerator.CreateUniqueOrder(pet.id);

            order.id = 5;
            var createResponse = await _apiClient.PostAsync("store/order", order); 
            createResponse.EnsureSuccessStatusCode();
            var createdOrder = await createResponse.Content.ReadFromJsonAsync<Order>();
            Assert.That(createdOrder.petId, Is.EqualTo(order.petId));

            await Task.Delay(2000);

            var getResponse = await _apiClient.GetAsync($"store/order/{order.id}");
            getResponse.EnsureSuccessStatusCode();
            var retrievedOrder = await getResponse.Content.ReadFromJsonAsync<Order>();
            Assert.That(retrievedOrder.id, Is.EqualTo(order.id));

            var deleteResponse = await _apiClient.DeleteAsync($"store/order/{createdOrder.id}");
            deleteResponse.EnsureSuccessStatusCode();

            // var getAfterDeleteResponse = await _apiClient.GetAsync($"store/order/{order.id}");
            // Assert.That(getAfterDeleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            await _apiClient.DeleteAsync($"pet/{pet.id}"); //clean
        }
    }
}