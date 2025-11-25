namespace OpenTK_winforms_z02 {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.GlControl1 = new OpenTK.GLControl();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnMouseControl2D = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.numericXeye = new System.Windows.Forms.NumericUpDown();
            this.numericYeye = new System.Windows.Forms.NumericUpDown();
            this.numericZeye = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.numericCameraDepth = new System.Windows.Forms.NumericUpDown();
            this.btnMouseControl3D = new System.Windows.Forms.Button();
            this.btnLights = new System.Windows.Forms.Button();
            this.btnLightsNo = new System.Windows.Forms.Button();
            this.btnLight0 = new System.Windows.Forms.Button();
            this.btnLight0Reset = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.trackLight0PositionX = new System.Windows.Forms.TrackBar();
            this.trackLight0PositionY = new System.Windows.Forms.TrackBar();
            this.trackLight0PositionZ = new System.Windows.Forms.TrackBar();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.numericLight0Ambient_Red = new System.Windows.Forms.NumericUpDown();
            this.numericLight0Ambient_Green = new System.Windows.Forms.NumericUpDown();
            this.numericLight0Ambient_Blue = new System.Windows.Forms.NumericUpDown();
            this.numericLight0Difuse_Blue = new System.Windows.Forms.NumericUpDown();
            this.numericLight0Difuse_Green = new System.Windows.Forms.NumericUpDown();
            this.numericLight0Difuse_Red = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.numericLight0Specular_Blue = new System.Windows.Forms.NumericUpDown();
            this.numericLight0Specular_Green = new System.Windows.Forms.NumericUpDown();
            this.numericLight0Specular_Red = new System.Windows.Forms.NumericUpDown();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.chkLight0Spotlight = new System.Windows.Forms.CheckBox();
            this.numericSpotCutoff = new System.Windows.Forms.NumericUpDown();
            this.numericSpotExponent = new System.Windows.Forms.NumericUpDown();
            this.labelSpotCutoff = new System.Windows.Forms.Label();
            this.labelSpotExponent = new System.Windows.Forms.Label();
            this.numericAttenuationConstant = new System.Windows.Forms.NumericUpDown();
            this.numericAttenuationLinear = new System.Windows.Forms.NumericUpDown();
            this.numericAttenuationQuadratic = new System.Windows.Forms.NumericUpDown();
            this.labelAttenuation = new System.Windows.Forms.Label();
            this.groupGlobalAmbient = new System.Windows.Forms.GroupBox();
            this.numericGlobalAmbientRed = new System.Windows.Forms.NumericUpDown();
            this.numericGlobalAmbientGreen = new System.Windows.Forms.NumericUpDown();
            this.numericGlobalAmbientBlue = new System.Windows.Forms.NumericUpDown();
            this.btnLight1 = new System.Windows.Forms.Button();
            this.trackLight1X = new System.Windows.Forms.TrackBar();
            this.trackLight1Y = new System.Windows.Forms.TrackBar();
            this.trackLight1Z = new System.Windows.Forms.TrackBar();
            this.btnLight2 = new System.Windows.Forms.Button();
            this.trackLight2X = new System.Windows.Forms.TrackBar();
            this.trackLight2Y = new System.Windows.Forms.TrackBar();
            this.trackLight2Z = new System.Windows.Forms.TrackBar();
            this.numericLight1DiffuseR = new System.Windows.Forms.NumericUpDown();
            this.numericLight1DiffuseG = new System.Windows.Forms.NumericUpDown();
            this.numericLight1DiffuseB = new System.Windows.Forms.NumericUpDown();
            this.numericLight2DiffuseR = new System.Windows.Forms.NumericUpDown();
            this.numericLight2DiffuseG = new System.Windows.Forms.NumericUpDown();
            this.numericLight2DiffuseB = new System.Windows.Forms.NumericUpDown();
            this.groupMaterial = new System.Windows.Forms.GroupBox();
            this.labelMatAmbient = new System.Windows.Forms.Label();
            this.numericMatAmbientR = new System.Windows.Forms.NumericUpDown();
            this.numericMatAmbientG = new System.Windows.Forms.NumericUpDown();
            this.numericMatAmbientB = new System.Windows.Forms.NumericUpDown();
            this.labelMatDiffuse = new System.Windows.Forms.Label();
            this.numericMatDiffuseR = new System.Windows.Forms.NumericUpDown();
            this.numericMatDiffuseG = new System.Windows.Forms.NumericUpDown();
            this.numericMatDiffuseB = new System.Windows.Forms.NumericUpDown();
            this.labelMatSpecular = new System.Windows.Forms.Label();
            this.numericMatSpecularR = new System.Windows.Forms.NumericUpDown();
            this.numericMatSpecularG = new System.Windows.Forms.NumericUpDown();
            this.numericMatSpecularB = new System.Windows.Forms.NumericUpDown();
            this.labelMatShininess = new System.Windows.Forms.Label();
            this.numericMatShininess = new System.Windows.Forms.NumericUpDown();
            this.btnShowAxes = new System.Windows.Forms.Button();
            this.btnCubeQ = new System.Windows.Forms.Button();
            this.btnCubeT = new System.Windows.Forms.Button();
            this.btnResetObjects = new System.Windows.Forms.Button();
            this.btnSphere = new System.Windows.Forms.Button();
            this.btnCone = new System.Windows.Forms.Button();
            this.groupShading = new System.Windows.Forms.GroupBox();
            this.radioFlat = new System.Windows.Forms.RadioButton();
            this.radioSmooth = new System.Windows.Forms.RadioButton();
            this.groupBlending = new System.Windows.Forms.GroupBox();
            this.chkBlending = new System.Windows.Forms.CheckBox();
            this.numericAlpha = new System.Windows.Forms.NumericUpDown();
            this.labelAlpha = new System.Windows.Forms.Label();
            this.groupFog = new System.Windows.Forms.GroupBox();
            this.chkFog = new System.Windows.Forms.CheckBox();
            this.comboFogMode = new System.Windows.Forms.ComboBox();
            this.labelFogMode = new System.Windows.Forms.Label();
            this.numericFogDensity = new System.Windows.Forms.NumericUpDown();
            this.labelFogDensity = new System.Windows.Forms.Label();
            this.numericFogStart = new System.Windows.Forms.NumericUpDown();
            this.numericFogEnd = new System.Windows.Forms.NumericUpDown();
            this.labelFogStart = new System.Windows.Forms.Label();
            this.labelFogEnd = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericXeye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericYeye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericZeye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericCameraDepth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight0PositionX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight0PositionY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight0PositionZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Ambient_Red)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Ambient_Green)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Ambient_Blue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Difuse_Blue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Difuse_Green)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Difuse_Red)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Specular_Blue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Specular_Green)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Specular_Red)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericSpotCutoff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericSpotExponent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAttenuationConstant)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAttenuationLinear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAttenuationQuadratic)).BeginInit();
            this.groupGlobalAmbient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericGlobalAmbientRed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericGlobalAmbientGreen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericGlobalAmbientBlue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight1X)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight1Y)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight1Z)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight2X)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight2Y)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight2Z)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight1DiffuseR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight1DiffuseG)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight1DiffuseB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight2DiffuseR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight2DiffuseG)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight2DiffuseB)).BeginInit();
            this.groupMaterial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatAmbientR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatAmbientG)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatAmbientB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatDiffuseR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatDiffuseG)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatDiffuseB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatSpecularR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatSpecularG)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatSpecularB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatShininess)).BeginInit();
            this.groupShading.SuspendLayout();
            this.groupBlending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericAlpha)).BeginInit();
            this.groupFog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericFogDensity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFogStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFogEnd)).BeginInit();
            this.SuspendLayout();
            // 
            // GlControl1
            // 
            this.GlControl1.BackColor = System.Drawing.Color.Black;
            this.GlControl1.Location = new System.Drawing.Point(13, 13);
            this.GlControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GlControl1.Name = "GlControl1";
            this.GlControl1.Size = new System.Drawing.Size(881, 776);
            this.GlControl1.TabIndex = 0;
            this.GlControl1.VSync = false;
            this.GlControl1.Paint += new System.Windows.Forms.PaintEventHandler(this.GlControl1_Paint);
            this.GlControl1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.GlControl1_MouseDown);
            this.GlControl1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.GlControl1_MouseMove);
            this.GlControl1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.GlControl1_MouseUp);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Red;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(914, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Ox";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(927, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = "ViewDepthX";
            // 
            // btnMouseControl2D
            // 
            this.btnMouseControl2D.Location = new System.Drawing.Point(917, 150);
            this.btnMouseControl2D.Name = "btnMouseControl2D";
            this.btnMouseControl2D.Size = new System.Drawing.Size(388, 28);
            this.btnMouseControl2D.TabIndex = 10;
            this.btnMouseControl2D.UseVisualStyleBackColor = true;
            this.btnMouseControl2D.Click += new System.EventHandler(this.btnMouseControl2D_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Gold;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1035, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 23);
            this.label2.TabIndex = 11;
            this.label2.Text = "Oy";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.LimeGreen;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1156, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 23);
            this.label3.TabIndex = 12;
            this.label3.Text = "Oz";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1047, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 17);
            this.label5.TabIndex = 13;
            this.label5.Text = "ViewDepthY";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1171, 47);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 17);
            this.label6.TabIndex = 14;
            this.label6.Text = "ViewDepthZ";
            // 
            // numericXeye
            // 
            this.numericXeye.Location = new System.Drawing.Point(917, 67);
            this.numericXeye.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.numericXeye.Name = "numericXeye";
            this.numericXeye.Size = new System.Drawing.Size(112, 22);
            this.numericXeye.TabIndex = 15;
            this.numericXeye.ValueChanged += new System.EventHandler(this.numericXeye_ValueChanged);
            // 
            // numericYeye
            // 
            this.numericYeye.Location = new System.Drawing.Point(1038, 67);
            this.numericYeye.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.numericYeye.Name = "numericYeye";
            this.numericYeye.Size = new System.Drawing.Size(112, 22);
            this.numericYeye.TabIndex = 16;
            this.numericYeye.ValueChanged += new System.EventHandler(this.numericYeye_ValueChanged);
            // 
            // numericZeye
            // 
            this.numericZeye.Location = new System.Drawing.Point(1159, 67);
            this.numericZeye.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.numericZeye.Name = "numericZeye";
            this.numericZeye.Size = new System.Drawing.Size(112, 22);
            this.numericZeye.TabIndex = 17;
            this.numericZeye.ValueChanged += new System.EventHandler(this.numericZeye_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(914, 109);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 17);
            this.label7.TabIndex = 18;
            this.label7.Text = "Camera depth:";
            // 
            // numericCameraDepth
            // 
            this.numericCameraDepth.Location = new System.Drawing.Point(1021, 109);
            this.numericCameraDepth.Maximum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.numericCameraDepth.Name = "numericCameraDepth";
            this.numericCameraDepth.Size = new System.Drawing.Size(284, 22);
            this.numericCameraDepth.TabIndex = 19;
            this.numericCameraDepth.ValueChanged += new System.EventHandler(this.numericCameraDepth_ValueChanged);
            // 
            // btnMouseControl3D
            // 
            this.btnMouseControl3D.Location = new System.Drawing.Point(917, 184);
            this.btnMouseControl3D.Name = "btnMouseControl3D";
            this.btnMouseControl3D.Size = new System.Drawing.Size(388, 28);
            this.btnMouseControl3D.TabIndex = 20;
            this.btnMouseControl3D.UseVisualStyleBackColor = true;
            this.btnMouseControl3D.Click += new System.EventHandler(this.btnMouseControl3D_Click);
            // 
            // btnShowAxes
            // 
            this.btnShowAxes.Location = new System.Drawing.Point(917, 218);
            this.btnShowAxes.Name = "btnShowAxes";
            this.btnShowAxes.Size = new System.Drawing.Size(388, 28);
            this.btnShowAxes.TabIndex = 21;
            this.btnShowAxes.UseVisualStyleBackColor = true;
            this.btnShowAxes.Click += new System.EventHandler(this.btnShowAxes_Click);
            // 
            // btnCubeQ
            // 
            this.btnCubeQ.Location = new System.Drawing.Point(917, 252);
            this.btnCubeQ.Name = "btnCubeQ";
            this.btnCubeQ.Size = new System.Drawing.Size(142, 34);
            this.btnCubeQ.TabIndex = 22;
            this.btnCubeQ.Text = "Load cube (quads)";
            this.btnCubeQ.UseVisualStyleBackColor = true;
            this.btnCubeQ.Visible = false;
            this.btnCubeQ.Click += new System.EventHandler(this.btnCubeQ_Click);
            // 
            // btnCubeT
            // 
            this.btnCubeT.Location = new System.Drawing.Point(1149, 252);
            this.btnCubeT.Name = "btnCubeT";
            this.btnCubeT.Size = new System.Drawing.Size(156, 34);
            this.btnCubeT.TabIndex = 23;
            this.btnCubeT.Text = "Load cube (triangles)";
            this.btnCubeT.UseVisualStyleBackColor = true;
            this.btnCubeT.Visible = false;
            this.btnCubeT.Click += new System.EventHandler(this.btnCubeT_Click);
            // 
            // btnResetObjects
            // 
            this.btnResetObjects.Location = new System.Drawing.Point(912, 292);
            this.btnResetObjects.Name = "btnResetObjects";
            this.btnResetObjects.Size = new System.Drawing.Size(393, 28);
            this.btnResetObjects.TabIndex = 24;
            this.btnResetObjects.Text = "Reset 3D objects";
            this.btnResetObjects.UseVisualStyleBackColor = true;
            this.btnResetObjects.Click += new System.EventHandler(this.btnResetObjects_Click);
            // 
            // btnLights
            // 
            this.btnLights.Location = new System.Drawing.Point(912, 370);
            this.btnLights.Name = "btnLights";
            this.btnLights.Size = new System.Drawing.Size(393, 28);
            this.btnLights.TabIndex = 25;
            this.btnLights.UseVisualStyleBackColor = true;
            this.btnLights.Click += new System.EventHandler(this.btnLights_Click);
            // 
            // btnLight0
            // 
            this.btnLight0.Location = new System.Drawing.Point(1027, 404);
            this.btnLight0.Name = "btnLight0";
            this.btnLight0.Size = new System.Drawing.Size(135, 34);
            this.btnLight0.TabIndex = 26;
            this.btnLight0.UseVisualStyleBackColor = true;
            this.btnLight0.Click += new System.EventHandler(this.btnLight0_Click);
            // 
            // btnLight0Reset
            // 
            this.btnLight0Reset.Location = new System.Drawing.Point(1168, 404);
            this.btnLight0Reset.Name = "btnLight0Reset";
            this.btnLight0Reset.Size = new System.Drawing.Size(137, 34);
            this.btnLight0Reset.TabIndex = 27;
            this.btnLight0Reset.Text = "Reset";
            this.btnLight0Reset.UseVisualStyleBackColor = true;
            this.btnLight0Reset.Click += new System.EventHandler(this.btnLight0Reset_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(914, 441);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(178, 17);
            this.label8.TabIndex = 28;
            this.label8.Text = "Manipulare pozitie sursă 0:";
            // 
            // trackLight0PositionX
            // 
            this.trackLight0PositionX.BackColor = System.Drawing.Color.Red;
            this.trackLight0PositionX.LargeChange = 10;
            this.trackLight0PositionX.Location = new System.Drawing.Point(912, 461);
            this.trackLight0PositionX.Maximum = 50;
            this.trackLight0PositionX.Minimum = -50;
            this.trackLight0PositionX.Name = "trackLight0PositionX";
            this.trackLight0PositionX.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.trackLight0PositionX.Size = new System.Drawing.Size(56, 357);
            this.trackLight0PositionX.TabIndex = 29;
            this.trackLight0PositionX.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
            this.trackLight0PositionX.Scroll += new System.EventHandler(this.trackLight0PositionX_Scroll);
            // 
            // trackLight0PositionY
            // 
            this.trackLight0PositionY.BackColor = System.Drawing.Color.Gold;
            this.trackLight0PositionY.LargeChange = 10;
            this.trackLight0PositionY.Location = new System.Drawing.Point(979, 461);
            this.trackLight0PositionY.Maximum = 50;
            this.trackLight0PositionY.Minimum = -50;
            this.trackLight0PositionY.Name = "trackLight0PositionY";
            this.trackLight0PositionY.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.trackLight0PositionY.Size = new System.Drawing.Size(56, 357);
            this.trackLight0PositionY.TabIndex = 30;
            this.trackLight0PositionY.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
            this.trackLight0PositionY.Scroll += new System.EventHandler(this.trackLight0PositionY_Scroll);
            // 
            // trackLight0PositionZ
            // 
            this.trackLight0PositionZ.BackColor = System.Drawing.Color.LimeGreen;
            this.trackLight0PositionZ.LargeChange = 10;
            this.trackLight0PositionZ.Location = new System.Drawing.Point(1041, 461);
            this.trackLight0PositionZ.Maximum = 50;
            this.trackLight0PositionZ.Minimum = -50;
            this.trackLight0PositionZ.Name = "trackLight0PositionZ";
            this.trackLight0PositionZ.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.trackLight0PositionZ.Size = new System.Drawing.Size(56, 357);
            this.trackLight0PositionZ.TabIndex = 31;
            this.trackLight0PositionZ.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
            this.trackLight0PositionZ.Scroll += new System.EventHandler(this.trackLight0PositionZ_Scroll);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1121, 441);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(184, 17);
            this.label9.TabIndex = 32;
            this.label9.Text = "Manipulare culoare sursă 0:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(1121, 462);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(37, 17);
            this.label10.TabIndex = 33;
            this.label10.Text = "RED";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(1121, 490);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(57, 17);
            this.label11.TabIndex = 34;
            this.label11.Text = "GREEN";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(1121, 518);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(44, 17);
            this.label12.TabIndex = 35;
            this.label12.Text = "BLUE";
            // 
            // numericLight0Ambient_Red
            // 
            this.numericLight0Ambient_Red.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Ambient_Red.Location = new System.Drawing.Point(1188, 460);
            this.numericLight0Ambient_Red.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Ambient_Red.Name = "numericLight0Ambient_Red";
            this.numericLight0Ambient_Red.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Ambient_Red.TabIndex = 37;
            this.numericLight0Ambient_Red.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Ambient_Red.ValueChanged += new System.EventHandler(this.numericLight0Ambient_Red_ValueChanged);
            // 
            // numericLight0Ambient_Green
            // 
            this.numericLight0Ambient_Green.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Ambient_Green.Location = new System.Drawing.Point(1188, 488);
            this.numericLight0Ambient_Green.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Ambient_Green.Name = "numericLight0Ambient_Green";
            this.numericLight0Ambient_Green.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Ambient_Green.TabIndex = 38;
            this.numericLight0Ambient_Green.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Ambient_Green.ValueChanged += new System.EventHandler(this.numericLight0Ambient_Green_ValueChanged);
            // 
            // numericLight0Ambient_Blue
            // 
            this.numericLight0Ambient_Blue.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Ambient_Blue.Location = new System.Drawing.Point(1188, 516);
            this.numericLight0Ambient_Blue.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Ambient_Blue.Name = "numericLight0Ambient_Blue";
            this.numericLight0Ambient_Blue.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Ambient_Blue.TabIndex = 39;
            this.numericLight0Ambient_Blue.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Ambient_Blue.ValueChanged += new System.EventHandler(this.numericLight0Ambient_Blue_ValueChanged);
            // 
            // numericLight0Difuse_Blue
            // 
            this.numericLight0Difuse_Blue.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Difuse_Blue.Location = new System.Drawing.Point(1188, 645);
            this.numericLight0Difuse_Blue.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Difuse_Blue.Name = "numericLight0Difuse_Blue";
            this.numericLight0Difuse_Blue.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Difuse_Blue.TabIndex = 47;
            this.numericLight0Difuse_Blue.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Difuse_Blue.ValueChanged += new System.EventHandler(this.numericLight0Difuse_Blue_ValueChanged);
            // 
            // numericLight0Difuse_Green
            // 
            this.numericLight0Difuse_Green.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Difuse_Green.Location = new System.Drawing.Point(1188, 617);
            this.numericLight0Difuse_Green.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Difuse_Green.Name = "numericLight0Difuse_Green";
            this.numericLight0Difuse_Green.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Difuse_Green.TabIndex = 46;
            this.numericLight0Difuse_Green.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Difuse_Green.ValueChanged += new System.EventHandler(this.numericLight0Difuse_Green_ValueChanged);
            // 
            // numericLight0Difuse_Red
            // 
            this.numericLight0Difuse_Red.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Difuse_Red.Location = new System.Drawing.Point(1188, 589);
            this.numericLight0Difuse_Red.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Difuse_Red.Name = "numericLight0Difuse_Red";
            this.numericLight0Difuse_Red.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Difuse_Red.TabIndex = 45;
            this.numericLight0Difuse_Red.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Difuse_Red.ValueChanged += new System.EventHandler(this.numericLight0Difuse_Red_ValueChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(1121, 562);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(117, 17);
            this.label14.TabIndex = 44;
            this.label14.Text = "(iluminare difuză)";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(1121, 647);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(44, 17);
            this.label15.TabIndex = 43;
            this.label15.Text = "BLUE";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(1121, 619);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(57, 17);
            this.label16.TabIndex = 42;
            this.label16.Text = "GREEN";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(1121, 591);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(37, 17);
            this.label17.TabIndex = 41;
            this.label17.Text = "RED";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(1121, 541);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(184, 17);
            this.label18.TabIndex = 40;
            this.label18.Text = "Manipulare culoare sursă 0:";
            // 
            // numericLight0Specular_Blue
            // 
            this.numericLight0Specular_Blue.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Specular_Blue.Location = new System.Drawing.Point(1188, 774);
            this.numericLight0Specular_Blue.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Specular_Blue.Name = "numericLight0Specular_Blue";
            this.numericLight0Specular_Blue.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Specular_Blue.TabIndex = 55;
            this.numericLight0Specular_Blue.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Specular_Blue.ValueChanged += new System.EventHandler(this.numericLight0Specular_Blue_ValueChanged);
            // 
            // numericLight0Specular_Green
            // 
            this.numericLight0Specular_Green.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Specular_Green.Location = new System.Drawing.Point(1188, 746);
            this.numericLight0Specular_Green.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Specular_Green.Name = "numericLight0Specular_Green";
            this.numericLight0Specular_Green.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Specular_Green.TabIndex = 54;
            this.numericLight0Specular_Green.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Specular_Green.ValueChanged += new System.EventHandler(this.numericLight0Specular_Green_ValueChanged);
            // 
            // numericLight0Specular_Red
            // 
            this.numericLight0Specular_Red.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericLight0Specular_Red.Location = new System.Drawing.Point(1188, 718);
            this.numericLight0Specular_Red.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericLight0Specular_Red.Name = "numericLight0Specular_Red";
            this.numericLight0Specular_Red.Size = new System.Drawing.Size(112, 22);
            this.numericLight0Specular_Red.TabIndex = 53;
            this.numericLight0Specular_Red.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numericLight0Specular_Red.ValueChanged += new System.EventHandler(this.numericLight0Specular_Red_ValueChanged);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(1121, 691);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(141, 17);
            this.label19.TabIndex = 52;
            this.label19.Text = "(iluminare speculară)";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(1121, 776);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(44, 17);
            this.label20.TabIndex = 51;
            this.label20.Text = "BLUE";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(1121, 748);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(57, 17);
            this.label21.TabIndex = 50;
            this.label21.Text = "GREEN";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(1121, 720);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(37, 17);
            this.label22.TabIndex = 49;
            this.label22.Text = "RED";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(1121, 670);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(184, 17);
            this.label23.TabIndex = 48;
            this.label23.Text = "Manipulare culoare sursă 0:";
            // 
            // btnLightsNo
            // 
            this.btnLightsNo.Location = new System.Drawing.Point(917, 404);
            this.btnLightsNo.Name = "btnLightsNo";
            this.btnLightsNo.Size = new System.Drawing.Size(94, 34);
            this.btnLightsNo.TabIndex = 56;
            this.btnLightsNo.Text = "Lights #";
            this.btnLightsNo.UseVisualStyleBackColor = true;
            this.btnLightsNo.Click += new System.EventHandler(this.btnLightsNo_Click);
            // 
            // btnSphere
            // 
            this.btnSphere.Location = new System.Drawing.Point(917, 326);
            this.btnSphere.Name = "btnSphere";
            this.btnSphere.Size = new System.Drawing.Size(120, 30);
            this.btnSphere.TabIndex = 57;
            this.btnSphere.Text = "Cube (Triangles)";
            this.btnSphere.UseVisualStyleBackColor = true;
            this.btnSphere.Click += new System.EventHandler(this.btnSphere_Click);
            // 
            // btnCone
            // 
            this.btnCone.Location = new System.Drawing.Point(1169, 326);
            this.btnCone.Name = "btnCone";
            this.btnCone.Size = new System.Drawing.Size(120, 30);
            this.btnCone.TabIndex = 59;
            this.btnCone.Text = "Cone";
            this.btnCone.UseVisualStyleBackColor = true;
            this.btnCone.Click += new System.EventHandler(this.btnCone_Click);
            // 
            // groupShading
            // 
            this.groupShading.Controls.Add(this.radioSmooth);
            this.groupShading.Controls.Add(this.radioFlat);
            this.groupShading.Location = new System.Drawing.Point(1320, 13);
            this.groupShading.Name = "groupShading";
            this.groupShading.Size = new System.Drawing.Size(150, 80);
            this.groupShading.TabIndex = 60;
            this.groupShading.TabStop = false;
            this.groupShading.Text = "Shading Model";
            // 
            // radioSmooth
            // 
            this.radioSmooth.AutoSize = true;
            this.radioSmooth.Checked = true;
            this.radioSmooth.Location = new System.Drawing.Point(10, 20);
            this.radioSmooth.Name = "radioSmooth";
            this.radioSmooth.Size = new System.Drawing.Size(116, 21);
            this.radioSmooth.TabIndex = 0;
            this.radioSmooth.TabStop = true;
            this.radioSmooth.Text = "Smooth (Gouraud)";
            this.radioSmooth.UseVisualStyleBackColor = true;
            this.radioSmooth.CheckedChanged += new System.EventHandler(this.radioSmooth_CheckedChanged);
            // 
            // radioFlat
            // 
            this.radioFlat.AutoSize = true;
            this.radioFlat.Location = new System.Drawing.Point(10, 47);
            this.radioFlat.Name = "radioFlat";
            this.radioFlat.Size = new System.Drawing.Size(50, 21);
            this.radioFlat.TabIndex = 1;
            this.radioFlat.Text = "Flat";
            this.radioFlat.UseVisualStyleBackColor = true;
            this.radioFlat.CheckedChanged += new System.EventHandler(this.radioFlat_CheckedChanged);
            // 
            // groupMaterial
            // 
            this.groupMaterial.Controls.Add(this.labelMatAmbient);
            this.groupMaterial.Controls.Add(this.numericMatAmbientR);
            this.groupMaterial.Controls.Add(this.numericMatAmbientG);
            this.groupMaterial.Controls.Add(this.numericMatAmbientB);
            this.groupMaterial.Controls.Add(this.labelMatDiffuse);
            this.groupMaterial.Controls.Add(this.numericMatDiffuseR);
            this.groupMaterial.Controls.Add(this.numericMatDiffuseG);
            this.groupMaterial.Controls.Add(this.numericMatDiffuseB);
            this.groupMaterial.Controls.Add(this.labelMatSpecular);
            this.groupMaterial.Controls.Add(this.numericMatSpecularR);
            this.groupMaterial.Controls.Add(this.numericMatSpecularG);
            this.groupMaterial.Controls.Add(this.numericMatSpecularB);
            this.groupMaterial.Controls.Add(this.labelMatShininess);
            this.groupMaterial.Controls.Add(this.numericMatShininess);
            this.groupMaterial.Location = new System.Drawing.Point(1320, 99);
            this.groupMaterial.Name = "groupMaterial";
            this.groupMaterial.Size = new System.Drawing.Size(250, 250);
            this.groupMaterial.TabIndex = 61;
            this.groupMaterial.TabStop = false;
            this.groupMaterial.Text = "Material Properties";
            // 
            // labelMatAmbient
            // 
            this.labelMatAmbient.AutoSize = true;
            this.labelMatAmbient.Location = new System.Drawing.Point(10, 25);
            this.labelMatAmbient.Name = "labelMatAmbient";
            this.labelMatAmbient.Size = new System.Drawing.Size(60, 17);
            this.labelMatAmbient.TabIndex = 0;
            this.labelMatAmbient.Text = "Ambient (RGB):";
            // 
            // numericMatAmbientR
            // 
            this.numericMatAmbientR.Location = new System.Drawing.Point(10, 45);
            this.numericMatAmbientR.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatAmbientR.Name = "numericMatAmbientR";
            this.numericMatAmbientR.Size = new System.Drawing.Size(60, 22);
            this.numericMatAmbientR.TabIndex = 1;
            this.numericMatAmbientR.Value = new decimal(new int[] { 51, 0, 0, 0 });
            this.numericMatAmbientR.ValueChanged += new System.EventHandler(this.numericMatAmbientR_ValueChanged);
            // 
            // numericMatAmbientG
            // 
            this.numericMatAmbientG.Location = new System.Drawing.Point(76, 45);
            this.numericMatAmbientG.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatAmbientG.Name = "numericMatAmbientG";
            this.numericMatAmbientG.Size = new System.Drawing.Size(60, 22);
            this.numericMatAmbientG.TabIndex = 2;
            this.numericMatAmbientG.Value = new decimal(new int[] { 51, 0, 0, 0 });
            this.numericMatAmbientG.ValueChanged += new System.EventHandler(this.numericMatAmbientG_ValueChanged);
            // 
            // numericMatAmbientB
            // 
            this.numericMatAmbientB.Location = new System.Drawing.Point(142, 45);
            this.numericMatAmbientB.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatAmbientB.Name = "numericMatAmbientB";
            this.numericMatAmbientB.Size = new System.Drawing.Size(60, 22);
            this.numericMatAmbientB.TabIndex = 3;
            this.numericMatAmbientB.Value = new decimal(new int[] { 51, 0, 0, 0 });
            this.numericMatAmbientB.ValueChanged += new System.EventHandler(this.numericMatAmbientB_ValueChanged);
            // 
            // labelMatDiffuse
            // 
            this.labelMatDiffuse.AutoSize = true;
            this.labelMatDiffuse.Location = new System.Drawing.Point(10, 75);
            this.labelMatDiffuse.Name = "labelMatDiffuse";
            this.labelMatDiffuse.Size = new System.Drawing.Size(60, 17);
            this.labelMatDiffuse.TabIndex = 4;
            this.labelMatDiffuse.Text = "Diffuse (RGB):";
            // 
            // numericMatDiffuseR
            // 
            this.numericMatDiffuseR.Location = new System.Drawing.Point(10, 95);
            this.numericMatDiffuseR.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatDiffuseR.Name = "numericMatDiffuseR";
            this.numericMatDiffuseR.Size = new System.Drawing.Size(60, 22);
            this.numericMatDiffuseR.TabIndex = 5;
            this.numericMatDiffuseR.Value = new decimal(new int[] { 204, 0, 0, 0 });
            this.numericMatDiffuseR.ValueChanged += new System.EventHandler(this.numericMatDiffuseR_ValueChanged);
            // 
            // numericMatDiffuseG
            // 
            this.numericMatDiffuseG.Location = new System.Drawing.Point(76, 95);
            this.numericMatDiffuseG.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatDiffuseG.Name = "numericMatDiffuseG";
            this.numericMatDiffuseG.Size = new System.Drawing.Size(60, 22);
            this.numericMatDiffuseG.TabIndex = 6;
            this.numericMatDiffuseG.Value = new decimal(new int[] { 204, 0, 0, 0 });
            this.numericMatDiffuseG.ValueChanged += new System.EventHandler(this.numericMatDiffuseG_ValueChanged);
            // 
            // numericMatDiffuseB
            // 
            this.numericMatDiffuseB.Location = new System.Drawing.Point(142, 95);
            this.numericMatDiffuseB.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatDiffuseB.Name = "numericMatDiffuseB";
            this.numericMatDiffuseB.Size = new System.Drawing.Size(60, 22);
            this.numericMatDiffuseB.TabIndex = 7;
            this.numericMatDiffuseB.Value = new decimal(new int[] { 204, 0, 0, 0 });
            this.numericMatDiffuseB.ValueChanged += new System.EventHandler(this.numericMatDiffuseB_ValueChanged);
            // 
            // labelMatSpecular
            // 
            this.labelMatSpecular.AutoSize = true;
            this.labelMatSpecular.Location = new System.Drawing.Point(10, 125);
            this.labelMatSpecular.Name = "labelMatSpecular";
            this.labelMatSpecular.Size = new System.Drawing.Size(70, 17);
            this.labelMatSpecular.TabIndex = 8;
            this.labelMatSpecular.Text = "Specular (RGB):";
            // 
            // numericMatSpecularR
            // 
            this.numericMatSpecularR.Location = new System.Drawing.Point(10, 145);
            this.numericMatSpecularR.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatSpecularR.Name = "numericMatSpecularR";
            this.numericMatSpecularR.Size = new System.Drawing.Size(60, 22);
            this.numericMatSpecularR.TabIndex = 9;
            this.numericMatSpecularR.Value = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatSpecularR.ValueChanged += new System.EventHandler(this.numericMatSpecularR_ValueChanged);
            // 
            // numericMatSpecularG
            // 
            this.numericMatSpecularG.Location = new System.Drawing.Point(76, 145);
            this.numericMatSpecularG.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatSpecularG.Name = "numericMatSpecularG";
            this.numericMatSpecularG.Size = new System.Drawing.Size(60, 22);
            this.numericMatSpecularG.TabIndex = 10;
            this.numericMatSpecularG.Value = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatSpecularG.ValueChanged += new System.EventHandler(this.numericMatSpecularG_ValueChanged);
            // 
            // numericMatSpecularB
            // 
            this.numericMatSpecularB.Location = new System.Drawing.Point(142, 145);
            this.numericMatSpecularB.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatSpecularB.Name = "numericMatSpecularB";
            this.numericMatSpecularB.Size = new System.Drawing.Size(60, 22);
            this.numericMatSpecularB.TabIndex = 11;
            this.numericMatSpecularB.Value = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericMatSpecularB.ValueChanged += new System.EventHandler(this.numericMatSpecularB_ValueChanged);
            // 
            // labelMatShininess
            // 
            this.labelMatShininess.AutoSize = true;
            this.labelMatShininess.Location = new System.Drawing.Point(10, 175);
            this.labelMatShininess.Name = "labelMatShininess";
            this.labelMatShininess.Size = new System.Drawing.Size(75, 17);
            this.labelMatShininess.TabIndex = 12;
            this.labelMatShininess.Text = "Shininess:";
            // 
            // numericMatShininess
            // 
            this.numericMatShininess.Location = new System.Drawing.Point(10, 195);
            this.numericMatShininess.Maximum = new decimal(new int[] { 128, 0, 0, 0 });
            this.numericMatShininess.Name = "numericMatShininess";
            this.numericMatShininess.Size = new System.Drawing.Size(90, 22);
            this.numericMatShininess.TabIndex = 13;
            this.numericMatShininess.Value = new decimal(new int[] { 50, 0, 0, 0 });
            this.numericMatShininess.ValueChanged += new System.EventHandler(this.numericMatShininess_ValueChanged);
            // 
            // chkLight0Spotlight
            // 
            this.chkLight0Spotlight.AutoSize = true;
            this.chkLight0Spotlight.Location = new System.Drawing.Point(1320, 355);
            this.chkLight0Spotlight.Name = "chkLight0Spotlight";
            this.chkLight0Spotlight.Size = new System.Drawing.Size(150, 21);
            this.chkLight0Spotlight.TabIndex = 62;
            this.chkLight0Spotlight.Text = "Light0 is Spotlight";
            this.chkLight0Spotlight.UseVisualStyleBackColor = true;
            this.chkLight0Spotlight.CheckedChanged += new System.EventHandler(this.chkLight0Spotlight_CheckedChanged);
            // 
            // labelSpotCutoff
            // 
            this.labelSpotCutoff.AutoSize = true;
            this.labelSpotCutoff.Location = new System.Drawing.Point(1320, 380);
            this.labelSpotCutoff.Name = "labelSpotCutoff";
            this.labelSpotCutoff.Size = new System.Drawing.Size(90, 17);
            this.labelSpotCutoff.TabIndex = 63;
            this.labelSpotCutoff.Text = "Spot Cutoff:";
            // 
            // numericSpotCutoff
            // 
            this.numericSpotCutoff.Location = new System.Drawing.Point(1420, 378);
            this.numericSpotCutoff.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            this.numericSpotCutoff.Name = "numericSpotCutoff";
            this.numericSpotCutoff.Size = new System.Drawing.Size(80, 22);
            this.numericSpotCutoff.TabIndex = 64;
            this.numericSpotCutoff.Value = new decimal(new int[] { 45, 0, 0, 0 });
            this.numericSpotCutoff.ValueChanged += new System.EventHandler(this.numericSpotCutoff_ValueChanged);
            // 
            // labelSpotExponent
            // 
            this.labelSpotExponent.AutoSize = true;
            this.labelSpotExponent.Location = new System.Drawing.Point(1320, 408);
            this.labelSpotExponent.Name = "labelSpotExponent";
            this.labelSpotExponent.Size = new System.Drawing.Size(110, 17);
            this.labelSpotExponent.TabIndex = 65;
            this.labelSpotExponent.Text = "Spot Exponent:";
            // 
            // numericSpotExponent
            // 
            this.numericSpotExponent.DecimalPlaces = 1;
            this.numericSpotExponent.Location = new System.Drawing.Point(1435, 406);
            this.numericSpotExponent.Maximum = new decimal(new int[] { 128, 0, 0, 0 });
            this.numericSpotExponent.Name = "numericSpotExponent";
            this.numericSpotExponent.Size = new System.Drawing.Size(80, 22);
            this.numericSpotExponent.TabIndex = 66;
            this.numericSpotExponent.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numericSpotExponent.ValueChanged += new System.EventHandler(this.numericSpotExponent_ValueChanged);
            // 
            // labelAttenuation
            // 
            this.labelAttenuation.AutoSize = true;
            this.labelAttenuation.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold);
            this.labelAttenuation.Location = new System.Drawing.Point(1320, 438);
            this.labelAttenuation.Name = "labelAttenuation";
            this.labelAttenuation.Size = new System.Drawing.Size(95, 17);
            this.labelAttenuation.TabIndex = 67;
            this.labelAttenuation.Text = "Attenuation";
            // 
            // numericAttenuationConstant
            // 
            this.numericAttenuationConstant.DecimalPlaces = 2;
            this.numericAttenuationConstant.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            this.numericAttenuationConstant.Location = new System.Drawing.Point(1320, 458);
            this.numericAttenuationConstant.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numericAttenuationConstant.Name = "numericAttenuationConstant";
            this.numericAttenuationConstant.Size = new System.Drawing.Size(80, 22);
            this.numericAttenuationConstant.TabIndex = 68;
            this.numericAttenuationConstant.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericAttenuationConstant.ValueChanged += new System.EventHandler(this.numericAttenuationConstant_ValueChanged);
            // 
            // numericAttenuationLinear
            // 
            this.numericAttenuationLinear.DecimalPlaces = 3;
            this.numericAttenuationLinear.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            this.numericAttenuationLinear.Location = new System.Drawing.Point(1320, 486);
            this.numericAttenuationLinear.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericAttenuationLinear.Name = "numericAttenuationLinear";
            this.numericAttenuationLinear.Size = new System.Drawing.Size(80, 22);
            this.numericAttenuationLinear.TabIndex = 69;
            this.numericAttenuationLinear.ValueChanged += new System.EventHandler(this.numericAttenuationLinear_ValueChanged);
            // 
            // numericAttenuationQuadratic
            // 
            this.numericAttenuationQuadratic.DecimalPlaces = 4;
            this.numericAttenuationQuadratic.Increment = new decimal(new int[] { 1, 0, 0, 262144 });
            this.numericAttenuationQuadratic.Location = new System.Drawing.Point(1320, 514);
            this.numericAttenuationQuadratic.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericAttenuationQuadratic.Name = "numericAttenuationQuadratic";
            this.numericAttenuationQuadratic.Size = new System.Drawing.Size(80, 22);
            this.numericAttenuationQuadratic.TabIndex = 70;
            this.numericAttenuationQuadratic.ValueChanged += new System.EventHandler(this.numericAttenuationQuadratic_ValueChanged);
            // 
            // groupGlobalAmbient
            // 
            this.groupGlobalAmbient.Controls.Add(this.numericGlobalAmbientRed);
            this.groupGlobalAmbient.Controls.Add(this.numericGlobalAmbientGreen);
            this.groupGlobalAmbient.Controls.Add(this.numericGlobalAmbientBlue);
            this.groupGlobalAmbient.Location = new System.Drawing.Point(1320, 545);
            this.groupGlobalAmbient.Name = "groupGlobalAmbient";
            this.groupGlobalAmbient.Size = new System.Drawing.Size(250, 80);
            this.groupGlobalAmbient.TabIndex = 71;
            this.groupGlobalAmbient.TabStop = false;
            this.groupGlobalAmbient.Text = "Global Ambient Light";
            // 
            // numericGlobalAmbientRed
            // 
            this.numericGlobalAmbientRed.Location = new System.Drawing.Point(10, 30);
            this.numericGlobalAmbientRed.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericGlobalAmbientRed.Name = "numericGlobalAmbientRed";
            this.numericGlobalAmbientRed.Size = new System.Drawing.Size(60, 22);
            this.numericGlobalAmbientRed.TabIndex = 0;
            this.numericGlobalAmbientRed.Value = new decimal(new int[] { 51, 0, 0, 0 });
            this.numericGlobalAmbientRed.ValueChanged += new System.EventHandler(this.numericGlobalAmbientRed_ValueChanged);
            // 
            // numericGlobalAmbientGreen
            // 
            this.numericGlobalAmbientGreen.Location = new System.Drawing.Point(76, 30);
            this.numericGlobalAmbientGreen.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericGlobalAmbientGreen.Name = "numericGlobalAmbientGreen";
            this.numericGlobalAmbientGreen.Size = new System.Drawing.Size(60, 22);
            this.numericGlobalAmbientGreen.TabIndex = 1;
            this.numericGlobalAmbientGreen.Value = new decimal(new int[] { 51, 0, 0, 0 });
            this.numericGlobalAmbientGreen.ValueChanged += new System.EventHandler(this.numericGlobalAmbientGreen_ValueChanged);
            // 
            // numericGlobalAmbientBlue
            // 
            this.numericGlobalAmbientBlue.Location = new System.Drawing.Point(142, 30);
            this.numericGlobalAmbientBlue.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericGlobalAmbientBlue.Name = "numericGlobalAmbientBlue";
            this.numericGlobalAmbientBlue.Size = new System.Drawing.Size(60, 22);
            this.numericGlobalAmbientBlue.TabIndex = 2;
            this.numericGlobalAmbientBlue.Value = new decimal(new int[] { 51, 0, 0, 0 });
            this.numericGlobalAmbientBlue.ValueChanged += new System.EventHandler(this.numericGlobalAmbientBlue_ValueChanged);
            // 
            // btnLight1
            // 
            this.btnLight1.Location = new System.Drawing.Point(1320, 631);
            this.btnLight1.Name = "btnLight1";
            this.btnLight1.Size = new System.Drawing.Size(100, 30);
            this.btnLight1.TabIndex = 72;
            this.btnLight1.Text = "Light1 OFF";
            this.btnLight1.UseVisualStyleBackColor = true;
            this.btnLight1.Click += new System.EventHandler(this.btnLight1_Click);
            // 
            // trackLight1X
            // 
            this.trackLight1X.BackColor = System.Drawing.Color.IndianRed;
            this.trackLight1X.Location = new System.Drawing.Point(1320, 667);
            this.trackLight1X.Maximum = 50;
            this.trackLight1X.Minimum = -50;
            this.trackLight1X.Name = "trackLight1X";
            this.trackLight1X.Size = new System.Drawing.Size(60, 56);
            this.trackLight1X.TabIndex = 73;
            this.trackLight1X.Value = -5;
            this.trackLight1X.Scroll += new System.EventHandler(this.trackLight1X_Scroll);
            // 
            // trackLight1Y
            // 
            this.trackLight1Y.BackColor = System.Drawing.Color.LightGreen;
            this.trackLight1Y.Location = new System.Drawing.Point(1386, 667);
            this.trackLight1Y.Maximum = 50;
            this.trackLight1Y.Minimum = -50;
            this.trackLight1Y.Name = "trackLight1Y";
            this.trackLight1Y.Size = new System.Drawing.Size(60, 56);
            this.trackLight1Y.TabIndex = 74;
            this.trackLight1Y.Value = 3;
            this.trackLight1Y.Scroll += new System.EventHandler(this.trackLight1Y_Scroll);
            // 
            // trackLight1Z
            // 
            this.trackLight1Z.BackColor = System.Drawing.Color.LightBlue;
            this.trackLight1Z.Location = new System.Drawing.Point(1452, 667);
            this.trackLight1Z.Maximum = 50;
            this.trackLight1Z.Minimum = -50;
            this.trackLight1Z.Name = "trackLight1Z";
            this.trackLight1Z.Size = new System.Drawing.Size(60, 56);
            this.trackLight1Z.TabIndex = 75;
            this.trackLight1Z.Value = 5;
            this.trackLight1Z.Scroll += new System.EventHandler(this.trackLight1Z_Scroll);
            // 
            // numericLight1DiffuseR
            // 
            this.numericLight1DiffuseR.Location = new System.Drawing.Point(1426, 631);
            this.numericLight1DiffuseR.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericLight1DiffuseR.Name = "numericLight1DiffuseR";
            this.numericLight1DiffuseR.Size = new System.Drawing.Size(50, 22);
            this.numericLight1DiffuseR.TabIndex = 80;
            this.numericLight1DiffuseR.Value = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericLight1DiffuseR.ValueChanged += new System.EventHandler(this.numericLight1DiffuseR_ValueChanged);
            // 
            // numericLight1DiffuseG
            // 
            this.numericLight1DiffuseG.Location = new System.Drawing.Point(1482, 631);
            this.numericLight1DiffuseG.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericLight1DiffuseG.Name = "numericLight1DiffuseG";
            this.numericLight1DiffuseG.Size = new System.Drawing.Size(50, 22);
            this.numericLight1DiffuseG.TabIndex = 81;
            this.numericLight1DiffuseG.Value = new decimal(new int[] { 200, 0, 0, 0 });
            this.numericLight1DiffuseG.ValueChanged += new System.EventHandler(this.numericLight1DiffuseG_ValueChanged);
            // 
            // numericLight1DiffuseB
            // 
            this.numericLight1DiffuseB.Location = new System.Drawing.Point(1538, 631);
            this.numericLight1DiffuseB.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericLight1DiffuseB.Name = "numericLight1DiffuseB";
            this.numericLight1DiffuseB.Size = new System.Drawing.Size(50, 22);
            this.numericLight1DiffuseB.TabIndex = 82;
            this.numericLight1DiffuseB.Value = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericLight1DiffuseB.ValueChanged += new System.EventHandler(this.numericLight1DiffuseB_ValueChanged);
            // 
            // btnLight2
            // 
            this.btnLight2.Location = new System.Drawing.Point(1320, 729);
            this.btnLight2.Name = "btnLight2";
            this.btnLight2.Size = new System.Drawing.Size(100, 30);
            this.btnLight2.TabIndex = 76;
            this.btnLight2.Text = "Light2 OFF";
            this.btnLight2.UseVisualStyleBackColor = true;
            this.btnLight2.Click += new System.EventHandler(this.btnLight2_Click);
            // 
            // trackLight2X
            // 
            this.trackLight2X.BackColor = System.Drawing.Color.IndianRed;
            this.trackLight2X.Location = new System.Drawing.Point(1320, 765);
            this.trackLight2X.Maximum = 50;
            this.trackLight2X.Minimum = -50;
            this.trackLight2X.Name = "trackLight2X";
            this.trackLight2X.Size = new System.Drawing.Size(60, 56);
            this.trackLight2X.TabIndex = 77;
            this.trackLight2X.Value = 5;
            this.trackLight2X.Scroll += new System.EventHandler(this.trackLight2X_Scroll);
            // 
            // trackLight2Y
            // 
            this.trackLight2Y.BackColor = System.Drawing.Color.LightGreen;
            this.trackLight2Y.Location = new System.Drawing.Point(1386, 765);
            this.trackLight2Y.Maximum = 50;
            this.trackLight2Y.Minimum = -50;
            this.trackLight2Y.Name = "trackLight2Y";
            this.trackLight2Y.Size = new System.Drawing.Size(60, 56);
            this.trackLight2Y.TabIndex = 78;
            this.trackLight2Y.Value = -3;
            this.trackLight2Y.Scroll += new System.EventHandler(this.trackLight2Y_Scroll);
            // 
            // trackLight2Z
            // 
            this.trackLight2Z.BackColor = System.Drawing.Color.LightBlue;
            this.trackLight2Z.Location = new System.Drawing.Point(1452, 765);
            this.trackLight2Z.Maximum = 50;
            this.trackLight2Z.Minimum = -50;
            this.trackLight2Z.Name = "trackLight2Z";
            this.trackLight2Z.Size = new System.Drawing.Size(60, 56);
            this.trackLight2Z.TabIndex = 79;
            this.trackLight2Z.Value = 5;
            this.trackLight2Z.Scroll += new System.EventHandler(this.trackLight2Z_Scroll);
            // 
            // numericLight2DiffuseR
            // 
            this.numericLight2DiffuseR.Location = new System.Drawing.Point(1426, 729);
            this.numericLight2DiffuseR.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericLight2DiffuseR.Name = "numericLight2DiffuseR";
            this.numericLight2DiffuseR.Size = new System.Drawing.Size(50, 22);
            this.numericLight2DiffuseR.TabIndex = 83;
            this.numericLight2DiffuseR.Value = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericLight2DiffuseR.ValueChanged += new System.EventHandler(this.numericLight2DiffuseR_ValueChanged);
            // 
            // numericLight2DiffuseG
            // 
            this.numericLight2DiffuseG.Location = new System.Drawing.Point(1482, 729);
            this.numericLight2DiffuseG.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericLight2DiffuseG.Name = "numericLight2DiffuseG";
            this.numericLight2DiffuseG.Size = new System.Drawing.Size(50, 22);
            this.numericLight2DiffuseG.TabIndex = 84;
            this.numericLight2DiffuseG.Value = new decimal(new int[] { 150, 0, 0, 0 });
            this.numericLight2DiffuseG.ValueChanged += new System.EventHandler(this.numericLight2DiffuseG_ValueChanged);
            // 
            // numericLight2DiffuseB
            // 
            this.numericLight2DiffuseB.Location = new System.Drawing.Point(1538, 729);
            this.numericLight2DiffuseB.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericLight2DiffuseB.Name = "numericLight2DiffuseB";
            this.numericLight2DiffuseB.Size = new System.Drawing.Size(50, 22);
            this.numericLight2DiffuseB.TabIndex = 85;
            this.numericLight2DiffuseB.Value = new decimal(new int[] { 255, 0, 0, 0 });
            this.numericLight2DiffuseB.ValueChanged += new System.EventHandler(this.numericLight2DiffuseB_ValueChanged);
            // 
            // groupBlending
            // 
            this.groupBlending.Controls.Add(this.chkBlending);
            this.groupBlending.Controls.Add(this.labelAlpha);
            this.groupBlending.Controls.Add(this.numericAlpha);
            this.groupBlending.Location = new System.Drawing.Point(1580, 13);
            this.groupBlending.Name = "groupBlending";
            this.groupBlending.Size = new System.Drawing.Size(200, 120);
            this.groupBlending.TabIndex = 80;
            this.groupBlending.TabStop = false;
            this.groupBlending.Text = "Transparency/Blending";
            // 
            // chkBlending
            // 
            this.chkBlending.AutoSize = true;
            this.chkBlending.Location = new System.Drawing.Point(10, 25);
            this.chkBlending.Name = "chkBlending";
            this.chkBlending.Size = new System.Drawing.Size(135, 21);
            this.chkBlending.TabIndex = 0;
            this.chkBlending.Text = "Enable Blending";
            this.chkBlending.UseVisualStyleBackColor = true;
            this.chkBlending.CheckedChanged += new System.EventHandler(this.chkBlending_CheckedChanged);
            // 
            // labelAlpha
            // 
            this.labelAlpha.AutoSize = true;
            this.labelAlpha.Location = new System.Drawing.Point(10, 55);
            this.labelAlpha.Name = "labelAlpha";
            this.labelAlpha.Size = new System.Drawing.Size(90, 17);
            this.labelAlpha.TabIndex = 1;
            this.labelAlpha.Text = "Alpha Value:";
            // 
            // numericAlpha
            // 
            this.numericAlpha.Location = new System.Drawing.Point(10, 75);
            this.numericAlpha.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericAlpha.Name = "numericAlpha";
            this.numericAlpha.Size = new System.Drawing.Size(80, 22);
            this.numericAlpha.TabIndex = 2;
            this.numericAlpha.Value = new decimal(new int[] { 50, 0, 0, 0 });
            this.numericAlpha.ValueChanged += new System.EventHandler(this.numericAlpha_ValueChanged);
            // 
            // groupFog
            // 
            this.groupFog.Controls.Add(this.chkFog);
            this.groupFog.Controls.Add(this.labelFogMode);
            this.groupFog.Controls.Add(this.comboFogMode);
            this.groupFog.Controls.Add(this.labelFogDensity);
            this.groupFog.Controls.Add(this.numericFogDensity);
            this.groupFog.Controls.Add(this.labelFogStart);
            this.groupFog.Controls.Add(this.numericFogStart);
            this.groupFog.Controls.Add(this.labelFogEnd);
            this.groupFog.Controls.Add(this.numericFogEnd);
            this.groupFog.Location = new System.Drawing.Point(1580, 139);
            this.groupFog.Name = "groupFog";
            this.groupFog.Size = new System.Drawing.Size(200, 280);
            this.groupFog.TabIndex = 81;
            this.groupFog.TabStop = false;
            this.groupFog.Text = "Fog Effects";
            // 
            // chkFog
            // 
            this.chkFog.AutoSize = true;
            this.chkFog.Location = new System.Drawing.Point(10, 25);
            this.chkFog.Name = "chkFog";
            this.chkFog.Size = new System.Drawing.Size(100, 21);
            this.chkFog.TabIndex = 0;
            this.chkFog.Text = "Enable Fog";
            this.chkFog.UseVisualStyleBackColor = true;
            this.chkFog.CheckedChanged += new System.EventHandler(this.chkFog_CheckedChanged);
            // 
            // labelFogMode
            // 
            this.labelFogMode.AutoSize = true;
            this.labelFogMode.Location = new System.Drawing.Point(10, 55);
            this.labelFogMode.Name = "labelFogMode";
            this.labelFogMode.Size = new System.Drawing.Size(75, 17);
            this.labelFogMode.TabIndex = 1;
            this.labelFogMode.Text = "Fog Mode:";
            // 
            // comboFogMode
            // 
            this.comboFogMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFogMode.FormattingEnabled = true;
            this.comboFogMode.Items.AddRange(new object[] { "EXP", "EXP2", "LINEAR" });
            this.comboFogMode.Location = new System.Drawing.Point(10, 75);
            this.comboFogMode.Name = "comboFogMode";
            this.comboFogMode.Size = new System.Drawing.Size(120, 24);
            this.comboFogMode.TabIndex = 2;
            this.comboFogMode.SelectedIndex = 0;
            this.comboFogMode.SelectedIndexChanged += new System.EventHandler(this.comboFogMode_SelectedIndexChanged);
            // 
            // labelFogDensity
            // 
            this.labelFogDensity.AutoSize = true;
            this.labelFogDensity.Location = new System.Drawing.Point(10, 110);
            this.labelFogDensity.Name = "labelFogDensity";
            this.labelFogDensity.Size = new System.Drawing.Size(85, 17);
            this.labelFogDensity.TabIndex = 3;
            this.labelFogDensity.Text = "Fog Density:";
            // 
            // numericFogDensity
            // 
            this.numericFogDensity.DecimalPlaces = 2;
            this.numericFogDensity.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numericFogDensity.Location = new System.Drawing.Point(10, 130);
            this.numericFogDensity.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numericFogDensity.Name = "numericFogDensity";
            this.numericFogDensity.Size = new System.Drawing.Size(80, 22);
            this.numericFogDensity.TabIndex = 4;
            this.numericFogDensity.Value = new decimal(new int[] { 35, 0, 0, 131072 });
            this.numericFogDensity.ValueChanged += new System.EventHandler(this.numericFogDensity_ValueChanged);
            // 
            // labelFogStart
            // 
            this.labelFogStart.AutoSize = true;
            this.labelFogStart.Location = new System.Drawing.Point(10, 165);
            this.labelFogStart.Name = "labelFogStart";
            this.labelFogStart.Size = new System.Drawing.Size(72, 17);
            this.labelFogStart.TabIndex = 5;
            this.labelFogStart.Text = "Fog Start:";
            // 
            // numericFogStart
            // 
            this.numericFogStart.Location = new System.Drawing.Point(10, 185);
            this.numericFogStart.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.numericFogStart.Name = "numericFogStart";
            this.numericFogStart.Size = new System.Drawing.Size(80, 22);
            this.numericFogStart.TabIndex = 6;
            this.numericFogStart.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericFogStart.ValueChanged += new System.EventHandler(this.numericFogStart_ValueChanged);
            // 
            // labelFogEnd
            // 
            this.labelFogEnd.AutoSize = true;
            this.labelFogEnd.Location = new System.Drawing.Point(10, 220);
            this.labelFogEnd.Name = "labelFogEnd";
            this.labelFogEnd.Size = new System.Drawing.Size(65, 17);
            this.labelFogEnd.TabIndex = 7;
            this.labelFogEnd.Text = "Fog End:";
            // 
            // numericFogEnd
            // 
            this.numericFogEnd.Location = new System.Drawing.Point(10, 240);
            this.numericFogEnd.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            this.numericFogEnd.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericFogEnd.Name = "numericFogEnd";
            this.numericFogEnd.Size = new System.Drawing.Size(80, 22);
            this.numericFogEnd.TabIndex = 8;
            this.numericFogEnd.Value = new decimal(new int[] { 50, 0, 0, 0 });
            this.numericFogEnd.ValueChanged += new System.EventHandler(this.numericFogEnd_ValueChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1800, 850);
            this.Controls.Add(this.groupFog);
            this.Controls.Add(this.groupBlending);
            this.Controls.Add(this.numericLight2DiffuseB);
            this.Controls.Add(this.numericLight2DiffuseG);
            this.Controls.Add(this.numericLight2DiffuseR);
            this.Controls.Add(this.trackLight2Z);
            this.Controls.Add(this.trackLight2Y);
            this.Controls.Add(this.trackLight2X);
            this.Controls.Add(this.btnLight2);
            this.Controls.Add(this.numericLight1DiffuseB);
            this.Controls.Add(this.numericLight1DiffuseG);
            this.Controls.Add(this.numericLight1DiffuseR);
            this.Controls.Add(this.trackLight1Z);
            this.Controls.Add(this.trackLight1Y);
            this.Controls.Add(this.trackLight1X);
            this.Controls.Add(this.btnLight1);
            this.Controls.Add(this.groupGlobalAmbient);
            this.Controls.Add(this.numericAttenuationQuadratic);
            this.Controls.Add(this.numericAttenuationLinear);
            this.Controls.Add(this.numericAttenuationConstant);
            this.Controls.Add(this.labelAttenuation);
            this.Controls.Add(this.numericSpotExponent);
            this.Controls.Add(this.labelSpotExponent);
            this.Controls.Add(this.numericSpotCutoff);
            this.Controls.Add(this.labelSpotCutoff);
            this.Controls.Add(this.chkLight0Spotlight);
            this.Controls.Add(this.groupMaterial);
            this.Controls.Add(this.groupShading);
            this.Controls.Add(this.btnCone);
            this.Controls.Add(this.btnSphere);
            this.Controls.Add(this.btnLightsNo);
            this.Controls.Add(this.numericLight0Specular_Blue);
            this.Controls.Add(this.numericLight0Specular_Green);
            this.Controls.Add(this.numericLight0Specular_Red);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.numericLight0Difuse_Blue);
            this.Controls.Add(this.numericLight0Difuse_Green);
            this.Controls.Add(this.numericLight0Difuse_Red);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.numericLight0Ambient_Blue);
            this.Controls.Add(this.numericLight0Ambient_Green);
            this.Controls.Add(this.numericLight0Ambient_Red);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.trackLight0PositionZ);
            this.Controls.Add(this.trackLight0PositionY);
            this.Controls.Add(this.trackLight0PositionX);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnLight0Reset);
            this.Controls.Add(this.btnLight0);
            this.Controls.Add(this.btnLights);
            this.Controls.Add(this.btnResetObjects);
            this.Controls.Add(this.btnCubeT);
            this.Controls.Add(this.btnCubeQ);
            this.Controls.Add(this.btnShowAxes);
            this.Controls.Add(this.btnMouseControl3D);
            this.Controls.Add(this.numericCameraDepth);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.numericZeye);
            this.Controls.Add(this.numericYeye);
            this.Controls.Add(this.numericXeye);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnMouseControl2D);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GlControl1);
            this.Name = "Form1";
            this.Text = "Illumination";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericXeye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericYeye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericZeye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericCameraDepth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight0PositionX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight0PositionY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight0PositionZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Ambient_Red)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Ambient_Green)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Ambient_Blue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Difuse_Blue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Difuse_Green)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Difuse_Red)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Specular_Blue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Specular_Green)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight0Specular_Red)).EndInit();
            this.groupShading.ResumeLayout(false);
            this.groupShading.PerformLayout();
            this.groupMaterial.ResumeLayout(false);
            this.groupMaterial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatAmbientR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatAmbientG)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatAmbientB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatDiffuseR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatDiffuseG)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatDiffuseB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatSpecularR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatSpecularG)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatSpecularB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatShininess)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericSpotCutoff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericSpotExponent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAttenuationConstant)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAttenuationLinear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAttenuationQuadratic)).EndInit();
            this.groupGlobalAmbient.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericGlobalAmbientRed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericGlobalAmbientGreen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericGlobalAmbientBlue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight1X)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight1Y)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight1Z)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight2X)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight2Y)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLight2Z)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight1DiffuseR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight1DiffuseG)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight1DiffuseB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight2DiffuseR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight2DiffuseG)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLight2DiffuseB)).EndInit();
            this.groupBlending.ResumeLayout(false);
            this.groupBlending.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericAlpha)).EndInit();
            this.groupFog.ResumeLayout(false);
            this.groupFog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericFogDensity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFogStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFogEnd)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private OpenTK.GLControl GlControl1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnMouseControl2D;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericXeye;
        private System.Windows.Forms.NumericUpDown numericYeye;
        private System.Windows.Forms.NumericUpDown numericZeye;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericCameraDepth;
        private System.Windows.Forms.Button btnMouseControl3D;
        private System.Windows.Forms.Button btnShowAxes;
        private System.Windows.Forms.Button btnCubeQ;
        private System.Windows.Forms.Button btnCubeT;
        private System.Windows.Forms.Button btnResetObjects;
        private System.Windows.Forms.Button btnLights;
        private System.Windows.Forms.Button btnLight0;
        private System.Windows.Forms.Button btnLight0Reset;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TrackBar trackLight0PositionX;
        private System.Windows.Forms.TrackBar trackLight0PositionY;
        private System.Windows.Forms.TrackBar trackLight0PositionZ;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown numericLight0Ambient_Red;
        private System.Windows.Forms.NumericUpDown numericLight0Ambient_Green;
        private System.Windows.Forms.NumericUpDown numericLight0Ambient_Blue;
        private System.Windows.Forms.NumericUpDown numericLight0Difuse_Blue;
        private System.Windows.Forms.NumericUpDown numericLight0Difuse_Green;
        private System.Windows.Forms.NumericUpDown numericLight0Difuse_Red;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.NumericUpDown numericLight0Specular_Blue;
        private System.Windows.Forms.NumericUpDown numericLight0Specular_Green;
        private System.Windows.Forms.NumericUpDown numericLight0Specular_Red;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Button btnLightsNo;
        private System.Windows.Forms.Button btnSphere;
        private System.Windows.Forms.Button btnCone;
        private System.Windows.Forms.GroupBox groupShading;
        private System.Windows.Forms.RadioButton radioFlat;
        private System.Windows.Forms.RadioButton radioSmooth;
        private System.Windows.Forms.GroupBox groupMaterial;
        private System.Windows.Forms.Label labelMatAmbient;
        private System.Windows.Forms.NumericUpDown numericMatAmbientR;
        private System.Windows.Forms.NumericUpDown numericMatAmbientG;
        private System.Windows.Forms.NumericUpDown numericMatAmbientB;
        private System.Windows.Forms.Label labelMatDiffuse;
        private System.Windows.Forms.NumericUpDown numericMatDiffuseR;
        private System.Windows.Forms.NumericUpDown numericMatDiffuseG;
        private System.Windows.Forms.NumericUpDown numericMatDiffuseB;
        private System.Windows.Forms.Label labelMatSpecular;
        private System.Windows.Forms.NumericUpDown numericMatSpecularR;
        private System.Windows.Forms.NumericUpDown numericMatSpecularG;
        private System.Windows.Forms.NumericUpDown numericMatSpecularB;
        private System.Windows.Forms.Label labelMatShininess;
        private System.Windows.Forms.NumericUpDown numericMatShininess;
        private System.Windows.Forms.CheckBox chkLight0Spotlight;
        private System.Windows.Forms.NumericUpDown numericSpotCutoff;
        private System.Windows.Forms.NumericUpDown numericSpotExponent;
        private System.Windows.Forms.Label labelSpotCutoff;
        private System.Windows.Forms.Label labelSpotExponent;
        private System.Windows.Forms.NumericUpDown numericAttenuationConstant;
        private System.Windows.Forms.NumericUpDown numericAttenuationLinear;
        private System.Windows.Forms.NumericUpDown numericAttenuationQuadratic;
        private System.Windows.Forms.Label labelAttenuation;
        private System.Windows.Forms.GroupBox groupGlobalAmbient;
        private System.Windows.Forms.NumericUpDown numericGlobalAmbientRed;
        private System.Windows.Forms.NumericUpDown numericGlobalAmbientGreen;
        private System.Windows.Forms.NumericUpDown numericGlobalAmbientBlue;
        private System.Windows.Forms.Button btnLight1;
        private System.Windows.Forms.TrackBar trackLight1X;
        private System.Windows.Forms.TrackBar trackLight1Y;
        private System.Windows.Forms.TrackBar trackLight1Z;
        private System.Windows.Forms.Button btnLight2;
        private System.Windows.Forms.TrackBar trackLight2X;
        private System.Windows.Forms.TrackBar trackLight2Y;
        private System.Windows.Forms.TrackBar trackLight2Z;
        private System.Windows.Forms.GroupBox groupBlending;
        private System.Windows.Forms.CheckBox chkBlending;
        private System.Windows.Forms.NumericUpDown numericAlpha;
        private System.Windows.Forms.Label labelAlpha;
        private System.Windows.Forms.GroupBox groupFog;
        private System.Windows.Forms.CheckBox chkFog;
        private System.Windows.Forms.ComboBox comboFogMode;
        private System.Windows.Forms.Label labelFogMode;
        private System.Windows.Forms.NumericUpDown numericFogDensity;
        private System.Windows.Forms.Label labelFogDensity;
        private System.Windows.Forms.NumericUpDown numericFogStart;
        private System.Windows.Forms.NumericUpDown numericFogEnd;
        private System.Windows.Forms.Label labelFogStart;
        private System.Windows.Forms.Label labelFogEnd;
        private System.Windows.Forms.NumericUpDown numericLight1DiffuseR;
        private System.Windows.Forms.NumericUpDown numericLight1DiffuseG;
        private System.Windows.Forms.NumericUpDown numericLight1DiffuseB;
        private System.Windows.Forms.NumericUpDown numericLight2DiffuseR;
        private System.Windows.Forms.NumericUpDown numericLight2DiffuseG;
        private System.Windows.Forms.NumericUpDown numericLight2DiffuseB;
    }
}

