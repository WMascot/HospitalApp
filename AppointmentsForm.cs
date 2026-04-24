using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp;

public partial class AppointmentsForm : Form
{
    public AppointmentsForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AppointmentsForm));
        listBoxAppointments = new ListBox();
        buttonBack = new Button();
        listBox1 = new ListBox();
        listBox2 = new ListBox();
        buttonLogout = new Button();
        labelWelcome = new Label();
        SuspendLayout();
        // 
        // listBoxAppointments
        // 
        listBoxAppointments.BackColor = Color.Azure;
        listBoxAppointments.FormattingEnabled = true;
        listBoxAppointments.ItemHeight = 15;
        listBoxAppointments.Items.AddRange(new object[] { "05.05.2026, 10:00 - Приём терапевта", "10.05.2026, 15:30 - УЗИ органов брюшной полости" });
        listBoxAppointments.Location = new Point(18, 97);
        listBoxAppointments.MaximumSize = new Size(64, 184);
        listBoxAppointments.MinimumSize = new Size(64, 184);
        listBoxAppointments.Name = "listBoxAppointments";
        listBoxAppointments.Size = new Size(64, 184);
        listBoxAppointments.TabIndex = 1;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = Color.DarkSlateBlue;
        buttonBack.ForeColor = Color.White;
        buttonBack.Location = new Point(82, 324);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new Size(200, 40);
        buttonBack.TabIndex = 2;
        buttonBack.Text = "Назад";
        buttonBack.UseVisualStyleBackColor = false;
        buttonBack.Click += buttonBack_Click;
        // 
        // listBox1
        // 
        listBox1.BackColor = Color.Azure;
        listBox1.FormattingEnabled = true;
        listBox1.ItemHeight = 15;
        listBox1.Items.AddRange(new object[] { "05.05.2026, 10:00 - Приём терапевта", "10.05.2026, 15:30 - УЗИ органов брюшной полости" });
        listBox1.Location = new Point(88, 97);
        listBox1.MaximumSize = new Size(117, 184);
        listBox1.MinimumSize = new Size(117, 184);
        listBox1.Name = "listBox1";
        listBox1.Size = new Size(117, 184);
        listBox1.TabIndex = 3;
        // 
        // listBox2
        // 
        listBox2.BackColor = Color.Azure;
        listBox2.FormattingEnabled = true;
        listBox2.ItemHeight = 15;
        listBox2.Items.AddRange(new object[] { "05.05.2026, 10:00 - Приём терапевта", "10.05.2026, 15:30 - УЗИ органов брюшной полости" });
        listBox2.Location = new Point(209, 97);
        listBox2.MinimumSize = new Size(77, 184);
        listBox2.Name = "listBox2";
        listBox2.Size = new Size(131, 184);
        listBox2.TabIndex = 4;
        // 
        // buttonLogout
        // 
        buttonLogout.BackColor = Color.Transparent;
        buttonLogout.FlatAppearance.BorderSize = 0;
        buttonLogout.FlatStyle = FlatStyle.Flat;
        buttonLogout.ForeColor = Color.White;
        buttonLogout.Image = (Image)resources.GetObject("buttonLogout.Image");
        buttonLogout.Location = new Point(8, 2);
        buttonLogout.Name = "buttonLogout";
        buttonLogout.Size = new Size(50, 50);
        buttonLogout.TabIndex = 6;
        buttonLogout.TextAlign = ContentAlignment.BottomCenter;
        buttonLogout.UseVisualStyleBackColor = false;
        buttonLogout.Click += buttonLogout_Click;
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.AliceBlue;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Location = new Point(64, 17);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(250, 35);
        labelWelcome.TabIndex = 7;
        labelWelcome.Text = "Предстоящие записи:";
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // AppointmentsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.LightBlue;
        ClientSize = new Size(352, 403);
        Controls.Add(labelWelcome);
        Controls.Add(buttonLogout);
        Controls.Add(listBox2);
        Controls.Add(listBox1);
        Controls.Add(buttonBack);
        Controls.Add(listBoxAppointments);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "AppointmentsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Предстоящие записи";
        ResumeLayout(false);
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        new MainForm().Show();
        this.Hide();
    }

    private ListBox listBoxAppointments;
    private Button buttonBack;
    private ListBox listBox1;
    private ListBox listBox2;
    private Label labelWelcome;
    private Button buttonLogout;

    private void label1_Click(object sender, EventArgs e)
    {

    }

    private void buttonLogout_Click(object sender, EventArgs e)
    {

    }
}