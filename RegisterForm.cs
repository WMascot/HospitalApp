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
        buttonRegister = new Button();
        buttonBack = new Button();
        textBox3 = new TextBox();
        textBox2 = new TextBox();
        textBox1 = new TextBox();
        labelWelcome = new Label();
        textBoxEmail = new TextBox();
        textBoxPhone = new TextBox();
        textBoxName = new TextBox();
        textBox4 = new TextBox();
        textBox5 = new TextBox();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        label6 = new Label();
        label7 = new Label();
        label8 = new Label();
        label9 = new Label();
        textBox6 = new TextBox();
        SuspendLayout();
        // 
        // buttonRegister
        // 
        buttonRegister.BackColor = Color.DarkSlateBlue;
        buttonRegister.ForeColor = Color.White;
        buttonRegister.Location = new Point(12, 319);
        buttonRegister.Name = "buttonRegister";
        buttonRegister.Size = new Size(161, 44);
        buttonRegister.TabIndex = 6;
        buttonRegister.Text = "Зарегистрироваться";
        buttonRegister.UseVisualStyleBackColor = false;
        buttonRegister.Click += buttonRegister_Click;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = Color.DarkSlateBlue;
        buttonBack.ForeColor = Color.White;
        buttonBack.Location = new Point(179, 319);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new Size(161, 44);
        buttonBack.TabIndex = 7;
        buttonBack.Text = "Назад";
        buttonBack.UseVisualStyleBackColor = false;
        buttonBack.Click += buttonBack_Click;
        // 
        // textBox3
        // 
        textBox3.Location = new Point(78, 198);
        textBox3.Name = "textBox3";
        textBox3.Size = new Size(200, 23);
        textBox3.TabIndex = 28;
        // 
        // textBox2
        // 
        textBox2.Location = new Point(78, 169);
        textBox2.Name = "textBox2";
        textBox2.Size = new Size(200, 23);
        textBox2.TabIndex = 26;
        // 
        // textBox1
        // 
        textBox1.Location = new Point(78, 82);
        textBox1.Name = "textBox1";
        textBox1.Size = new Size(200, 23);
        textBox1.TabIndex = 24;
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.AliceBlue;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Location = new Point(78, 9);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(200, 31);
        labelWelcome.TabIndex = 22;
        labelWelcome.Text = "Регистрация:";
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // textBoxEmail
        // 
        textBoxEmail.Location = new Point(78, 227);
        textBoxEmail.Name = "textBoxEmail";
        textBoxEmail.Size = new Size(200, 23);
        textBoxEmail.TabIndex = 21;
        // 
        // textBoxPhone
        // 
        textBoxPhone.Location = new Point(78, 111);
        textBoxPhone.Name = "textBoxPhone";
        textBoxPhone.Size = new Size(200, 23);
        textBoxPhone.TabIndex = 19;
        // 
        // textBoxName
        // 
        textBoxName.Location = new Point(78, 53);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(200, 23);
        textBoxName.TabIndex = 17;
        // 
        // textBox4
        // 
        textBox4.Location = new Point(78, 256);
        textBox4.Name = "textBox4";
        textBox4.Size = new Size(200, 23);
        textBox4.TabIndex = 30;
        // 
        // textBox5
        // 
        textBox5.Location = new Point(78, 285);
        textBox5.Name = "textBox5";
        textBox5.Size = new Size(200, 23);
        textBox5.TabIndex = 29;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(11, 61);
        label1.Name = "label1";
        label1.Size = new Size(61, 15);
        label1.TabIndex = 31;
        label1.Text = "Фамилия:";
        label1.Click += label1_Click;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(38, 90);
        label2.Name = "label2";
        label2.Size = new Size(34, 15);
        label2.TabIndex = 32;
        label2.Text = "Имя:";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(11, 119);
        label3.Name = "label3";
        label3.Size = new Size(61, 15);
        label3.TabIndex = 33;
        label3.Text = "Отчество:";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(28, 235);
        label4.Name = "label4";
        label4.Size = new Size(44, 15);
        label4.TabIndex = 36;
        label4.Text = "Почта:";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(13, 206);
        label5.Name = "label5";
        label5.Size = new Size(59, 15);
        label5.TabIndex = 35;
        label5.Text = "Телефон:";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(29, 177);
        label6.Name = "label6";
        label6.Size = new Size(43, 15);
        label6.TabIndex = 34;
        label6.Text = "Адрес:";
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.Location = new Point(20, 293);
        label7.Name = "label7";
        label7.Size = new Size(52, 15);
        label7.TabIndex = 38;
        label7.Text = "Пароль:";
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(28, 264);
        label8.Name = "label8";
        label8.Size = new Size(44, 15);
        label8.TabIndex = 37;
        label8.Text = "Логин:";
        // 
        // label9
        // 
        label9.AutoSize = true;
        label9.Location = new Point(39, 148);
        label9.Name = "label9";
        label9.Size = new Size(33, 15);
        label9.TabIndex = 40;
        label9.Text = "Пол:";
        // 
        // textBox6
        // 
        textBox6.Location = new Point(78, 140);
        textBox6.Name = "textBox6";
        textBox6.Size = new Size(200, 23);
        textBox6.TabIndex = 39;
        // 
        // RegisterForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.LightBlue;
        ClientSize = new Size(352, 403);
        Controls.Add(label9);
        Controls.Add(textBox6);
        Controls.Add(label7);
        Controls.Add(label8);
        Controls.Add(label4);
        Controls.Add(label5);
        Controls.Add(label6);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(textBox4);
        Controls.Add(textBox5);
        Controls.Add(textBox3);
        Controls.Add(textBox2);
        Controls.Add(textBox1);
        Controls.Add(labelWelcome);
        Controls.Add(textBoxEmail);
        Controls.Add(textBoxPhone);
        Controls.Add(textBoxName);
        Controls.Add(buttonBack);
        Controls.Add(buttonRegister);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Регистрация";
        Load += RegisterForm_Load;
        ResumeLayout(false);
        PerformLayout();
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
    private Button buttonRegister;
    private TextBox textBox3;
    private TextBox textBox2;
    private TextBox textBox1;
    private Label labelWelcome;
    private TextBox textBoxEmail;
    private TextBox textBoxPhone;
    private TextBox textBoxName;
    private TextBox textBox4;
    private TextBox textBox5;
    private ToolTip toolTip1;
    private System.ComponentModel.IContainer components;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private Label label6;
    private Label label7;
    private Label label8;
    private Label label9;
    private TextBox textBox6;
    private Button buttonBack;

    private void RegisterForm_Load(object sender, EventArgs e)
    {

    }

    private void label1_Click(object sender, EventArgs e)
    {

    }
}