using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using gdidrop.Properties;

namespace gdidrop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            images = new Image[]
            {
                Resources.working_1,
                Resources.working_2,
                Resources.working_1,
                Resources.working_3
            };
            idleImage = Resources.idle;
        }

        private Image idleImage;
        private Image[] images;
        private int animationFrame;
        private bool inProgress;

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = !inProgress && GetDroppedCue(e.Data) != null
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            if (inProgress)
                return;

            string filename = GetDroppedCue(e.Data);
            if (filename == null)
                return;

            var threadData = new ThreadDto { cueFileInfo = new FileInfo(filename) };
            progressBar1.Maximum = 99;
            progressBar1.Value = 0;
            animationFrame = 0;
            inProgress = true;

            var worker = new Thread(DoConversion)
            {
                Priority = ThreadPriority.Lowest,
                Name = "Converter"
            };
            try
            {
                worker.Start(threadData);
            }
            catch
            {
                inProgress = false;
                throw;
            }
        }

        private static string GetDroppedCue(IDataObject data)
        {
            var files = data?.GetData(DataFormats.FileDrop) as string[];
            return files != null && files.Length == 1 && CommandLine.IsCuePath(files[0])
                ? files[0]
                : null;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (inProgress && (e.CloseReason == CloseReason.UserClosing || e.CloseReason == CloseReason.None))
                e.Cancel = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (inProgress)
            {
                int frame = animationFrame % images.Length;
                pictureBox1.BackgroundImage = images[frame];
                animationFrame = frame + 1;
            }
            else
            {
                if (animationFrame != 0)
                {
                    pictureBox1.BackgroundImage = idleImage;
                    animationFrame = 0;
                }
            }
        }

        public class ThreadDto
        {
            public FileInfo cueFileInfo;
        }

        public void DoConversion(object threadDto)
        {
            var dto = (ThreadDto)threadDto;
            if (!formLoaded)
            {
                GdiConverter.Convert(dto.cueFileInfo);
                return;
            }

            Exception error = null;
            try
            {
                GdiConverter.Convert(dto.cueFileInfo, (completed, total) =>
                    PostToForm(delegate
                    {
                        progressBar1.Maximum = total;
                        progressBar1.Value = completed;
                    }));
            }
            catch (Exception ex)
            {
                error = ex;
            }

            PostToForm(delegate
            {
                inProgress = false;
                if (error == null)
                {
                    MessageBox.Show(this, "Operation Completed!", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(this, "ERROR: " + error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });
        }

        private void PostToForm(MethodInvoker callback)
        {
            if (IsDisposed || Disposing)
                return;

            try
            {
                BeginInvoke(callback);
            }
            catch (InvalidOperationException) when (IsDisposed || Disposing || !IsHandleCreated)
            {
                // A forced shutdown can destroy the handle while the worker is finishing.
            }
        }

        private bool mouseDown;
        private Point lastLocation;
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            mouseDown = true;
            lastLocation = e.Location;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDown)
            {
                this.Location = new Point(
                    (this.Location.X - lastLocation.X) + e.X, (this.Location.Y - lastLocation.Y) + e.Y);

                this.Update();
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDown = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private bool formLoaded = false;

        private void Form1_Load(object sender, EventArgs e)
        {

            formLoaded = true;
        }
    }
}
