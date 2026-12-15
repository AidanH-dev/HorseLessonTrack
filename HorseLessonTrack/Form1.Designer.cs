namespace HorseLessonTrack
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpLesson = new GroupBox();
            lblLessonType = new Label();
            cboLessonType = new ComboBox();
            lblHorse = new Label();
            cboHorse = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblHours = new Label();
            numHours = new NumericUpDown();
            lblSkills = new Label();
            txtSkills = new TextBox();
            lblJumpHeight = new Label();
            numJumpHeight = new NumericUpDown();
            lblTrailName = new Label();
            txtTrailName = new TextBox();
            lblDistance = new Label();
            numDistance = new NumericUpDown();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnAddLesson = new Button();
            grpHorse = new GroupBox();
            lblHorseName = new Label();
            txtHorseName = new TextBox();
            lblBreed = new Label();
            txtBreed = new TextBox();
            lblAge = new Label();
            numAge = new NumericUpDown();
            btnAddHorse = new Button();
            grpHistory = new GroupBox();
            lblFilter = new Label();
            cboFilterHorse = new ComboBox();
            cboFilterType = new ComboBox();
            lstLessons = new ListBox();
            grpStats = new GroupBox();
            lblTotalHours = new Label();
            lblLevel = new Label();
            lblFavoriteHorse = new Label();
            lblTopSkill = new Label();
            grpLesson.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJumpHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDistance).BeginInit();
            grpHorse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            grpHistory.SuspendLayout();
            grpStats.SuspendLayout();
            SuspendLayout();
            // 
            // grpLesson
            // 
            grpLesson.Controls.Add(lblLessonType);
            grpLesson.Controls.Add(cboLessonType);
            grpLesson.Controls.Add(lblHorse);
            grpLesson.Controls.Add(cboHorse);
            grpLesson.Controls.Add(lblDate);
            grpLesson.Controls.Add(dtpDate);
            grpLesson.Controls.Add(lblHours);
            grpLesson.Controls.Add(numHours);
            grpLesson.Controls.Add(lblSkills);
            grpLesson.Controls.Add(txtSkills);
            grpLesson.Controls.Add(lblJumpHeight);
            grpLesson.Controls.Add(numJumpHeight);
            grpLesson.Controls.Add(lblTrailName);
            grpLesson.Controls.Add(txtTrailName);
            grpLesson.Controls.Add(lblDistance);
            grpLesson.Controls.Add(numDistance);
            grpLesson.Controls.Add(lblNotes);
            grpLesson.Controls.Add(txtNotes);
            grpLesson.Controls.Add(btnAddLesson);
            grpLesson.Location = new Point(12, 12);
            grpLesson.Name = "grpLesson";
            grpLesson.Size = new Size(420, 370);
            grpLesson.TabIndex = 0;
            grpLesson.TabStop = false;
            grpLesson.Text = "Log a Lesson";
            // 
            // lblLessonType
            // 
            lblLessonType.AutoSize = true;
            lblLessonType.Location = new Point(15, 31);
            lblLessonType.Name = "lblLessonType";
            lblLessonType.Size = new Size(74, 15);
            lblLessonType.TabIndex = 0;
            lblLessonType.Text = "Lesson Type:";
            // 
            // cboLessonType
            // 
            cboLessonType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLessonType.FormattingEnabled = true;
            cboLessonType.Location = new Point(130, 28);
            cboLessonType.Name = "cboLessonType";
            cboLessonType.Size = new Size(260, 23);
            cboLessonType.TabIndex = 1;
            // 
            // lblHorse
            // 
            lblHorse.AutoSize = true;
            lblHorse.Location = new Point(15, 61);
            lblHorse.Name = "lblHorse";
            lblHorse.Size = new Size(41, 15);
            lblHorse.TabIndex = 2;
            lblHorse.Text = "Horse:";
            // 
            // cboHorse
            // 
            cboHorse.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHorse.FormattingEnabled = true;
            cboHorse.Location = new Point(130, 58);
            cboHorse.Name = "cboHorse";
            cboHorse.Size = new Size(260, 23);
            cboHorse.TabIndex = 3;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(15, 91);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(34, 15);
            lblDate.TabIndex = 4;
            lblDate.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(130, 88);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(260, 23);
            dtpDate.TabIndex = 5;
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.Location = new Point(15, 121);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(42, 15);
            lblHours.TabIndex = 6;
            lblHours.Text = "Hours:";
            // 
            // numHours
            // 
            numHours.DecimalPlaces = 1;
            numHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numHours.Location = new Point(130, 118);
            numHours.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numHours.Name = "numHours";
            numHours.Size = new Size(80, 23);
            numHours.TabIndex = 7;
            numHours.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSkills
            // 
            lblSkills.AutoSize = true;
            lblSkills.Location = new Point(15, 151);
            lblSkills.Name = "lblSkills";
            lblSkills.Size = new Size(88, 15);
            lblSkills.TabIndex = 8;
            lblSkills.Text = "Skills (comma):";
            // 
            // txtSkills
            // 
            txtSkills.Location = new Point(130, 148);
            txtSkills.Name = "txtSkills";
            txtSkills.Size = new Size(260, 23);
            txtSkills.TabIndex = 9;
            // 
            // lblJumpHeight
            // 
            lblJumpHeight.AutoSize = true;
            lblJumpHeight.Location = new Point(15, 181);
            lblJumpHeight.Name = "lblJumpHeight";
            lblJumpHeight.Size = new Size(97, 15);
            lblJumpHeight.TabIndex = 10;
            lblJumpHeight.Text = "Jump Height (ft):";
            // 
            // numJumpHeight
            // 
            numJumpHeight.DecimalPlaces = 1;
            numJumpHeight.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numJumpHeight.Location = new Point(130, 178);
            numJumpHeight.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numJumpHeight.Name = "numJumpHeight";
            numJumpHeight.Size = new Size(80, 23);
            numJumpHeight.TabIndex = 11;
            // 
            // lblTrailName
            // 
            lblTrailName.AutoSize = true;
            lblTrailName.Location = new Point(15, 211);
            lblTrailName.Name = "lblTrailName";
            lblTrailName.Size = new Size(67, 15);
            lblTrailName.TabIndex = 12;
            lblTrailName.Text = "Trail Name:";
            // 
            // txtTrailName
            // 
            txtTrailName.Location = new Point(130, 208);
            txtTrailName.Name = "txtTrailName";
            txtTrailName.Size = new Size(260, 23);
            txtTrailName.TabIndex = 13;
            // 
            // lblDistance
            // 
            lblDistance.AutoSize = true;
            lblDistance.Location = new Point(15, 241);
            lblDistance.Name = "lblDistance";
            lblDistance.Size = new Size(80, 15);
            lblDistance.TabIndex = 14;
            lblDistance.Text = "Distance (mi):";
            // 
            // numDistance
            // 
            numDistance.DecimalPlaces = 1;
            numDistance.Location = new Point(130, 238);
            numDistance.Name = "numDistance";
            numDistance.Size = new Size(80, 23);
            numDistance.TabIndex = 15;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(15, 271);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(41, 15);
            lblNotes.TabIndex = 16;
            lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(130, 268);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(260, 55);
            txtNotes.TabIndex = 17;
            // 
            // btnAddLesson
            // 
            btnAddLesson.Location = new Point(130, 330);
            btnAddLesson.Name = "btnAddLesson";
            btnAddLesson.Size = new Size(110, 28);
            btnAddLesson.TabIndex = 18;
            btnAddLesson.Text = "Add Lesson";
            btnAddLesson.UseVisualStyleBackColor = true;
            // 
            // grpHorse
            // 
            grpHorse.Controls.Add(lblHorseName);
            grpHorse.Controls.Add(txtHorseName);
            grpHorse.Controls.Add(lblBreed);
            grpHorse.Controls.Add(txtBreed);
            grpHorse.Controls.Add(lblAge);
            grpHorse.Controls.Add(numAge);
            grpHorse.Controls.Add(btnAddHorse);
            grpHorse.Location = new Point(12, 390);
            grpHorse.Name = "grpHorse";
            grpHorse.Size = new Size(420, 160);
            grpHorse.TabIndex = 1;
            grpHorse.TabStop = false;
            grpHorse.Text = "Add a Horse";
            // 
            // lblHorseName
            // 
            lblHorseName.AutoSize = true;
            lblHorseName.Location = new Point(15, 31);
            lblHorseName.Name = "lblHorseName";
            lblHorseName.Size = new Size(42, 15);
            lblHorseName.TabIndex = 0;
            lblHorseName.Text = "Name:";
            // 
            // txtHorseName
            // 
            txtHorseName.Location = new Point(110, 28);
            txtHorseName.Name = "txtHorseName";
            txtHorseName.Size = new Size(200, 23);
            txtHorseName.TabIndex = 1;
            // 
            // lblBreed
            // 
            lblBreed.AutoSize = true;
            lblBreed.Location = new Point(15, 61);
            lblBreed.Name = "lblBreed";
            lblBreed.Size = new Size(40, 15);
            lblBreed.TabIndex = 2;
            lblBreed.Text = "Breed:";
            // 
            // txtBreed
            // 
            txtBreed.Location = new Point(110, 58);
            txtBreed.Name = "txtBreed";
            txtBreed.Size = new Size(200, 23);
            txtBreed.TabIndex = 3;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(15, 91);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 4;
            lblAge.Text = "Age:";
            // 
            // numAge
            // 
            numAge.Location = new Point(110, 88);
            numAge.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(80, 23);
            numAge.TabIndex = 5;
            // 
            // btnAddHorse
            // 
            btnAddHorse.Location = new Point(110, 120);
            btnAddHorse.Name = "btnAddHorse";
            btnAddHorse.Size = new Size(110, 28);
            btnAddHorse.TabIndex = 6;
            btnAddHorse.Text = "Add Horse";
            btnAddHorse.UseVisualStyleBackColor = true;
            // 
            // grpHistory
            // 
            grpHistory.Controls.Add(lblFilter);
            grpHistory.Controls.Add(cboFilterHorse);
            grpHistory.Controls.Add(cboFilterType);
            grpHistory.Controls.Add(lstLessons);
            grpHistory.Location = new Point(444, 12);
            grpHistory.Name = "grpHistory";
            grpHistory.Size = new Size(428, 370);
            grpHistory.TabIndex = 2;
            grpHistory.TabStop = false;
            grpHistory.Text = "Lesson History";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(15, 31);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(52, 15);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Filter by:";
            // 
            // cboFilterHorse
            // 
            cboFilterHorse.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterHorse.FormattingEnabled = true;
            cboFilterHorse.Location = new Point(90, 28);
            cboFilterHorse.Name = "cboFilterHorse";
            cboFilterHorse.Size = new Size(150, 23);
            cboFilterHorse.TabIndex = 1;
            // 
            // cboFilterType
            // 
            cboFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterType.FormattingEnabled = true;
            cboFilterType.Location = new Point(250, 28);
            cboFilterType.Name = "cboFilterType";
            cboFilterType.Size = new Size(160, 23);
            cboFilterType.TabIndex = 2;
            // 
            // lstLessons
            // 
            lstLessons.FormattingEnabled = true;
            lstLessons.Location = new Point(15, 62);
            lstLessons.Name = "lstLessons";
            lstLessons.Size = new Size(398, 289);
            lstLessons.TabIndex = 3;
            // 
            // grpStats
            // 
            grpStats.Controls.Add(lblTotalHours);
            grpStats.Controls.Add(lblLevel);
            grpStats.Controls.Add(lblFavoriteHorse);
            grpStats.Controls.Add(lblTopSkill);
            grpStats.Location = new Point(444, 390);
            grpStats.Name = "grpStats";
            grpStats.Size = new Size(428, 160);
            grpStats.TabIndex = 3;
            grpStats.TabStop = false;
            grpStats.Text = "My Stats";
            // 
            // lblTotalHours
            // 
            lblTotalHours.AutoSize = true;
            lblTotalHours.Location = new Point(15, 30);
            lblTotalHours.Name = "lblTotalHours";
            lblTotalHours.Size = new Size(71, 15);
            lblTotalHours.TabIndex = 0;
            lblTotalHours.Text = "Total Hours:";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(15, 58);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(96, 15);
            lblLevel.TabIndex = 1;
            lblLevel.Text = "Experience Level:";
            // 
            // lblFavoriteHorse
            // 
            lblFavoriteHorse.AutoSize = true;
            lblFavoriteHorse.Location = new Point(15, 86);
            lblFavoriteHorse.Name = "lblFavoriteHorse";
            lblFavoriteHorse.Size = new Size(86, 15);
            lblFavoriteHorse.TabIndex = 2;
            lblFavoriteHorse.Text = "Favorite Horse:";
            // 
            // lblTopSkill
            // 
            lblTopSkill.AutoSize = true;
            lblTopSkill.Location = new Point(15, 114);
            lblTopSkill.Name = "lblTopSkill";
            lblTopSkill.Size = new Size(113, 15);
            lblTopSkill.TabIndex = 3;
            lblTopSkill.Text = "Most Practiced Skill:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1779, 815);
            Controls.Add(grpLesson);
            Controls.Add(grpHorse);
            Controls.Add(grpHistory);
            Controls.Add(grpStats);
            Name = "Form1";
            Text = "Riding Log";
            grpLesson.ResumeLayout(false);
            grpLesson.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJumpHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDistance).EndInit();
            grpHorse.ResumeLayout(false);
            grpHorse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            grpHistory.ResumeLayout(false);
            grpHistory.PerformLayout();
            grpStats.ResumeLayout(false);
            grpStats.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // "Log a Lesson" box
        private GroupBox grpLesson;
        private Label lblLessonType;
        private ComboBox cboLessonType;
        private Label lblHorse;
        private ComboBox cboHorse;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblHours;
        private NumericUpDown numHours;
        private Label lblSkills;
        private TextBox txtSkills;
        private Label lblJumpHeight;
        private NumericUpDown numJumpHeight;
        private Label lblTrailName;
        private TextBox txtTrailName;
        private Label lblDistance;
        private NumericUpDown numDistance;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnAddLesson;

        // "Add a Horse" box
        private GroupBox grpHorse;
        private Label lblHorseName;
        private TextBox txtHorseName;
        private Label lblBreed;
        private TextBox txtBreed;
        private Label lblAge;
        private NumericUpDown numAge;
        private Button btnAddHorse;

        // "Lesson History" box
        private GroupBox grpHistory;
        private Label lblFilter;
        private ComboBox cboFilterHorse;
        private ComboBox cboFilterType;
        private ListBox lstLessons;

        // "My Stats" box
        private GroupBox grpStats;
        private Label lblTotalHours;
        private Label lblLevel;
        private Label lblFavoriteHorse;
        private Label lblTopSkill;
    }
}
