using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GymAppBusiness.Abstract;
using GymAppEntities;
using GymAppPresentation.ViewModels;

namespace GymAppPresentation
{
    public partial class UCTrainingProgramExercise : UserControl
    {
        private readonly ITrainingProgramExerciseService _tpeService;
        private readonly ITrainingProgramService _programService;
        private readonly IExerciseService _exerciseService;
        private DataGridView dgvProgramExercises;
        private ComboBox cmbPrograms;
        private ComboBox cmbExercises;
        private NumericUpDown nudSets;
        private NumericUpDown nudReps;
        private TextBox txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnList, btnSearch;
        private int? _selectedId = null;

        private readonly Color PrimaryColor = Color.FromArgb(0, 122, 204);
        private readonly Color HeaderColor = Color.FromArgb(0, 102, 178);
        private readonly Color SecondaryColor = Color.FromArgb(0, 151, 230);

        public UCTrainingProgramExercise(ITrainingProgramExerciseService tpeService, ITrainingProgramService programService, IExerciseService exerciseService)
        {
            _tpeService = tpeService;
            _programService = programService;
            _exerciseService = exerciseService;
            InitializeComponent();
            SetupUI();
            LoadComboBoxes();
            LoadData();
        }

        private void SetupUI()
        {
            this.BackColor = Color.White;
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(10) };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var formPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(240, 248, 255), Padding = new Padding(15), BorderStyle = BorderStyle.FixedSingle };
            var lblTitle = new Label { Text = "Programa Egzersiz Ekle", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = PrimaryColor, Location = new Point(10, 5), AutoSize = true };
            formPanel.Controls.Add(lblTitle);

