using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp;

public partial class EditDataForm : Form
{
    public EditDataForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditDataForm));
        labelName = new Label();
        textBoxName = new TextBox();
        labelPhone = new Label();
        textBoxPhone = new TextBox();
        labelEmail = new Label();
        textBoxEmail = new TextBox();
        buttonSave = new Button();
        buttonCancel = new Button();
        buttonLogout = new Button();
        labelWelcome = new Label();
        textBox1 = new TextBox();
        label1 = new Label();
        textBox2 = new TextBox();
        label2 = new Label();
        textBox3 = new TextBox();
        label3 = new Label();
        SuspendLayout();
        // 
        // labelName
        // 
        labelName.AutoSize = true;
        labelName.BackColor = Color.AliceBlue;
        labelName.Location = new Point(76, 62);
        labelName.Name = "labelName";
        labelName.Size = new Size(37, 15);
        labelName.TabIndex = 0;
        labelName.Text = "ФИО:";
        // 
        // textBoxName
        // 
        textBoxName.Location = new Point(76, 80);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(200, 23);
        textBoxName.TabIndex = 1;
        // 
        // labelPhone
        // 
        labelPhone.AutoSize = true;
        labelPhone.BackColor = Color.AliceBlue;
        labelPhone.Location = new Point(76, 150);
        labelPhone.Name = "labelPhone";
        labelPhone.Size = new Size(59, 15);
        labelPhone.TabIndex = 2;
        labelPhone.Text = "Телефон:";
        // 
        // textBoxPhone
        // 
        textBoxPhone.Location = new Point(76, 168);
        textBoxPhone.Name = "textBoxPhone";
        textBoxPhone.Size = new Size(200, 23);
        textBoxPhone.TabIndex = 3;
        // 
        // labelEmail
        // 
        labelEmail.AutoSize = true;
        labelEmail.BackColor = Color.AliceBlue;
        labelEmail.Location = new Point(76, 282);
        labelEmail.Name = "labelEmail";
        labelEmail.Size = new Size(44, 15);
        labelEmail.TabIndex = 4;
        labelEmail.Text = "Почта:";
        // 
        // textBoxEmail
        // 
        textBoxEmail.Location = new Point(76, 300);
        textBoxEmail.Name = "textBoxEmail";
        textBoxEmail.Size = new Size(200, 23);
        textBoxEmail.TabIndex = 5;
        // 
        // buttonSave
        // 
        buttonSave.BackColor = Color.DarkSlateBlue;
        buttonSave.ForeColor = Color.White;
        buttonSave.Location = new Point(26, 328);
        buttonSave.Name = "buttonSave";
        buttonSave.Size = new Size(124, 43);
        buttonSave.TabIndex = 6;
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = false;
        buttonSave.Click += buttonSave_Click;
        // 
        // buttonCancel
        // 
        buttonCancel.BackColor = Color.DarkSlateBlue;
        buttonCancel.ForeColor = Color.White;
        buttonCancel.Location = new Point(198, 328);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(124, 43);
        buttonCancel.TabIndex = 7;
        buttonCancel.Text = "Отмена";
        buttonCancel.UseVisualStyleBackColor = false;
        buttonCancel.Click += buttonCancel_Click;
        // 
        // buttonLogout
        // 
        buttonLogout.BackColor = Color.Transparent;
        buttonLogout.FlatAppearance.BorderSize = 0;
        buttonLogout.FlatStyle = FlatStyle.Flat;
        buttonLogout.ForeColor = Color.White;
        buttonLogout.Image = (Image)resources.GetObject("buttonLogout.Image");
        buttonLogout.Location = new Point(12, 2);
        buttonLogout.Name = "buttonLogout";
        buttonLogout.Size = new Size(50, 50);
        buttonLogout.TabIndex = 8;
        buttonLogout.TextAlign = ContentAlignment.BottomCenter;
        buttonLogout.UseVisualStyleBackColor = false;
        buttonLogout.Click += buttonLogout_Click;
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.AliceBlue;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Location = new Point(76, 21);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(200, 31);
        labelWelcome.TabIndex = 9;
        labelWelcome.Text = "Изменить данные:";
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        labelWelcome.Click += labelWelcome_Click;
        // 
        // textBox1
        // 
        textBox1.Location = new Point(76, 124);
        textBox1.Name = "textBox1";
        textBox1.Size = new Size(200, 23);
        textBox1.TabIndex = 11;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.BackColor = Color.AliceBlue;
        label1.Location = new Point(76, 106);
        label1.Name = "label1";
        label1.Size = new Size(93, 15);
        label1.TabIndex = 10;
        label1.Text = "Дата рождения:";
        // 
        // textBox2
        // 
        textBox2.Location = new Point(76, 212);
        textBox2.Name = "textBox2";
        textBox2.Size = new Size(200, 23);
        textBox2.TabIndex = 13;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.BackColor = Color.AliceBlue;
        label2.Location = new Point(76, 194);
        label2.Name = "label2";
        label2.Size = new Size(33, 15);
        label2.TabIndex = 12;
        label2.Text = "Пол:";
        label2.Click += label2_Click;
        // 
        // textBox3
        // 
        textBox3.Location = new Point(76, 256);
        textBox3.Name = "textBox3";
        textBox3.Size = new Size(200, 23);
        textBox3.TabIndex = 15;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.BackColor = Color.AliceBlue;
        label3.Location = new Point(76, 238);
        label3.Name = "label3";
        label3.Size = new Size(43, 15);
        label3.TabIndex = 14;
        label3.Text = "Адрес:";
        // 
        // EditDataForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.LightBlue;
        ClientSize = new Size(352, 403);
        Controls.Add(textBox3);
        Controls.Add(label3);
        Controls.Add(textBox2);
        Controls.Add(label2);
        Controls.Add(textBox1);
        Controls.Add(label1);
        Controls.Add(labelWelcome);
        Controls.Add(buttonLogout);
        Controls.Add(buttonCancel);
        Controls.Add(buttonSave);
        Controls.Add(textBoxEmail);
        Controls.Add(labelEmail);
        Controls.Add(textBoxPhone);
        Controls.Add(labelPhone);
        Controls.Add(textBoxName);
        Controls.Add(labelName);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "EditDataForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Изменить данные";
        Load += EditDataForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    private void buttonSave_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        new MyDataForm().Show();
        this.Hide();
    }

    private void buttonCancel_Click(object sender, EventArgs e)
    {
        new MyDataForm().Show();
        this.Hide();
    }

    private Label labelName;
    private TextBox textBoxName;
    private Label labelPhone;
    private TextBox textBoxPhone;
    private Label labelEmail;
    private TextBox textBoxEmail;
    private Button buttonSave;
    private Button buttonLogout;
    private Label labelWelcome;
    private TextBox textBox1;
    private Label label1;
    private TextBox textBox2;
    private Label label2;
    private TextBox textBox3;
    private Label label3;
    private Button buttonCancel;

    private void EditDataForm_Load(object sender, EventArgs e)
    {

    }

    private void labelWelcome_Click(object sender, EventArgs e)
    {

    }

    private void label2_Click(object sender, EventArgs e)
    {

    }

    private void buttonLogout_Click(object sender, EventArgs e)
    {

    }
}