using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GymAppBusiness.Abstract;
using GymAppEntities;
using GymAppPresentation.ViewModels;

namespace GymAppPresentation
{
    public partial class UCTrainingProgram : UserControl
    {
        private readonly ITrainingProgramService _programService;
        private readonly IExerciseService _exerciseService;
        private DataGridView dgvPrograms;
        private ComboBox cmbProgramName;
        private ComboBox cmbExercises;
        private TextBox txtSearch;
        private NumericUpDown nudDuration;
        private Button btnAdd, btnUpdate, btnDelete, btnList, btnSearch;
        private int _selectedId = 0;

        private readonly Color PrimaryColor = Color.FromArgb(0, 122, 204);
        private readonly Color HeaderColor = Color.FromArgb(0, 102, 178);
        private readonly Color SecondaryColor = Color.FromArgb(0, 151, 230);

        public UCTrainingProgram(ITrainingProgramService programService, IExerciseService exerciseService)
        {
            _programService = programService;
            _exerciseService = exerciseService;
            InitializeComponent();
            SetupUI();
            LoadExercises();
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
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var formPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(240, 248, 255), Padding = new Padding(15), BorderStyle = BorderStyle.FixedSingle };

            var lblTitle = new Label { Text = "Program Bilgileri", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = PrimaryColor, Location = new Point(10, 5), AutoSize = true };
            formPanel.Controls.Add(lblTitle);

            int y = 40;
            formPanel.Controls.Add(new Label { Text = "Program", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            cmbProgramName = new ComboBox 
            { 
                Location = new Point(95, y), 
                Width = 200, 
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems
            };
            UIHelper.StyleComboBox(cmbProgramName);
            formPanel.Controls.Add(cmbProgramName);

            y += 35;
            formPanel.Controls.Add(new Label { Text = "Süre (Gün):", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            nudDuration = new NumericUpDown { Location = new Point(95, y), Width = 80, Minimum = 1, Maximum = 365, Value = 30, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleNumericUpDown(nudDuration);
            formPanel.Controls.Add(nudDuration);

            formPanel.Controls.Add(new Label { Text = "Egzersiz:", Location = new Point(200, y + 3), Width = 65, Font = new Font("Segoe UI", 10) });
            cmbExercises = new ComboBox { Location = new Point(270, y), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleComboBox(cmbExercises);
            formPanel.Controls.Add(cmbExercises);

            // Butonlar - DAHA GENIS ARALIKLI
            int btnX = 500;
            int btnY = 40;
            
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

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            dgvPrograms = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, EnableHeadersVisualStyles = false, Font = new Font("Segoe UI", 9) };
            dgvPrograms.ColumnHeadersDefaultCellStyle.BackColor = HeaderColor;
            dgvPrograms.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPrograms.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPrograms.ColumnHeadersHeight = 35;
            dgvPrograms.DefaultCellStyle.SelectionBackColor = SecondaryColor;
            dgvPrograms.DefaultCellStyle.ForeColor = Color.Black;
            dgvPrograms.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgvPrograms.CellClick += DgvPrograms_CellClick;
            UIHelper.StyleDataGridView(dgvPrograms);

            gridPanel.Controls.Add(dgvPrograms);
            mainLayout.Controls.Add(gridPanel, 0, 1);

            this.Controls.Add(mainLayout);
        }

        private void LoadExercises()
        {
            var exercises = _exerciseService.TGetAll();
            var exerciseList = new List<ComboBoxItemViewModel> { new ComboBoxItemViewModel { Id = null, Display = "(Egzersiz Seçilmedi)" } };
            exerciseList.AddRange(exercises.Select(e => new ComboBoxItemViewModel { Id = e.Id, Display = e.Name + " (" + e.MuscleGroup + ")" }));
            cmbExercises.DataSource = exerciseList;
            cmbExercises.DisplayMember = "Display"; cmbExercises.ValueMember = "Id";
        }

        private void LoadData()
        {
            var programs = _programService.TGetAll();
            var exercises = _exerciseService.TGetAll().ToDictionary(e => e.Id);
            dgvPrograms.DataSource = programs.Select(p => new TrainingProgramViewModel { Id = p.Id, ProgramAdi = p.Name, Sure = p.DurationDays + " gün", Egzersiz = p.ExerciseId.HasValue && exercises.ContainsKey(p.ExerciseId.Value) ? exercises[p.ExerciseId.Value].Name : "-" }).ToList();
            
            // ComboBox'ı mevcut programlarla doldur
            LoadProgramsToComboBox(programs);
        }

        private void LoadProgramsToComboBox(IEnumerable<TrainingProgram> programs)
        {
            cmbProgramName.Items.Clear();
            foreach (var program in programs)
            {
                cmbProgramName.Items.Add(program.Name);
            }
        }

        private void ClearFields() { cmbProgramName.Text = ""; cmbProgramName.SelectedIndex = -1; nudDuration.Value = 30; if (cmbExercises.Items.Count > 0) cmbExercises.SelectedIndex = 0; _selectedId = 0; }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbProgramName.Text))
            {
                MessageBox.Show("Program adi zorunludur.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _programService.TAdd(new TrainingProgram { Name = cmbProgramName.Text, DurationDays = (int)nudDuration.Value, ExerciseId = cmbExercises.SelectedValue as int? });
                LoadData();
                ClearFields();
                MessageBox.Show("Program basariyla eklendi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Lutfen guncellenecek programi secin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var program = _programService.TGetById(_selectedId);
                program.Name = cmbProgramName.Text;
                program.DurationDays = (int)nudDuration.Value;
                program.ExerciseId = cmbExercises.SelectedValue as int?;
                _programService.TUpdate(program);
                LoadData();
                MessageBox.Show("Program basariyla guncellendi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPrograms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen silinecek programi secin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Silmek istediginizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var id = (int)dgvPrograms.SelectedRows[0].Cells["Id"].Value;
                var program = _programService.TGetById(id);
                _programService.TDelete(program);
                LoadData();
                ClearFields();
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var search = txtSearch.Text.ToLower();
            var programs = _programService.TGetByFilter(p => p.Name.ToLower().Contains(search));
            var exercises = _exerciseService.TGetAll().ToDictionary(e => e.Id);
            dgvPrograms.DataSource = programs.Select(p => new TrainingProgramViewModel { Id = p.Id, ProgramAdi = p.Name, Sure = p.DurationDays + " gün", Egzersiz = p.ExerciseId.HasValue && exercises.ContainsKey(p.ExerciseId.Value) ? exercises[p.ExerciseId.Value].Name : "-" }).ToList();
        }

        private void BtnList_Click(object sender, EventArgs e) { LoadData(); txtSearch.Clear(); }

        private void DgvPrograms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvPrograms.Rows[e.RowIndex];
            _selectedId = (int)row.Cells["Id"].Value;
            cmbProgramName.Text = row.Cells["ProgramAdi"].Value?.ToString();
            var sureStr = row.Cells["Sure"].Value?.ToString()?.Replace(" gün", "");
            if (int.TryParse(sureStr, out int sure)) nudDuration.Value = sure;
            
            // Seçilen programın egzersizini bul ve ComboBox'ta seç
            var program = _programService.TGetById(_selectedId);
            if (program.ExerciseId.HasValue)
                cmbExercises.SelectedValue = program.ExerciseId;
            else
                cmbExercises.SelectedIndex = 0;
        }

        private void UCTrainingProgram_Load(object sender, EventArgs e) { }
    }
}
