using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GymAppBusiness.Abstract;
using GymAppEntities;
using GymAppPresentation.ViewModels;

namespace GymAppPresentation
{
    public partial class UCExercise : UserControl
    {
        private readonly IExerciseService _exerciseService;
        private DataGridView dgvExercises;
        private TextBox txtName;
        private ComboBox cmbMuscleGroup;
        private ComboBox cmbDifficulty;
        private TextBox txtDescription;
        private TextBox txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnList, btnSearch;
        private int _selectedId = 0;

        private readonly Color PrimaryColor = Color.FromArgb(0, 122, 204);
        private readonly Color HeaderColor = Color.FromArgb(0, 102, 178);
        private readonly Color SecondaryColor = Color.FromArgb(0, 151, 230);

        public UCExercise(IExerciseService exerciseService)
        {
            _exerciseService = exerciseService;
            InitializeComponent();
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            this.BackColor = Color.White;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Padding = new Padding(10)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Form Panel
            var formPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 248, 255),
                Padding = new Padding(15),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text = "Egzersiz Bilgileri",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = PrimaryColor,
                Location = new Point(10, 5),
                AutoSize = true
            };
            formPanel.Controls.Add(lblTitle);

            int y = 35;
            formPanel.Controls.Add(new Label { Text = "Ad:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            txtName = new TextBox { Location = new Point(95, y), Width = 200, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleTextBox(txtName);
            formPanel.Controls.Add(txtName);

            y += 30;
            formPanel.Controls.Add(new Label { Text = "Kas Grubu:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            cmbMuscleGroup = new ComboBox { Location = new Point(95, y), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbMuscleGroup.Items.AddRange(new[] { "On Kol", "Arka Kol", "Gogus", "Sirt", "Omuz", "Bacak", "Karin" });
            UIHelper.StyleComboBox(cmbMuscleGroup);
            formPanel.Controls.Add(cmbMuscleGroup);

            y += 30;
            formPanel.Controls.Add(new Label { Text = "Zorluk:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            cmbDifficulty = new ComboBox { Location = new Point(95, y), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbDifficulty.Items.AddRange(new[] { "Kolay", "Orta", "Zor" });
            UIHelper.StyleComboBox(cmbDifficulty);
            formPanel.Controls.Add(cmbDifficulty);

            y += 30;
            formPanel.Controls.Add(new Label { Text = "Aciklama:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            txtDescription = new TextBox { Location = new Point(95, y), Width = 200, Height = 50, Multiline = true, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleTextBox(txtDescription);
            formPanel.Controls.Add(txtDescription);

            // Butonlar - DAHA GENIS ARALIKLI
            int btnX = 500;
            int btnY = 35;
            
            // İlk satır: Ekle, Güncelle, Sil
            btnAdd = new Button { Text = "Ekle", Location = new Point(btnX, btnY), Size = new Size(100, 38) };
            UIHelper.StyleButton(btnAdd, PrimaryColor, Color.White);
            btnAdd.Click += BtnAdd_Click;
            
            btnUpdate = new Button { Text = "Guncelle", Location = new Point(btnX + 110, btnY), Size = new Size(100, 38) };
            UIHelper.StyleButton(btnUpdate, PrimaryColor, Color.White);
            btnUpdate.Click += BtnUpdate_Click;
            
            btnDelete = new Button { Text = "Sil", Location = new Point(btnX + 220, btnY), Size = new Size(100, 38) };
            UIHelper.StyleButton(btnDelete, Color.FromArgb(220, 53, 69), Color.White);
            btnDelete.Click += BtnDelete_Click;
            
            // İkinci satır: Arama TextBox, Ara, Listele - GENIS ARALIKLI
            btnY += 50;
            txtSearch = new TextBox { Location = new Point(btnX, btnY), Width = 140, Height = 30, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleTextBox(txtSearch);
            
            btnSearch = new Button { Text = "Ara", Location = new Point(btnX + 150, btnY - 3), Size = new Size(80, 38) };
            UIHelper.StyleButton(btnSearch, PrimaryColor, Color.White);
            btnSearch.Click += BtnSearch_Click;
            
            btnList = new Button { Text = "Listele", Location = new Point(btnX + 240, btnY - 3), Size = new Size(80, 38) };
            UIHelper.StyleButton(btnList, PrimaryColor, Color.White);
            btnList.Click += BtnList_Click;

            formPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, txtSearch, btnSearch, btnList });
            mainLayout.Controls.Add(formPanel, 0, 0);

            // Grid Panel
            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };

            dgvExercises = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9)
            };
            dgvExercises.ColumnHeadersDefaultCellStyle.BackColor = HeaderColor;
            dgvExercises.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvExercises.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvExercises.ColumnHeadersHeight = 35;
            dgvExercises.DefaultCellStyle.SelectionBackColor = SecondaryColor;
            dgvExercises.DefaultCellStyle.ForeColor = Color.Black;
            dgvExercises.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgvExercises.CellClick += DgvExercises_CellClick;
            UIHelper.StyleDataGridView(dgvExercises);

            gridPanel.Controls.Add(dgvExercises);
            mainLayout.Controls.Add(gridPanel, 0, 1);

            this.Controls.Add(mainLayout);
        }

        private void LoadData()
        {
            var exercises = _exerciseService.TGetAll();
            dgvExercises.DataSource = exercises.Select(e => new ExerciseViewModel
            {
                Id = e.Id,
                Ad = e.Name,
                KasGrubu = e.MuscleGroup,
                Zorluk = e.Difficulty,
                Aciklama = e.Description
            }).ToList();
        }

        private void ClearFields()
        {
            txtName.Clear();
            cmbMuscleGroup.SelectedIndex = -1;
            cmbDifficulty.SelectedIndex = -1;
            txtDescription.Clear();
            _selectedId = 0;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Egzersiz adi zorunludur.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _exerciseService.TAdd(new Exercise
                {
                    Name = txtName.Text,
                    MuscleGroup = cmbMuscleGroup.SelectedItem?.ToString() ?? "",
                    Difficulty = cmbDifficulty.SelectedItem?.ToString(),
                    Description = txtDescription.Text
                });
                LoadData();
                ClearFields();
                MessageBox.Show("Egzersiz basariyla eklendi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Lutfen guncellenecek egzersizi secin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var exercise = _exerciseService.TGetById(_selectedId);
                exercise.Name = txtName.Text;
                exercise.MuscleGroup = cmbMuscleGroup.SelectedItem?.ToString() ?? "";
                exercise.Difficulty = cmbDifficulty.SelectedItem?.ToString();
                exercise.Description = txtDescription.Text;
                _exerciseService.TUpdate(exercise);
                LoadData();
                MessageBox.Show("Egzersiz basariyla guncellendi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExercises.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen silinecek egzersizi secin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Silmek istediginizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var id = (int)dgvExercises.SelectedRows[0].Cells["Id"].Value;
                var exercise = _exerciseService.TGetById(id);
                _exerciseService.TDelete(exercise);
                LoadData();
                ClearFields();
                MessageBox.Show("Egzersiz basariyla silindi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var search = txtSearch.Text.ToLower();
            var exercises = _exerciseService.TGetByFilter(x => x.Name.ToLower().Contains(search) || x.MuscleGroup.ToLower().Contains(search));
            dgvExercises.DataSource = exercises.Select(ex => new ExerciseViewModel { Id = ex.Id, Ad = ex.Name, KasGrubu = ex.MuscleGroup, Zorluk = ex.Difficulty, Aciklama = ex.Description }).ToList();
        }

        private void BtnList_Click(object sender, EventArgs e) { LoadData(); txtSearch.Clear(); }

        private void DgvExercises_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvExercises.Rows[e.RowIndex];
            _selectedId = (int)row.Cells["Id"].Value;
            txtName.Text = row.Cells["Ad"].Value?.ToString();
            cmbMuscleGroup.SelectedItem = row.Cells["KasGrubu"].Value?.ToString();
            cmbDifficulty.SelectedItem = row.Cells["Zorluk"].Value?.ToString();
            txtDescription.Text = row.Cells["Aciklama"].Value?.ToString();
        }

        private void UCExercise_Load(object sender, EventArgs e)
        {

        }
    }
}
