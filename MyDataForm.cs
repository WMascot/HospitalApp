using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp;

public partial class MyDataForm : Form
{
    public MyDataForm()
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
        this.buttonEdit = new Button();
        this.buttonBack = new Button();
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
        this.textBoxName.ReadOnly = true;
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
        this.textBoxPhone.ReadOnly = true;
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
        this.textBoxEmail.ReadOnly = true;
        // 
        // buttonEdit
        // 
        this.buttonEdit.Location = new Point(50, 200);
        this.buttonEdit.Name = "buttonEdit";
        this.buttonEdit.Size = new Size(200, 30);
        this.buttonEdit.TabIndex = 6;
        this.buttonEdit.Text = "Изменить данные";
        this.buttonEdit.UseVisualStyleBackColor = true;
        this.buttonEdit.Click += new EventHandler(this.buttonEdit_Click);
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
        // MyDataForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(300, 300);
        this.Controls.Add(this.buttonBack);
        this.Controls.Add(this.buttonEdit);
        this.Controls.Add(this.textBoxEmail);
        this.Controls.Add(this.labelEmail);
        this.Controls.Add(this.textBoxPhone);
        this.Controls.Add(this.labelPhone);
        this.Controls.Add(this.textBoxName);
        this.Controls.Add(this.labelName);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MyDataForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Мои Данные";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void buttonEdit_Click(object sender, EventArgs e)
    {
        new EditDataForm().Show();
        this.Hide();
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        new MainForm().Show();
        this.Hide();
    }

    private Label labelName;
    private TextBox textBoxName;
    private Label labelPhone;
    private TextBox textBoxPhone;
    private Label labelEmail;
    private TextBox textBoxEmail;
    private Button buttonEdit;
    private Button buttonBack;
}