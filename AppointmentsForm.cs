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
        this.listBoxAppointments = new ListBox();
        this.buttonBack = new Button();
        this.label1 = new Label();
        this.SuspendLayout();
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.label1.Location = new Point(50, 20);
        this.label1.Name = "label1";
        this.label1.Size = new Size(150, 19);
        this.label1.TabIndex = 0;
        this.label1.Text = "Предстоящие записи:";
        // 
        // listBoxAppointments
        // 
        this.listBoxAppointments.FormattingEnabled = true;
        this.listBoxAppointments.ItemHeight = 15;
        this.listBoxAppointments.Location = new Point(50, 50);
        this.listBoxAppointments.Name = "listBoxAppointments";
        this.listBoxAppointments.Size = new Size(200, 184);
        this.listBoxAppointments.TabIndex = 1;
        // Пример данных
        this.listBoxAppointments.Items.Add("05.05.2026, 10:00 - Приём терапевта");
        this.listBoxAppointments.Items.Add("10.05.2026, 15:30 - УЗИ органов брюшной полости");
        // 
        // buttonBack
        // 
        this.buttonBack.Location = new Point(50, 250);
        this.buttonBack.Name = "buttonBack";
        this.buttonBack.Size = new Size(200, 40);
        this.buttonBack.TabIndex = 2;
        this.buttonBack.Text = "Назад";
        this.buttonBack.UseVisualStyleBackColor = true;
        this.buttonBack.Click += new EventHandler(this.buttonBack_Click);
        // 
        // AppointmentsForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(300, 320);
        this.Controls.Add(this.buttonBack);
        this.Controls.Add(this.listBoxAppointments);
        this.Controls.Add(this.label1);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "AppointmentsForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Предстоящие записи";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        new MainForm().Show();
        this.Hide();
    }

    private ListBox listBoxAppointments;
    private Button buttonBack;
    private Label label1;
}