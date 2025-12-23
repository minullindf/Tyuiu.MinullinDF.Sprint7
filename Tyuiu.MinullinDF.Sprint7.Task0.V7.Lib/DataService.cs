using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Tyuiu.MinullinDF.Sprint7.Task0.V7.Lib
{
    public class DataService
    {
        public int EntranceNumber;
        public int ApartmentNumber;
        public double TotalArea;
        public double UsefulArea;
        public int RoomsCount;
        public string TenantLastName;
        public DateTime RegistrationDate;
        public int FamilyMembersCount;
        public int ChildrenCount;
        public bool HasDebt;
        public string Notes;

        public int getEntranceNumber()
        {
            return EntranceNumber;
        }

        public int getApartmentNumber()
        {
            return ApartmentNumber;
        }

        public double getTotalArea()
        {
            return TotalArea;
        }

        public double getUsefulArea()
        {
            return UsefulArea;
        }

        public int getRoomsCount()
        {
            return RoomsCount;
        }

        public string getTenantLastName()
        {
            return TenantLastName;
        }

        public string getRegistrationDate()
        {
            return RegistrationDate.ToString("yyyy-MM-dd");
        }

        public int getFamilyMembersCount()
        {
            return FamilyMembersCount;
        }

        public int getChildrenCount()
        {
            return ChildrenCount;
        }

        public bool getHasDebt()
        {
            return HasDebt;
        }

        public string getNotes()
        {
            return Notes;
        }
        public void setEntranceNumber(int value)
        {
            EntranceNumber = value;
        }

        public void setApartmentNumber(int value)
        {
            ApartmentNumber = value;
        }

        public void setTotalArea(double value)
        {
            TotalArea = value;
        }

        public void setUsefulArea(double value)
        {
            UsefulArea = value;
        }

        public void setRoomsCount(int value)
        {
            RoomsCount = value;
        }

        public void setTenantLastName(string value)
        {
            TenantLastName = value;
        }

        public void setRegistrationDate(string value)
        {
            RegistrationDate = DateTime.Parse(value);
        }

        public void setFamilyMembersCount(int value)
        {
            FamilyMembersCount = value;
        }

        public void setChildrenCount(int value)
        {
            ChildrenCount = value;
        }

        public void setHasDebt(bool value)
        {
            HasDebt = value;
        }

        public void setNotes(string value)
        {
            Notes = value;
        }

        public List<DataService> LoadFromCsv(string filePath)
        {
            var result = new List<DataService>();

            if (!File.Exists(filePath))
                return result;

            using var reader = new StreamReader(filePath);
            string? line = reader.ReadLine();

            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(';');
                if (parts.Length < 11) continue;

                var item = new DataService();
                item.setEntranceNumber(int.Parse(parts[0]));
                item.setApartmentNumber(int.Parse(parts[1]));
                item.setTotalArea(double.Parse(parts[2], CultureInfo.InvariantCulture));
                item.setUsefulArea(double.Parse(parts[3], CultureInfo.InvariantCulture));
                item.setRoomsCount(int.Parse(parts[4]));
                item.setTenantLastName(parts[5]);
                item.setRegistrationDate(parts[6]);
                item.setFamilyMembersCount(int.Parse(parts[7]));
                item.setChildrenCount(int.Parse(parts[8]));
                item.setHasDebt(parts[9] == "1");
                item.setNotes(parts[10]);

                result.Add(item);
            }

            return result;
        }

        public void SaveToCsv(string filePath, List<DataService> items)
        {
            using var writer = new StreamWriter(filePath, false);
            writer.WriteLine("Номер подъезда;номер квартиры;Общая площадь;Полезная площадь;Количество комнат;Имя арендатора;Дата регистрации;Количество членов семьи;Количество детей;Задолженность;Примечания");

            foreach (var a in items)
            {
                string line = string.Join(";", new[]
                {
                    a.getEntranceNumber().ToString(),
                    a.getApartmentNumber().ToString(),
                    a.getTotalArea().ToString(CultureInfo.InvariantCulture),
                    a.getUsefulArea().ToString(CultureInfo.InvariantCulture),
                    a.getRoomsCount().ToString(),
                    a.getTenantLastName() ?? "",
                    a.getRegistrationDate(),
                    a.getFamilyMembersCount().ToString(),
                    a.getChildrenCount().ToString(),
                    a.getHasDebt() ? "1" : "0",
                    (a.getNotes() ?? string.Empty).Replace(";", ",")
                });

                writer.WriteLine(line);
            }
        }

        public int GetCount(List<DataService> items)
        {
            return items.Count;
        }

        public double GetSumTotalArea(List<DataService> items)
        {
            return items.Sum(a => a.getTotalArea());
        }

        public double GetAverageTotalArea(List<DataService> items)
        {
            return items.Any() ? items.Average(a => a.getTotalArea()) : 0.0;
        }

        public double GetMinTotalArea(List<DataService> items)
        {
            return items.Any() ? items.Min(a => a.getTotalArea()) : 0.0;
        }

        public double GetMaxTotalArea(List<DataService> items)
        {
            return items.Any() ? items.Max(a => a.getTotalArea()) : 0.0;
        }

        public int GetSumRoomsCount(List<DataService> items)
        {
            return items.Sum(a => a.getRoomsCount());
        }

        public int GetAverageRoomsCount(List<DataService> items)
        {
            return items.Any() ? (int)items.Average(a => a.getRoomsCount()) : 0;
        }

        public int GetMinRoomsCount(List<DataService> items)
        {
            return items.Any() ? items.Min(a => a.getRoomsCount()) : 0;
        }

        public int GetMaxRoomsCount(List<DataService> items)
        {
            return items.Any() ? items.Max(a => a.getRoomsCount()) : 0;
        }

        public int GetDebtorsCount(List<DataService> items)
        {
            return items.Count(a => a.getHasDebt());
        }

        public int GetFamiliesWithChildrenCount(List<DataService> items)
        {
            return items.Count(a => a.getChildrenCount() > 0);
        }

        public List<DataService> SearchByLastName(List<DataService> items, string lastNamePart)
        {
            if (string.IsNullOrWhiteSpace(lastNamePart))
                return new List<DataService>();

            return items.Where(a => a.getTenantLastName() != null &&
                                   a.getTenantLastName().Contains(lastNamePart, StringComparison.OrdinalIgnoreCase))
                       .ToList();
        }
        public List<DataService> FilterByDebt(List<DataService> items, bool hasDebt)
        {
            return items.Where(a => a.getHasDebt() == hasDebt).ToList();
        }
        public List<DataService> SortByApartmentNumber(List<DataService> items, bool ascending = true)
        {
            return ascending
                ? items.OrderBy(a => a.getApartmentNumber()).ToList()
                : items.OrderByDescending(a => a.getApartmentNumber()).ToList();
        }
    }
}
