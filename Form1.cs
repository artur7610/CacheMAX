using ImageMagick;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;


namespace CacheMAX
{
    public partial class Form1 : Form
    {
        private string RabRoot; 
        private string MaxPath;
        string PictureCatalog; 

        public Form1()
        {
            InitializeComponent();
            //photolist.DoubleBuffered(true);

            if (Directory.Exists(Properties.Settings.Default.copyfolder)==false) 
            {
                Properties.Settings.Default.copyfolder = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                Properties.Settings.Default.Save();
            }
            textBox1.Text = Properties.Settings.Default.copyfolder;
            folderBrowserDialog1.SelectedPath = Properties.Settings.Default.copyfolder;

            userlist.Items.Clear();
            RabRoot = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ONEME";
            if (Directory.Exists(RabRoot) == false) 
            {
                if (DialogResult.OK==MessageBox.Show("Кэш не найден, возможно MAX не установлен")) 
                { 
                    Application.Exit();
                }
            }
            
            foreach (string s in Directory.GetDirectories(RabRoot)) 
            {
                string s1=Path.GetFileName(s);
                if (s1.Substring(0,4)=="user") 
                { 
                    userlist.Items.Add(s1);
                }
            }
            if (userlist.Items.Count > 0) 
            { 
                userlist.SelectedIndex = 0;
            }
            zapolnit();
        }

        Image[] imgs1;
        private bool[] listcheckbox;
        private void zapolnit() 
        {
            
            try
            {
                if (userlist.SelectedIndex >= 0 && userlist.SelectedIndex < userlist.Items.Count)
                {
                    string user = userlist.Items[userlist.SelectedIndex].ToString();
                    MaxPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ONEME\\" + user + "\\files\\scaledImages";

                    if (Directory.Exists(MaxPath) == false)
                    {
                        if (MessageBox.Show("Каталог кеша в папке AppData\\Local\\ONEME не найден") == DialogResult.OK)
                        {
                            Application.Exit();
                        }
                    }

                    if (imgs1 != null && imgs1.Length > 0) { for (int i = 0; i < imgs1.Length; i++) { imgs1[i].Dispose(); } }
                    photolist.Items.Clear();

                    if (checkBox1.Checked)
                    {
                        string[] photos = Directory.GetFiles(MaxPath, "*", SearchOption.AllDirectories);
                        List<string>ls=new List<string>();
                        ls.Clear();
                        foreach (string path in photos) 
                        { 
                            FileInfo fileInfo = new FileInfo(path);
                            string lastModified = fileInfo.LastWriteTime.ToString().Substring(0,10);
                            string calendardate = monthCalendar1.SelectionEnd.ToString().Substring(0,10);
                           
                            if (lastModified == calendardate) 
                            {
                                ls.Add(path);
                                
                            }
                        }
                        listcheckbox = new bool[ls.Count];
                        for (int i = 0; i < ls.Count; i++)
                        {
                            listcheckbox[i]=true;
                        }
                        photolist.Items.AddRange(ls.ToArray());
                    }
                    else
                    {
                        string[] paths = Directory.GetFiles(MaxPath, "*", SearchOption.AllDirectories);
                        listcheckbox = new bool[paths.Length];
                        for (int i = 0; i < paths.Length; i++)
                        {
                            listcheckbox[i] = true;
                        }
                        photolist.Items.AddRange(paths);
                    }
                    
                    
                   
                    imgs1 = new Image[photolist.Items.Count];
                    for (int i = 0; i < photolist.Items.Count; i++) 
                    {
                        imgs1[i] = GetThumbnail(photolist.Items[i].ToString());
                    }

                }
            }
            catch { photolist.Items.Clear(); }
            label_photocount.Text=photolist.Items.Count.ToString()+" фото найдено";
        }


