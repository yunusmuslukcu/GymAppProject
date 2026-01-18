using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GymAppBusiness.Abstract;
using GymAppEntities;
using GymAppPresentation.ViewModels;

namespace GymAppPresentation
{
    public partial class UCMember : UserControl
    {
        private readonly IMemberService _memberService;
        private DataGridView dgvMembers;
        private Label lblMemberCode;
        private TextBox txtFirstName, txtLastName, txtEmail, txtPhone, txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnList, btnSearch;
        private int _selectedMemberId = 0;

        private readonly Color PrimaryColor = Color.FromArgb(0, 122, 204);
        private readonly Color HeaderColor = Color.FromArgb(0, 102, 178);
        private readonly Color SecondaryColor = Color.FromArgb(0, 151, 230);

        public UCMember(IMemberService memberService)
        {
            _memberService = memberService;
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
                Text = "Uye Bilgileri",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = PrimaryColor,
                Location = new Point(10, 5),
                AutoSize = true
            };
            formPanel.Controls.Add(lblTitle);

            // Form alanları
            int y = 35;
            formPanel.Controls.Add(new Label { Text = "Uye", Location = new Point(10, y + 3), Width = 50, Font = new Font("Segoe UI", 10) });
            lblMemberCode = new Label { Text = "(Otomatik)", Location = new Point(70, y + 3), Width = 150, Font = new Font("Segoe UI", 10), ForeColor = Color.Gray };
            formPanel.Controls.Add(lblMemberCode);

            y += 25;
            AddFormField(formPanel, "Ad:", ref y, out Label _, out TextBox txt1);
            txtFirstName = txt1;
            UIHelper.StyleTextBox(txtFirstName);

            AddFormField(formPanel, "Soyad:", ref y, out Label _, out TextBox txt2);
            txtLastName = txt2;
            UIHelper.StyleTextBox(txtLastName);

            AddFormField(formPanel, "Email:", ref y, out Label _, out TextBox txt3);
            txtEmail = txt3;
            UIHelper.StyleTextBox(txtEmail);

            AddFormField(formPanel, "Telefon:", ref y, out Label _, out TextBox txt4);
            txtPhone = txt4;
            UIHelper.StyleTextBox(txtPhone);

            // Butonlar - sag tarafta - DAHA GENIS ARALIKLI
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

            dgvMembers = new DataGridView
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
            dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = HeaderColor;
            dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMembers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvMembers.ColumnHeadersHeight = 35;
            dgvMembers.DefaultCellStyle.SelectionBackColor = SecondaryColor;
            dgvMembers.DefaultCellStyle.ForeColor = Color.Black;
            dgvMembers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgvMembers.CellClick += DgvMembers_CellClick;
            UIHelper.StyleDataGridView(dgvMembers);

            gridPanel.Controls.Add(dgvMembers);
            mainLayout.Controls.Add(gridPanel, 0, 1);

            this.Controls.Add(mainLayout);
        }

        private void AddFormField(Panel panel, string labelText, ref int y, out Label label, out TextBox textBox)
        {
            label = new Label { Text = labelText, Location = new Point(10, y + 3), Width = 60, Font = new Font("Segoe UI", 10) };
            textBox = new TextBox { Location = new Point(80, y), Width = 200, Font = new Font("Segoe UI", 10) };
            panel.Controls.Add(label);
            panel.Controls.Add(textBox);
            y += 28;
        }

        private void LoadData()
        {
            var members = _memberService.TGetAll();
            dgvMembers.DataSource = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                UyeKodu = m.MemberCode,
                Ad = m.FirstName,
                Soyad = m.LastName,
                Email = m.Email,
                Telefon = m.Phone,
                KayitTarihi = m.RegistrationDate.ToShortDateString()
            }).ToList();
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            lblMemberCode.Text = "(Otomatik)";
            _selectedMemberId = 0;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Ad ve Soyad alanlari zorunludur.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var memberCode = "BiruniGYM-" + new Random().Next(1000, 9999).ToString("D4");
                _memberService.TAdd(new Member
                {
                    MemberCode = memberCode,
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    RegistrationDate = DateTime.Now
                });
                LoadData();
                ClearFields();
                MessageBox.Show("Uye basariyla eklendi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedMemberId == 0)
            {
                MessageBox.Show("Lutfen guncellenecek uyeyi secin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var member = _memberService.TGetById(_selectedMemberId);
                member.FirstName = txtFirstName.Text;
                member.LastName = txtLastName.Text;
                member.Email = txtEmail.Text;
                member.Phone = txtPhone.Text;
                _memberService.TUpdate(member);
                LoadData();
                MessageBox.Show("Uye basariyla guncellendi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen silinecek uyeyi secin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Uyeyi silmek istediginizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var id = (int)dgvMembers.SelectedRows[0].Cells["Id"].Value;
                    var member = _memberService.TGetById(id);
                    _memberService.TDelete(member);
                    LoadData();
                    ClearFields();
                    MessageBox.Show("Uye basariyla silindi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var search = txtSearch.Text.ToLower();
            var members = _memberService.TGetByFilter(m =>
                m.FirstName.ToLower().Contains(search) ||
                m.LastName.ToLower().Contains(search) ||
                m.MemberCode.ToLower().Contains(search));

            dgvMembers.DataSource = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                UyeKodu = m.MemberCode,
                Ad = m.FirstName,
                Soyad = m.LastName,
                Email = m.Email,
                Telefon = m.Phone,
                KayitTarihi = m.RegistrationDate.ToShortDateString()
            }).ToList();
        }

        private void BtnList_Click(object sender, EventArgs e)
        {
            LoadData();
            txtSearch.Clear();
        }

        private void DgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvMembers.Rows[e.RowIndex];
            _selectedMemberId = (int)row.Cells["Id"].Value;
            lblMemberCode.Text = row.Cells["UyeKodu"].Value?.ToString();
            txtFirstName.Text = row.Cells["Ad"].Value?.ToString();
            txtLastName.Text = row.Cells["Soyad"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtPhone.Text = row.Cells["Telefon"].Value?.ToString();
        }

        private void UCMember_Load(object sender, EventArgs e)
        {

        }
    }
}
