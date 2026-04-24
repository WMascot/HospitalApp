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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyDataForm));
        buttonEdit = new Button();
        buttonBack = new Button();
        textBox3 = new TextBox();
        label3 = new Label();
        textBox2 = new TextBox();
        label2 = new Label();
        textBox1 = new TextBox();
        label1 = new Label();
        labelWelcome = new Label();
        buttonLogout = new Button();
        textBoxEmail = new TextBox();
        labelEmail = new Label();
        textBoxPhone = new TextBox();
        labelPhone = new Label();
        textBoxName = new TextBox();
        labelName = new Label();
        SuspendLayout();
        // 
        // buttonEdit
        // 
        buttonEdit.BackColor = Color.DarkSlateBlue;
        buttonEdit.ForeColor = Color.White;
        buttonEdit.Location = new Point(12, 334);
        buttonEdit.Name = "buttonEdit";
        buttonEdit.Size = new Size(145, 46);
        buttonEdit.TabIndex = 6;
        buttonEdit.Text = "Изменить данные";
        buttonEdit.UseVisualStyleBackColor = false;
        buttonEdit.Click += buttonEdit_Click;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = Color.DarkSlateBlue;
        buttonBack.ForeColor = Color.White;
        buttonBack.Location = new Point(186, 334);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new Size(145, 46);
        buttonBack.TabIndex = 7;
        buttonBack.Text = "Назад";
        buttonBack.UseVisualStyleBackColor = false;
        buttonBack.Click += buttonBack_Click;
        // 
        // textBox3
        // 
        textBox3.Location = new Point(77, 244);
        textBox3.Name = "textBox3";
        textBox3.Size = new Size(200, 23);
        textBox3.TabIndex = 29;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.BackColor = Color.AliceBlue;
        label3.Location = new Point(77, 226);
        label3.Name = "label3";
        label3.Size = new Size(43, 15);
        label3.TabIndex = 28;
        label3.Text = "Адрес:";
        // 
        // textBox2
        // 
        textBox2.Location = new Point(77, 200);
        textBox2.Name = "textBox2";
        textBox2.Size = new Size(200, 23);
        textBox2.TabIndex = 27;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.BackColor = Color.AliceBlue;
        label2.Location = new Point(77, 182);
        label2.Name = "label2";
        label2.Size = new Size(33, 15);
        label2.TabIndex = 26;
        label2.Text = "Пол:";
        // 
        // textBox1
        // 
        textBox1.Location = new Point(77, 112);
        textBox1.Name = "textBox1";
        textBox1.Size = new Size(200, 23);
        textBox1.TabIndex = 25;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.BackColor = Color.AliceBlue;
        label1.Location = new Point(77, 94);
        label1.Name = "label1";
        label1.Size = new Size(93, 15);
        label1.TabIndex = 24;
        label1.Text = "Дата рождения:";
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.AliceBlue;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Location = new Point(77, 9);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(200, 31);
        labelWelcome.TabIndex = 23;
        labelWelcome.Text = "Мои данные:";
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // buttonLogout
        // 
        buttonLogout.BackColor = Color.Transparent;
        buttonLogout.FlatAppearance.BorderSize = 0;
        buttonLogout.FlatStyle = FlatStyle.Flat;
        buttonLogout.ForeColor = Color.White;
        buttonLogout.Image = (Image)resources.GetObject("buttonLogout.Image");
        buttonLogout.Location = new Point(22, 0);
        buttonLogout.Name = "buttonLogout";
        buttonLogout.Size = new Size(40, 40);
        buttonLogout.TabIndex = 22;
        buttonLogout.TextAlign = ContentAlignment.BottomCenter;
        buttonLogout.UseVisualStyleBackColor = false;
        buttonLogout.Click += buttonLogout_Click;
        // 
        // textBoxEmail
        // 
        textBoxEmail.Location = new Point(77, 288);
        textBoxEmail.Name = "textBoxEmail";
        textBoxEmail.Size = new Size(200, 23);
        textBoxEmail.TabIndex = 21;
        // 
        // labelEmail
        // 
        labelEmail.AutoSize = true;
        labelEmail.BackColor = Color.AliceBlue;
        labelEmail.Location = new Point(77, 270);
        labelEmail.Name = "labelEmail";
        labelEmail.Size = new Size(44, 15);
        labelEmail.TabIndex = 20;
        labelEmail.Text = "Почта:";
        // 
        // textBoxPhone
        // 
        textBoxPhone.Location = new Point(77, 156);
        textBoxPhone.Name = "textBoxPhone";
        textBoxPhone.Size = new Size(200, 23);
        textBoxPhone.TabIndex = 19;
        // 
        // labelPhone
        // 
        labelPhone.AutoSize = true;
        labelPhone.BackColor = Color.AliceBlue;
        labelPhone.Location = new Point(77, 138);
        labelPhone.Name = "labelPhone";
        labelPhone.Size = new Size(59, 15);
        labelPhone.TabIndex = 18;
        labelPhone.Text = "Телефон:";
        // 
        // textBoxName
        // 
        textBoxName.Location = new Point(77, 68);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(200, 23);
        textBoxName.TabIndex = 17;
        // 
        // labelName
        // 
        labelName.AutoSize = true;
        labelName.BackColor = Color.AliceBlue;
        labelName.Location = new Point(77, 50);
        labelName.Name = "labelName";
        labelName.Size = new Size(37, 15);
        labelName.TabIndex = 16;
        labelName.Text = "ФИО:";
        // 
        // MyDataForm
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
        Controls.Add(textBoxEmail);
        Controls.Add(labelEmail);
        Controls.Add(textBoxPhone);
        Controls.Add(labelPhone);
        Controls.Add(textBoxName);
        Controls.Add(labelName);
        Controls.Add(buttonBack);
        Controls.Add(buttonEdit);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "MyDataForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Мои Данные";
        ResumeLayout(false);
        PerformLayout();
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
    private Button buttonEdit;
    private TextBox textBox3;
    private Label label3;
    private TextBox textBox2;
    private Label label2;
    private TextBox textBox1;
    private Label label1;
    private Label labelWelcome;
    private Button buttonLogout;
    private TextBox textBoxEmail;
    private Label labelEmail;
    private TextBox textBoxPhone;
    private Label labelPhone;
    private TextBox textBoxName;
    private Label labelName;
    private Button buttonBack;

    private void buttonLogout_Click(object sender, EventArgs e)
    {

    }
}