using System.Data;
using Tyuiu.MinullinDF.Sprint7.Task0.V7.Lib;

namespace Tyuiu.MinullinDF.Sprint7.Task0.V7
{
    public partial class FormMain : Form
    {
        private DataService ds = new DataService();
        private List<DataService> dataList = new List<DataService>();
        private string currentFilePath = "";

        public FormMain()
        {
            InitializeComponent();
            SetupDataGridView();

            toolStripButtonNew_MDF.Click += ActionNew;
            toolStripButtonOpen_MDF.Click += ActionOpen;
            toolStripButtonSave_MDF.Click += ActionSave;
            toolStripButtonAdd_MDF.Click += ActionAddRow;
            toolStripButtonDelete_MDF.Click += ActionDeleteRow;
            toolStripButtonExit_MDF.Click += (s, e) => Close();

            toolStripMenuItemAbout_MDF.Click += (s, e) => MessageBox.Show("Спринт 7. Вариант 7.\nВыполнил: Минуллин Д.Ф.", "О программе");

            buttonSearch_MDF.Click += ActionSearch;
            buttonStats_MDF.Click += ActionStats;
        }

        private void SetupDataGridView()
        {
            dataGridView_MDF.AllowUserToAddRows = false;
            dataGridView_MDF.ReadOnly = false;
            dataGridView_MDF.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ActionNew(object sender, EventArgs e)
        {
            currentFilePath = "";

            dataList = new List<DataService>();
            DataTable dt = ListToDataTable(dataList);
            dataGridView_MDF.DataSource = dt;
            ConfigureGridHeaders();

            MessageBox.Show("Новый проект создан. Добавьте данные и сохраните файл.", "Создание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ActionOpen(object sender, EventArgs e)
        {
            if (openFileDialog_MDF.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog_MDF.FileName;
                try
                {
                    dataList = ds.LoadFromCsv(currentFilePath);
                    DataTable dt = ListToDataTable(dataList);
                    dataGridView_MDF.DataSource = dt;
                    ConfigureGridHeaders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ActionSave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                if (saveFileDialog_MDF.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog_MDF.FileName;
                }
                else
                {
                    return;
                }
            }

            try
            {
                if (dataGridView_MDF.DataSource is DataTable dt)
                {
                    List<DataService> listToSave = DataTableToList(dt);
                    ds.SaveToCsv(currentFilePath, listToSave);
                    dataList = listToSave;
                    MessageBox.Show("Файл успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActionAddRow(object sender, EventArgs e)
        {
            if (dataGridView_MDF.DataSource is DataTable dt)
            {
                dt.Rows.Add(1, 0, 0.0, 0.0, 1, "Новый", DateTime.Now.ToString("yyyy-MM-dd"), 1, 0, false, "");
            }
            else
            {
                MessageBox.Show("Сначала создайте или откройте файл!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void ActionDeleteRow(object sender, EventArgs e)
        {
            if (dataGridView_MDF.CurrentRow != null && !dataGridView_MDF.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("Удалить выбранную строку?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dataGridView_MDF.Rows.Remove(dataGridView_MDF.CurrentRow);
                }
            }
        }

        private void ActionSearch(object sender, EventArgs e)
        {
            if (dataGridView_MDF.DataSource is DataTable dt)
            {
                dataList = DataTableToList(dt);

                string query = textBoxSearch_MDF.Text;
                if (string.IsNullOrWhiteSpace(query))
                {
                    dataGridView_MDF.DataSource = ListToDataTable(dataList);
                }
                else
                {
                    var filtered = ds.SearchByLastName(dataList, query);
                    dataGridView_MDF.DataSource = ListToDataTable(filtered);
                }
                ConfigureGridHeaders();
            }
        }

        private void ActionStats(object sender, EventArgs e)
        {
            if (dataGridView_MDF.DataSource is DataTable dt)
            {
                var currentItems = DataTableToList(dt);
                if (currentItems.Count == 0)
                {
                    MessageBox.Show("Нет данных.");
                    return;
                }

                double max = ds.GetMaxTotalArea(currentItems);
                double min = ds.GetMinTotalArea(currentItems);
                double avg = ds.GetAverageTotalArea(currentItems);
                int debtors = ds.GetDebtorsCount(currentItems);

                MessageBox.Show(
                    $"Количество записей: {currentItems.Count}\n" +
                    $"Макс. площадь: {max}\n" +
                    $"Мин. площадь: {min}\n" +
                    $"Средняя площадь: {avg:F2}\n" +
                    $"Количество должников: {debtors}",
                    "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ConfigureGridHeaders()
        {
            if (dataGridView_MDF.Columns.Contains("EntranceNumber"))
                dataGridView_MDF.Columns["EntranceNumber"].HeaderText = "Номер подъезда";

            if (dataGridView_MDF.Columns.Contains("ApartmentNumber"))
                dataGridView_MDF.Columns["ApartmentNumber"].HeaderText = "Номер квартиры";

            if (dataGridView_MDF.Columns.Contains("TotalArea"))
                dataGridView_MDF.Columns["TotalArea"].HeaderText = "Общая площадь";

            if (dataGridView_MDF.Columns.Contains("UsefulArea"))
                dataGridView_MDF.Columns["UsefulArea"].HeaderText = "Полезная площадь";

            if (dataGridView_MDF.Columns.Contains("RoomsCount"))
                dataGridView_MDF.Columns["RoomsCount"].HeaderText = "Количество комнат";

            if (dataGridView_MDF.Columns.Contains("TenantLastName"))
                dataGridView_MDF.Columns["TenantLastName"].HeaderText = "Имя арендатора";

            if (dataGridView_MDF.Columns.Contains("RegistrationDate"))
                dataGridView_MDF.Columns["RegistrationDate"].HeaderText = "Дата регистрации";

            if (dataGridView_MDF.Columns.Contains("FamilyMembersCount"))
                dataGridView_MDF.Columns["FamilyMembersCount"].HeaderText = "Количество членов семьи";

            if (dataGridView_MDF.Columns.Contains("ChildrenCount"))
                dataGridView_MDF.Columns["ChildrenCount"].HeaderText = "Количество детей";

            if (dataGridView_MDF.Columns.Contains("HasDebt"))
                dataGridView_MDF.Columns["HasDebt"].HeaderText = "Задолженность";

            if (dataGridView_MDF.Columns.Contains("Notes"))
                dataGridView_MDF.Columns["Notes"].HeaderText = "Примечания";
        }

        private DataTable ListToDataTable(List<DataService> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("EntranceNumber", typeof(int));
            dt.Columns.Add("ApartmentNumber", typeof(int));
            dt.Columns.Add("TotalArea", typeof(double));
            dt.Columns.Add("UsefulArea", typeof(double));
            dt.Columns.Add("RoomsCount", typeof(int));
            dt.Columns.Add("TenantLastName", typeof(string));
            dt.Columns.Add("RegistrationDate", typeof(string));
            dt.Columns.Add("FamilyMembersCount", typeof(int));
            dt.Columns.Add("ChildrenCount", typeof(int));
            dt.Columns.Add("HasDebt", typeof(bool));
            dt.Columns.Add("Notes", typeof(string));

            foreach (var item in list)
            {
                dt.Rows.Add(
                    item.getEntranceNumber(),
                    item.getApartmentNumber(),
                    item.getTotalArea(),
                    item.getUsefulArea(),
                    item.getRoomsCount(),
                    item.getTenantLastName(),
                    item.getRegistrationDate(),
                    item.getFamilyMembersCount(),
                    item.getChildrenCount(),
                    item.getHasDebt(),
                    item.getNotes()
                );
            }
            return dt;
        }

        private List<DataService> DataTableToList(DataTable dt)
        {
            var list = new List<DataService>();
            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                var item = new DataService();
                try
                {
                    item.setEntranceNumber(Convert.ToInt32(row["EntranceNumber"]));
                    item.setApartmentNumber(Convert.ToInt32(row["ApartmentNumber"]));
                    item.setTotalArea(Convert.ToDouble(row["TotalArea"]));
                    item.setUsefulArea(Convert.ToDouble(row["UsefulArea"]));
                    item.setRoomsCount(Convert.ToInt32(row["RoomsCount"]));
                    item.setTenantLastName(row["TenantLastName"].ToString());
                    item.setRegistrationDate(row["RegistrationDate"].ToString());
                    item.setFamilyMembersCount(Convert.ToInt32(row["FamilyMembersCount"]));
                    item.setChildrenCount(Convert.ToInt32(row["ChildrenCount"]));
                    item.setHasDebt(Convert.ToBoolean(row["HasDebt"]));
                    item.setNotes(row["Notes"].ToString());
                    list.Add(item);
                }
                catch { }
            }
            return list;
        }
    }
}
