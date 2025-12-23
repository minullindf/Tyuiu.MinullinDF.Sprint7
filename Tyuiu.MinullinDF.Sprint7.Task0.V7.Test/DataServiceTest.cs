using Tyuiu.MinullinDF.Sprint7.Task0.V7.Lib;

namespace Tyuiu.MinullinDF.Sprint7.Task0.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private const string BasePath = @"D:\TYUIU\Tyuiu.MinullinDF.Sprint7";
        //private string BasePath = Path.GetTempPath();


        [TestMethod]
        public void TestLoadDataAndGetters()
        {
            if (!Directory.Exists(BasePath))
            {
                Directory.CreateDirectory(BasePath);
            }
            string _testFilePath1 = Path.Combine(BasePath, $"test_1.csv");

            var testData = @"Номер подъезда;номер квартиры;Общая площадь;Полезная площадь;Количество комнат;Имя арендатора;Дата регистрации;Количество членов семьи;Количество детей;Задолженность;Примечания
1;101;50.0;30.0;2;Иванов;2020-01-01;3;1;0;Ок
1;102;70.0;50.0;3;Петров;2019-05-05;4;2;1;Долг
2;201;40.0;20.0;1;Сидоров;2021-08-08;1;0;0;Ок
2;202;90.0;70.0;4;Козлов;2018-12-12;5;3;1;Долг";

            File.WriteAllText(_testFilePath1, testData);
            var ds = new DataService();
            var items = ds.LoadFromCsv(_testFilePath1);

            Assert.AreEqual(4, items.Count);
            Assert.AreEqual(101, items[0].getApartmentNumber());
            Assert.AreEqual("Иванов", items[0].getTenantLastName());
        }

        [TestMethod]
        public void TestStatistics()
        {
            if (!Directory.Exists(BasePath))
            {
                Directory.CreateDirectory(BasePath);
            }
            string _testFilePath2 = Path.Combine(BasePath, $"test_2.csv");

            var testData = @"Номер подъезда;номер квартиры;Общая площадь;Полезная площадь;Количество комнат;Имя арендатора;Дата регистрации;Количество членов семьи;Количество детей;Задолженность;Примечания
1;101;50.0;30.0;2;Иванов;2020-01-01;3;1;0;Ок
1;102;70.0;50.0;3;Петров;2019-05-05;4;2;1;Долг
2;201;40.0;20.0;1;Сидоров;2021-08-08;1;0;0;Ок
2;202;90.0;70.0;4;Козлов;2018-12-12;5;3;1;Долг";

            File.WriteAllText(_testFilePath2, testData);

            var ds = new DataService();
            var items = ds.LoadFromCsv(_testFilePath2);

            Assert.AreEqual(40.0, ds.GetMinTotalArea(items), 0.001);
            Assert.AreEqual(90.0, ds.GetMaxTotalArea(items), 0.001);
            Assert.AreEqual(2, ds.GetDebtorsCount(items));
        }

        [TestMethod]
        public void TestSearchAndSort()
        {
            if (!Directory.Exists(BasePath))
            {
                Directory.CreateDirectory(BasePath);
            }
            string _testFilePath3 = Path.Combine(BasePath, $"test_3.csv");

            var testData = @"Номер подъезда;номер квартиры;Общая площадь;Полезная площадь;Количество комнат;Имя арендатора;Дата регистрации;Количество членов семьи;Количество детей;Задолженность;Примечания
1;101;50.0;30.0;2;Иванов;2020-01-01;3;1;0;Ок
1;102;70.0;50.0;3;Петров;2019-05-05;4;2;1;Долг
2;201;40.0;20.0;1;Сидоров;2021-08-08;1;0;0;Ок
2;202;90.0;70.0;4;Козлов;2018-12-12;5;3;1;Долг";

            File.WriteAllText(_testFilePath3, testData);
            var ds = new DataService();
            var items = ds.LoadFromCsv(_testFilePath3);

            var searchRes = ds.SearchByLastName(items, "Иван");
            Assert.AreEqual(1, searchRes.Count);

            var sorted = ds.SortByApartmentNumber(items, false);
            Assert.AreEqual(202, sorted[0].getApartmentNumber());
        }
    }
}
