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
        this.labelName = new Label();
        this.textBoxName = new TextBox();
        this.labelPhone = new Label();
        this.textBoxPhone = new TextBox();
        this.labelEmail = new Label();
        this.textBoxEmail = new TextBox();
        this.buttonSave = new Button();
        this.buttonCancel = new Button();
        this.SuspendLayout();
        // 
        // labelName
        // 
        this.labelName.AutoSize = true;
        this.labelName.Location = new Point(50, 20);
        this.labelName.Name = "labelName";
        this.labelName.Size = new Size(41, 15);
        this.labelName.TabIndex = 0;
        this.labelName.Text = "Имя:";
        // 
        // textBoxName
        // 
        this.textBoxName.Location = new Point(50, 40);
        this.textBoxName.Name = "textBoxName";
        this.textBoxName.Size = new Size(200, 23);
        this.textBoxName.TabIndex = 1;
        this.textBoxName.Text = "Иван Иванов";
        // 
        // labelPhone
        // 
        this.labelPhone.AutoSize = true;
        this.labelPhone.Location = new Point(50, 80);
        this.labelPhone.Name = "labelPhone";
        this.labelPhone.Size = new Size(65, 15);
        this.labelPhone.TabIndex = 2;
        this.labelPhone.Text = "Телефон:";
        // 
        // textBoxPhone
        // 
        this.textBoxPhone.Location = new Point(50, 100);
        this.textBoxPhone.Name = "textBoxPhone";
        this.textBoxPhone.Size = new Size(200, 23);
        this.textBoxPhone.TabIndex = 3;
        this.textBoxPhone.Text = "+7 (999) 123-45-67";
        // 
        // labelEmail
        // 
        this.labelEmail.AutoSize = true;
        this.labelEmail.Location = new Point(50, 140);
        this.labelEmail.Name = "labelEmail";
        this.labelEmail.Size = new Size(46, 15);
        this.labelEmail.TabIndex = 4;
        this.labelEmail.Text = "Email:";
        // 
        // textBoxEmail
        // 
        this.textBoxEmail.Location = new Point(50, 160);
        this.textBoxEmail.Name = "textBoxEmail";
        this.textBoxEmail.Size = new Size(200, 23);
        this.textBoxEmail.TabIndex = 5;
        this.textBoxEmail.Text = "ivan@example.com";
        // 
        // buttonSave
        // 
        this.buttonSave.Location = new Point(50, 200);
        this.buttonSave.Name = "buttonSave";
        this.buttonSave.Size = new Size(90, 30);
        this.buttonSave.TabIndex = 6;
        this.buttonSave.Text = "Сохранить";
        this.buttonSave.UseVisualStyleBackColor = true;
        this.buttonSave.Click += new EventHandler(this.buttonSave_Click);
        // 
        // buttonCancel
        // 
        this.buttonCancel.Location = new Point(160, 200);
        this.buttonCancel.Name = "buttonCancel";
        this.buttonCancel.Size = new Size(90, 30);
        this.buttonCancel.TabIndex = 7;
        this.buttonCancel.Text = "Отмена";
        this.buttonCancel.UseVisualStyleBackColor = true;
        this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);
        // 
        // EditDataForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(300, 260);
        this.Controls.Add(this.buttonCancel);
        this.Controls.Add(this.buttonSave);
        this.Controls.Add(this.textBoxEmail);
        this.Controls.Add(this.labelEmail);
        this.Controls.Add(this.textBoxPhone);
        this.Controls.Add(this.labelPhone);
        this.Controls.Add(this.textBoxName);
        this.Controls.Add(this.labelName);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "EditDataForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Изменить данные";
        this.ResumeLayout(false);
        this.PerformLayout();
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
    private Button buttonCancel;
}