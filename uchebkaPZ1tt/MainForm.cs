using System;
using System.Linq;
using System.Windows.Forms;
using uchebkaPZ1tt.Models;

namespace uchebkaPZ1tt
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadRequests();
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            try
            {
                using (var context = new Ispr2524RazeevDVUchebkaContext())
                {
                    int total = context.InputDataRequests.Count();
                    int completed = context.InputDataRequests
                        .Count(x => x.RequestStatus == "Готова к выдаче");
                    lblTotal.Text = $"Всего заявок: {total}";
                    lblCompleted.Text = $"Выполнено: {completed}";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void LoadRequests()
        {
            using (var context = new Ispr2524RazeevDVUchebkaContext())
            {
                var data = context.InputDataRequests
                    .Select(x => new
                    {
                        Номер_заявки = x.RequestId,
                        Дата_начала = x.StartDate,
                        Тип_техники = x.ComputerTechType,
                        Модель = x.ComputerTechModel,
                        Описание = x.ProblemDescryption,
                        Статус = x.RequestStatus
                    })
                    .ToList();

                dgvRequests.DataSource = data;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddForm form = new AddForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadRequests();
                UpdateStatistics();
            }
        }

        private void dgvRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRequests();
            UpdateStatistics();
        }
    }
}