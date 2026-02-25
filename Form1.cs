using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace detecção_de_rostos
{
    public partial class Form1 : Form
    {
        // variaveis publicas / public variables
        VideoCapture cam; // incia variavel para iniciar a camera / variable to star webcam
        CascadeClassifier face; // variavel para identificar rostos / variable for identifying faces
        Mat frame = new Mat(); // armazenar o frame da camera / Stores frame from webcam
        Mat gray = new Mat(); // armazena o frame da camera em preto e branco / Stores the frame from camera in black and white

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            face = new CascadeClassifier("haarcascade_frontalface_alt_tree.xml"); // passando o algoritimo para de identificar rostos para o programa
                                                                                  // sending the algorithm to identifying faces to program
            cam = new VideoCapture(0);// iniciando a camera / starting webcam

            Task.Run(() => Webcam()); // faz a função webcam rodar separadamente / make the function run separately
        }

        void Webcam() // função para exibir a camera / function to display the camera
        {
            while (true) // loop infinito para sempre aparecer a camera / itenfini loop that displays the camera image continuously.
            {
                cam.Read(frame);// adiciona o frame da camera no frame que sera exibido // add the frame from the camera on picture box

                if (frame.Empty())
                {
                    continue;// se tiver frame continue / if have frame continue
                }

                Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);// converte o frame atual em preto e branco / convert current frame in black and white

                var faces = face.DetectMultiScale(gray, 1.1, 3);// adiciona todos os rostos da lista em uma variavel / add all faces list in one variable

                for (int i = 0; i < faces.Length; i++)// percorro a lista de rostos / I walk the face list
                {
                    Cv2.Rectangle(frame, faces[i], Scalar.Green, 4);// quando ver um rosto desenha um retangulo por ele / if see a face, Drawing rectangle around the face
                }

                Bitmap bmp = BitmapConverter.ToBitmap(frame);// converter a imagem para bitmap / convert the image to bitmap

                pictureBox1.Image = bmp;// atualiza a imagem atual da picture box para o frame de bitmap convertido / update current image from picture box to frame of bitmap converted
            }
        }
    }
}
