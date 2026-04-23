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
        this.listBoxHistory = new ListBox();
        this.buttonBack = new Button();
        this.label1 = new Label();
        this.SuspendLayout();
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.label1.Location = new Point(50, 20);
        this.label1.Name = "label1";
        this.label1.Size = new Size(120, 19);
        this.label1.TabIndex = 0;
        this.label1.Text = "Моя История:";
        // 
        // listBoxHistory
        // 
        this.listBoxHistory.FormattingEnabled = true;
        this.listBoxHistory.ItemHeight = 15;
        this.listBoxHistory.Location = new Point(50, 50);
        this.listBoxHistory.Name = "listBoxHistory";
        this.listBoxHistory.Size = new Size(200, 184);
        this.listBoxHistory.TabIndex = 1;
        // Пример данных
        this.listBoxHistory.Items.Add("01.04.2026 - Приём терапевта: Осмотр, рекомендации");
        this.listBoxHistory.Items.Add("15.03.2026 - Анализы: Кровь - норма");
        // 
        // buttonBack
        // 
        this.buttonBack.Location = new Point(50, 250);
        this.buttonBack.Name = "buttonBack";
        this.buttonBack.Size = new Size(200, 40);
        this.buttonBack.TabIndex = 2;
        this.buttonBack.Text = "Назад";
        this.buttonBack.UseVisualStyleBackColor = true;
        this.buttonBack.Click += new EventHandler(this.buttonBack_Click);
        // 
        // HistoryForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(300, 320);
        this.Controls.Add(this.buttonBack);
        this.Controls.Add(this.listBoxHistory);
        this.Controls.Add(this.label1);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "HistoryForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Моя История";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        new MainForm().Show();
        this.Hide();
    }

    private ListBox listBoxHistory;
    private Button buttonBack;
    private Label label1;
}