        public static void ConvertWebPToJpg(string webpFilePath, string jpgFilePath)
        {
            try
            {
                using (MagickImage image = new MagickImage(webpFilePath))
                {
                    image.Format = MagickFormat.Jpeg;
                    image.Write(jpgFilePath);
                }
             
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при конвертации: {ex.Message}");
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            PictureCatalog = textBox1.Text + "\\PhotoMAX_" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year;
            if (Directory.Exists(PictureCatalog) == false)
            {
                Directory.CreateDirectory(PictureCatalog);
            }
            int y = 0;

            for (int i = 0; i < photolist.Items.Count; i++)
            {
                if (listcheckbox[i])
                {
                    y++;
                    string number1 = "";
                    string lastModified="";
                    string pathfile = photolist.Items[i].ToString();

                    
                    if (checkBox_YYYYMMDD.Checked) {
                        FileInfo fileInfo = new FileInfo(pathfile);
                        lastModified = " "+fileInfo.LastWriteTime.Year.ToString() + "." + fileInfo.LastWriteTime.Month.ToString("D2") + "." + fileInfo.LastWriteTime.Day.ToString("D2"); //fileInfo.LastWriteTime.ToString().Substring(0, 10);                                                                                                                                                  
                    }
                    if (checkBox_number.Checked) 
                    {
                        string dec1 = "D" + (photolist.Items.Count.ToString().Length+1).ToString();
                        number1 =y.ToString(dec1)+" "; 
                    }

                    string outputfile = PictureCatalog + "\\"+ number1 + Path.GetFileName(photolist.Items[i].ToString())+lastModified + ".jpg";

                    ConvertWebPToJpg(pathfile, outputfile);
                }
            }
            //MessageBox.Show("Скопировано "+y.ToString()+" фото");
            try
            {
                Process.Start(PictureCatalog);
            }
            catch (Exception win32Exception)
            {
                MessageBox.Show(win32Exception.Message);
            }
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            zapolnit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            zapolnit();
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            zapolnit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] photos = Directory.GetDirectories(MaxPath);
            foreach (string path in photos)
            {
                Directory.Delete(path, true);
            }
            photolist.Items.Clear();
            label_photocount.Text = photolist.Items.Count.ToString() + " фото найдено";
        }

