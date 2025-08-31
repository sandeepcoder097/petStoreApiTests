using PetstoreApiTests.Models;
using System;

namespace PetstoreApiTests.TestData
{
    public static class TestDataGenerator
    {
        public static Pet CreateUniquePet()
        {
            long uniqueId = DateTimeOffset.UtcNow.Ticks;
            return new Pet
            {
                id = uniqueId,
                name = $"doggie-{uniqueId}",
                status = "available"
            };
        }

        public static Order CreateUniqueOrder(long petId)
        {
            return new Order
            {
                id = new Random().Next(1, 10),
                petId = petId,
                quantity = 1,
                shipDate = DateTime.UtcNow.ToString("o"),
                status = "placed",
                complete = true
            };
        }
    }
}