            int y = 40;
            formPanel.Controls.Add(new Label { Text = "Program:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            cmbPrograms = new ComboBox { Location = new Point(95, y), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleComboBox(cmbPrograms);
            formPanel.Controls.Add(cmbPrograms);

            y += 35;
            formPanel.Controls.Add(new Label { Text = "Egzersiz:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            cmbExercises = new ComboBox { Location = new Point(95, y), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleComboBox(cmbExercises);
            formPanel.Controls.Add(cmbExercises);

            y += 35;
            formPanel.Controls.Add(new Label { Text = "Set:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            nudSets = new NumericUpDown { Location = new Point(95, y), Width = 80, Minimum = 1, Maximum = 20, Value = 3, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleNumericUpDown(nudSets);
            formPanel.Controls.Add(nudSets);
            
            formPanel.Controls.Add(new Label { Text = "Tekrar:", Location = new Point(190, y + 3), Width = 60, Font = new Font("Segoe UI", 10) });
            nudReps = new NumericUpDown { Location = new Point(255, y), Width = 80, Minimum = 1, Maximum = 100, Value = 12, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleNumericUpDown(nudReps);
            formPanel.Controls.Add(nudReps);

            // Butonlar - DAHA GENIS ARALIKLI
            int btnX = 550;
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
            
            // İkinci satır: Arama TextBox, Ara, Listele - YENİ EKLENDİ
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
            dgvProgramExercises = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, EnableHeadersVisualStyles = false, Font = new Font("Segoe UI", 9) };
            dgvProgramExercises.ColumnHeadersDefaultCellStyle.BackColor = HeaderColor;
            dgvProgramExercises.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProgramExercises.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvProgramExercises.ColumnHeadersHeight = 35;
            dgvProgramExercises.DefaultCellStyle.SelectionBackColor = SecondaryColor;
            dgvProgramExercises.DefaultCellStyle.ForeColor = Color.Black;
            dgvProgramExercises.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgvProgramExercises.CellClick += DgvProgramExercises_CellClick;
            UIHelper.StyleDataGridView(dgvProgramExercises);
            gridPanel.Controls.Add(dgvProgramExercises);
            mainLayout.Controls.Add(gridPanel, 0, 1);
            this.Controls.Add(mainLayout);
        }

        private void LoadComboBoxes()
        {
            var programs = _programService.TGetAll();
            cmbPrograms.DataSource = programs.Select(p => new ComboBoxItemViewModel { Id = p.Id, Display = p.Name }).ToList();
            cmbPrograms.DisplayMember = "Display"; cmbPrograms.ValueMember = "Id";
            var exercises = _exerciseService.TGetAll();
            cmbExercises.DataSource = exercises.Select(e => new ComboBoxItemViewModel { Id = e.Id, Display = e.Name + " (" + e.MuscleGroup + ")" }).ToList();
            cmbExercises.DisplayMember = "Display"; cmbExercises.ValueMember = "Id";
        }

        private void LoadData()
        {
            var data = _tpeService.TGetAll();
            var programs = _programService.TGetAll().ToDictionary(p => p.Id);
            var exercises = _exerciseService.TGetAll().ToDictionary(e => e.Id);
            dgvProgramExercises.DataSource = data.Select(tpe => new TrainingProgramExerciseViewModel { Id = tpe.Id, Program = programs.ContainsKey(tpe.TrainingProgramId) ? programs[tpe.TrainingProgramId].Name : "?", Egzersiz = exercises.ContainsKey(tpe.ExerciseId) ? exercises[tpe.ExerciseId].Name : "?", KasGrubu = exercises.ContainsKey(tpe.ExerciseId) ? exercises[tpe.ExerciseId].MuscleGroup : "?", Set = tpe.Sets, Tekrar = tpe.Reps }).ToList();
        }

        private void ClearFields()
        {
            _selectedId = null;
            if (cmbPrograms.Items.Count > 0) cmbPrograms.SelectedIndex = 0;
            if (cmbExercises.Items.Count > 0) cmbExercises.SelectedIndex = 0;
            nudSets.Value = 3;
            nudReps.Value = 12;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbPrograms.SelectedValue == null || cmbExercises.SelectedValue == null)
            {
                MessageBox.Show("Lutfen program ve egzersiz secin!", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _tpeService.TAdd(new TrainingProgramExercise
                {
                    TrainingProgramId = (int)cmbPrograms.SelectedValue,
                    ExerciseId = (int)cmbExercises.SelectedValue,
                    Sets = (int)nudSets.Value,
                    Reps = (int)nudReps.Value
                });
                MessageBox.Show("Egzersiz programa eklendi!", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("Lutfen guncellenecek kaydi secin!", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPrograms.SelectedValue == null || cmbExercises.SelectedValue == null)
            {
                MessageBox.Show("Lutfen program ve egzersiz secin!", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var item = _tpeService.TGetById(_selectedId.Value);
                item.TrainingProgramId = (int)cmbPrograms.SelectedValue;
                item.ExerciseId = (int)cmbExercises.SelectedValue;
                item.Sets = (int)nudSets.Value;
                item.Reps = (int)nudReps.Value;
                _tpeService.TUpdate(item);
                MessageBox.Show("Egzersiz guncellendi!", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProgramExercises.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen silinecek kaydi secin!", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Silmek istediginizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var id = (int)dgvProgramExercises.SelectedRows[0].Cells["Id"].Value;
                    var item = _tpeService.TGetById(id);
                    _tpeService.TDelete(item);
                    MessageBox.Show("Egzersiz programdan kaldirildi!", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var search = txtSearch.Text.ToLower();
            var data = _tpeService.TGetAll();
            var programs = _programService.TGetAll().ToDictionary(p => p.Id);
            var exercises = _exerciseService.TGetAll().ToDictionary(ex => ex.Id);
            
            var filtered = data.Where(tpe => 
                (programs.ContainsKey(tpe.TrainingProgramId) && programs[tpe.TrainingProgramId].Name.ToLower().Contains(search)) ||
                (exercises.ContainsKey(tpe.ExerciseId) && (exercises[tpe.ExerciseId].Name.ToLower().Contains(search) || exercises[tpe.ExerciseId].MuscleGroup.ToLower().Contains(search)))
            );
            
            dgvProgramExercises.DataSource = filtered.Select(tpe => new TrainingProgramExerciseViewModel { Id = tpe.Id, Program = programs.ContainsKey(tpe.TrainingProgramId) ? programs[tpe.TrainingProgramId].Name : "?", Egzersiz = exercises.ContainsKey(tpe.ExerciseId) ? exercises[tpe.ExerciseId].Name : "?", KasGrubu = exercises.ContainsKey(tpe.ExerciseId) ? exercises[tpe.ExerciseId].MuscleGroup : "?", Set = tpe.Sets, Tekrar = tpe.Reps }).ToList();
        }

        private void BtnList_Click(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadData();
            ClearFields();
            txtSearch.Clear();
        }

        private void DgvProgramExercises_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                var id = (int)dgvProgramExercises.Rows[e.RowIndex].Cells["Id"].Value;
                _selectedId = id;
                var item = _tpeService.TGetById(id);

                cmbPrograms.SelectedValue = item.TrainingProgramId;
                cmbExercises.SelectedValue = item.ExerciseId;
                nudSets.Value = item.Sets;
                nudReps.Value = item.Reps;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayit yuklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
