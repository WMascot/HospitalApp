using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp;

public partial class RegisterForm : Form
{
    public RegisterForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.label1 = new Label();
        this.textBoxName = new TextBox();
        this.textBoxLogin = new TextBox();
        this.label2 = new Label();
        this.textBoxPassword = new TextBox();
        this.label3 = new Label();
        this.buttonRegister = new Button();
        this.buttonBack = new Button();
        this.SuspendLayout();
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new Point(50, 20);
        this.label1.Name = "label1";
        this.label1.Size = new Size(41, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "Имя:";
        // 
        // textBoxName
        // 
        this.textBoxName.Location = new Point(50, 40);
        this.textBoxName.Name = "textBoxName";
        this.textBoxName.Size = new Size(200, 23);
        this.textBoxName.TabIndex = 1;
        // 
        // textBoxLogin
        // 
        this.textBoxLogin.Location = new Point(50, 100);
        this.textBoxLogin.Name = "textBoxLogin";
        this.textBoxLogin.Size = new Size(200, 23);
        this.textBoxLogin.TabIndex = 3;
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Location = new Point(50, 80);
        this.label2.Name = "label2";
        this.label2.Size = new Size(47, 15);
        this.label2.TabIndex = 2;
        this.label2.Text = "Логин:";
        // 
        // textBoxPassword
        // 
        this.textBoxPassword.Location = new Point(50, 160);
        this.textBoxPassword.Name = "textBoxPassword";
        this.textBoxPassword.Size = new Size(200, 23);
        this.textBoxPassword.TabIndex = 5;
        this.textBoxPassword.UseSystemPasswordChar = true;
        // 
        // label3
        // 
        this.label3.AutoSize = true;
        this.label3.Location = new Point(50, 140);
        this.label3.Name = "label3";
        this.label3.Size = new Size(52, 15);
        this.label3.TabIndex = 4;
        this.label3.Text = "Пароль:";
        // 
        // buttonRegister
        // 
        this.buttonRegister.Location = new Point(50, 210);
        this.buttonRegister.Name = "buttonRegister";
        this.buttonRegister.Size = new Size(200, 30);
        this.buttonRegister.TabIndex = 6;
        this.buttonRegister.Text = "Зарегистрироваться";
        this.buttonRegister.UseVisualStyleBackColor = true;
        this.buttonRegister.Click += new EventHandler(this.buttonRegister_Click);
        // 
        // buttonBack
        // 
        this.buttonBack.Location = new Point(50, 250);
        this.buttonBack.Name = "buttonBack";
        this.buttonBack.Size = new Size(200, 30);
        this.buttonBack.TabIndex = 7;
        this.buttonBack.Text = "Назад";
        this.buttonBack.UseVisualStyleBackColor = true;
        this.buttonBack.Click += new EventHandler(this.buttonBack_Click);
        // 
        // RegisterForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(300, 300);
        this.Controls.Add(this.buttonBack);
        this.Controls.Add(this.buttonRegister);
        this.Controls.Add(this.label3);
        this.Controls.Add(this.textBoxPassword);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.textBoxLogin);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.textBoxName);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "RegisterForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Регистрация";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void buttonRegister_Click(object sender, EventArgs e)
    {
        // Заглушка: регистрация прошла успешно
        MessageBox.Show("Регистрация успешна!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        new LoginForm().Show();
        this.Hide();
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        new LoginForm().Show();
        this.Hide();
    }

    private Label label1;
    private TextBox textBoxName;
    private TextBox textBoxLogin;
    private Label label2;
    private TextBox textBoxPassword;
    private Label label3;
    private Button buttonRegister;
    private Button buttonBack;
}