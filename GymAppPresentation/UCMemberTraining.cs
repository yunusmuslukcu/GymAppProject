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
    public partial class UCMemberTraining : UserControl
    {
        private readonly IMemberTrainingService _memberTrainingService;
        private readonly IMemberService _memberService;
        private readonly ITrainingProgramService _trainingProgramService;
        private readonly IExerciseService _exerciseService;
        private DataGridView dgvMemberTrainings;
        private ComboBox cmbMembers;
        private ComboBox cmbPrograms;
        private ComboBox cmbExercises;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private TextBox txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnList, btnSearch;
        private int? _selectedId = null;

        private readonly Color PrimaryColor = Color.FromArgb(0, 122, 204);
        private readonly Color HeaderColor = Color.FromArgb(0, 102, 178);
        private readonly Color SecondaryColor = Color.FromArgb(0, 151, 230);

        public UCMemberTraining(IMemberTrainingService memberTrainingService, IMemberService memberService, ITrainingProgramService trainingProgramService, IExerciseService exerciseService)
        {
            _memberTrainingService = memberTrainingService;
            _memberService = memberService;
            _trainingProgramService = trainingProgramService;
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
            var lblTitle = new Label { Text = "Uye-Program Atama", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = PrimaryColor, Location = new Point(10, 5), AutoSize = true };
            formPanel.Controls.Add(lblTitle);

            int y = 40;
            formPanel.Controls.Add(new Label { Text = "Uye:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            cmbMembers = new ComboBox { Location = new Point(95, y), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleComboBox(cmbMembers);
            formPanel.Controls.Add(cmbMembers);

            y += 35;
            formPanel.Controls.Add(new Label { Text = "Program:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            cmbPrograms = new ComboBox { Location = new Point(95, y), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleComboBox(cmbPrograms);
            formPanel.Controls.Add(cmbPrograms);

            formPanel.Controls.Add(new Label { Text = "Egzersiz:", Location = new Point(285, y + 3), Width = 65, Font = new Font("Segoe UI", 10) });
            cmbExercises = new ComboBox { Location = new Point(355, y), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleComboBox(cmbExercises);
            formPanel.Controls.Add(cmbExercises);

            y += 35;
            formPanel.Controls.Add(new Label { Text = "Başlangıç:", Location = new Point(10, y + 3), Width = 80, Font = new Font("Segoe UI", 10) });
            dtpStartDate = new DateTimePicker { Location = new Point(95, y), Width = 150, Font = new Font("Segoe UI", 10) };
            UIHelper.StyleDateTimePicker(dtpStartDate);
            formPanel.Controls.Add(dtpStartDate);

            formPanel.Controls.Add(new Label { Text = "Bitiş:", Location = new Point(260, y + 3), Width = 50, Font = new Font("Segoe UI", 10) });
            dtpEndDate = new DateTimePicker { Location = new Point(315, y), Width = 150, Font = new Font("Segoe UI", 10) };
            dtpEndDate.Value = DateTime.Now.AddDays(30);
            UIHelper.StyleDateTimePicker(dtpEndDate);
            formPanel.Controls.Add(dtpEndDate);

            // Butonlar - DAHA GENIS ARALIKLI
            int btnX = 550;
            int btnY = 35;
            
            // İlk satır: Ata, Güncelle, Sil
            btnAdd = new Button { Text = "Ata", Location = new Point(btnX, btnY), Size = new Size(100, 38) };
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
            dgvMemberTrainings = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, EnableHeadersVisualStyles = false, Font = new Font("Segoe UI", 9) };
            dgvMemberTrainings.ColumnHeadersDefaultCellStyle.BackColor = HeaderColor;
            dgvMemberTrainings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMemberTrainings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvMemberTrainings.ColumnHeadersHeight = 35;
            dgvMemberTrainings.DefaultCellStyle.SelectionBackColor = SecondaryColor;
            dgvMemberTrainings.DefaultCellStyle.ForeColor = Color.Black;
            dgvMemberTrainings.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgvMemberTrainings.CellClick += DgvMemberTrainings_CellClick;
            UIHelper.StyleDataGridView(dgvMemberTrainings);
            gridPanel.Controls.Add(dgvMemberTrainings);
            mainLayout.Controls.Add(gridPanel, 0, 1);
            this.Controls.Add(mainLayout);
        }

        private void LoadComboBoxes()
        {
            var members = _memberService.TGetAll();
            cmbMembers.DataSource = members.Select(m => new ComboBoxItemViewModel { Id = m.Id, Display = m.MemberCode + " - " + m.FirstName + " " + m.LastName }).ToList();
            cmbMembers.DisplayMember = "Display"; cmbMembers.ValueMember = "Id";
            var programs = _trainingProgramService.TGetAll();
            cmbPrograms.DataSource = programs.Select(p => new ComboBoxItemViewModel { Id = p.Id, Display = p.Name + " (" + p.DurationDays + " gun)" }).ToList();
            cmbPrograms.DisplayMember = "Display"; cmbPrograms.ValueMember = "Id";
            
            var exercises = _exerciseService.TGetAll();
            var exerciseList = new List<ComboBoxItemViewModel> { new ComboBoxItemViewModel { Id = null, Display = "(Egzersiz Seçilmedi)" } };
            exerciseList.AddRange(exercises.Select(e => new ComboBoxItemViewModel { Id = e.Id, Display = e.Name + " (" + e.MuscleGroup + ")" }));
            cmbExercises.DataSource = exerciseList;
            cmbExercises.DisplayMember = "Display"; cmbExercises.ValueMember = "Id";
        }

        private void LoadData()
        {
            var data = _memberTrainingService.TGetAll();
            var members = _memberService.TGetAll().ToDictionary(m => m.Id);
            var programs = _trainingProgramService.TGetAll().ToDictionary(p => p.Id);
            var exercises = _exerciseService.TGetAll().ToDictionary(e => e.Id);
            dgvMemberTrainings.DataSource = data.Select(mt => new MemberTrainingViewModel { Id = mt.Id, Uye = members.ContainsKey(mt.MemberId) ? members[mt.MemberId].MemberCode + " - " + members[mt.MemberId].FullName : "?", Program = programs.ContainsKey(mt.TrainingProgramId) ? programs[mt.TrainingProgramId].Name : "?", Egzersiz = mt.ExerciseId.HasValue && exercises.ContainsKey(mt.ExerciseId.Value) ? exercises[mt.ExerciseId.Value].Name : "-", Baslangic = mt.StartDate.ToShortDateString(), Bitis = mt.EndDate?.ToShortDateString() ?? "-" }).ToList();
        }

        private void ClearFields()
        {
            _selectedId = null;
            if (cmbMembers.Items.Count > 0) cmbMembers.SelectedIndex = 0;
            if (cmbPrograms.Items.Count > 0) cmbPrograms.SelectedIndex = 0;
            if (cmbExercises.Items.Count > 0) cmbExercises.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now.AddDays(30);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbMembers.SelectedValue == null || cmbPrograms.SelectedValue == null)
            {
                MessageBox.Show("Lutfen uye ve program secin!", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            try
            {
                _memberTrainingService.TAdd(new MemberTraining
                {
                    MemberId = (int)cmbMembers.SelectedValue,
                    TrainingProgramId = (int)cmbPrograms.SelectedValue,
                    ExerciseId = cmbExercises.SelectedValue as int?,
                    StartDate = dtpStartDate.Value,
                    EndDate = dtpEndDate.Value
                });
                MessageBox.Show("Program atamasi basarili!", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            if (cmbMembers.SelectedValue == null || cmbPrograms.SelectedValue == null)
            {
                MessageBox.Show("Lutfen uye ve program secin!", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var item = _memberTrainingService.TGetById(_selectedId.Value);
                item.MemberId = (int)cmbMembers.SelectedValue;
                item.TrainingProgramId = (int)cmbPrograms.SelectedValue;
                item.ExerciseId = cmbExercises.SelectedValue as int?;
                item.StartDate = dtpStartDate.Value;
                item.EndDate = dtpEndDate.Value;
                _memberTrainingService.TUpdate(item);
                MessageBox.Show("Program atamasi guncellendi!", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (dgvMemberTrainings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen silinecek kaydi secin!", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Silmek istediginizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var id = (int)dgvMemberTrainings.SelectedRows[0].Cells["Id"].Value;
                    var item = _memberTrainingService.TGetById(id);
                    _memberTrainingService.TDelete(item);
                    MessageBox.Show("Kayit silindi!", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            var data = _memberTrainingService.TGetAll();
            var members = _memberService.TGetAll().ToDictionary(m => m.Id);
            var programs = _trainingProgramService.TGetAll().ToDictionary(p => p.Id);
            var exercises = _exerciseService.TGetAll().ToDictionary(e => e.Id);
            
            var filtered = data.Where(mt => 
                (members.ContainsKey(mt.MemberId) && (members[mt.MemberId].MemberCode.ToLower().Contains(search) || members[mt.MemberId].FullName.ToLower().Contains(search))) ||
                (programs.ContainsKey(mt.TrainingProgramId) && programs[mt.TrainingProgramId].Name.ToLower().Contains(search)) ||
                (mt.ExerciseId.HasValue && exercises.ContainsKey(mt.ExerciseId.Value) && exercises[mt.ExerciseId.Value].Name.ToLower().Contains(search))
            );
            
            dgvMemberTrainings.DataSource = filtered.Select(mt => new MemberTrainingViewModel { Id = mt.Id, Uye = members.ContainsKey(mt.MemberId) ? members[mt.MemberId].MemberCode + " - " + members[mt.MemberId].FullName : "?", Program = programs.ContainsKey(mt.TrainingProgramId) ? programs[mt.TrainingProgramId].Name : "?", Egzersiz = mt.ExerciseId.HasValue && exercises.ContainsKey(mt.ExerciseId.Value) ? exercises[mt.ExerciseId.Value].Name : "-", Baslangic = mt.StartDate.ToShortDateString(), Bitis = mt.EndDate?.ToShortDateString() ?? "-" }).ToList();
        }

        private void BtnList_Click(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadData();
            ClearFields();
            txtSearch.Clear();
        }

        private void DgvMemberTrainings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                var id = (int)dgvMemberTrainings.Rows[e.RowIndex].Cells["Id"].Value;
                _selectedId = id;
                var item = _memberTrainingService.TGetById(id);

                cmbMembers.SelectedValue = item.MemberId;
                cmbPrograms.SelectedValue = item.TrainingProgramId;
                if (item.ExerciseId.HasValue)
                    cmbExercises.SelectedValue = item.ExerciseId;
                else
                    cmbExercises.SelectedIndex = 0;
                dtpStartDate.Value = item.StartDate;
                dtpEndDate.Value = item.EndDate ?? DateTime.Now.AddDays(30);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayit yuklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
