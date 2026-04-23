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
        buttonAppointments = new RoundedButton();
        buttonMyData = new RoundedButton();
        buttonHistory = new RoundedButton();
        buttonLogout = new RoundedButton();
        labelWelcome = new Label();
        buttonMakeAppointment = new RoundedButton();
        SuspendLayout();
        // --- Логотип (слева сверху) ---
        logoPanel = new Panel();
        logoPanel.Size = new Size(100, 60);
        logoPanel.Location = new Point(10, 10);
        logoPanel.BackColor = Color.Transparent;
        logoPanel.Padding = new Padding(5);

        pictureBoxLogo = new PictureBox();
        pictureBoxLogo.Dock = DockStyle.Fill;
        pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom; // Или StretchImage
        pictureBoxLogo.Image = Properties.Resources.logoImg; // Загрузите изображение: Properties.Resources.logo
        pictureBoxLogo.BorderStyle = BorderStyle.None;
        pictureBoxLogo.BackColor = Color.Transparent;
        logoPanel.Controls.Add(pictureBoxLogo);

        // --- Иконка уведомлений (справа сверху) ---
        notificationsPanel = new Panel();
        notificationsPanel.Size = new Size(50, 50);
        notificationsPanel.Location = new Point(this.ClientSize.Width - notificationsPanel.Width - 10, 10);
        notificationsPanel.BackColor = Color.Transparent;
        notificationsPanel.Padding = new Padding(5);

        pictureBoxNotifications = new PictureBox();
        pictureBoxNotifications.Dock = DockStyle.Fill;
        pictureBoxNotifications.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxNotifications.Image = null; // Загрузите: Properties.Resources.notifications_icon
        pictureBoxNotifications.BorderStyle = BorderStyle.None;
        pictureBoxNotifications.BackColor = Color.Transparent;
        notificationsPanel.Controls.Add(pictureBoxNotifications);
        // 
        // buttonAppointments
        // 
        buttonAppointments.BackColor = Color.DarkSlateBlue;
        buttonAppointments.ForeColor = Color.White;
        buttonAppointments.Location = new Point(81, 129);
        buttonAppointments.Name = "buttonAppointments";
        buttonAppointments.Size = new Size(200, 40);
        buttonAppointments.TabIndex = 1;
        buttonAppointments.Text = "Предстоящие записи";
        buttonAppointments.UseVisualStyleBackColor = false;
        buttonAppointments.Click += buttonAppointments_Click;
        // 
        // buttonMyData
        // 
        buttonMyData.BackColor = Color.DarkSlateBlue;
        buttonMyData.ForeColor = Color.White;
        buttonMyData.Location = new Point(81, 66);
        buttonMyData.Name = "buttonMyData";
        buttonMyData.Size = new Size(200, 40);
        buttonMyData.TabIndex = 2;
        buttonMyData.Text = "Мои данные";
        buttonMyData.UseVisualStyleBackColor = false;
        buttonMyData.Click += buttonMyData_Click;
        // 
        // buttonHistory
        // 
        buttonHistory.BackColor = Color.DarkSlateBlue;
        buttonHistory.ForeColor = Color.White;
        buttonHistory.Location = new Point(81, 257);
        buttonHistory.Name = "buttonHistory";
        buttonHistory.Size = new Size(200, 40);
        buttonHistory.TabIndex = 3;
        buttonHistory.Text = "Моя история";
        buttonHistory.UseVisualStyleBackColor = false;
        buttonHistory.Click += buttonHistory_Click;
        // 
        // buttonLogout
        // 
        buttonLogout.BackColor = Color.DarkSlateBlue;
        buttonLogout.ForeColor = Color.White;
        buttonLogout.Location = new Point(81, 320);
        buttonLogout.Name = "buttonLogout";
        buttonLogout.Size = new Size(200, 40);
        buttonLogout.TabIndex = 5;
        buttonLogout.Text = "Выйти";
        buttonLogout.UseVisualStyleBackColor = false;
        buttonLogout.Click += buttonLogout_Click;
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.White;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Location = new Point(54, 9);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(250, 35);
        labelWelcome.TabIndex = 0;
        labelWelcome.Text = "Добро пожаловать, Пациент!";
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // buttonMakeAppointment
        // 
        buttonMakeAppointment.BackColor = Color.DarkSlateBlue;
        buttonMakeAppointment.ForeColor = Color.White;
        buttonMakeAppointment.Location = new Point(81, 193);
        buttonMakeAppointment.Name = "buttonMakeAppointment";
        buttonMakeAppointment.Size = new Size(200, 40);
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
        Cursor = Cursors.Default;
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