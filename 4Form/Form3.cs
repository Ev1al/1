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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void продукцияBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.продукцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void продукцияBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.продукцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void продукцияBindingNavigatorSaveItem_Click_2(object sender, EventArgs e)
        {
            this.Validate();
            this.продукцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void продукцияBindingNavigatorSaveItem_Click_3(object sender, EventArgs e)
        {
            this.Validate();
            this.продукцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void продукцияBindingNavigatorSaveItem_Click_4(object sender, EventArgs e)
        {
            this.Validate();
            this.продукцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void продукцияBindingNavigatorSaveItem_Click_5(object sender, EventArgs e)
        {
            this.Validate();
            this.продукцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void продукцияBindingNavigatorSaveItem_Click_6(object sender, EventArgs e)
        {
            this.Validate();
            this.продукцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void продукцияBindingNavigatorSaveItem_Click_7(object sender, EventArgs e)
        {
            this.Validate();
            this.продукцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Абакумова_Евгения_УП_02_01DataSet);

        }

        private void Form3_Load(object sender, EventArgs e)
        {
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

        }
    }
}
