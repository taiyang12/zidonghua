using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPro.Dialog
{
    public class ImgMessageBox : Form
    {
        public static DialogResult Show(string text, string caption, Image image = null)
        {
            using (var form = new ImgMessageBox())
            {
                form.Text = caption;
                form.SetContent(text, image);
                return form.ShowDialog(); // 返回DialogResult（OK或Cancel）
            }
        }

        private void SetContent(string text, Image image)
        {
            // 设置窗体样式
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(400, 300); // 基础尺寸

            // 先添加底部按钮容器（确保底部空间被优先预留）
            var buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(10, 0, 10, 0)
            };
            this.Controls.Add(buttonPanel);

            // 再添加顶部文字标签（预留顶部空间）
            var textLabel = new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(10),
                Height = 40 // 文字区域高度
            };
            this.Controls.Add(textLabel);

            // 最后添加图片容器（填充剩余中间空间）
            if (image != null)
            {
                var pictureContainer = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(10),
                    BackColor = Color.LightGray // 方便观察边界
                };
                this.Controls.Add(pictureContainer);

                var pictureBox = new PictureBox
                {
                    Image = image,
                    SizeMode = PictureBoxSizeMode.Zoom, // 保持比例缩放
                    Dock = DockStyle.Fill,
                    BorderStyle = BorderStyle.FixedSingle
                };
                pictureContainer.Controls.Add(pictureBox);
            }

            // 添加确认按钮
            var okButton = new Button
            {
                Text = "确定",
                Width = 80,
                Dock = DockStyle.Right,
                Margin = new Padding(0, 0, 10, 0),
                DialogResult = DialogResult.OK
            };
            okButton.Click += (s, e) => this.Close();
            buttonPanel.Controls.Add(okButton);

            // 添加取消按钮
            var cancelButton = new Button
            {
                Text = "取消",
                Width = 80,
                Dock = DockStyle.Right,
                DialogResult = DialogResult.Cancel
            };
            cancelButton.Click += (s, e) => this.Close();
            buttonPanel.Controls.Add(cancelButton);

            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
        }
    }
}