        private void photolist_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index >= 0)
            {
                e.DrawBackground(); // Рисуем стандартный фон

                // Рисуем чередующийся фон, если элемент НЕ в фокусе
                if ((e.State & DrawItemState.Focus) != DrawItemState.Focus) //изменил условие
                {
                    if (e.Index % 2 == 0)
                    {
                        e.Graphics.FillRectangle(Brushes.LightGreen, e.Bounds);
                    }
                    else
                    {
                        e.Graphics.FillRectangle(Brushes.White, e.Bounds);
                    }
                }
                // Рисуем прямоугольник фокуса (если он нужен)
                if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && (e.State & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect)
                {
                    e.DrawFocusRectangle();
                }
                Rectangle img1 = new Rectangle(new Point(e.Bounds.X + 40, e.Bounds.Y + 3), new Size(imgs1[e.Index].Width - 6, imgs1[e.Index].Height - 6));
                e.Graphics.DrawImage(imgs1[e.Index], img1);
                if (listcheckbox[e.Index])
                {
                    e.Graphics.DrawImage(Properties.Resources._checked, (float)e.Bounds.Location.X + 5, (float)e.Bounds.Location.Y + (photolist.ItemHeight / 2) - 10, 24f, 24f);
                }
                else { e.Graphics.DrawImage(Properties.Resources._unchecked, (float)e.Bounds.Location.X + 5, (float)e.Bounds.Location.Y + (photolist.ItemHeight / 2) - 10, 24f, 24f); }
                e.Graphics.DrawString(Path.GetFileName(photolist.Items[e.Index].ToString()), photolist.Font, new SolidBrush(photolist.ForeColor), new Point(e.Bounds.X + img1.Width + 60, e.Bounds.Y + 20));
            }
        }

        //private void photolist_DrawItem(object sender, DrawItemEventArgs e)
        //{
        //    if (e.Index >= 0)
        //    {
        //        e.DrawBackground(); // Рисуем стандартный фон

        //        Bitmap buff = new Bitmap(e.Bounds.Width, e.Bounds.Height);
        //        Graphics g = Graphics.FromImage(buff);

        //        // Рисуем чередующийся фон, если элемент НЕ в фокусе
        //        if ((e.State & DrawItemState.Focus) != DrawItemState.Focus) //изменил условие
        //        {
        //            if (e.Index % 2 == 0)
        //            {
        //                g.FillRectangle(Brushes.LightGreen, new RectangleF(0, 0, e.Bounds.Width, e.Bounds.Height));
        //            }
        //            else
        //            {
        //                g.FillRectangle(Brushes.White, new RectangleF(0, 0, e.Bounds.Width, e.Bounds.Height));
        //            }
        //        }
        //        else { g.FillRectangle(Brushes.White, new RectangleF(0, 0, e.Bounds.Width, e.Bounds.Height)); }

        //        // Рисуем прямоугольник фокуса (если он нужен)
        //        if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && (e.State & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect) 
        //        {
        //            e.DrawFocusRectangle();
        //            g.FillRectangle(SystemBrushes.ActiveCaption, new RectangleF(0, 0, e.Bounds.Width, e.Bounds.Height));
        //        }
        //        Rectangle img1 = new Rectangle(new Point(40, 3), new Size(imgs1[e.Index].Width - 6, imgs1[e.Index].Height - 6));
        //        g.DrawImage(imgs1[e.Index], img1);
        //        if (listcheckbox[e.Index])
        //        {
        //            g.DrawImage(Properties.Resources._checked, 5, (photolist.ItemHeight / 2) - 10, 24f, 24f);
        //        }
        //        else {
        //            g.DrawImage(Properties.Resources._unchecked, 5, (photolist.ItemHeight / 2) - 10, 24f, 24f);
        //        }

        //        g.DrawString(Path.GetFileName(photolist.Items[e.Index].ToString()), photolist.Font, Brushes.Black, new Point(img1.Width + 60, 20));

        //        e.Graphics.DrawImage(buff,e.Bounds);

        //        g.Dispose();
        //        buff.Dispose();
        //    }
        //}


        private void photolist_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        public Image GetThumbnail(string path)
        {
            Image Thumbnail;
            try
            {
                using (MagickImage image = new MagickImage(path))
                {
                    using (var memStream = new MemoryStream()) 
                    {
                        image.Format = MagickFormat.Jpeg;

                        decimal dl = (decimal)image.Width / (decimal)image.Height;
                        decimal wi1 = (decimal)photolist.ItemHeight * dl;
                        
                        Size thumbsize = GetResizeImg(new Size((int)image.Width, (int)image.Height), new Size((int)wi1, photolist.ItemHeight),100, false);
                        
                        image.Thumbnail((uint)thumbsize.Width, (uint)thumbsize.Height);
                        image.Write(memStream);
                        Thumbnail= new System.Drawing.Bitmap(memStream);
                    }
                }
            }
            catch
            {
                Thumbnail = new Bitmap(10, 10);

            }

            return Thumbnail;

        }

        public static Size GetResizeImg(Size input_size, Size rectangle_size, decimal mashtab, bool obrezka)
        {
            decimal masht = mashtab / 100;
            Size RazmerBumagi = rectangle_size;
            Size RazmerPhoto = input_size;
            decimal vWidth = 0; decimal vHight = 0;

            decimal coef_widthXhight = Convert.ToDecimal(RazmerPhoto.Width) / Convert.ToDecimal(RazmerPhoto.Height);
            vWidth = RazmerBumagi.Width;
            vHight = RazmerBumagi.Width / coef_widthXhight;

            if (obrezka)
            {
                if (vHight < RazmerBumagi.Height)
                {

                    vHight = RazmerBumagi.Height;
                    vWidth = vHight * coef_widthXhight;
                }
            }
            else        //вместить
            {
                if (vHight > RazmerBumagi.Height)
                {
                    vHight = RazmerBumagi.Height;
                    vWidth = RazmerBumagi.Height * coef_widthXhight;
                }
            }
            Size ItogSize = new Size((int)(vWidth * masht), (int)(vHight * masht));

            return ItogSize;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == folderBrowserDialog1.ShowDialog()) 
            {
                if (Directory.Exists(folderBrowserDialog1.SelectedPath)) 
                {
                    textBox1.Text = folderBrowserDialog1.SelectedPath;
                    Properties.Settings.Default.copyfolder = folderBrowserDialog1.SelectedPath; 
                    Properties.Settings.Default.Save();
                }
            }
        }

        private void photolist_MouseDown(object sender, MouseEventArgs e)
        {
            // Получаем индекс элемента, на который кликнули мышью
            int index = photolist.IndexFromPoint(e.Location);

            // Проверяем, что клик был сделан на каком-то элементе, а не на пустой области
            if (index != ListBox.NoMatches)
            {
                // Получаем значение элемента
                //string clickedItem = photolist.Items[index].ToString();

                //// Выводим информацию, или выполняем нужные действия
                //MessageBox.Show($"Кликнули на элемент с индексом: {index} и значением: {clickedItem}");
                listcheckbox[index] = !listcheckbox[index];

                Rectangle itemRect = photolist.GetItemRectangle(index);

                // **Перерисовываем только этот прямоугольник**
                photolist.Invalidate(itemRect);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listcheckbox.Length; i++)
            {
                listcheckbox[i] = true;
            }
            photolist.Invalidate();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listcheckbox.Length; i++)
            {
                listcheckbox[i] = false;
            }
            photolist.Invalidate();
        }

        private void buttonupdate_Click(object sender, EventArgs e)
        {
            zapolnit();
        }
    }
    //public static class ControlExtensions
    //{
    //    public static void DoubleBuffered(this Control control, bool enable)
    //    {
    //        var method = typeof(Control).GetMethod("SetStyle", BindingFlags.Instance | BindingFlags.NonPublic);
    //        method.Invoke(control, new object[] { ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, enable });
    //    }
    //}
}
