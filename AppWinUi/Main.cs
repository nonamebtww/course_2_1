using System;
using System.Windows.Forms;
using Task1WinForms;

namespace AppWinUi {
  public partial class Main : Form {
    private const string HelpText =
      "Программа находит путь минимального веса между двумя вершинами взвешенного орграфа, " +
      "заданного матрицей весов, и показывает граф на схеме.\n\n" +
      "1. Задайте число вершин (от 2 до 20).\n" +
      "2. Заполните матрицу весов: щелчок по ячейке позволяет ввести целый вес дуги " +
      "из вершины строки в вершину столбца (вес может быть отрицательным), " +
      "пустая ячейка или \"-\" означает отсутствие дуги, клавиша Delete удаляет дугу. " +
      "Диагональ недоступна, петли не допускаются. " +
      "Граф можно сгенерировать кнопкой \"Случайный граф\", загрузить из файла или сохранить в файл.\n" +
      "3. Выберите алгоритм (Дейкстра, Беллман-Форд или SPFA), начальную и конечную вершины " +
      "и нажмите \"Найти путь\". Алгоритм Дейкстры не работает с отрицательными весами.\n\n" +
      "Справа выводятся вес найденного пути, сам путь и число дуг в нём, " +
      "а на схеме графа путь подсвечивается красным. Если из начальной вершины достижим цикл " +
      "отрицательного веса, через который можно попасть в конечную вершину, " +
      "программа сообщает, что путь минимального веса не определён.\n\n" +
      "Схема графа строится автоматически. Колесом мыши её можно приближать и отдалять, " +
      "левой кнопкой мыши перетаскивать холст и отдельные вершины, " +
      "двойной щелчок вписывает граф в окно.";

    private const string AboutText =
      "Курсовой проект по дисциплине \"Программирование на платформе .NET Framework\".\n\n" +
      "Тема: программная реализация задачи о путях во взвешенных ориентированных графах " +
      "(алгоритмы Дейкстры, Беллмана-Форда и SPFA).\n\n" +
      "Разработал: Горяйнов П.А., группа бИЦ-252.";

    private readonly Task1Page page;

    public Main() {
      InitializeComponent();

      page = new Task1Page();
      page.Dock = DockStyle.Fill;
      body.Controls.Add(page);
    }

    private void menuOpen_Click(object sender, EventArgs e) {
      page.LoadGraph();
    }

    private void menuSave_Click(object sender, EventArgs e) {
      page.SaveGraph();
    }

    private void menuHelp_Click(object sender, EventArgs e) {
      MessageBox.Show(this, HelpText, "Помощь", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void menuAbout_Click(object sender, EventArgs e) {
      MessageBox.Show(this, AboutText, "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
  }
}