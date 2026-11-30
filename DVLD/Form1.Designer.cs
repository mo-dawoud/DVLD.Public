namespace DVLD
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.AppSM = new System.Windows.Forms.ToolStripMenuItem();
            this.smDrivingLicensesServices = new System.Windows.Forms.ToolStripMenuItem();
            this.smNewDrivingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smLocalLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smInternationalLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smRenewDrivingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smReplacement = new System.Windows.Forms.ToolStripMenuItem();
            this.smReleaseDetainedLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smRetakeTest = new System.Windows.Forms.ToolStripMenuItem();
            this.smManageApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.smLocalDrivingLicenseApp = new System.Windows.Forms.ToolStripMenuItem();
            this.smInternationalDLApp = new System.Windows.Forms.ToolStripMenuItem();
            this.smDetainLicenses = new System.Windows.Forms.ToolStripMenuItem();
            this.smManageDetainedLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smDetaineLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smReleaseDetainedLicenses = new System.Windows.Forms.ToolStripMenuItem();
            this.smManageApplicationTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.smManageTestTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.sToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.sToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.sToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.smCurrentAccountInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.smChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.smSignOut = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AppSM,
            this.sToolStripMenuItem,
            this.sToolStripMenuItem1,
            this.sToolStripMenuItem2,
            this.sToolStripMenuItem3});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::DVLD.Properties.Resources.IconLogo;
            this.pictureBox1.Location = new System.Drawing.Point(0, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 426);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // AppSM
            // 
            this.AppSM.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smDrivingLicensesServices,
            this.smManageApplications,
            this.smDetainLicenses,
            this.smManageApplicationTypes,
            this.smManageTestTypes});
            this.AppSM.Image = global::DVLD.Properties.Resources.Applications_64;
            this.AppSM.Name = "AppSM";
            this.AppSM.Size = new System.Drawing.Size(101, 20);
            this.AppSM.Text = "Applications";
            // 
            // smDrivingLicensesServices
            // 
            this.smDrivingLicensesServices.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smNewDrivingLicense,
            this.smRenewDrivingLicense,
            this.smReplacement,
            this.smReleaseDetainedLicense,
            this.smRetakeTest});
            this.smDrivingLicensesServices.Image = global::DVLD.Properties.Resources.Driver_License_48;
            this.smDrivingLicensesServices.Name = "smDrivingLicensesServices";
            this.smDrivingLicensesServices.Size = new System.Drawing.Size(213, 22);
            this.smDrivingLicensesServices.Text = "Driving Licenses Services";
            // 
            // smNewDrivingLicense
            // 
            this.smNewDrivingLicense.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smLocalLicense,
            this.smInternationalLicense});
            this.smNewDrivingLicense.Image = global::DVLD.Properties.Resources.New_Driving_License_32;
            this.smNewDrivingLicense.Name = "smNewDrivingLicense";
            this.smNewDrivingLicense.Size = new System.Drawing.Size(296, 22);
            this.smNewDrivingLicense.Text = "New Driving License";
            // 
            // smLocalLicense
            // 
            this.smLocalLicense.Image = global::DVLD.Properties.Resources.Local_32;
            this.smLocalLicense.Name = "smLocalLicense";
            this.smLocalLicense.Size = new System.Drawing.Size(183, 22);
            this.smLocalLicense.Text = "Local License";
            // 
            // smInternationalLicense
            // 
            this.smInternationalLicense.Image = global::DVLD.Properties.Resources.International_32;
            this.smInternationalLicense.Name = "smInternationalLicense";
            this.smInternationalLicense.Size = new System.Drawing.Size(183, 22);
            this.smInternationalLicense.Text = "International License";
            // 
            // smRenewDrivingLicense
            // 
            this.smRenewDrivingLicense.Image = global::DVLD.Properties.Resources.Renew_Driving_License_32;
            this.smRenewDrivingLicense.Name = "smRenewDrivingLicense";
            this.smRenewDrivingLicense.Size = new System.Drawing.Size(296, 22);
            this.smRenewDrivingLicense.Text = "Renew Driving License";
            // 
            // smReplacement
            // 
            this.smReplacement.Image = global::DVLD.Properties.Resources.Renew_Driving_License_32;
            this.smReplacement.Name = "smReplacement";
            this.smReplacement.Size = new System.Drawing.Size(296, 22);
            this.smReplacement.Text = "Replacement for Lost or Damaged License";
            // 
            // smReleaseDetainedLicense
            // 
            this.smReleaseDetainedLicense.Image = global::DVLD.Properties.Resources.Detained_Driving_License_32;
            this.smReleaseDetainedLicense.Name = "smReleaseDetainedLicense";
            this.smReleaseDetainedLicense.Size = new System.Drawing.Size(296, 22);
            this.smReleaseDetainedLicense.Text = "Release Detained License";
            // 
            // smRetakeTest
            // 
            this.smRetakeTest.Image = global::DVLD.Properties.Resources.Retake_Test_32;
            this.smRetakeTest.Name = "smRetakeTest";
            this.smRetakeTest.Size = new System.Drawing.Size(296, 22);
            this.smRetakeTest.Text = "Retake Test";
            // 
            // smManageApplications
            // 
            this.smManageApplications.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smLocalDrivingLicenseApp,
            this.smInternationalDLApp});
            this.smManageApplications.Image = global::DVLD.Properties.Resources.Applications;
            this.smManageApplications.Name = "smManageApplications";
            this.smManageApplications.Size = new System.Drawing.Size(213, 22);
            this.smManageApplications.Text = "Manage Applications";
            // 
            // smLocalDrivingLicenseApp
            // 
            this.smLocalDrivingLicenseApp.Image = global::DVLD.Properties.Resources.LocalDriving_License;
            this.smLocalDrivingLicenseApp.Name = "smLocalDrivingLicenseApp";
            this.smLocalDrivingLicenseApp.Size = new System.Drawing.Size(293, 22);
            this.smLocalDrivingLicenseApp.Text = "Local Driving License Applications";
            // 
            // smInternationalDLApp
            // 
            this.smInternationalDLApp.Image = global::DVLD.Properties.Resources.International_32;
            this.smInternationalDLApp.Name = "smInternationalDLApp";
            this.smInternationalDLApp.Size = new System.Drawing.Size(293, 22);
            this.smInternationalDLApp.Text = "International Driving License Applications";
            // 
            // smDetainLicenses
            // 
            this.smDetainLicenses.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smManageDetainedLicense,
            this.smDetaineLicense,
            this.smReleaseDetainedLicenses});
            this.smDetainLicenses.Image = global::DVLD.Properties.Resources.Detain_512;
            this.smDetainLicenses.Name = "smDetainLicenses";
            this.smDetainLicenses.Size = new System.Drawing.Size(213, 22);
            this.smDetainLicenses.Text = "Detain Licenses";
            // 
            // smManageDetainedLicense
            // 
            this.smManageDetainedLicense.Image = global::DVLD.Properties.Resources.Detain_512;
            this.smManageDetainedLicense.Name = "smManageDetainedLicense";
            this.smManageDetainedLicense.Size = new System.Drawing.Size(214, 22);
            this.smManageDetainedLicense.Text = "Manage Detained Licenses";
            // 
            // smDetaineLicense
            // 
            this.smDetaineLicense.Image = global::DVLD.Properties.Resources.Detain_512;
            this.smDetaineLicense.Name = "smDetaineLicense";
            this.smDetaineLicense.Size = new System.Drawing.Size(214, 22);
            this.smDetaineLicense.Text = "Detain License";
            // 
            // smReleaseDetainedLicenses
            // 
            this.smReleaseDetainedLicenses.Image = global::DVLD.Properties.Resources.Release_Detained_License_512;
            this.smReleaseDetainedLicenses.Name = "smReleaseDetainedLicenses";
            this.smReleaseDetainedLicenses.Size = new System.Drawing.Size(214, 22);
            this.smReleaseDetainedLicenses.Text = "Release Detained License";
            // 
            // smManageApplicationTypes
            // 
            this.smManageApplicationTypes.Image = global::DVLD.Properties.Resources.Manage_Applications_64;
            this.smManageApplicationTypes.Name = "smManageApplicationTypes";
            this.smManageApplicationTypes.Size = new System.Drawing.Size(213, 22);
            this.smManageApplicationTypes.Text = "Manage Application Types";
            // 
            // smManageTestTypes
            // 
            this.smManageTestTypes.Image = global::DVLD.Properties.Resources.Test_Type_64;
            this.smManageTestTypes.Name = "smManageTestTypes";
            this.smManageTestTypes.Size = new System.Drawing.Size(213, 22);
            this.smManageTestTypes.Text = "Manage Test Types";
            // 
            // sToolStripMenuItem
            // 
            this.sToolStripMenuItem.Image = global::DVLD.Properties.Resources.People_400;
            this.sToolStripMenuItem.Name = "sToolStripMenuItem";
            this.sToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.sToolStripMenuItem.Text = "People";
            // 
            // sToolStripMenuItem1
            // 
            this.sToolStripMenuItem1.Image = global::DVLD.Properties.Resources.Drivers_64;
            this.sToolStripMenuItem1.Name = "sToolStripMenuItem1";
            this.sToolStripMenuItem1.Size = new System.Drawing.Size(71, 20);
            this.sToolStripMenuItem1.Text = "Drivers";
            // 
            // sToolStripMenuItem2
            // 
            this.sToolStripMenuItem2.Image = global::DVLD.Properties.Resources.Add_New_User_72;
            this.sToolStripMenuItem2.Name = "sToolStripMenuItem2";
            this.sToolStripMenuItem2.Size = new System.Drawing.Size(63, 20);
            this.sToolStripMenuItem2.Text = "Users";
            // 
            // sToolStripMenuItem3
            // 
            this.sToolStripMenuItem3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smCurrentAccountInfo,
            this.smChangePassword,
            this.smSignOut});
            this.sToolStripMenuItem3.Image = global::DVLD.Properties.Resources.account_settings_64;
            this.sToolStripMenuItem3.Name = "sToolStripMenuItem3";
            this.sToolStripMenuItem3.Size = new System.Drawing.Size(125, 20);
            this.sToolStripMenuItem3.Text = "Account Settings";
            // 
            // smCurrentAccountInfo
            // 
            this.smCurrentAccountInfo.Image = global::DVLD.Properties.Resources.PersonDetails_32;
            this.smCurrentAccountInfo.Name = "smCurrentAccountInfo";
            this.smCurrentAccountInfo.Size = new System.Drawing.Size(186, 22);
            this.smCurrentAccountInfo.Text = "Current Account Info";
            // 
            // smChangePassword
            // 
            this.smChangePassword.Image = global::DVLD.Properties.Resources.Password_32;
            this.smChangePassword.Name = "smChangePassword";
            this.smChangePassword.Size = new System.Drawing.Size(186, 22);
            this.smChangePassword.Text = "Change Password";
            // 
            // smSignOut
            // 
            this.smSignOut.Image = global::DVLD.Properties.Resources.sign_out_32__2;
            this.smSignOut.Name = "smSignOut";
            this.smSignOut.Size = new System.Drawing.Size(186, 22);
            this.smSignOut.Text = "Sign out";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.Text = "Main";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem AppSM;
        private System.Windows.Forms.ToolStripMenuItem sToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem sToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem sToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem smDrivingLicensesServices;
        private System.Windows.Forms.ToolStripMenuItem smManageApplications;
        private System.Windows.Forms.ToolStripMenuItem smDetainLicenses;
        private System.Windows.Forms.ToolStripMenuItem smManageApplicationTypes;
        private System.Windows.Forms.ToolStripMenuItem smManageTestTypes;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripMenuItem smNewDrivingLicense;
        private System.Windows.Forms.ToolStripMenuItem smRenewDrivingLicense;
        private System.Windows.Forms.ToolStripMenuItem smReplacement;
        private System.Windows.Forms.ToolStripMenuItem smReleaseDetainedLicense;
        private System.Windows.Forms.ToolStripMenuItem smRetakeTest;
        private System.Windows.Forms.ToolStripMenuItem smLocalLicense;
        private System.Windows.Forms.ToolStripMenuItem smInternationalLicense;
        private System.Windows.Forms.ToolStripMenuItem smLocalDrivingLicenseApp;
        private System.Windows.Forms.ToolStripMenuItem smInternationalDLApp;
        private System.Windows.Forms.ToolStripMenuItem smManageDetainedLicense;
        private System.Windows.Forms.ToolStripMenuItem smDetaineLicense;
        private System.Windows.Forms.ToolStripMenuItem smReleaseDetainedLicenses;
        private System.Windows.Forms.ToolStripMenuItem smCurrentAccountInfo;
        private System.Windows.Forms.ToolStripMenuItem smChangePassword;
        private System.Windows.Forms.ToolStripMenuItem smSignOut;
    }
}

