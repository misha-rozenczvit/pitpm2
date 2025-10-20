using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Xunit;
using EventAgency;

namespace EventAgency.Tests
{
    public class DataManagerTests : IDisposable
    {
        private readonly string testDir = Path.Combine(Path.GetTempPath(), "EventAgencyTests");

        public DataManagerTests()
        {
            // Создаем тестовую папку
            Directory.CreateDirectory(testDir);

            // Подменяем пути (рефакторинг DataManager на тестируемые пути рекомендуется!)
            typeof(DataManager)
                .GetField("dataDirectory", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                ?.SetValue(null, testDir + Path.DirectorySeparatorChar);
        }

        [Fact]
        public void SaveClients_ThenLoadClients_ShouldReturnSameData()
        {
            var clients = new List<Client>
            {
                new Client { ClientId = 1, Name = "TestName", ContactPerson = "Contact", PhoneNumber = "123456" }
            };

            DataManager.SaveClients(clients);
            var loaded = DataManager.LoadClients();

            Assert.Single(loaded);
            Assert.Equal(clients[0].Name, loaded[0].Name);
        }

        [Fact]
        public void SaveEmployees_ThenLoadEmployees_ShouldReturnSameData()
        {
            var employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, FullName = "John Doe", Position = "Manager" }
            };

            DataManager.SaveEmployees(employees);
            var loaded = DataManager.LoadEmployees();

            Assert.Single(loaded);
            Assert.Equal("John Doe", loaded[0].FullName);
        }

        [Fact]
        public void SaveEvents_ThenLoadEvents_ShouldReturnSameData()
        {
            var eventsList = new List<Event>
            {
                new Event
                {
                    EventId = 1,
                    ClientId = 2,
                    Name = "Conference",
                    EventDate = new DateTime(2025, 12, 31),
                    Location = "Hall A",
                    Budget = 1000.50m,
                    Status = "Планируется"
                }
            };

            DataManager.SaveEvents(eventsList);
            var loaded = DataManager.LoadEvents();

            Assert.Single(loaded);
            Assert.Equal("Conference", loaded[0].Name);
            Assert.Equal(1000.50m, loaded[0].Budget);
        }

        [Fact]
        public void LoadClients_EmptyFile_ShouldReturnEmptyList()
        {
            var file = Path.Combine(testDir, "clients.txt");
            if (File.Exists(file)) File.Delete(file);

            var result = DataManager.LoadClients();
            Assert.Empty(result);
        }

        [Fact]
        public void AddClient_ShouldIncreaseClientCount()
        {
            var clients = new List<Client>();
            clients.Add(new Client { ClientId = 1, Name = "A", ContactPerson = "B", PhoneNumber = "123" });
            DataManager.SaveClients(clients);

            clients = DataManager.LoadClients();
            clients.Add(new Client { ClientId = 2, Name = "New", ContactPerson = "C", PhoneNumber = "456" });
            DataManager.SaveClients(clients);

            var loaded = DataManager.LoadClients();
            Assert.Equal(2, loaded.Count);
        }

        [Fact]
        public void EditClient_ShouldUpdateData()
        {
            var clients = new List<Client>
            {
                new Client { ClientId = 1, Name = "OldName", ContactPerson = "Old", PhoneNumber = "111" }
            };
            DataManager.SaveClients(clients);

            var loaded = DataManager.LoadClients();
            loaded[0].Name = "NewName";
            DataManager.SaveClients(loaded);

            var reloaded = DataManager.LoadClients();
            Assert.Equal("NewName", reloaded[0].Name);
        }

        [Fact]
        public void LoadEmployees_EmptyFile_ShouldReturnEmptyList()
        {
            var file = Path.Combine(testDir, "employees.txt");
            if (File.Exists(file)) File.Delete(file);

            var result = DataManager.LoadEmployees();
            Assert.Empty(result);
        }

        [Fact]
        public void LoadEvents_EmptyFile_ShouldReturnEmptyList()
        {
            var file = Path.Combine(testDir, "events.txt");
            if (File.Exists(file)) File.Delete(file);

            var result = DataManager.LoadEvents();
            Assert.Empty(result);
        }

        public void Dispose()
        {
            // Удаляем временные тестовые файлы
            if (Directory.Exists(testDir))
            {
                Directory.Delete(testDir, true);
            }
        }
    }
}
