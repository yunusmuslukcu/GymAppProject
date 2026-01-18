using System;
using System.Drawing;
using System.Windows.Forms;
using GymAppBusiness.Abstract;
using GymAppBusiness.Security;

namespace GymAppPresentation
{
    public partial class MainForm : Form
    {
        private readonly IMemberService _memberService;
        private readonly IExerciseService _exerciseService;
        private readonly ITrainingProgramService _trainingProgramService;
        private readonly IMemberTrainingService _memberTrainingService;
        private readonly ITrainingProgramExerciseService _trainingProgramExerciseService;
        private readonly CurrentUserSession _session;

        private UCMember ucMember;
        private UCExercise ucExercise;
        private UCTrainingProgram ucTrainingProgram;
        private UCTrainingProgramExercise ucProgramExercise;
        private UCMemberTraining ucMemberTraining;

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Button btnToggle;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblUser;
        
        private bool sidebarExpanded = true;
        private const int SIDEBAR_WIDTH = 180;
        private const int SIDEBAR_COLLAPSED = 45;

        private readonly Color PrimaryColor = Color.FromArgb(0, 122, 204);
        private readonly Color SidebarColor = Color.FromArgb(45, 55, 72);

        public MainForm(
            IMemberService memberService,
            IExerciseService exerciseService,
            ITrainingProgramService trainingProgramService,
            IMemberTrainingService memberTrainingService,
            ITrainingProgramExerciseService trainingProgramExerciseService,
            CurrentUserSession session)
        {
            _memberService = memberService;
            _exerciseService = exerciseService;
            _trainingProgramService = trainingProgramService;
            _memberTrainingService = memberTrainingService;
            _trainingProgramExerciseService = trainingProgramExerciseService;
            _session = session;

            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "GymApp Pro - Yonetim Paneli v1.0";
            this.Size = new Size(1200, 700);
            this.MinimumSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // StatusBar - EN ONCE
            statusStrip = new StatusStrip { BackColor = SidebarColor, Dock = DockStyle.Bottom };
            lblStatus = new ToolStripStatusLabel { Text = "Hazir", ForeColor = Color.White, Spring = true };
            lblUser = new ToolStripStatusLabel { Text = _session.Username + " (" + _session.Role + ")", ForeColor = Color.LightGreen };
            statusStrip.Items.Add(lblStatus);
            statusStrip.Items.Add(lblUser);
            this.Controls.Add(statusStrip);

            // Sidebar - Dock KULLANMA, manuel pozisyon
            pnlSidebar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(SIDEBAR_WIDTH, this.ClientSize.Height - statusStrip.Height),
                BackColor = SidebarColor,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };

            // Toggle Button
            btnToggle = new Button
            {
                Text = "<<",
                Size = new Size(40, 30),
                Location = new Point(SIDEBAR_WIDTH - 42, 5),
                FlatStyle = FlatStyle.Flat,
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.Click += BtnToggle_Click;
            pnlSidebar.Controls.Add(btnToggle);

            // Logo
            var lblLogo = new Label
            {
                Text = "GymApp",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 8),
                AutoSize = true
            };
            pnlSidebar.Controls.Add(lblLogo);

            // Menu Buttons
            int y = 50;
            AddMenuButton("Uyeler", "U", y, BtnMembers_Click); y += 40;
            AddMenuButton("Egzersizler", "E", y, BtnExercises_Click); y += 40;
            AddMenuButton("Programlar", "P", y, BtnPrograms_Click); y += 40;
            AddMenuButton("Hareket Ekle", "H", y, BtnProgramAssign_Click); y += 40;
            AddMenuButton("Program Ata", "A", y, BtnMemberAssign_Click);

            this.Controls.Add(pnlSidebar);

            // Content Panel - Sidebar YANINDA
            pnlContent = new Panel
            {
                Location = new Point(SIDEBAR_WIDTH, 0),
                Size = new Size(this.ClientSize.Width - SIDEBAR_WIDTH, this.ClientSize.Height - statusStrip.Height),
                BackColor = Color.FromArgb(250, 252, 255),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(10)
            };
            this.Controls.Add(pnlContent);

            this.Resize += MainForm_Resize;
        }

        private Button[] menuButtons = new Button[5];
        private Label[] menuLabels = new Label[5];
        private int menuIndex = 0;

        private void AddMenuButton(string text, string shortText, int y, EventHandler handler)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                Location = new Point(45, y + 8),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lbl.Click += handler;
            menuLabels[menuIndex] = lbl;
            pnlSidebar.Controls.Add(lbl);

            var btn = new Button
            {
                Text = shortText,
                Size = new Size(35, 35),
                Location = new Point(5, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += handler;
            menuButtons[menuIndex] = btn;
            pnlSidebar.Controls.Add(btn);

            menuIndex++;
        }

        private void BtnToggle_Click(object sender, EventArgs e)
        {
            sidebarExpanded = !sidebarExpanded;
            
            if (sidebarExpanded)
            {
                pnlSidebar.Width = SIDEBAR_WIDTH;
                pnlContent.Location = new Point(SIDEBAR_WIDTH, 0);
                pnlContent.Width = this.ClientSize.Width - SIDEBAR_WIDTH;
                btnToggle.Text = "<<";
                btnToggle.Location = new Point(SIDEBAR_WIDTH - 42, 5);
                foreach (var lbl in menuLabels) if (lbl != null) lbl.Visible = true;
            }
            else
            {
                pnlSidebar.Width = SIDEBAR_COLLAPSED;
                pnlContent.Location = new Point(SIDEBAR_COLLAPSED, 0);
                pnlContent.Width = this.ClientSize.Width - SIDEBAR_COLLAPSED;
                btnToggle.Text = ">>";
                btnToggle.Location = new Point(3, 5);
                foreach (var lbl in menuLabels) if (lbl != null) lbl.Visible = false;
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            int sidebarW = sidebarExpanded ? SIDEBAR_WIDTH : SIDEBAR_COLLAPSED;
            pnlSidebar.Height = this.ClientSize.Height - statusStrip.Height;
            pnlContent.Size = new Size(this.ClientSize.Width - sidebarW, this.ClientSize.Height - statusStrip.Height);
        }

        private void BtnMembers_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            if (ucMember == null) ucMember = new UCMember(_memberService);
            ucMember.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ucMember);
            lblStatus.Text = "Uye yonetimi acildi";
        }

        private void BtnExercises_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            if (ucExercise == null) ucExercise = new UCExercise(_exerciseService);
            ucExercise.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ucExercise);
            lblStatus.Text = "Egzersiz yonetimi acildi";
        }

        private void BtnPrograms_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            if (ucTrainingProgram == null) ucTrainingProgram = new UCTrainingProgram(_trainingProgramService, _exerciseService);
            ucTrainingProgram.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ucTrainingProgram);
            lblStatus.Text = "Program yonetimi acildi";
        }

        private void BtnProgramAssign_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            if (ucProgramExercise == null) ucProgramExercise = new UCTrainingProgramExercise(_trainingProgramExerciseService, _trainingProgramService, _exerciseService);
            ucProgramExercise.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ucProgramExercise);
            lblStatus.Text = "Program-Egzersiz atamasi acildi";
        }

        private void BtnMemberAssign_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            if (ucMemberTraining == null) ucMemberTraining = new UCMemberTraining(_memberTrainingService, _memberService, _trainingProgramService, _exerciseService);
            ucMemberTraining.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ucMemberTraining);
            lblStatus.Text = "Uye-Program atamasi acildi";
        }
    }
}
