using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prac7
{
    public partial class Form1 : Form
    {
        private Point PreviousPoint, point; //Точка до перемещения курсора мыши и текущая точка 
        private Bitmap bmp;
        private Bitmap originalBmp; //сохраняем оригинальное изображение
        private Pen blackPen;
        private Graphics g;
        
        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            blackPen = new Pen(Color.Black, 4); //подготавливаем перо для рисования         
        }


        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog(); //описываем и порождаем объект dialog класса OpenFileDialog 
            //задаем расширения файлов  
            dialog.Filter = "Image files (*.BMP, *.JPG, *.GIF, *.TIF, *.PNG, *.ICO, *.EMF, *.WMF)| *.bmp; *.jpg; *.gif; *.tif; *.png; *.ico; *.emf; *.wmf";
            if (dialog.ShowDialog() == DialogResult.OK)//вызываем диалоговое окно и проверяем выбран ли файл 
            {
                Image image = Image.FromFile(dialog.FileName); //Загружаем в image изображение из выбранного файла 
                int width = image.Width;
                int height = image.Height;
                pictureBox1.Width = width;
                pictureBox1.Height = height;
                
                bmp = new Bitmap(image, width, height); //создаем и загружаем из image изображение в форматье bmp 
                originalBmp = new Bitmap(bmp); //сохраняем копию оригинального изображения

                pictureBox1.Image = bmp; //записываем изображение в формате bmp в pictureBox1                
                g = Graphics.FromImage(pictureBox1.Image);
            }
        }
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        { // обработчик события нажатия кнопки на мыши 
            // записываем в предыдущую точку (PreviousPoint) текущие координаты 
            PreviousPoint.X = e.X;
            PreviousPoint.Y = e.Y;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog savedialog = new SaveFileDialog();//описываем и порождаем объект savedialog  
            //задаем свойства для savedialog 
            savedialog.Title = "Сохранить картинку как ...";
            savedialog.OverwritePrompt = true;
            savedialog.CheckPathExists = true;
            savedialog.Filter = "Bitmap File(*.bmp)|*.bmp|" + "GIF File(*.gif)|*.gif|" +
                "JPEG File(*.jpg)|*.jpg|" +
                "TIF File(*.tif)|*.tif|" + "PNG File(*.png)|*.png";
            savedialog.ShowHelp = true;

            if (savedialog.ShowDialog() == DialogResult.OK)//вызываем диалоговое окно и проверяем задано ли имя файла 
            {
                // в строку fileName записываем указанный в savedialog полный путь к файлу                 
                string fileName = savedialog.FileName;
                // Убираем из имени три последних символа (расширение файла)                 
                string strFilExtn = fileName.Remove(0, fileName.Length - 3);
                // Сохраняем файл в нужном формате и с нужным расширением                 
                switch (strFilExtn)
                {
                    case "bmp": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Bmp); break;
                    case "jpg": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Jpeg); break;
                    case "gif": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Gif); break;
                    case "tif": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Tiff); break;
                    case "png": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Png); break;
                    default: break;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (bmp == null) return;
            
            for (int i = 0; i < bmp.Width; i++)
                for (int j = 0; j < bmp.Height; j++)
                {
                    int R = bmp.GetPixel(i, j).R; //извлекаем в R значение красного цвета в текущей точке 
                    int G = bmp.GetPixel(i, j).G; //извлекаем в G значение зеленого цвета в текущей точке 
                    int B = bmp.GetPixel(i, j).B; //извлекаем в B значение синего цвета в текущей точке 
                    int Gray = (R + G + B) / 3; // высчитываем среденее арифметическое трех каналов 
                    Color p = Color.FromArgb(255, Gray, Gray, Gray); //переводим int в значение цвета. 255 - показывает степень прозрачности. остальные значения одинаковы для трех каналов R,G,B 
                    bmp.SetPixel(i, j, p);
                }
            Refresh();
        }

        // Задача 7: Ромб
        private void button4_Click(object sender, EventArgs e)
        {
            if (bmp == null) return;
            bmp = new Bitmap(originalBmp);
            
            int width = bmp.Width;
            int height = bmp.Height;
            int centerX = width / 2;
            int centerY = height / 2;
            
            for (int i = 0; i < width; i++)
                for (int j = 0; j < height; j++)
                {
                    int dx = Math.Abs(i - centerX);
                    int dy = Math.Abs(j - centerY);
                    
                    bool insideDiamond = (dx + dy) <= Math.Min(centerX, centerY);
                    
                    if (insideDiamond)
                    {
                        bmp.SetPixel(i, j, Color.Green);
                    }
                    else
                    {
                        Color c = bmp.GetPixel(i, j);
                        int gray = (c.R + c.G + c.B) / 3;
                        bmp.SetPixel(i, j, Color.FromArgb(gray, gray, gray));
                    }
                }
            
            pictureBox1.Image = bmp;
            Refresh();
        }

        // Задача 8: Горизонтальные линии для четных строк
        private void button5_Click(object sender, EventArgs e)
        {
            if (bmp == null) return;
            bmp = new Bitmap(originalBmp);
            
            for (int j = 0; j < bmp.Height; j += 2)
                for (int i = 0; i < bmp.Width; i++)
                    bmp.SetPixel(i, j, Color.Black);
            
            pictureBox1.Image = bmp;
            Refresh();
        }

        // Задача 9: Вертикальные линии для нечетных столбцов
        private void button6_Click(object sender, EventArgs e)
        {
            if (bmp == null) return;
            bmp = new Bitmap(originalBmp);
            
            for (int i = 1; i < bmp.Width; i += 2)
                for (int j = 0; j < bmp.Height; j++)
                    bmp.SetPixel(i, j, Color.Black);
            
            pictureBox1.Image = bmp;
            Refresh();
        }

        // Задача 10: Разбивка на четыре части с R, G, B, Gray
        private void button7_Click(object sender, EventArgs e)
        {
            if (bmp == null) return;
            bmp = new Bitmap(originalBmp);
            
            int width = bmp.Width;
            int height = bmp.Height;
            int halfWidth = width / 2;
            int halfHeight = height / 2;
            
            for (int i = 0; i < width; i++)
                for (int j = 0; j < height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    Color newColor;
                    
                    if (i < halfWidth && j < halfHeight)
                    {
                        // Верхний левый: R канал
                        newColor = Color.FromArgb(c.R, 0, 0);
                    }
                    else if (i >= halfWidth && j < halfHeight)
                    {
                        // Верхний правый: G канал
                        newColor = Color.FromArgb(0, c.G, 0);
                    }
                    else if (i < halfWidth && j >= halfHeight)
                    {
                        // Нижний левый: B канал
                        newColor = Color.FromArgb(0, 0, c.B);
                    }
                    else
                    {
                        // Нижний правый: Gray
                        int gray = (c.R + c.G + c.B) / 3;
                        newColor = Color.FromArgb(gray, gray, gray);
                    }
                    
                    bmp.SetPixel(i, j, newColor);
                }
            
            pictureBox1.Image = bmp;
            Refresh();
        }

        // Задача 11: Замена синего цвета на красный
        private void button8_Click(object sender, EventArgs e)
        {
            if (bmp == null) return;
            bmp = new Bitmap(originalBmp);
            
            for (int i = 0; i < bmp.Width; i++)
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    
                    // Если синий канал доминирует (синий цвет)
                    if (c.B > c.R && c.B > c.G)
                    {
                        bmp.SetPixel(i, j, Color.Red);
                    }
                }
            
            pictureBox1.Image = bmp;
            Refresh();
        }

        // Задача 12: Инвертирование изображения в градациях серого в негатив
        private void button9_Click(object sender, EventArgs e)
        {
            if (bmp == null) return;
            bmp = new Bitmap(originalBmp);
            
            // Сначала переводим в градации серого
            for (int i = 0; i < bmp.Width; i++)
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int gray = (c.R + c.G + c.B) / 3;
                    bmp.SetPixel(i, j, Color.FromArgb(gray, gray, gray));
                }
            
            // Затем инвертируем в негатив
            for (int i = 0; i < bmp.Width; i++)
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int inverted = 255 - c.R;
                    bmp.SetPixel(i, j, Color.FromArgb(inverted, inverted, inverted));
                }
            
            pictureBox1.Image = bmp;
            Refresh();
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {//Обработчик события перемещения мыши по pictuteBox1 
            if (e.Button == MouseButtons.Left) //Проверяем нажата ли левая кнопка мыши 
            {   //запоминаем в point текущее положение курсора мыши                
                point.X = e.X;
                point.Y = e.Y;

                //соеденяем линией предыдущую точку с текущей 
                g.DrawLine(blackPen, PreviousPoint, point);

                //текущее положение курсора мыши сохраняем в PreviousPoint 
                PreviousPoint.X = point.X;
                PreviousPoint.Y = point.Y;
                pictureBox1.Invalidate();//Принудительно вызываем переррисовку pictureBox1 
            }
        }
    }
}
