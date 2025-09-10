using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4Form
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void должностиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.должностиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Заявки". При необходимости она может быть перемещена или удалена.
            this.заявкиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Заявки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Партнеры". При необходимости она может быть перемещена или удалена.
            this.партнерыTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Партнеры);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Поставщики". При необходимости она может быть перемещена или удалена.
            this.поставщикиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Поставщики);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Поставки". При необходимости она может быть перемещена или удалена.
            this.поставкиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Поставки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.История_изменений_склада". При необходимости она может быть перемещена или удалена.
            this.история_изменений_складаTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.История_изменений_склада);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Типы_материалов". При необходимости она может быть перемещена или удалена.
            this.типы_материаловTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Типы_материалов);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Материалы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Позиции_заявки". При необходимости она может быть перемещена или удалена.
            this.позиции_заявкиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Позиции_заявки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Материалы_для_продукции". При необходимости она может быть перемещена или удалена.
            this.материалы_для_продукцииTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Материалы_для_продукции);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Типы_продукции". При необходимости она может быть перемещена или удалена.
            this.типы_продукцииTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Типы_продукции);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Продукция". При необходимости она может быть перемещена или удалена.
            this.продукцияTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Продукция);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Пользователи". При необходимости она может быть перемещена или удалена.
            this.пользователиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Пользователи);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Сотрудники);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Сотрудники);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Пользователи". При необходимости она может быть перемещена или удалена.
            this.пользователиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Пользователи);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Абакумова_Евгения_УП_02_01DataSet.Должности". При необходимости она может быть перемещена или удалена.
            this.должностиTableAdapter.Fill(this._Абакумова_Евгения_УП_02_01DataSet.Должности);

        }

        private void сотрудникиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void продукцияDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void id_сотрудникаLabel_Click(object sender, EventArgs e)
        {

        }

        private void фиоLabel_Click(object sender, EventArgs e)
        {

        }

        private void путь_к_изображениюTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void путь_к_изображениюLabel_Click(object sender, EventArgs e)
        {

        }

        private void tabPage9_Click(object sender, EventArgs e)
        {

        }

        private void наличие_семьиCheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
