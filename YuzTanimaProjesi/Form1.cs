using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace YuzTanimaProjesi
{
    public partial class Form1 : Form
    {
        private VideoCapture capture;
        private CascadeClassifier faceDetector;
        private bool isCapturing = false;

        private LBPHFaceRecognizer recognizer;

        private List<Image<Gray, byte>> trainingImages = new List<Image<Gray, byte>>();
        private List<int> trainingLabels = new List<int>();

        private Dictionary<int, string> labelsMap = new Dictionary<int, string>();
        private int labelCounter = 0;
        private bool isTrained = false;

        private readonly string modelPath = @"D:\yuzModeli.yml";
        private readonly string labelsPath = @"D:\labelsMap.json";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            capture = new VideoCapture(0);
            faceDetector = new CascadeClassifier("haarcascade_frontalface_default.xml");
            isCapturing = true;
            timer1.Start();

            // TextBox tasarımı
            txtAd.BorderStyle = BorderStyle.None;
            Panel underline = new Panel();
            underline.Height = 2;
            underline.Width = txtAd.Width;
            underline.BackColor = Color.DodgerBlue;
            underline.Location = new Point(txtAd.Left, txtAd.Bottom - 1);
            this.Controls.Add(underline);









            recognizer = new LBPHFaceRecognizer();

            // Modeli yükle
            if (File.Exists(modelPath) && new FileInfo(modelPath).Length > 0)
            {
                recognizer.Read(modelPath);
                isTrained = true;
                MessageBox.Show("Model başarıyla yüklendi!");
            }

            // labelsMap'i yükle
            if (File.Exists(labelsPath))
            {
                labelsMap = JsonConvert.DeserializeObject<Dictionary<int, string>>(File.ReadAllText(labelsPath));
                if (labelsMap != null && labelsMap.Count > 0)
                    labelCounter = labelsMap.Keys.Max();
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            capture = new VideoCapture(0);
            faceDetector = new CascadeClassifier("haarcascade_frontalface_default.xml");
            isCapturing = true;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (capture != null && isCapturing)
            {
                using (Mat frame = capture.QueryFrame())
                {
                    if (frame != null)
                    {
                        Image<Bgr, byte> image = frame.ToImage<Bgr, byte>();
                        Image<Gray, byte> grayImage = image.Convert<Gray, byte>();
                        Rectangle[] faces = faceDetector.DetectMultiScale(grayImage, 1.1, 10, Size.Empty);

                        foreach (var face in faces)
                        {
                            image.Draw(face, new Bgr(Color.Red), 3);

                            if (isTrained)
                            {
                                Image<Gray, byte> faceToRecognize = grayImage.Copy(face).Resize(100, 100, Inter.Cubic);
                                var result = recognizer.Predict(faceToRecognize);

                                string name = "Bilinmiyor";
                                if (result.Distance < 100 && labelsMap.ContainsKey(result.Label))
                                    name = labelsMap[result.Label];

                                string text = $"The name of the person I saw : {name} (Mesafe: {result.Distance:F0})";
                                image.Draw(text, new Point(face.X - 10, face.Y - 20), FontFace.HersheyComplex, 0.5, new Bgr(Color.Red));
                            }
                        }

                        picCamera.Image = image.ToBitmap();
                    }
                }
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            isCapturing = false;
            timer1.Stop();
            capture?.Dispose();
        }

        private void btnYuzEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAd.Text))
            {
                MessageBox.Show("Lütfen bir isim girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (capture == null) return;

            using (Mat frame = capture.QueryFrame())
            {
                if (frame != null)
                {
                    Image<Bgr, byte> image = frame.ToImage<Bgr, byte>();
                    Image<Gray, byte> grayImage = image.Convert<Gray, byte>();
                    Rectangle[] faces = faceDetector.DetectMultiScale(grayImage, 1.1, 10, Size.Empty);

                    if (faces.Length == 1)
                    {
                        Image<Gray, byte> croppedFace = grayImage.Copy(faces[0]).Resize(100, 100, Inter.Cubic);

                        int id;
                        if (!labelsMap.ContainsValue(txtAd.Text))
                        {
                            labelCounter++;
                            id = labelCounter;
                            labelsMap.Add(id, txtAd.Text);
                        }
                        else
                        {
                            id = labelsMap.First(kv => kv.Value == txtAd.Text).Key;
                        }

                        trainingImages.Add(croppedFace);
                        trainingLabels.Add(id);

                        MessageBox.Show($"'{txtAd.Text}' için yüz örneği eklendi. (ID: {id})", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (faces.Length > 1)
                    {
                        MessageBox.Show("Lütfen kamerada sadece 1 yüz olduğundan emin olun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Kamerada yüz bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void btnEgit_Click(object sender, EventArgs e)
        {
            if (trainingImages.Count == 0)
            {
                MessageBox.Show("Eğitilecek yüz örneği yok.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VectorOfMat vm = new VectorOfMat();
            foreach (var img in trainingImages)
                vm.Push(img.Mat);

            recognizer.Train(vm, new VectorOfInt(trainingLabels.ToArray()));

            recognizer.Write(modelPath); // modeli kaydet
            File.WriteAllText(labelsPath, JsonConvert.SerializeObject(labelsMap)); // labelsMap'i kaydet

            isTrained = true;

            MessageBox.Show("Model başarıyla eğitildi ve kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
