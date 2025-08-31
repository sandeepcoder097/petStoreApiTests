using NUnit.Framework;
using PetstoreApiTests.Clients;
using PetstoreApiTests.TestData;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace PetstoreApiTests.Tests
{
    [TestFixture]
    public class PetTests
    {
        private ApiClient _apiClient;

        [SetUp]
        public void Setup()
        {
            _apiClient = new ApiClient();
        }

        [Test, Order(1)]
        public async Task FullPetLifecycle_CreateReadUpdateDelete()
        {
            var pet = TestDataGenerator.CreateUniquePet();
            var createResponse = await _apiClient.PostAsync("pet", pet);
            createResponse.EnsureSuccessStatusCode();

            var createdPet = await createResponse.Content.ReadFromJsonAsync<Pet>();
            Assert.That(createdPet.name, Is.EqualTo(pet.name));

            var getResponse = await _apiClient.GetAsync($"pet/{createdPet.id}");
            getResponse.EnsureSuccessStatusCode();
            var retrievedPet = await getResponse.Content.ReadFromJsonAsync<Pet>();
            Assert.That(retrievedPet.id, Is.EqualTo(createdPet.id));

            await Task.Delay(1000);

            retrievedPet.status = "sold";
            var updateResponse = await _apiClient.PutAsync("pet", retrievedPet);
            updateResponse.EnsureSuccessStatusCode();
            var updatedPet = await updateResponse.Content.ReadFromJsonAsync<Pet>();
            Assert.That(updatedPet.status, Is.EqualTo("sold"));

            var deleteResponse = await _apiClient.DeleteAsync($"pet/{updatedPet.id}");
            deleteResponse.EnsureSuccessStatusCode();

        }

        [Test, Order(2)]
        public async Task FindPetsByStatus_ShouldReturnPets()
        {

            var pet = TestDataGenerator.CreateUniquePet();
            pet.status = "available";
            await _apiClient.PostAsync("pet", pet);

            await Task.Delay(1000);

            var findResponse = await _apiClient.GetAsync("pet/findByStatus?status=available");
            findResponse.EnsureSuccessStatusCode();
            var foundPets = await findResponse.Content.ReadFromJsonAsync<List<Pet>>();

            Assert.That(foundPets, Is.Not.Null);
            Assert.That(foundPets.Any(p => p.id == pet.id), "Our uniquely created pet was not found in the 'available' list.");

            await _apiClient.DeleteAsync($"pet/{pet.id}");//cleanup
        }
    }
}