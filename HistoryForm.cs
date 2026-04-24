using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp;

public partial class HistoryForm : Form
{
    public HistoryForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HistoryForm));
        listBoxHistory = new ListBox();
        buttonBack = new Button();
        buttonLogout = new Button();
        labelWelcome = new Label();
        SuspendLayout();
        // 
        // listBoxHistory
        // 
        listBoxHistory.FormattingEnabled = true;
        listBoxHistory.ItemHeight = 15;
        listBoxHistory.Items.AddRange(new object[] { "01.04.2026 - Приём терапевта: Осмотр, рекомендации", "15.03.2026 - Анализы: Кровь - норма" });
        listBoxHistory.Location = new Point(74, 113);
        listBoxHistory.Name = "listBoxHistory";
        listBoxHistory.Size = new Size(200, 169);
        listBoxHistory.TabIndex = 1;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = Color.DarkSlateBlue;
        buttonBack.ForeColor = Color.White;
        buttonBack.Location = new Point(74, 328);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new Size(200, 40);
        buttonBack.TabIndex = 2;
        buttonBack.Text = "Назад";
        buttonBack.UseVisualStyleBackColor = false;
        buttonBack.Click += buttonBack_Click;
        // 
        // buttonLogout
        // 
        buttonLogout.BackColor = Color.Transparent;
        buttonLogout.FlatAppearance.BorderSize = 0;
        buttonLogout.FlatStyle = FlatStyle.Flat;
        buttonLogout.ForeColor = Color.White;
        buttonLogout.Image = (Image)resources.GetObject("buttonLogout.Image");
        buttonLogout.Location = new Point(6, 2);
        buttonLogout.Name = "buttonLogout";
        buttonLogout.Size = new Size(50, 50);
        buttonLogout.TabIndex = 9;
        buttonLogout.TextAlign = ContentAlignment.BottomCenter;
        buttonLogout.UseVisualStyleBackColor = false;
        buttonLogout.Click += buttonLogout_Click;
        // 
        // labelWelcome
        // 
        labelWelcome.BackColor = Color.AliceBlue;
        labelWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelWelcome.Location = new Point(62, 22);
        labelWelcome.Name = "labelWelcome";
        labelWelcome.Size = new Size(212, 31);
        labelWelcome.TabIndex = 10;
        labelWelcome.Text = "Моя история:";
        labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
        labelWelcome.Click += labelWelcome_Click;
        // 
        // HistoryForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.LightBlue;
        ClientSize = new Size(352, 403);
        Controls.Add(labelWelcome);
        Controls.Add(buttonLogout);
        Controls.Add(buttonBack);
        Controls.Add(listBoxHistory);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "HistoryForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Моя История";
        ResumeLayout(false);
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        new MainForm().Show();
        this.Hide();
    }

    private ListBox listBoxHistory;
    private Button buttonBack;
    private Label labelWelcome;
    private Button buttonLogout;

    private void labelWelcome_Click(object sender, EventArgs e)
    {

    }

    private void buttonLogout_Click(object sender, EventArgs e)
    {

    }
}