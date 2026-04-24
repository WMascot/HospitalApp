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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
        label1 = new Label();
        textBoxLogin = new TextBox();
        textBoxPassword = new TextBox();
        label2 = new Label();
        buttonLogin = new Button();
        buttonRegister = new Button();
        labelWelcome = new Label();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(78, 138);
        label1.Name = "label1";
        label1.Size = new Size(44, 15);
        label1.TabIndex = 0;
        label1.Text = "Логин:";
        // 
        // textBoxLogin
        // 
        textBoxLogin.Location = new Point(78, 156);
        textBoxLogin.Name = "textBoxLogin";
        textBoxLogin.Size = new Size(200, 23);
        textBoxLogin.TabIndex = 1;
        // 
        // textBoxPassword
        // 
        textBoxPassword.Location = new Point(78, 200);
        textBoxPassword.Name = "textBoxPassword";
        textBoxPassword.Size = new Size(200, 23);
        textBoxPassword.TabIndex = 3;
        textBoxPassword.UseSystemPasswordChar = true;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(78, 182);
        label2.Name = "label2";
        label2.Size = new Size(52, 15);
        label2.TabIndex = 2;
        label2.Text = "Пароль:";
        // 
        // buttonLogin
        // 
        buttonLogin.BackColor = Color.DarkSlateBlue;
        buttonLogin.ForeColor = Color.White;
        buttonLogin.Location = new Point(78, 264);
        buttonLogin.Name = "buttonLogin";
        buttonLogin.Size = new Size(200, 48);
        buttonLogin.TabIndex = 4;
        buttonLogin.Text = "Войти";
        buttonLogin.UseVisualStyleBackColor = false;
        buttonLogin.Click += buttonLogin_Click;
        // 
        // buttonRegister
        // 
        buttonRegister.BackColor = Color.DarkSlateBlue;
        buttonRegister.ForeColor = Color.White;
        buttonRegister.Location = new Point(78, 318);
        buttonRegister.Name = "buttonRegister";
        buttonRegister.Size = new Size(200, 48);
        buttonRegister.TabIndex = 5;
        buttonRegister.Text = "Зарегистрироваться";
        buttonRegister.UseVisualStyleBackColor = false;
        buttonRegister.Click += buttonRegister_Click;
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.Transparent;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Image = (Image)resources.GetObject("labelWelcome.Image");
        labelWelcome.Location = new Point(129, 23);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(100, 100);
        labelWelcome.TabIndex = 6;
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        labelWelcome.Click += labelWelcome_Click;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.LightBlue;
        ClientSize = new Size(352, 403);
        Controls.Add(labelWelcome);
        Controls.Add(buttonRegister);
        Controls.Add(buttonLogin);
        Controls.Add(label2);
        Controls.Add(textBoxPassword);
        Controls.Add(label1);
        Controls.Add(textBoxLogin);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Авторизация";
        ResumeLayout(false);
        PerformLayout();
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
    private Label labelWelcome;
    private Button buttonRegister;

    private void labelWelcome_Click(object sender, EventArgs e)
    {

    }
}