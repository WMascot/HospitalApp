using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.label1 = new Label();
        this.textBoxLogin = new TextBox();
        this.textBoxPassword = new TextBox();
        this.label2 = new Label();
        this.buttonLogin = new Button();
        this.buttonRegister = new Button();
        this.SuspendLayout();
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new Point(50, 50);
        this.label1.Name = "label1";
        this.label1.Size = new Size(47, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "Логин:";
        // 
        // textBoxLogin
        // 
        this.textBoxLogin.Location = new Point(50, 70);
        this.textBoxLogin.Name = "textBoxLogin";
        this.textBoxLogin.Size = new Size(200, 23);
        this.textBoxLogin.TabIndex = 1;
        // 
        // textBoxPassword
        // 
        this.textBoxPassword.Location = new Point(50, 130);
        this.textBoxPassword.Name = "textBoxPassword";
        this.textBoxPassword.Size = new Size(200, 23);
        this.textBoxPassword.TabIndex = 3;
        this.textBoxPassword.UseSystemPasswordChar = true;
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Location = new Point(50, 110);
        this.label2.Name = "label2";
        this.label2.Size = new Size(52, 15);
        this.label2.TabIndex = 2;
        this.label2.Text = "Пароль:";
        // 
        // buttonLogin
        // 
        this.buttonLogin.Location = new Point(50, 180);
        this.buttonLogin.Name = "buttonLogin";
        this.buttonLogin.Size = new Size(200, 30);
        this.buttonLogin.TabIndex = 4;
        this.buttonLogin.Text = "Войти";
        this.buttonLogin.UseVisualStyleBackColor = true;
        this.buttonLogin.Click += new EventHandler(this.buttonLogin_Click);
        // 
        // buttonRegister
        // 
        this.buttonRegister.Location = new Point(50, 220);
        this.buttonRegister.Name = "buttonRegister";
        this.buttonRegister.Size = new Size(200, 30);
        this.buttonRegister.TabIndex = 5;
        this.buttonRegister.Text = "Зарегистрироваться";
        this.buttonRegister.UseVisualStyleBackColor = true;
        this.buttonRegister.Click += new EventHandler(this.buttonRegister_Click);
        // 
        // LoginForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(300, 300);
        this.Controls.Add(this.buttonRegister);
        this.Controls.Add(this.buttonLogin);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.textBoxPassword);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.textBoxLogin);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Авторизация";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void buttonLogin_Click(object sender, EventArgs e)
    {
        // Пока просто переходим на главную (заглушка)
        new MainForm().Show();
        this.Hide();
    }

    private void buttonRegister_Click(object sender, EventArgs e)
    {
        new RegisterForm().Show();
        this.Hide();
    }

    private Label label1;
    private TextBox textBoxLogin;
    private TextBox textBoxPassword;
    private Label label2;
    private Button buttonLogin;
    private Button buttonRegister;
}