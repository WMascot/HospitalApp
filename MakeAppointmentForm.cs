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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MakeAppointmentForm));
        label1 = new Label();
        comboBoxService = new ComboBox();
        label2 = new Label();
        dateTimePicker = new DateTimePicker();
        label3 = new Label();
        comboBoxTime = new ComboBox();
        buttonConfirm = new Button();
        buttonBack = new Button();
        labelWelcome = new Label();
        buttonLogout = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(74, 97);
        label1.Name = "label1";
        label1.Size = new Size(47, 15);
        label1.TabIndex = 0;
        label1.Text = "Услуга:";
        // 
        // comboBoxService
        // 
        comboBoxService.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxService.FormattingEnabled = true;
        comboBoxService.Items.AddRange(new object[] { "Приём терапевта", "УЗИ", "Анализы", "Кардиолог", "Невролог" });
        comboBoxService.Location = new Point(74, 117);
        comboBoxService.Name = "comboBoxService";
        comboBoxService.Size = new Size(200, 23);
        comboBoxService.TabIndex = 1;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(74, 141);
        label2.Name = "label2";
        label2.Size = new Size(35, 15);
        label2.TabIndex = 2;
        label2.Text = "Дата:";
        // 
        // dateTimePicker
        // 
        dateTimePicker.Location = new Point(74, 161);
        dateTimePicker.MinDate = new DateTime(2026, 4, 24, 0, 0, 0, 0);
        dateTimePicker.Name = "dateTimePicker";
        dateTimePicker.Size = new Size(200, 23);
        dateTimePicker.TabIndex = 3;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(74, 201);
        label3.Name = "label3";
        label3.Size = new Size(45, 15);
        label3.TabIndex = 4;
        label3.Text = "Время:";
        // 
        // comboBoxTime
        // 
        comboBoxTime.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxTime.FormattingEnabled = true;
        comboBoxTime.Items.AddRange(new object[] { "09:00", "10:00", "11:00", "14:00", "15:00", "16:00" });
        comboBoxTime.Location = new Point(74, 221);
        comboBoxTime.Name = "comboBoxTime";
        comboBoxTime.Size = new Size(200, 23);
        comboBoxTime.TabIndex = 5;
        // 
        // buttonConfirm
        // 
        buttonConfirm.BackColor = Color.DarkSlateBlue;
        buttonConfirm.ForeColor = Color.White;
        buttonConfirm.Location = new Point(74, 271);
        buttonConfirm.Name = "buttonConfirm";
        buttonConfirm.Size = new Size(200, 45);
        buttonConfirm.TabIndex = 6;
        buttonConfirm.Text = "Подтвердить запись";
        buttonConfirm.UseVisualStyleBackColor = false;
        buttonConfirm.Click += buttonConfirm_Click;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = Color.DarkSlateBlue;
        buttonBack.ForeColor = Color.White;
        buttonBack.Location = new Point(74, 333);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new Size(200, 45);
        buttonBack.TabIndex = 7;
        buttonBack.Text = "Назад";
        buttonBack.UseVisualStyleBackColor = false;
        buttonBack.Click += buttonBack_Click;
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.AliceBlue;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Location = new Point(50, 17);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(250, 35);
        labelWelcome.TabIndex = 8;
        labelWelcome.Text = "Запись на услугу:";
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // buttonLogout
        // 
        buttonLogout.BackColor = Color.Transparent;
        buttonLogout.FlatAppearance.BorderSize = 0;
        buttonLogout.FlatStyle = FlatStyle.Flat;
        buttonLogout.ForeColor = Color.White;
        Image logImage = (Image)resources.GetObject("buttonLogout.Image");
        Image rlogImage = new Bitmap(logImage, new Size(40, 40));
        buttonLogout.Image = rlogImage;

        buttonLogout.Location = new Point(4, 12);
        buttonLogout.Name = "buttonLogout";
        buttonLogout.Size = new Size(40, 40);
        buttonLogout.TabIndex = 9;
        buttonLogout.TextAlign = ContentAlignment.BottomCenter;
        buttonLogout.UseVisualStyleBackColor = false;
        buttonLogout.Click += buttonLogout_Click;
        // 
        // MakeAppointmentForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.LightBlue;
        ClientSize = new Size(352, 403);
        Controls.Add(buttonLogout);
        Controls.Add(labelWelcome);
        Controls.Add(buttonBack);
        Controls.Add(buttonConfirm);
        Controls.Add(comboBoxTime);
        Controls.Add(label3);
        Controls.Add(dateTimePicker);
        Controls.Add(label2);
        Controls.Add(comboBoxService);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "MakeAppointmentForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Запись на услугу";
        ResumeLayout(false);
        PerformLayout();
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
    private Label labelWelcome;
    private Button buttonLogout;
    private Button buttonBack;

    private void buttonLogout_Click(object sender, EventArgs e)
    {

    }
}