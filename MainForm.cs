using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        buttonAppointments = new Button();
        buttonMyData = new Button();
        buttonHistory = new Button();
        buttonLogout = new Button();
        labelWelcome = new Label();
        buttonMakeAppointment = new Button();
        SuspendLayout();
        // 
        // buttonAppointments
        // 
        buttonAppointments.BackColor = Color.Transparent;
        buttonAppointments.Cursor = Cursors.No;
        buttonAppointments.FlatAppearance.BorderSize = 0;
        buttonAppointments.FlatStyle = FlatStyle.Flat;
        buttonAppointments.ForeColor = Color.Transparent;
        buttonAppointments.Image = (Image)resources.GetObject("buttonAppointments.Image");
        buttonAppointments.Location = new Point(300, 19);
        buttonAppointments.MaximumSize = new Size(40, 40);
        buttonAppointments.MinimumSize = new Size(40, 40);
        buttonAppointments.Name = "buttonAppointments";
        buttonAppointments.RightToLeft = RightToLeft.No;
        buttonAppointments.Size = new Size(40, 40);
        buttonAppointments.TabIndex = 1;
        buttonAppointments.UseVisualStyleBackColor = false;
        buttonAppointments.Click += buttonAppointments_Click;
        // 
        // buttonMyData
        // 
        buttonMyData.BackColor = Color.DarkSlateBlue;
        buttonMyData.ForeColor = Color.White;
        buttonMyData.Location = new Point(81, 93);
        buttonMyData.Name = "buttonMyData";
        buttonMyData.Size = new Size(200, 53);
        buttonMyData.TabIndex = 2;
        buttonMyData.Text = "Мои данные";
        buttonMyData.UseVisualStyleBackColor = false;
        buttonMyData.Click += buttonMyData_Click;
        // 
        // buttonHistory
        // 
        buttonHistory.BackColor = Color.DarkSlateBlue;
        buttonHistory.ForeColor = Color.White;
        buttonHistory.Location = new Point(81, 182);
        buttonHistory.Name = "buttonHistory";
        buttonHistory.Size = new Size(200, 56);
        buttonHistory.TabIndex = 3;
        buttonHistory.Text = "Моя история";
        buttonHistory.UseVisualStyleBackColor = false;
        buttonHistory.Click += buttonHistory_Click;
        // 
        // buttonLogout
        // 
        buttonLogout.BackColor = Color.Transparent;
        buttonLogout.FlatAppearance.BorderSize = 0;
        buttonLogout.FlatStyle = FlatStyle.Flat;
        buttonLogout.ForeColor = Color.White;
        buttonLogout.Image = (Image)resources.GetObject("buttonLogout.Image");
        buttonLogout.Location = new Point(12, 9);
        buttonLogout.Name = "buttonLogout";
        buttonLogout.Size = new Size(50, 50);
        buttonLogout.TabIndex = 5;
        buttonLogout.TextAlign = ContentAlignment.BottomCenter;
        buttonLogout.UseVisualStyleBackColor = false;
        buttonLogout.Click += buttonLogout_Click;
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.AliceBlue;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Location = new Point(81, 9);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(200, 50);
        labelWelcome.TabIndex = 0;
        labelWelcome.Text = "Добро пожаловать, Пациент!";
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // buttonMakeAppointment
        // 
        buttonMakeAppointment.BackColor = Color.DarkSlateBlue;
        buttonMakeAppointment.ForeColor = Color.White;
        buttonMakeAppointment.Location = new Point(81, 276);
        buttonMakeAppointment.Name = "buttonMakeAppointment";
        buttonMakeAppointment.Size = new Size(200, 56);
        buttonMakeAppointment.TabIndex = 4;
        buttonMakeAppointment.Text = "Запись на услугу";
        buttonMakeAppointment.UseVisualStyleBackColor = false;
        buttonMakeAppointment.Click += buttonMakeAppointment_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.LightBlue;
        ClientSize = new Size(352, 403);
        Controls.Add(buttonLogout);
        Controls.Add(buttonMakeAppointment);
        Controls.Add(buttonHistory);
        Controls.Add(buttonMyData);
        Controls.Add(buttonAppointments);
        Controls.Add(labelWelcome);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Главная страница";
        Load += MainForm_Load;
        ResumeLayout(false);
    }

    private void buttonAppointments_Click(object sender, EventArgs e)
    {
        new AppointmentsForm().Show();
        this.Hide();
    }

    private void buttonMyData_Click(object sender, EventArgs e)
    {
        new MyDataForm().Show();
        this.Hide();
    }

    private void buttonHistory_Click(object sender, EventArgs e)
    {
        new HistoryForm().Show();
        this.Hide();
    }

    private void buttonMakeAppointment_Click(object sender, EventArgs e)
    {
        new MakeAppointmentForm().Show();
        this.Hide();
    }

    private void buttonLogout_Click(object sender, EventArgs e)
    {
        new LoginForm().Show();
        this.Hide();
    }

    private Button buttonAppointments;
    private Button buttonMyData;
    private Button buttonHistory;
    private Button buttonLogout;
    private Label labelWelcome;
    private Button buttonMakeAppointment;
    private Panel logoPanel;
    private PictureBox pictureBoxLogo;
    private Panel notificationsPanel;
    private PictureBox pictureBoxNotifications;

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
}