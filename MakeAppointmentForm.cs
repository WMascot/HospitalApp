using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp;

public partial class MakeAppointmentForm : Form
{
    public MakeAppointmentForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.label1 = new Label();
        this.comboBoxService = new ComboBox();
        this.label2 = new Label();
        this.dateTimePicker = new DateTimePicker();
        this.label3 = new Label();
        this.comboBoxTime = new ComboBox();
        this.buttonConfirm = new Button();
        this.buttonBack = new Button();
        this.SuspendLayout();
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new Point(50, 20);
        this.label1.Name = "label1";
        this.label1.Size = new Size(52, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "Услуга:";
        // 
        // comboBoxService
        // 
        this.comboBoxService.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboBoxService.FormattingEnabled = true;
        this.comboBoxService.Items.AddRange(new object[] { "Приём терапевта", "УЗИ", "Анализы", "Кардиолог", "Невролог" });
        this.comboBoxService.Location = new Point(50, 40);
        this.comboBoxService.Name = "comboBoxService";
        this.comboBoxService.Size = new Size(200, 23);
        this.comboBoxService.TabIndex = 1;
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Location = new Point(50, 80);
        this.label2.Name = "label2";
        this.label2.Size = new Size(40, 15);
        this.label2.TabIndex = 2;
        this.label2.Text = "Дата:";
        // 
        // dateTimePicker
        // 
        this.dateTimePicker.Location = new Point(50, 100);
        this.dateTimePicker.Name = "dateTimePicker";
        this.dateTimePicker.Size = new Size(200, 23);
        this.dateTimePicker.TabIndex = 3;
        this.dateTimePicker.MinDate = DateTime.Today;
        // 
        // label3
        // 
        this.label3.AutoSize = true;
        this.label3.Location = new Point(50, 140);
        this.label3.Name = "label3";
        this.label3.Size = new Size(44, 15);
        this.label3.TabIndex = 4;
        this.label3.Text = "Время:";
        // 
        // comboBoxTime
        // 
        this.comboBoxTime.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboBoxTime.FormattingEnabled = true;
        this.comboBoxTime.Items.AddRange(new object[] { "09:00", "10:00", "11:00", "14:00", "15:00", "16:00" });
        this.comboBoxTime.Location = new Point(50, 160);
        this.comboBoxTime.Name = "comboBoxTime";
        this.comboBoxTime.Size = new Size(200, 23);
        this.comboBoxTime.TabIndex = 5;
        // 
        // buttonConfirm
        // 
        this.buttonConfirm.Location = new Point(50, 200);
        this.buttonConfirm.Name = "buttonConfirm";
        this.buttonConfirm.Size = new Size(200, 30);
        this.buttonConfirm.TabIndex = 6;
        this.buttonConfirm.Text = "Подтвердить запись";
        this.buttonConfirm.UseVisualStyleBackColor = true;
        this.buttonConfirm.Click += new EventHandler(this.buttonConfirm_Click);
        // 
        // buttonBack
        // 
        this.buttonBack.Location = new Point(50, 240);
        this.buttonBack.Name = "buttonBack";
        this.buttonBack.Size = new Size(200, 30);
        this.buttonBack.TabIndex = 7;
        this.buttonBack.Text = "Назад";
        this.buttonBack.UseVisualStyleBackColor = true;
        this.buttonBack.Click += new EventHandler(this.buttonBack_Click);
        // 
        // MakeAppointmentForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(300, 300);
        this.Controls.Add(this.buttonBack);
        this.Controls.Add(this.buttonConfirm);
        this.Controls.Add(this.comboBoxTime);
        this.Controls.Add(this.label3);
        this.Controls.Add(this.dateTimePicker);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.comboBoxService);
        this.Controls.Add(this.label1);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MakeAppointmentForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Запись на услугу";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void buttonConfirm_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Вы успешно записаны на приём!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        new AppointmentsForm().Show();
        this.Hide();
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        new MainForm().Show();
        this.Hide();
    }

    private Label label1;
    private ComboBox comboBoxService;
    private Label label2;
    private DateTimePicker dateTimePicker;
    private Label label3;
    private ComboBox comboBoxTime;
    private Button buttonConfirm;
    private Button buttonBack;
}