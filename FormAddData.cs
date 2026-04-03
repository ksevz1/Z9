using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Z9.Models;

namespace Z9
{
    public partial class FormAddData : Form
    {
        public FormAddData()
        {
            InitializeComponent();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            FormShow form1 = new FormShow();
            form1.Show();
            Hide();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (pictureBox.Image == null)
            {
                MessageBox.Show("Не задан файл с фотографией!");
                return;
            }

            ModelDB model = new ModelDB();
            Student student = new Student();
            student.Name = textBoxName.Text;
            student.Group_ = textBoxGroup.Text;
            byte[] bImg = (byte[])new ImageConverter().ConvertTo(pictureBox.Image, typeof(byte[]));
            student.Photo = bImg;
            model.Student.Add(student);
            try
            {
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show("Сохраняю");
            textBoxName.Text = "";
            textBoxGroup.Text = "";
            pictureBox.Image = null;
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Выберите фото сотрудника";
            ofd.Filter = "Файлы JPG, PNG|*.jpg;*.png|Все файлы (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox.Image = Image.FromFile(ofd.FileName);
            }
        }

        
    }
}
