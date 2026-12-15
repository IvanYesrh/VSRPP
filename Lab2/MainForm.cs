using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Lab2
{
    public partial class MainForm : Form
    {
        private string _overlayText = "Привет, мир!";
        private Font _overlayFont = new Font("Arial", 24, FontStyle.Bold);
        private Color _overlayColor = Color.Red;
        private bool _showText = true;
        private string _currentFilePath = "";

        public MainForm()
        {
            InitializeComponent();
        }

        // --- ФАЙЛ ---

        private void menuOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                    _currentFilePath = openFileDialog1.FileName;
                    this.Text = "Графический редактор - " + System.IO.Path.GetFileName(_currentFilePath);
                    pictureBox1.Invalidate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuSaveAs_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Нет изображения для сохранения.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Сохраняем не исходник, а итоговую композицию PictureBox: изображение
                    // в масштабе Zoom, цвет полей и надпись в тех же координатах, что на экране.
                    using (Bitmap bmp = RenderPictureBox())
                    {
                        // Сохраняем в зависимости от расширения
                        string ext = System.IO.Path.GetExtension(saveFileDialog1.FileName).ToLowerInvariant();
                        if (ext == ".jpg" || ext == ".jpeg")
                            bmp.Save(saveFileDialog1.FileName, ImageFormat.Jpeg);
                        else if (ext == ".png")
                            bmp.Save(saveFileDialog1.FileName, ImageFormat.Png);
                        else if (ext == ".bmp")
                            bmp.Save(saveFileDialog1.FileName, ImageFormat.Bmp);
                        else
                            bmp.Save(saveFileDialog1.FileName); // по умолчанию
                    }

                    MessageBox.Show("Файл сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- ВИД ---

        private void menuChangeBg_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                // Меняем цвет и у формы, и у PictureBox
                this.BackColor = colorDialog1.Color;
                pictureBox1.BackColor = colorDialog1.Color;
            }
        }

        private void menuToggleText_Click(object sender, EventArgs e)
        {
            _showText = !_showText;
            menuToggleText.Checked = _showText;
            pictureBox1.Invalidate(); // Перерисовать
        }

        // --- ТЕКСТ ---

        private void menuSetText_Click(object sender, EventArgs e)
        {
            using (var inputForm = new TextInputForm(_overlayText))
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    _overlayText = inputForm.InputText;
                    pictureBox1.Invalidate();
                }
            }
        }

        private void menuSetFont_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                _overlayFont = fontDialog1.Font;
                pictureBox1.Invalidate();
            }
        }

        private void menuSetTextColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                _overlayColor = colorDialog1.Color;
                pictureBox1.Invalidate();
            }
        }

        // --- ВАРИАНТ 4: ФИЛЬТРЫ ---

        private void menuGrayFilter_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Сначала загрузите изображение.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Bitmap original = new Bitmap(pictureBox1.Image);
                Bitmap grayImage = new Bitmap(original.Width, original.Height);

                using (Graphics g = Graphics.FromImage(grayImage))
                {
                    // Матрица цветов для оттенков серого
                    ColorMatrix colorMatrix = new ColorMatrix(
                        new float[][]
                        {
                            new float[] {.3f, .3f, .3f, 0, 0},
                            new float[] {.59f, .59f, .59f, 0, 0},
                            new float[] {.11f, .11f, .11f, 0, 0},
                            new float[] {0, 0, 0, 1, 0},
                            new float[] {0, 0, 0, 0, 1}
                        });

                    ImageAttributes attributes = new ImageAttributes();
                    attributes.SetColorMatrix(colorMatrix);

                    g.DrawImage(original, new Rectangle(0, 0, original.Width, original.Height),
                        0, 0, original.Width, original.Height, GraphicsUnit.Pixel, attributes);
                }

                pictureBox1.Image = grayImage;
                pictureBox1.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при применении фильтра: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- ОТРИСОВКА ТЕКСТА ПОВЕРХ ИЗОБРАЖЕНИЯ ---

        private Bitmap RenderPictureBox()
        {
            Size canvasSize = pictureBox1.ClientSize;
            if (canvasSize.Width <= 0 || canvasSize.Height <= 0)
                throw new InvalidOperationException("Область изображения имеет нулевой размер.");

            var result = new Bitmap(canvasSize.Width, canvasSize.Height, PixelFormat.Format32bppArgb);
            try
            {
                // DrawString использует DPI Graphics при преобразовании размера шрифта из пунктов
                // в пиксели. Берем DPI PictureBox, чтобы итоговый шрифт имел экранный размер.
                using (Graphics controlGraphics = pictureBox1.CreateGraphics())
                    result.SetResolution(controlGraphics.DpiX, controlGraphics.DpiY);

                using (Graphics graphics = Graphics.FromImage(result))
                {
                    graphics.Clear(pictureBox1.BackColor);

                    if (pictureBox1.Image != null)
                    {
                        Rectangle imageBounds = GetZoomImageBounds(pictureBox1.Image.Size, canvasSize);
                        graphics.DrawImage(pictureBox1.Image, imageBounds);
                    }

                    DrawOverlayText(graphics);
                }

                return result;
            }
            catch
            {
                result.Dispose();
                throw;
            }
        }

        private static Rectangle GetZoomImageBounds(Size imageSize, Size canvasSize)
        {
            float scale = Math.Min(
                (float)canvasSize.Width / imageSize.Width,
                (float)canvasSize.Height / imageSize.Height);
            int width = Math.Max(1, (int)(imageSize.Width * scale));
            int height = Math.Max(1, (int)(imageSize.Height * scale));

            return new Rectangle(
                (canvasSize.Width - width) / 2,
                (canvasSize.Height - height) / 2,
                width,
                height);
        }

        private void DrawOverlayText(Graphics graphics)
        {
            if (_showText && !string.IsNullOrEmpty(_overlayText))
            {
                using (Brush brush = new SolidBrush(_overlayColor))
                {
                    // Позиция совпадает с pictureBox1_Paint.
                    graphics.DrawString(_overlayText, _overlayFont, brush, 20, 20);
                }
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            DrawOverlayText(e.Graphics);
        }
    }
}
