namespace LAB10;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        comboBoxEvent.Items.Add("Олимпиада по программированию");
        comboBoxEvent.Items.Add("Научная конференция");
        comboBoxEvent.Items.Add("Хакатон");
        comboBoxEvent.Items.Add("Мастер-класс по дизайну");
    }

    private void buttonSubmit_Click(object? sender, EventArgs e)
    {
        string name = textBoxName.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Введите имя участника.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(textBoxAge.Text.Trim(), out int age))
        {
            MessageBox.Show("Введите возраст целым числом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (age < 0 || age > 120)
        {
            MessageBox.Show("Возраст должен быть от 0 до 120.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (comboBoxEvent.SelectedItem == null)
        {
            MessageBox.Show("Выберите мероприятие.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string format;
        if (radioButtonInPerson.Checked)
        {
            format = "очно";
        }
        else if (radioButtonOnline.Checked)
        {
            format = "онлайн";
        }
        else
        {
            MessageBox.Show("Выберите формат участия.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string notifications = checkBoxNotifications.Checked ? "да" : "нет";
        string selectedEvent = comboBoxEvent.SelectedItem.ToString() ?? "";

        labelResult.Text =
            $"Участник: {name}, возраст: {age}\n" +
            $"Мероприятие: {selectedEvent}\n" +
            $"Формат: {format}\n" +
            $"Уведомления: {notifications}";
    }

    private void buttonClear_Click(object? sender, EventArgs e)
    {
        textBoxName.Clear();
        textBoxAge.Clear();
        comboBoxEvent.SelectedIndex = -1;
        radioButtonInPerson.Checked = false;
        radioButtonOnline.Checked = false;
        checkBoxNotifications.Checked = false;
        labelResult.Text = "Заполните анкету и нажмите «Отправить».";
    }
}
