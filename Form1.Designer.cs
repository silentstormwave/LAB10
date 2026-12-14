namespace LAB10;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        labelName = new Label();
        textBoxName = new TextBox();
        labelAge = new Label();
        textBoxAge = new TextBox();
        labelEvent = new Label();
        comboBoxEvent = new ComboBox();
        labelFormat = new Label();
        radioButtonInPerson = new RadioButton();
        radioButtonOnline = new RadioButton();
        checkBoxNotifications = new CheckBox();
        buttonSubmit = new Button();
        buttonClear = new Button();
        labelResult = new Label();
        SuspendLayout();

        labelName.AutoSize = true;
        labelName.Font = new Font("Segoe UI", 10F);
        labelName.Location = new Point(30, 25);
        labelName.Name = "labelName";
        labelName.Size = new Size(40, 19);
        labelName.TabIndex = 0;
        labelName.Text = "Имя:";

        textBoxName.Font = new Font("Segoe UI", 10F);
        textBoxName.Location = new Point(150, 22);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(270, 25);
        textBoxName.TabIndex = 1;

        labelAge.AutoSize = true;
        labelAge.Font = new Font("Segoe UI", 10F);
        labelAge.Location = new Point(30, 62);
        labelAge.Name = "labelAge";
        labelAge.Size = new Size(65, 19);
        labelAge.TabIndex = 2;
        labelAge.Text = "Возраст:";

        textBoxAge.Font = new Font("Segoe UI", 10F);
        textBoxAge.Location = new Point(150, 59);
        textBoxAge.Name = "textBoxAge";
        textBoxAge.Size = new Size(100, 25);
        textBoxAge.TabIndex = 3;

        labelEvent.AutoSize = true;
        labelEvent.Font = new Font("Segoe UI", 10F);
        labelEvent.Location = new Point(30, 99);
        labelEvent.Name = "labelEvent";
        labelEvent.Size = new Size(105, 19);
        labelEvent.TabIndex = 4;
        labelEvent.Text = "Мероприятие:";

        comboBoxEvent.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxEvent.Font = new Font("Segoe UI", 10F);
        comboBoxEvent.FormattingEnabled = true;
        comboBoxEvent.Location = new Point(150, 96);
        comboBoxEvent.Name = "comboBoxEvent";
        comboBoxEvent.Size = new Size(270, 25);
        comboBoxEvent.TabIndex = 5;

        labelFormat.AutoSize = true;
        labelFormat.Font = new Font("Segoe UI", 10F);
        labelFormat.Location = new Point(30, 138);
        labelFormat.Name = "labelFormat";
        labelFormat.Size = new Size(110, 19);
        labelFormat.TabIndex = 6;
        labelFormat.Text = "Формат участия:";

        radioButtonInPerson.AutoSize = true;
        radioButtonInPerson.Font = new Font("Segoe UI", 10F);
        radioButtonInPerson.Location = new Point(150, 136);
        radioButtonInPerson.Name = "radioButtonInPerson";
        radioButtonInPerson.Size = new Size(65, 23);
        radioButtonInPerson.TabIndex = 7;
        radioButtonInPerson.TabStop = true;
        radioButtonInPerson.Text = "Очно";
        radioButtonInPerson.UseVisualStyleBackColor = true;

        radioButtonOnline.AutoSize = true;
        radioButtonOnline.Font = new Font("Segoe UI", 10F);
        radioButtonOnline.Location = new Point(235, 136);
        radioButtonOnline.Name = "radioButtonOnline";
        radioButtonOnline.Size = new Size(78, 23);
        radioButtonOnline.TabIndex = 8;
        radioButtonOnline.TabStop = true;
        radioButtonOnline.Text = "Онлайн";
        radioButtonOnline.UseVisualStyleBackColor = true;

        checkBoxNotifications.AutoSize = true;
        checkBoxNotifications.Font = new Font("Segoe UI", 10F);
        checkBoxNotifications.Location = new Point(30, 176);
        checkBoxNotifications.Name = "checkBoxNotifications";
        checkBoxNotifications.Size = new Size(265, 23);
        checkBoxNotifications.TabIndex = 9;
        checkBoxNotifications.Text = "Согласен получать уведомления";
        checkBoxNotifications.UseVisualStyleBackColor = true;

        buttonSubmit.Font = new Font("Segoe UI", 10F);
        buttonSubmit.Location = new Point(30, 215);
        buttonSubmit.Name = "buttonSubmit";
        buttonSubmit.Size = new Size(175, 35);
        buttonSubmit.TabIndex = 10;
        buttonSubmit.Text = "Отправить";
        buttonSubmit.UseVisualStyleBackColor = true;
        buttonSubmit.Click += buttonSubmit_Click;

        buttonClear.Font = new Font("Segoe UI", 10F);
        buttonClear.Location = new Point(225, 215);
        buttonClear.Name = "buttonClear";
        buttonClear.Size = new Size(175, 35);
        buttonClear.TabIndex = 11;
        buttonClear.Text = "Очистить";
        buttonClear.UseVisualStyleBackColor = true;
        buttonClear.Click += buttonClear_Click;

        labelResult.AutoSize = true;
        labelResult.Font = new Font("Segoe UI", 10F);
        labelResult.Location = new Point(30, 268);
        labelResult.MaximumSize = new Size(390, 0);
        labelResult.Name = "labelResult";
        labelResult.Size = new Size(150, 19);
        labelResult.TabIndex = 12;
        labelResult.Text = "Заполните анкету и нажмите «Отправить».";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(455, 390);
        Controls.Add(labelResult);
        Controls.Add(buttonClear);
        Controls.Add(buttonSubmit);
        Controls.Add(checkBoxNotifications);
        Controls.Add(radioButtonOnline);
        Controls.Add(radioButtonInPerson);
        Controls.Add(labelFormat);
        Controls.Add(comboBoxEvent);
        Controls.Add(labelEvent);
        Controls.Add(textBoxAge);
        Controls.Add(labelAge);
        Controls.Add(textBoxName);
        Controls.Add(labelName);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Анкета участника мероприятия";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelName = null!;
    private TextBox textBoxName = null!;
    private Label labelAge = null!;
    private TextBox textBoxAge = null!;
    private Label labelEvent = null!;
    private ComboBox comboBoxEvent = null!;
    private Label labelFormat = null!;
    private RadioButton radioButtonInPerson = null!;
    private RadioButton radioButtonOnline = null!;
    private CheckBox checkBoxNotifications = null!;
    private Button buttonSubmit = null!;
    private Button buttonClear = null!;
    private Label labelResult = null!;
}
