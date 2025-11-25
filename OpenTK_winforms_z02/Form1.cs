using System;

using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace OpenTK_winforms_z02
{
    public partial class Form1 : Form
    {

        //Stări de control cameră.
        private int eyePosX, eyePosY, eyePosZ;


        private Point mousePos;
        private float camDepth;

        //Stări de control mouse.
        private bool statusControlMouse2D, statusControlMouse3D, statusMouseDown;

        //Stări de control axe de coordonate.
        private bool statusControlAxe;

        //Stări de control iluminare.
        private bool lightON;
        private bool lightON_0;
        private bool lightON_1;
        private bool lightON_2;

        //Stări de control obiecte 3D.
        private string statusCube;
        private string currentObject = "NONE";
        private bool useSmoothShading = true;
        
        //Stări material.
        private float[] matAmbient = new float[] { 0.2f, 0.2f, 0.2f, 1.0f };
        private float[] matDiffuse = new float[] { 0.8f, 0.8f, 0.8f, 1.0f };
        private float[] matSpecular = new float[] { 1.0f, 1.0f, 1.0f, 1.0f };
        private float matShininess = 50.0f;
        private float[] matEmission = new float[] { 0.0f, 0.0f, 0.0f, 1.0f };
        
        //Global ambient light.
        private float[] globalAmbient = new float[] { 0.2f, 0.2f, 0.2f, 1.0f };
        
        //Spotlight parameters.
        private bool isSpotlight = false;
        private float spotCutoff = 45.0f;
        private float spotExponent = 2.0f;
        private float[] spotDirection = new float[] { 0.0f, 0.0f, -1.0f };
        
        //Attenuation parameters.
        private float attenuationConstant = 1.0f;
        private float attenuationLinear = 0.0f;
        private float attenuationQuadratic = 0.0f;
        
        //Fog parameters.
        private bool fogEnabled = false;
        private int fogMode = 0;
        private float fogDensity = 0.35f;
        private float fogStart = 1.0f;
        private float fogEnd = 50.0f;
        private float[] fogColor = new float[] { 0.5f, 0.5f, 0.5f, 1.0f };
        
        //Blending parameters.
        private bool blendingEnabled = false;
        private float alphaValue = 0.5f;
        
        //Additional lights.
        private float[] valuesPosition1 = new float[] { -5.0f, 3.0f, 5.0f, 1.0f };
        private float[] valuesPosition2 = new float[] { 5.0f, -3.0f, 5.0f, 1.0f };
        private float[] valuesDiffuse1 = new float[] { 1.0f, 0.78f, 0.39f, 1.0f }; // RGB(255, 200, 100)
        private float[] valuesDiffuse2 = new float[] { 0.39f, 0.59f, 1.0f, 1.0f }; // RGB(100, 150, 255)



        //Structuri de stocare a vertexurilor și a listelor de vertexuri.
        private int[,] arrVertex = new int[50, 3];         //Stocam matricea de vertexuri; 3 coloane vor reține informația pentru X, Y, Z. Nr. de linii definește nr. de vertexuri.
        private int nVertex;

        private int[] arrQuadsList = new int[100];        //Lista de vertexuri pentru construirea cubului prin intermediul quadurilor. Ne bazăm pe lista de vertexuri.
        private int nQuadsList;

        private int[] arrTrianglesList = new int[100];    //Lista de vertexuri pentru construirea cubului prin intermediul triunghiurilor. Ne bazăm pe lista de vertexuri.
        private int nTrianglesList;

        //Fișiere de in/out pentru manipularea vertexurilor.
        private string fileVertex = "vertexList.txt";
        private string fileQList = "quadsVertexList.txt";
        private string fileTList = "trianglesVertexList.txt";



        //Dim valuesAmbientTemplate0() As Single = {255, 0, 0, 1.0}      //Valori alternative ambientale(lumină colorată)
        //# SET 1
        private float[] valuesAmbientTemplate0 = new float[] { 0.1f, 0.1f, 0.1f, 1.0f };
        private float[] valuesDiffuseTemplate0 = new float[] { 1.0f, 1.0f, 1.0f, 1.0f };
        private float[] valuesSpecularTemplate0 = new float[] { 0.1f, 0.1f, 0.1f, 1.0f };
        private float[] valuesPositionTemplate0 = new float[] { 0.0f, 0.0f, 5.0f, 1.0f };
        //# SET 2
        //private float[] valuesAmbientTemplate0 = new float[] { 0.2f, 0.2f, 0.2f, 1.0f };
        //private float[] valuesDiffuseTemplate0 = new float[] { 1.0f, 1.0f, 1.0f, 1.0f };
        //private float[] valuesSpecularTemplate0 = new float[] { 1.0f, 1.0f, 1.0f, 1.0f };
        //private float[] valuesPositionTemplate0 = new float[] { 1.0f, 1.0f, 1.0f, 0.0f };

        private float[] valuesAmbient0 = new float[4];
        private float[] valuesDiffuse0 = new float[4];
        private float[] valuesSpecular0 = new float[4];
        private float[] valuesPosition0 = new float[4];


        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   ON_LOAD
        public Form1() {
            InitializeComponent();

            /// TODO:
            /// În fișierul <Form1.Designer.cs>, la linia 26 înlocuiți conțînutul original cu linia de mai jos:
            ///         this.GlControl1 = new OpenTK.GLControl(new OpenTK.Graphics.GraphicsMode(32, 24, 0, 8));
            /// Acest mod de inițializare va activa antialiasing-ul (multisampling MSAA la 8x).
            /// ATENTȚIE!
            /// Veți pierde designerul grafic. Aplicația funcționează dar pentru a putea accesa designerul grafic va trebui să reveniți la constructorul
            /// implicit al controlului OpenTK!
        }

        private void Form1_Load(object sender, EventArgs e) {

            SetupValues();
            SetupWindowGUI();
        }

        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   SETARI INIȚIALE
        private void SetupValues() {
            eyePosX = 100;
            eyePosY = 100;
            eyePosZ = 50;

            camDepth = 1.04f;

            setLight0Values();

            numericXeye.Value = eyePosX;
            numericYeye.Value = eyePosY;
            numericZeye.Value = eyePosZ;
        }


        private void SetupWindowGUI() {

            setControlMouse2D(false);
            setControlMouse3D(false);

            numericCameraDepth.Value = (int)camDepth;

            setControlAxe(true);

            setCubeStatus("OFF");
            setIlluminationStatus(false);
            setSource0Status(false);

            setTrackLigh0Default();
            setColorAmbientLigh0Default();
            setColorDifuseLigh0Default();
            setColorSpecularLigh0Default();
            
            lightON_1 = false;
            lightON_2 = false;
        }


        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   MANIPULARE VERTEXURI ȘI LISTE DE COORDONATE.
        //Încărcarea coordonatelor vertexurilor și lista de compunere a obiectelor 3D.
        private void loadVertex() {

            //Testăm dacă fișierul există
            try {
                StreamReader fileReader = new StreamReader((fileVertex));
                nVertex = Convert.ToInt32(fileReader.ReadLine().Trim());
                Console.WriteLine("Vertexuri citite: " + nVertex.ToString());

                string tmpStr = "";
                string[] str = new string[3];
                for (int i = 0; i < nVertex; i++) {
                    tmpStr = fileReader.ReadLine();
                    str = tmpStr.Trim().Split(' ');
                    arrVertex[i, 0] = Convert.ToInt32(str[0].Trim());
                    arrVertex[i, 1] = Convert.ToInt32(str[1].Trim());
                    arrVertex[i, 2] = Convert.ToInt32(str[2].Trim());
                }
                fileReader.Close();

            } catch (Exception) {
                Console.WriteLine("Fisierul cu informații vertex <" + fileVertex + "> nu exista!");
                MessageBox.Show("Fisierul cu informații vertex <" + fileVertex + "> nu exista!");
            }
        }

        private void loadQList() {

            //Testăm dacă fișierul există
            try {
                StreamReader fileReader = new StreamReader(fileQList);

                int tmp;
                string line;
                nQuadsList = 0;

                while ((line = fileReader.ReadLine()) != null) {
                    tmp = Convert.ToInt32(line.Trim());
                    arrQuadsList[nQuadsList] = tmp;
                    nQuadsList++;
                }

                fileReader.Close();
            } catch (Exception) {
                MessageBox.Show("Fisierul cu informații vertex <" + fileQList + "> nu exista!");
            }

        }

        private void loadTList() {

            //Testăm dacă fișierul există
            try {
                StreamReader fileReader = new StreamReader(fileTList);

                int tmp;
                string line;
                nTrianglesList = 0;

                while ((line = fileReader.ReadLine()) != null) {
                    tmp = Convert.ToInt32(line.Trim());
                    arrTrianglesList[nTrianglesList] = tmp;
                    nTrianglesList++;
                }

                fileReader.Close();
            } catch (Exception) {
                MessageBox.Show("Fisierul cu informații vertex <" + fileTList + "> nu exista!");
            }

        }

        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   CONTROL CAMERĂ

        //Controlul camerei după axa X cu spinner numeric (un cadran).
        private void numericXeye_ValueChanged(object sender, EventArgs e) {
            eyePosX = (int)numericXeye.Value;
            GlControl1.Invalidate(); //Forțează redesenarea întregului control OpenGL. Modificările vor fi luate în considerare (actualizare).
        }
        //Controlul camerei după axa Y cu spinner numeric (un cadran).
        private void numericYeye_ValueChanged(object sender, EventArgs e) {
            eyePosY = (int)numericYeye.Value;
            GlControl1.Invalidate(); //Forțează redesenarea întregului control OpenGL. Modificările vor fi luate în considerare (actualizare).
        }
        //Controlul camerei după axa Z cu spinner numeric (un cadran).
        private void numericZeye_ValueChanged(object sender, EventArgs e) {
            eyePosZ = (int)numericZeye.Value;
            GlControl1.Invalidate(); //Forțează redesenarea întregului control OpenGL. Modificările vor fi luate în considerare (actualizare).
        }
        //Controlul adâncimii camerei față de (0,0,0).
        private void numericCameraDepth_ValueChanged(object sender, EventArgs e) {
            camDepth = 1 + ((float)numericCameraDepth.Value) * 0.1f;
            GlControl1.Invalidate();
        }


        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   CONTROL MOUSE
        //Setăm variabila de stare pentru rotația în 2D a mouseului.
        private void setControlMouse2D(bool status) {
            if (status == false) {
                statusControlMouse2D = false;
                btnMouseControl2D.Text = "2D mouse control OFF";
            } else {
                statusControlMouse2D = true;
                btnMouseControl2D.Text = "2D mouse control ON";
            }
        }
        //Setăm variabila de stare pentru rotația în 3D a mouseului.
        private void setControlMouse3D(bool status) {
            if (status == false) {
                statusControlMouse3D = false;
                btnMouseControl3D.Text = "3D mouse control OFF";
            } else {
                statusControlMouse3D = true;
                btnMouseControl3D.Text = "3D mouse control ON";
            }
        }

        //Controlul mișcării setului de coordonate cu ajutorul mouseului (în plan 2D/3D)
        private void btnMouseControl2D_Click(object sender, EventArgs e) {
            if (statusControlMouse2D == true) {
                setControlMouse2D(false);
            } else {
                setControlMouse3D(false);
                setControlMouse2D(true);
            }
        }
        private void btnMouseControl3D_Click(object sender, EventArgs e) {
            if (statusControlMouse3D == true) {
                setControlMouse3D(false);
            } else {
                setControlMouse2D(false);
                setControlMouse3D(true);
            }
        }



        //Mișcarea lumii 3D cu ajutorul mouselui (click'n'drag de mouse).
        private void GlControl1_MouseMove(object sender, MouseEventArgs e) {
            if (statusMouseDown == true) {
                mousePos = new Point(e.X, e.Y);
                GlControl1.Invalidate();     //Forțează redesenarea întregului control OpenGL. Modificările vor fi luate în considerare (actualizare).
            }
        }
        private void GlControl1_MouseDown(object sender, MouseEventArgs e) {
            statusMouseDown = true;
        }
        private void GlControl1_MouseUp(object sender, MouseEventArgs e) {
            statusMouseDown = false;
        }


        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   CONTROL ILUMINARE
        //Setăm variabila de stare pentru iluminare.
        private void setIlluminationStatus(bool status) {
            if (status == false) {
                lightON = false;
                btnLights.Text = "Iluminare OFF";
            } else {
                lightON = true;
                btnLights.Text = "Iluminare ON";
            }
        }

        //Activăm/dezactivăm iluminarea.
        private void btnLights_Click(object sender, EventArgs e) {
            if (lightON == false) {
                setIlluminationStatus(true);
            } else {
                setIlluminationStatus(false);
            }
            GlControl1.Invalidate();
        }

        //Identifică numărul maxim de lumini pentru implementarea curentă a OpenGL.
        private void btnLightsNo_Click(object sender, EventArgs e) {
            int nr = GL.GetInteger(GetPName.MaxLights);
            MessageBox.Show("Nr. maxim de luminii pentru aceasta implementare este <" + nr.ToString() + ">.");
        }

        //Setăm variabila de stare pentru sursa de lumină 0.
        private void setSource0Status(bool status) {
            if (status == false) {
                lightON_0 = false;
                btnLight0.Text = "Sursa 0 OFF";
            } else {
                lightON_0 = true;
                btnLight0.Text = "Sursa 0 ON";
            }
        }

        //Activăm/dezactivăm sursa 0 de iluminare (doar dacă iluminarea este activă).
        private void btnLight0_Click(object sender, EventArgs e) {
            if (lightON == true) {
                if (lightON_0 == false) {
                    setSource0Status(true);
                } else {
                    setSource0Status(false);
                }
                GlControl1.Invalidate();
            }
        }

        //Schimbăm poziția sursei 0 de iluminare după axele XYZ.
        private void setTrackLigh0Default() {
            trackLight0PositionX.Value = (int)valuesPosition0[0];
            trackLight0PositionY.Value = (int)valuesPosition0[1];
            trackLight0PositionZ.Value = (int)valuesPosition0[2];
        }
        private void trackLight0PositionX_Scroll(object sender, EventArgs e) {
            valuesPosition0[0] = trackLight0PositionX.Value;
            GlControl1.Invalidate();
        }
        private void trackLight0PositionY_Scroll(object sender, EventArgs e) {
            valuesPosition0[1] = trackLight0PositionY.Value;
            GlControl1.Invalidate();
        }
        private void trackLight0PositionZ_Scroll(object sender, EventArgs e) {
            valuesPosition0[2] = trackLight0PositionZ.Value;
            GlControl1.Invalidate();
        }

        //Schimbăm culoarea sursei de lumină 0 (ambiental) în domeniul RGB.
        private void setColorAmbientLigh0Default() {
            numericLight0Ambient_Red.Value = (decimal)valuesAmbient0[0];
            numericLight0Ambient_Green.Value = (decimal)valuesAmbient0[1];
            numericLight0Ambient_Blue.Value = (decimal)valuesAmbient0[2];
        }
        private void numericLight0Ambient_Red_ValueChanged(object sender, EventArgs e) {
            valuesAmbient0[0] = (float)numericLight0Ambient_Red.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Ambient_Green_ValueChanged(object sender, EventArgs e) {
            valuesAmbient0[1] = (float)numericLight0Ambient_Green.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Ambient_Blue_ValueChanged(object sender, EventArgs e) {
            valuesAmbient0[2] = (float)numericLight0Ambient_Blue.Value / 100;
            GlControl1.Invalidate();
        }

        //Schimbăm culoarea sursei de lumină 0 (difuză) în domeniul RGB.
        private void setColorDifuseLigh0Default() {
            numericLight0Difuse_Red.Value = (decimal)valuesDiffuse0[0];
            numericLight0Difuse_Green.Value = (decimal)valuesDiffuse0[1];
            numericLight0Difuse_Blue.Value = (decimal)valuesDiffuse0[2];
        }
        private void numericLight0Difuse_Red_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse0[0] = (float)numericLight0Difuse_Red.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Difuse_Green_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse0[1] = (float)numericLight0Difuse_Green.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Difuse_Blue_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse0[2] = (float)numericLight0Difuse_Blue.Value / 100;
            GlControl1.Invalidate();
        }

        //Schimbăm culoarea sursei de lumină 0 (specular) în domeniul RGB.
        private void setColorSpecularLigh0Default() {
            numericLight0Specular_Red.Value = (decimal)valuesSpecular0[0];
            numericLight0Specular_Green.Value = (decimal)valuesSpecular0[1];
            numericLight0Specular_Blue.Value = (decimal)valuesSpecular0[2];
        }
        private void numericLight0Specular_Red_ValueChanged(object sender, EventArgs e) {
            valuesSpecular0[0] = (float)numericLight0Specular_Red.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Specular_Green_ValueChanged(object sender, EventArgs e) {
            valuesSpecular0[1] = (float)numericLight0Specular_Green.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Specular_Blue_ValueChanged(object sender, EventArgs e) {
            valuesSpecular0[2] = (float)numericLight0Specular_Blue.Value / 100;
            GlControl1.Invalidate();
        }

        //Resetare stare sursă de lumină nr. 0.
        private void setLight0Values() {
            for (int i = 0; i < valuesAmbientTemplate0.Length; i++) {
                valuesAmbient0[i] = valuesAmbientTemplate0[i];
            }
            for (int i = 0; i < valuesDiffuseTemplate0.Length; i++) {
                valuesDiffuse0[i] = valuesDiffuseTemplate0[i];
            }
            for (int i = 0; i < valuesPositionTemplate0.Length; i++) {
                valuesPosition0[i] = valuesPositionTemplate0[i];
            }
        }
        private void btnLight0Reset_Click(object sender, EventArgs e) {
            setLight0Values();
            setTrackLigh0Default();
            setColorAmbientLigh0Default();
            setColorDifuseLigh0Default();
            setColorSpecularLigh0Default();
            GlControl1.Invalidate();
        }

        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   CONTROL OBIECTE 3D
        //Setăm variabila de stare pentru afișarea/scunderea sistemului de coordonate.
        private void setControlAxe(bool status) {
            if (status == false) {
                statusControlAxe = false;
                btnShowAxes.Text = "Axe Oxyz OFF";
            } else {
                statusControlAxe = true;
                btnShowAxes.Text = "Axe Oxyz ON";
            }
        }

        //Controlul axelor de coordonate (ON/OFF).
        private void btnShowAxes_Click(object sender, EventArgs e) {
            if (statusControlAxe == true) {
                setControlAxe(false);
            } else {
                setControlAxe(true);
            }
            GlControl1.Invalidate();
        }

        //Setăm variabila de stare pentru desenarea cubului. Valorile acceptabile sunt:
        //TRIANGLES = cubul este desenat, prin triunghiuri.
        //QUADS = cubul este desenat, prin quaduri.
        //OFF (sau orice altceva) = cubul nu este desenat.
        private void setCubeStatus(string status) {
            if (status.Trim().ToUpper().Equals("TRIANGLES")) {
                statusCube = "TRIANGLES";
            } else if (status.Trim().ToUpper().Equals("QUADS")) {
                statusCube = "QUADS";
            } else {
                statusCube = "OFF";
            }
        }
        private void btnCubeQ_Click(object sender, EventArgs e) {
            loadVertex();
            loadQList();
            setCubeStatus("QUADS");
            GlControl1.Invalidate();
        }
        private void btnCubeT_Click(object sender, EventArgs e) {
            loadVertex();
            loadTList();
            setCubeStatus("TRIANGLES");
            GlControl1.Invalidate();
        }
        private void btnResetObjects_Click(object sender, EventArgs e) {
            setCubeStatus("OFF");
            currentObject = "NONE";
            GlControl1.Invalidate();
        }
        
        private void btnSphere_Click(object sender, EventArgs e) {
            loadVertex();
            loadTList();
            currentObject = "NONE";
            setCubeStatus("TRIANGLES");
            GlControl1.Invalidate();
        }
        
        private void btnCone_Click(object sender, EventArgs e) {
            currentObject = "CONE";
            setCubeStatus("OFF");
            GlControl1.Invalidate();
        }
        
        private void radioSmooth_CheckedChanged(object sender, EventArgs e) {
            useSmoothShading = true;
            GlControl1.Invalidate();
        }
        
        private void radioFlat_CheckedChanged(object sender, EventArgs e) {
            useSmoothShading = false;
            GlControl1.Invalidate();
        }
        
        private void numericMatAmbientR_ValueChanged(object sender, EventArgs e) {
            matAmbient[0] = (float)numericMatAmbientR.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatAmbientG_ValueChanged(object sender, EventArgs e) {
            matAmbient[1] = (float)numericMatAmbientG.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatAmbientB_ValueChanged(object sender, EventArgs e) {
            matAmbient[2] = (float)numericMatAmbientB.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatDiffuseR_ValueChanged(object sender, EventArgs e) {
            matDiffuse[0] = (float)numericMatDiffuseR.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatDiffuseG_ValueChanged(object sender, EventArgs e) {
            matDiffuse[1] = (float)numericMatDiffuseG.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatDiffuseB_ValueChanged(object sender, EventArgs e) {
            matDiffuse[2] = (float)numericMatDiffuseB.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatSpecularR_ValueChanged(object sender, EventArgs e) {
            matSpecular[0] = (float)numericMatSpecularR.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatSpecularG_ValueChanged(object sender, EventArgs e) {
            matSpecular[1] = (float)numericMatSpecularG.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatSpecularB_ValueChanged(object sender, EventArgs e) {
            matSpecular[2] = (float)numericMatSpecularB.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericMatShininess_ValueChanged(object sender, EventArgs e) {
            matShininess = (float)numericMatShininess.Value;
            GlControl1.Invalidate();
        }
        
        private void chkLight0Spotlight_CheckedChanged(object sender, EventArgs e) {
            isSpotlight = chkLight0Spotlight.Checked;
            GlControl1.Invalidate();
        }
        
        private void numericSpotCutoff_ValueChanged(object sender, EventArgs e) {
            spotCutoff = (float)numericSpotCutoff.Value;
            GlControl1.Invalidate();
        }
        
        private void numericSpotExponent_ValueChanged(object sender, EventArgs e) {
            spotExponent = (float)numericSpotExponent.Value;
            GlControl1.Invalidate();
        }
        
        private void numericAttenuationConstant_ValueChanged(object sender, EventArgs e) {
            attenuationConstant = (float)numericAttenuationConstant.Value;
            GlControl1.Invalidate();
        }
        
        private void numericAttenuationLinear_ValueChanged(object sender, EventArgs e) {
            attenuationLinear = (float)numericAttenuationLinear.Value;
            GlControl1.Invalidate();
        }
        
        private void numericAttenuationQuadratic_ValueChanged(object sender, EventArgs e) {
            attenuationQuadratic = (float)numericAttenuationQuadratic.Value;
            GlControl1.Invalidate();
        }
        
        private void numericGlobalAmbientRed_ValueChanged(object sender, EventArgs e) {
            globalAmbient[0] = (float)numericGlobalAmbientRed.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericGlobalAmbientGreen_ValueChanged(object sender, EventArgs e) {
            globalAmbient[1] = (float)numericGlobalAmbientGreen.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericGlobalAmbientBlue_ValueChanged(object sender, EventArgs e) {
            globalAmbient[2] = (float)numericGlobalAmbientBlue.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void btnLight1_Click(object sender, EventArgs e) {
            if (lightON) {
                lightON_1 = !lightON_1;
                btnLight1.Text = lightON_1 ? "Light1 ON" : "Light1 OFF";
                GlControl1.Invalidate();
            }
        }
        
        private void trackLight1X_Scroll(object sender, EventArgs e) {
            valuesPosition1[0] = trackLight1X.Value;
            GlControl1.Invalidate();
        }
        
        private void trackLight1Y_Scroll(object sender, EventArgs e) {
            valuesPosition1[1] = trackLight1Y.Value;
            GlControl1.Invalidate();
        }
        
        private void trackLight1Z_Scroll(object sender, EventArgs e) {
            valuesPosition1[2] = trackLight1Z.Value;
            GlControl1.Invalidate();
        }
        
        private void btnLight2_Click(object sender, EventArgs e) {
            if (lightON) {
                lightON_2 = !lightON_2;
                btnLight2.Text = lightON_2 ? "Light2 ON" : "Light2 OFF";
                GlControl1.Invalidate();
            }
        }
        
        private void trackLight2X_Scroll(object sender, EventArgs e) {
            valuesPosition2[0] = trackLight2X.Value;
            GlControl1.Invalidate();
        }
        
        private void trackLight2Y_Scroll(object sender, EventArgs e) {
            valuesPosition2[1] = trackLight2Y.Value;
            GlControl1.Invalidate();
        }
        
        private void trackLight2Z_Scroll(object sender, EventArgs e) {
            valuesPosition2[2] = trackLight2Z.Value;
            GlControl1.Invalidate();
        }
        
        private void chkBlending_CheckedChanged(object sender, EventArgs e) {
            blendingEnabled = chkBlending.Checked;
            GlControl1.Invalidate();
        }
        
        private void numericAlpha_ValueChanged(object sender, EventArgs e) {
            alphaValue = (float)numericAlpha.Value / 100.0f;
            GlControl1.Invalidate();
        }
        
        private void chkFog_CheckedChanged(object sender, EventArgs e) {
            fogEnabled = chkFog.Checked;
            GlControl1.Invalidate();
        }
        
        private void comboFogMode_SelectedIndexChanged(object sender, EventArgs e) {
            fogMode = comboFogMode.SelectedIndex;
            GlControl1.Invalidate();
        }
        
        private void numericFogDensity_ValueChanged(object sender, EventArgs e) {
            fogDensity = (float)numericFogDensity.Value;
            GlControl1.Invalidate();
        }
        
        private void numericFogStart_ValueChanged(object sender, EventArgs e) {
            fogStart = (float)numericFogStart.Value;
            GlControl1.Invalidate();
        }
        
        private void numericFogEnd_ValueChanged(object sender, EventArgs e) {
            fogEnd = (float)numericFogEnd.Value;
            GlControl1.Invalidate();
        }
        
        private void numericLight1DiffuseR_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse1[0] = (float)numericLight1DiffuseR.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericLight1DiffuseG_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse1[1] = (float)numericLight1DiffuseG.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericLight1DiffuseB_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse1[2] = (float)numericLight1DiffuseB.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericLight2DiffuseR_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse2[0] = (float)numericLight2DiffuseR.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericLight2DiffuseG_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse2[1] = (float)numericLight2DiffuseG.Value / 255.0f;
            GlControl1.Invalidate();
        }
        
        private void numericLight2DiffuseB_ValueChanged(object sender, EventArgs e) {
            valuesDiffuse2[2] = (float)numericLight2DiffuseB.Value / 255.0f;
            GlControl1.Invalidate();
        }


        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   ADMINISTRARE MOD 3D (METODA PRINCIPALĂ)
        private void GlControl1_Paint(object sender, PaintEventArgs e) {
            //Resetează buffer-ele la valori default.
            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Clear(ClearBufferMask.DepthBufferBit);

            //Culoarea default a mediului.
            GL.ClearColor(Color.Black);

            //Setări preliminară pentru mediul 3D.
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(camDepth, 4 / 3, 1, 10000);    //Declararea perspectivei spatiale.
            Matrix4 lookat = Matrix4.LookAt(eyePosX, eyePosY, eyePosZ, 0, 0, 0, 0, 1, 0);             //Declararea camerei (stare inițială).
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            GL.LoadMatrix(ref perspective);
            GL.MatrixMode(MatrixMode.Modelview);                                                             //Încărcarea modelului camerei.
            GL.LoadIdentity();
            GL.LoadMatrix(ref lookat);
            GL.Viewport(0, 0, GlControl1.Width, GlControl1.Height);                                      //Mărimea suprafeței randate (scena 3D este proiectată pe aceasta).
            GL.Enable(EnableCap.DepthTest);                                                                //Corecții de adâncime.
            GL.DepthFunc(DepthFunction.Less);                                                                //Corecții de adâncime.

            //Pornim iluminarea (daca avem permisiunea să o facem).
            if (lightON == true) {
                GL.Enable(EnableCap.Lighting);
                GL.LightModel(LightModelParameter.LightModelAmbient, globalAmbient);
            } else {
                GL.Disable(EnableCap.Lighting);
            }
            
            if (useSmoothShading) {
                GL.ShadeModel(ShadingModel.Smooth);
            } else {
                GL.ShadeModel(ShadingModel.Flat);
            }

            GL.Light(LightName.Light0, LightParameter.Ambient, valuesAmbient0);
            GL.Light(LightName.Light0, LightParameter.Diffuse, valuesDiffuse0);
            GL.Light(LightName.Light0, LightParameter.Specular, valuesSpecular0);
            GL.Light(LightName.Light0, LightParameter.Position, valuesPosition0);
            
            if (isSpotlight) {
                GL.Light(LightName.Light0, LightParameter.SpotCutoff, spotCutoff);
                GL.Light(LightName.Light0, LightParameter.SpotDirection, spotDirection);
                GL.Light(LightName.Light0, LightParameter.SpotExponent, spotExponent);
            } else {
                GL.Light(LightName.Light0, LightParameter.SpotCutoff, 180.0f);
            }
            
            GL.Light(LightName.Light0, LightParameter.ConstantAttenuation, attenuationConstant);
            GL.Light(LightName.Light0, LightParameter.LinearAttenuation, attenuationLinear);
            GL.Light(LightName.Light0, LightParameter.QuadraticAttenuation, attenuationQuadratic);

            if ((lightON == true) && (lightON_0 == true)) {
                GL.Enable(EnableCap.Light0);
            } else {
                GL.Disable(EnableCap.Light0);
            }
            
            if ((lightON == true) && (lightON_1 == true)) {
                GL.Light(LightName.Light1, LightParameter.Ambient, new float[] { 0.1f, 0.1f, 0.1f, 1.0f });
                GL.Light(LightName.Light1, LightParameter.Diffuse, valuesDiffuse1);
                GL.Light(LightName.Light1, LightParameter.Specular, new float[] { 1.0f, 1.0f, 1.0f, 1.0f });
                GL.Light(LightName.Light1, LightParameter.Position, valuesPosition1);
                GL.Enable(EnableCap.Light1);
            } else {
                GL.Disable(EnableCap.Light1);
            }
            
            if ((lightON == true) && (lightON_2 == true)) {
                GL.Light(LightName.Light2, LightParameter.Ambient, new float[] { 0.1f, 0.1f, 0.1f, 1.0f });
                GL.Light(LightName.Light2, LightParameter.Diffuse, valuesDiffuse2);
                GL.Light(LightName.Light2, LightParameter.Specular, new float[] { 1.0f, 1.0f, 1.0f, 1.0f });
                GL.Light(LightName.Light2, LightParameter.Position, valuesPosition2);
                GL.Enable(EnableCap.Light2);
            } else {
                GL.Disable(EnableCap.Light2);
            }
            
            GL.Material(MaterialFace.FrontAndBack, MaterialParameter.Ambient, matAmbient);
            GL.Material(MaterialFace.FrontAndBack, MaterialParameter.Diffuse, matDiffuse);
            GL.Material(MaterialFace.FrontAndBack, MaterialParameter.Specular, matSpecular);
            GL.Material(MaterialFace.FrontAndBack, MaterialParameter.Shininess, matShininess);
            GL.Material(MaterialFace.FrontAndBack, MaterialParameter.Emission, matEmission);
            
            if (blendingEnabled) {
                GL.Enable(EnableCap.Blend);
                GL.BlendFunc(BlendingFactorSrc.SrcAlpha, BlendingFactorDest.OneMinusSrcAlpha);
                matDiffuse[3] = alphaValue;
                matAmbient[3] = alphaValue;
            } else {
                GL.Disable(EnableCap.Blend);
                matDiffuse[3] = 1.0f;
                matAmbient[3] = 1.0f;
            }
            
            if (fogEnabled) {
                GL.Enable(EnableCap.Fog);
                GL.Fog(FogParameter.FogColor, fogColor);
                switch (fogMode) {
                    case 0:
                        GL.Fog(FogParameter.FogMode, (int)FogMode.Exp);
                        GL.Fog(FogParameter.FogDensity, fogDensity);
                        break;
                    case 1:
                        GL.Fog(FogParameter.FogMode, (int)FogMode.Exp2);
                        GL.Fog(FogParameter.FogDensity, fogDensity);
                        break;
                    case 2:
                        GL.Fog(FogParameter.FogMode, (int)FogMode.Linear);
                        GL.Fog(FogParameter.FogStart, fogStart);
                        GL.Fog(FogParameter.FogEnd, fogEnd);
                        break;
                }
            } else {
                GL.Disable(EnableCap.Fog);
            }

            //Controlul rotației cu mouse-ul (2D).
            if (statusControlMouse2D == true) {
                GL.Rotate(mousePos.X, 0, 1, 0);
            }

            //Controlul rotației cu mouse-ul (3D).
            if (statusControlMouse3D == true) {
                GL.Rotate(mousePos.X, 0, 1, 1);
            }

            //---------------------------
            //---------------------------
            //Descrierea obiectelor 3D!!! Axe de coordonate.
            if (statusControlAxe == true) {
                DeseneazaAxe();
            }

            //Desenăm obiectele 3D (cub format din quads sau triunghiuri).
            if (statusCube.ToUpper().Equals("QUADS")) {
                DeseneazaCubQ();
            } else if (statusCube.ToUpper().Equals("TRIANGLES")) {
                DeseneazaCubT();
            }
            
            switch (currentObject.ToUpper()) {
                case "CONE":
                    DrawCone();
                    break;
            }

            //Limitează viteza de randare pentru a nu supraîncarca unitatea GPU (în caz contrar randarea se face cât de rapid este posibil, pe 100% din resurse). 
            //Dezavantajul este că o viteză prea mică poate afecta negativ cursivitatea animației!
            //GraphicsContext.CurrentContext.SwapInterval = 1;                                         //Testati cu valori din 10 in 10!!!
            //GraphicsContext.CurrentContext.VSync = True

            GlControl1.SwapBuffers();
        }


        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //   DESENARE OBIECTE 3D
        //Desenează axe XYZ.
        private void DeseneazaAxe() {
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(Color.Red);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(75, 0, 0);
            GL.End();
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(Color.Yellow);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(0, 75, 0);
            GL.End();
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(Color.Green);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(0, 0, 75);
            GL.End();
        }
        //Desenează cubul - quads.
        private void DeseneazaCubQ() {
            GL.Begin(PrimitiveType.Quads);
            for (int i = 0; i < nQuadsList; i++) {
                switch (i % 4) {
                    case 0:
                        GL.Color3(Color.Blue);
                        break;
                    case 1:
                        GL.Color3(Color.Red);
                        break;
                    case 2:
                        GL.Color3(Color.Green);
                        break;
                    case 3:
                        GL.Color3(Color.Yellow);
                        break;
                }
                int x = arrQuadsList[i];
                GL.Vertex3(arrVertex[x, 0], arrVertex[x, 1], arrVertex[x, 2]);
            }
            GL.End();
        }
        //Desenează cubul - triunghuri.
        private void DeseneazaCubT() {
            GL.Begin(PrimitiveType.Triangles);
            for (int i = 0; i < nTrianglesList; i++) {
                switch (i % 3) {
                    case 0:
                        GL.Color3(Color.Blue);
                        break;
                    case 1:
                        GL.Color3(Color.Red);
                        break;
                    case 2:
                        GL.Color3(Color.Green);
                        break;
                }
                int x = arrTrianglesList[i];
                GL.Vertex3(arrVertex[x, 0], arrVertex[x, 1], arrVertex[x, 2]);
            }
            GL.End();
        }

        private void DrawCone() {
            int slices = 30;
            float radius = 10.0f;
            float height = 30.0f;

            GL.Begin(PrimitiveType.Triangles);
            for (int i = 0; i < slices; i++) {
                float angle1 = 2 * (float)Math.PI * i / slices;
                float angle2 = 2 * (float)Math.PI * (i + 1) / slices;
                
                float x1 = radius * (float)Math.Cos(angle1);
                float y1 = radius * (float)Math.Sin(angle1);
                float x2 = radius * (float)Math.Cos(angle2);
                float y2 = radius * (float)Math.Sin(angle2);

                float nx = (float)Math.Cos((angle1 + angle2) / 2);
                float ny = (float)Math.Sin((angle1 + angle2) / 2);
                float nz = radius / height;
                float len = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
                nx /= len; ny /= len; nz /= len;

                GL.Normal3(nx, ny, nz);
                GL.Vertex3(0, 0, height);
                GL.Vertex3(x1, y1, 0);
                GL.Vertex3(x2, y2, 0);
            }
            GL.End();

            GL.Begin(PrimitiveType.TriangleFan);
            GL.Normal3(0, 0, -1);
            GL.Vertex3(0, 0, 0);
            for (int i = slices; i >= 0; i--) {
                float angle = 2 * (float)Math.PI * i / slices;
                float x = radius * (float)Math.Cos(angle);
                float y = radius * (float)Math.Sin(angle);
                GL.Vertex3(x, y, 0);
            }
            GL.End();
        }

    }

}
