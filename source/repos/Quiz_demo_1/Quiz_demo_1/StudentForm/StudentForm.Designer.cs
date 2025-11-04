using System.ComponentModel;
using System.Windows.Forms;

namespace Quiz_demo_1
{
    partial class StudentForm 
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
            this.trangChủToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.giáoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.danhSáchLớpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đềThiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lịchSửThiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelloadform = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.trangChủToolStripMenuItem,
            this.giáoToolStripMenuItem,
            this.danhSáchLớpToolStripMenuItem,
            this.đềThiToolStripMenuItem,
            this.lịchSửThiToolStripMenuItem,
            this.đăngXuấtToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // trangChủToolStripMenuItem
            // 
            this.trangChủToolStripMenuItem.Name = "trangChủToolStripMenuItem";
            this.trangChủToolStripMenuItem.Size = new System.Drawing.Size(104, 29);
            this.trangChủToolStripMenuItem.Text = "Trang chủ";
            this.trangChủToolStripMenuItem.Click += new System.EventHandler(this.trangChủToolStripMenuItem_Click);
            // 
            // giáoToolStripMenuItem
            // 
            this.giáoToolStripMenuItem.Name = "giáoToolStripMenuItem";
            this.giáoToolStripMenuItem.Size = new System.Drawing.Size(101, 29);
            this.giáoToolStripMenuItem.Text = "Giáo viên";
            this.giáoToolStripMenuItem.Click += new System.EventHandler(this.giáoToolStripMenuItem_Click);
            // 
            // danhSáchLớpToolStripMenuItem
            // 
            this.danhSáchLớpToolStripMenuItem.Name = "danhSáchLớpToolStripMenuItem";
            this.danhSáchLớpToolStripMenuItem.Size = new System.Drawing.Size(141, 29);
            this.danhSáchLớpToolStripMenuItem.Text = "Danh sách lớp";
            this.danhSáchLớpToolStripMenuItem.Click += new System.EventHandler(this.danhSáchLớpToolStripMenuItem_Click);
            // 
            // đềThiToolStripMenuItem
            // 
            this.đềThiToolStripMenuItem.Name = "đềThiToolStripMenuItem";
            this.đềThiToolStripMenuItem.Size = new System.Drawing.Size(75, 29);
            this.đềThiToolStripMenuItem.Text = "Đề thi";
            this.đềThiToolStripMenuItem.Click += new System.EventHandler(this.đềThiToolStripMenuItem_Click);
            // 
            // lịchSửThiToolStripMenuItem
            // 
            this.lịchSửThiToolStripMenuItem.Name = "lịchSửThiToolStripMenuItem";
            this.lịchSửThiToolStripMenuItem.Size = new System.Drawing.Size(107, 29);
            this.lịchSửThiToolStripMenuItem.Text = "Lịch sử thi";
            this.lịchSửThiToolStripMenuItem.Click += new System.EventHandler(this.lịchSửThiToolStripMenuItem_Click);
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(109, 29);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng xuất";
            this.đăngXuấtToolStripMenuItem.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem_Click);
            // 
            // panelloadform
            // 
            this.panelloadform.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelloadform.Location = new System.Drawing.Point(0, 33);
            this.panelloadform.Name = "panelloadform";
            this.panelloadform.Size = new System.Drawing.Size(800, 417);
            this.panelloadform.TabIndex = 1;
            this.panelloadform.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelloadform);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "StudentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StudentForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.StudentForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem trangChủToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem giáoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem danhSáchLớpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đềThiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lịchSửThiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.Panel panelloadform;
    }
}